using System.Xml.Linq;
using i28511.Hattrick.ApiTrick.Parsing;

namespace i28511.Hattrick.ApiTrick.Files.YouthPlayerDetails.V1_4;

/// <summary>Mappings shared by youthplayerdetails 1.4 and youthplayerlist 1.4.</summary>
internal static class YouthPlayerMapping
{
    public static YouthPlayerDetailsSkills? Skills(XElement? skills) => skills is null ? null : new()
    {
        Keeper = Skill(skills, "KeeperSkill"),
        Defender = Skill(skills, "DefenderSkill"),
        Playmaker = Skill(skills, "PlaymakerSkill"),
        Winger = Skill(skills, "WingerSkill"),
        Passing = Skill(skills, "PassingSkill"),
        Scorer = Skill(skills, "ScorerSkill"),
        SetPieces = Skill(skills, "SetPiecesSkill")
    };

    private static YouthPlayerDetailsSkill? Skill(XElement skills, string name)
    {
        var value = skills.OptChild(name);
        var max = skills.OptChild(name + "Max");
        if (value is null && max is null)
        {
            return null;
        }

        var valueAvailable = value?.OptBoolAttr("IsAvailable") ?? false;
        var maxAvailable = max?.OptBoolAttr("IsAvailable") ?? false;
        return new YouthPlayerDetailsSkill
        {
            Value = valueAvailable ? skills.OptInt(name) : null,
            IsAvailable = valueAvailable,
            IsMaxReached = value?.OptBoolAttr("IsMaxReached") ?? false,
            MayUnlock = value?.OptBoolAttr("MayUnlock") ?? false,
            Max = maxAvailable ? skills.OptInt(name + "Max") : null,
            IsMaxAvailable = maxAvailable,
            MayUnlockMax = max?.OptBoolAttr("MayUnlock") ?? false
        };
    }

    public static YouthPlayerDetailsScoutCall? ScoutCall(XElement? call) => call is null || !call.IsAvailable() ? null : new()
    {
        ScoutId = call.OptChild("Scout")?.OptLong("ScoutId") ?? call.OptChild("Scout")?.OptLong("ScoutID"),
        ScoutName = call.OptChild("Scout")?.OptStr("ScoutName"),
        ScoutingRegionId = call.OptInt("ScoutingRegionID"),
        Comments = call.List("ScoutComments", "ScoutComment", c => new YouthPlayerDetailsScoutComment(
            c.OptStr("CommentText"), c.OptInt("CommentType"), c.OptInt("CommentSkillType"), c.OptInt("CommentSkillLevel")))
    };

    public static YouthPlayerDetailsLastMatch? LastMatch(XElement? match) => match is null || !match.IsAvailable() ? null : new(
        match.OptDate("Date"),
        match.OptLong("YouthMatchID"),
        match.OptInt("PositionCode"),
        match.OptInt("PlayedMinutes"),
        match.OptDecimal("Rating"));
}
