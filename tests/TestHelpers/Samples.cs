using System.Xml.Linq;
using i28511.Hattrick.ApiTrick.Parsing;

namespace i28511.Hattrick.ApiTrick.Tests.TestHelpers;

/// <summary>Real CHPP responses from tests/Samples (anonymized by tools/ChppSamples).</summary>
public static class Samples
{
    /// <summary>Folder of the samples copied to the test output.</summary>
    public static string Folder { get; } = Path.Combine(AppContext.BaseDirectory, "Samples");

    /// <summary>The raw text of a sample, by name without extension (for example <c>teamdetails-4.0</c>).</summary>
    public static string Text(string name) => File.ReadAllText(Path.Combine(Folder, name + ".xml"));

    /// <summary>A sample as a document.</summary>
    public static XDocument Load(string name) => XDocument.Parse(Text(name));

    /// <summary>Parses a sample with <typeparamref name="TParser"/>.</summary>
    public static TDomain Parse<TParser, TDomain>(string name)
        where TParser : ChppParser<TDomain>, new()
        where TDomain : class => new TParser().Parse(Load(name));

    /// <summary>
    /// Parses a sample after removing every element named in <paramref name="elementsToRemove"/>, to check
    /// that the parser tolerates optional elements that are missing.
    /// </summary>
    public static TDomain ParseWithout<TParser, TDomain>(string name, params string[] elementsToRemove)
        where TParser : ChppParser<TDomain>, new()
        where TDomain : class
    {
        var document = Load(name);
        document.Descendants().Where(e => elementsToRemove.Contains(e.Name.LocalName)).ToList().ForEach(e => e.Remove());
        return new TParser().Parse(document);
    }
}
