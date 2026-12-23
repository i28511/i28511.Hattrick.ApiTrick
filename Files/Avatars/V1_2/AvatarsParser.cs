using System.Xml.Linq;
using i28511.Hattrick.ApiTrick.Parsing;

namespace i28511.Hattrick.ApiTrick.Files.Avatars.V1_2;

/// <summary>Parser for avatars 1.2.</summary>
public sealed class AvatarsParser : ChppParser<AvatarsData>
{
    /// <inheritdoc/>
    public override string FileName => "avatars";

    /// <inheritdoc/>
    public override string Version => "1.2";

    /// <inheritdoc/>
    protected override AvatarsData Map(XElement root)
    {
        var team = root.Child("Team");
        return new AvatarsData
        {
            TeamId = team.Long("TeamId"),
            Players = team.List("Players", "Player", p => new AvatarsPlayer
            {
                PlayerId = p.Long("PlayerID"),
                Avatar = MapAvatar(p.OptChild("Avatar"))
            })
        };
    }

    private static AvatarsAvatar? MapAvatar(XElement? a) => a is null
        ? null
        : new AvatarsAvatar
        {
            BackgroundImage = a.OptStr("BackgroundImage"),
            Layers = a.Items("Layer", l => new AvatarsAvatarLayer(l.OptIntAttr("x"), l.OptIntAttr("y"), l.OptStr("Image")))
        };
}
