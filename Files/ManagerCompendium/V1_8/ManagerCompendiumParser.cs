using System.Globalization;
using System.Xml.Linq;
using i28511.Hattrick.ApiTrick.Parsing;

namespace i28511.Hattrick.ApiTrick.Files.ManagerCompendium.V1_8;

/// <summary>Parser for managercompendium 1.8.</summary>
public sealed class ManagerCompendiumParser : ChppParser<ManagerCompendiumData>
{
    /// <inheritdoc/>
    public override string FileName => "managercompendium";

    /// <inheritdoc/>
    public override string Version => "1.8";

    /// <inheritdoc/>
    protected override ManagerCompendiumData Map(XElement root)
    {
        var m = root.Child("Manager");
        return new ManagerCompendiumData
        {
            UserId = m.Long("UserId"),
            LoginName = m.OptStr("Loginname"),
            SupporterTier = m.OptStr("SupporterTier"),
            LastLogins = m.List("LastLogins", "LoginTime", l => MapLogin(l.Value)),
            Language = Ref(m.OptChild("Language"), "Language"),
            Country = Ref(m.OptChild("Country"), "Country"),
            Currency = m.OptChild("Currency") is { } c
                ? new ManagerCompendiumCurrency { CurrencyName = c.OptStr("CurrencyName"), CurrencyRate = c.OptDecimal("CurrencyRate") }
                : null,
            HasManagerLicense = m.OptBool("HasManagerLicense"),
            Teams = m.List("Teams", "Team", MapTeam),
            NationalTeamCoach = NationalTeams(m.OptChild("NationalTeamCoach")),
            NationalTeamAssistant = NationalTeams(m.OptChild("NationalTeamAssistant")),
            Avatar = m.OptChild("Avatar") is { } a
                ? new ManagerCompendiumAvatar
                {
                    BackgroundImage = a.OptStr("BackgroundImage"),
                    Layers = a.Items("Layer", l => new ManagerCompendiumAvatarLayer(l.OptIntAttr("x"), l.OptIntAttr("y"), l.OptStr("Image")))
                }
                : null
        };
    }

    private static ManagerCompendiumTeam MapTeam(XElement t) => new()
    {
        TeamId = t.Long("TeamId"),
        TeamName = t.OptStr("TeamName"),
        GenderId = t.OptInt("GenderID"),
        LeagueSystemId = t.OptInt("LeagueSystemID"),
        Arena = Ref(t.OptChild("Arena"), "Arena"),
        League = Ref(t.OptChild("League"), "League"),
        Season = t.OptChild("League")?.OptInt("Season"),
        Country = Ref(t.OptChild("Country"), "Country"),
        LeagueLevelUnit = Ref(t.OptChild("LeagueLevelUnit"), "LeagueLevelUnit"),
        Region = Ref(t.OptChild("Region"), "Region"),
        YouthTeam = t.OptChild("YouthTeam") is { } y && y.OptLong("YouthTeamId") is { } id and > 0
            ? new ManagerCompendiumYouthTeam
            {
                YouthTeamId = id,
                YouthTeamName = y.OptStr("YouthTeamName"),
                YouthLeague = Ref(y.OptChild("YouthLeague"), "YouthLeague")
            }
            : null
    };

    private static IReadOnlyList<ManagerCompendiumRef> NationalTeams(XElement? e) =>
        e is null ? [] : e.Elements("NationalTeam").Select(n => Ref(n, "NationalTeam")).OfType<ManagerCompendiumRef>().ToList();

    private static ManagerCompendiumRef? Ref(XElement? e, string prefix) =>
        e?.OptLong(prefix + "Id") is { } id ? new ManagerCompendiumRef(id, e.OptStr(prefix + "Name")) : null;

    private static ManagerCompendiumLogin MapLogin(string raw)
    {
        var parts = raw.Split(" : ", 2, StringSplitOptions.TrimEntries);
        DateTime? time = DateTime.TryParseExact(parts[0], "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out var t)
            ? t
            : null;
        return new ManagerCompendiumLogin(time, parts.Length > 1 && parts[1].Length > 0 ? parts[1] : null, raw);
    }
}
