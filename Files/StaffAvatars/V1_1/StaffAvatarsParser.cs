using System.Xml.Linq;
using i28511.Hattrick.ApiTrick.Parsing;

namespace i28511.Hattrick.ApiTrick.Files.StaffAvatars.V1_1;

/// <summary>Parser for staffavatars 1.1.</summary>
public sealed class StaffAvatarsParser : ChppParser<StaffAvatarsData>
{
    /// <inheritdoc/>
    public override string FileName => "staffavatars";

    /// <inheritdoc/>
    public override string Version => "1.1";

    /// <inheritdoc/>
    protected override StaffAvatarsData Map(XElement root) => new()
    {
        Trainer = root.OptChild("Trainer") is { } t
            ? new StaffAvatarsTrainer { TrainerId = t.Long("TrainerId"), Avatar = MapAvatar(t.OptChild("Avatar")) }
            : null,
        Staff = root.List("StaffMembers", "Staff", s => new StaffAvatarsStaff
        {
            StaffId = s.Long("StaffId"),
            Avatar = MapAvatar(s.OptChild("Avatar"))
        })
    };

    private static StaffAvatarsAvatar? MapAvatar(XElement? a) => a is null
        ? null
        : new StaffAvatarsAvatar
        {
            BackgroundImage = a.OptStr("BackgroundImage"),
            Layers = a.Items("Layer", l => new StaffAvatarsAvatarLayer(l.OptIntAttr("x"), l.OptIntAttr("y"), l.OptStr("Image")))
        };
}
