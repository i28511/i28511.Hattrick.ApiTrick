using System.Text.RegularExpressions;
using System.Xml.Linq;
using FluentAssertions;
using i28511.Hattrick.ApiTrick.Tests.TestHelpers;
using Microsoft.Extensions.Configuration;
using Xunit;

namespace i28511.Hattrick.ApiTrick.Tests.Core;

/// <summary>
/// The samples come from a real account and the repository is public: they must not contain the owner's
/// identifying values. The list of values lives in the user secrets (ChppSamples:Replacements, the same
/// list tools/ChppSamples uses), never in the repository.
/// </summary>
public class SampleAnonymizationTests
{
    [Fact]
    public void Samples_HaveNoPersonalFields()
    {
        foreach (var file in Directory.GetFiles(Samples.Folder, "*.xml"))
        {
            var document = XDocument.Load(file);
            foreach (var element in document.Descendants().Where(e => !e.HasElements && e.Value.Length > 0))
            {
                var name = element.Name.LocalName;
                if (name is "Loginname" or "LoginName")
                {
                    element.Value.Should().Be("example_user", $"{Path.GetFileName(file)} {element.Name}");
                }

                if (name is "ICQ" or "Email")
                {
                    element.Value.Should().BeEmpty($"{Path.GetFileName(file)} {element.Name}");
                }
            }
        }
    }

    [SkippableFact]
    public void Samples_DoNotContainTheOwnersValues()
    {
        var replacements = new ConfigurationBuilder().AddUserSecrets<SampleAnonymizationTests>().Build()["ChppSamples:Replacements"];
        Skip.If(string.IsNullOrWhiteSpace(replacements), "ChppSamples:Replacements is not set in the user secrets.");

        var originals = replacements!.Split('|', StringSplitOptions.RemoveEmptyEntries)
            .Select(p => p.Split("=>", 2)[0].Trim())
            .Where(v => v.Length > 0)
            .ToList();
        var leaks = new List<string>();

        foreach (var file in Directory.GetFiles(Samples.Folder, "*.xml"))
        {
            var document = XDocument.Load(file);
            var values = document.Descendants().Where(e => !e.HasElements).Select(e => e.Value)
                .Concat(document.Descendants().SelectMany(e => e.Attributes()).Select(a => a.Value))
                .ToList();

            foreach (var original in originals)
            {
                var pattern = original.All(char.IsAsciiDigit) ? $@"(?<!\d){original}(?!\d)"
                    : original.Contains(' ') ? Regex.Escape(original)
                    : null;
                var leaked = pattern is null
                    ? values.Any(v => v.Trim() == original)
                    : values.Any(v => Regex.IsMatch(v, pattern));
                if (leaked)
                {
                    // The value itself is not printed: the test output may be public too.
                    leaks.Add($"{Path.GetFileName(file)}: replacement #{originals.IndexOf(original) + 1}");
                }
            }
        }

        leaks.Should().BeEmpty("run tools/ChppSamples again to anonymize the samples");
    }

    [Fact]
    public void EveryCatalogFile_HasASample()
    {
        var names = Directory.GetFiles(Samples.Folder, "*.xml").Select(Path.GetFileNameWithoutExtension).ToList();
        foreach (var (file, version) in Catalog.ReadFiles)
        {
            names.Should().Contain($"{file}-{version}");
        }
    }
}
