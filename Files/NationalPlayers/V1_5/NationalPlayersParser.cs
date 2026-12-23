using System.Xml.Linq;
using i28511.Hattrick.ApiTrick.Enums;
using i28511.Hattrick.ApiTrick.Parsing;

namespace i28511.Hattrick.ApiTrick.Files.NationalPlayers.V1_5;

/// <summary>Parser for nationalplayers 1.5.</summary>
public sealed class NationalPlayersParser : ChppParser<NationalPlayersData>
{
    /// <inheritdoc/>
    public override string FileName => "nationalplayers";

    /// <inheritdoc/>
    public override string Version => "1.5";

    /// <inheritdoc/>
    protected override NationalPlayersData Map(XElement root) => new()
    {
        TeamId = root.Long("TeamID"),
        TeamName = root.OptStr("TeamName"),
        ActionType = root.OptStr("ActionType"),
        Players = root.List("Players", "Player", p => new NationalPlayersPlayer
        {
            PlayerId = p.Long("PlayerID"),
            PlayerName = p.OptStr("PlayerName"),
            Cards = p.OptInt("Cards"),
            Specialty = p.OptEnum<SpecialtyType>("Specialty"),
            Avatar = p.OptChild("Avatar") is { } a
                ? new NationalPlayersAvatar
                {
                    BackgroundImage = a.OptStr("BackgroundImage"),
                    Layers = a.Items("Layer", l => new NationalPlayersAvatarLayer(l.OptIntAttr("x"), l.OptIntAttr("y"), l.OptStr("Image")))
                }
                : null
        })
    };
}
