using System.Xml.Linq;
using i28511.Hattrick.ApiTrick.Parsing;

namespace i28511.Hattrick.ApiTrick.Files.ArenaDetails.V1_7;

/// <summary>Parser for arenadetails 1.7.</summary>
public sealed class ArenaDetailsParser : ChppParser<ArenaDetailsData>
{
    /// <inheritdoc/>
    public override string FileName => "arenadetails";

    /// <inheritdoc/>
    public override string Version => "1.7";

    /// <inheritdoc/>
    protected override ArenaDetailsData Map(XElement root)
    {
        var arena = root.Child("Arena");
        return new ArenaDetailsData
        {
            ArenaId = arena.Long("ArenaID"),
            ArenaName = arena.OptStr("ArenaName"),
            ArenaImage = arena.OptStr("ArenaImage"),
            ArenaFallbackImage = arena.OptStr("ArenaFallbackImage"),
            Team = Ref(arena.OptChild("Team"), "Team"),
            League = Ref(arena.OptChild("League"), "League"),
            Region = Ref(arena.OptChild("Region"), "Region"),
            CurrentCapacity = Capacity(arena.OptChild("CurrentCapacity")),
            ExpandedCapacity = Capacity(arena.OptChild("ExpandedCapacity"))
        };
    }

    private static ArenaDetailsRef? Ref(XElement? e, string prefix) =>
        e?.OptLong(prefix + "ID") is { } id ? new ArenaDetailsRef(id, e.OptStr(prefix + "Name")) : null;

    private static ArenaDetailsCapacity? Capacity(XElement? c) => c is null || !c.IsAvailable()
        ? null
        : new ArenaDetailsCapacity
        {
            RebuiltDate = c.OptChild("RebuiltDate").IsAvailable() ? c.OptDate("RebuiltDate") : null,
            ExpansionDate = c.OptChild("ExpansionDate").IsAvailable() ? c.OptDate("ExpansionDate") : null,
            Terraces = c.OptInt("Terraces"),
            Basic = c.OptInt("Basic"),
            Roof = c.OptInt("Roof"),
            Vip = c.OptInt("VIP"),
            Total = c.OptInt("Total")
        };
}
