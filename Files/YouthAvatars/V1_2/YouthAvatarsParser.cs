using System.Xml.Linq;
using i28511.Hattrick.ApiTrick.Parsing;

namespace i28511.Hattrick.ApiTrick.Files.YouthAvatars.V1_2;

/// <summary>Parser for youthavatars 1.2.</summary>
public sealed class YouthAvatarsParser : ChppParser<YouthAvatarsData>
{
    /// <inheritdoc/>
    public override string FileName => "youthavatars";

    /// <inheritdoc/>
    public override string Version => "1.2";

    /// <inheritdoc/>
    protected override YouthAvatarsData Map(XElement root)
    {
        var team = root.Child("YouthTeam");
        return new YouthAvatarsData
        {
            YouthTeamId = team.OptLong("YouthTeamId") ?? team.Long("YouthTeamID"),
            Players = team.List("YouthPlayers", "YouthPlayer", p => new YouthAvatarsPlayer(
                p.Long("YouthPlayerID"),
                p.OptChild("Avatar") is { } avatar
                    ? new YouthAvatarsAvatar(
                        avatar.OptStr("BackgroundImage"),
                        avatar.Items("Layer", l => new YouthAvatarsLayer(l.OptIntAttr("x"), l.OptIntAttr("y"), l.OptStr("Image"))))
                    : null))
        };
    }
}
