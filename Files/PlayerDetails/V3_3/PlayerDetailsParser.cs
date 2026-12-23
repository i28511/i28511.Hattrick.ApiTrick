using System.Xml.Linq;
using i28511.Hattrick.ApiTrick.Enums;
using i28511.Hattrick.ApiTrick.Parsing;

namespace i28511.Hattrick.ApiTrick.Files.PlayerDetails.V3_3;

/// <summary>Parser for playerdetails 3.3.</summary>
public sealed class PlayerDetailsParser : ChppParser<PlayerDetailsData>
{
    /// <inheritdoc/>
    public override string FileName => "playerdetails";

    /// <inheritdoc/>
    public override string Version => "3.3";

    /// <inheritdoc/>
    protected override PlayerDetailsData Map(XElement root) => new()
    {
        IsPlayingMatch = root.OptBool("IsPlayingMatch"),
        Player = MapPlayer(root.Child("Player"))
    };

    private static PlayerDetailsPlayer MapPlayer(XElement p) => new()
    {
        PlayerId = p.Long("PlayerID"),
        FirstName = p.OptStr("FirstName"),
        NickName = p.OptStr("NickName"),
        LastName = p.OptStr("LastName"),
        PlayerNumber = p.OptInt("PlayerNumber"),
        PlayerCategory = p.OptEnum<PlayerCategory>("PlayerCategoryID"),
        OwnerNotes = p.OptStr("OwnerNotes"),
        Age = p.OptInt("Age"),
        AgeDays = p.OptInt("AgeDays"),
        NextBirthDay = p.OptDate("NextBirthDay"),
        GenderId = p.OptInt("GenderID"),
        ArrivalDate = p.OptDate("ArrivalDate"),
        PlayerForm = p.OptInt("PlayerForm"),
        Cards = p.OptInt("Cards"),
        InjuryLevel = p.OptInt("InjuryLevel") is { } injury and >= 0 ? injury : null,
        Statement = p.OptStr("Statement"),
        PlayerLanguage = p.OptStr("PlayerLanguage"),
        PlayerLanguageId = p.OptInt("PlayerLanguageID"),
        TrainerData = p.OptChild("TrainerData") is { HasElements: true } t
            ? new PlayerDetailsTrainerData(t.OptInt("TrainerType"), t.OptInt("TrainerSkillLevel"))
            : null,
        OwningTeam = p.OptChild("OwningTeam") is { } owner && owner.OptLong("TeamID") is { } ownerId
            ? new PlayerDetailsOwningTeam(ownerId, owner.OptStr("TeamName"), owner.OptInt("LeagueID"))
            : null,
        Salary = p.OptDecimal("Salary"),
        IsAbroad = p.OptBool("IsAbroad"),
        Agreeability = p.OptEnum<PlayerAgreeability>("Agreeability"),
        Aggressiveness = p.OptEnum<PlayerAggressiveness>("Aggressiveness"),
        Honesty = p.OptEnum<PlayerHonesty>("Honesty"),
        Experience = p.OptInt("Experience"),
        Loyalty = p.OptInt("Loyalty"),
        MotherClubBonus = p.OptBool("MotherClubBonus"),
        MotherClub = MapTeam(p.OptChild("MotherClub")),
        Leadership = p.OptInt("Leadership"),
        Specialty = p.OptEnum<SpecialtyType>("Specialty"),
        NativeCountryId = p.OptInt("NativeCountryID"),
        NativeLeagueId = p.OptInt("NativeLeagueID"),
        NativeLeagueName = p.OptStr("NativeLeagueName"),
        Tsi = p.OptInt("TSI"),
        PlayerSkills = p.OptChild("PlayerSkills") is { HasElements: true } s && s.IsAvailable()
            ? new PlayerDetailsSkills
            {
                StaminaSkill = s.OptInt("StaminaSkill"),
                KeeperSkill = s.OptInt("KeeperSkill"),
                PlaymakerSkill = s.OptInt("PlaymakerSkill"),
                ScorerSkill = s.OptInt("ScorerSkill"),
                PassingSkill = s.OptInt("PassingSkill"),
                WingerSkill = s.OptInt("WingerSkill"),
                DefenderSkill = s.OptInt("DefenderSkill"),
                SetPiecesSkill = s.OptInt("SetPiecesSkill")
            }
            : null,
        Caps = p.OptInt("Caps"),
        CapsU20 = p.OptInt("CapsU20"),
        CareerGoals = p.OptInt("CareerGoals"),
        CareerHattricks = p.OptInt("CareerHattricks"),
        LeagueGoals = p.OptInt("LeagueGoals"),
        CupGoals = p.OptInt("CupGoals"),
        FriendliesGoals = p.OptInt("FriendliesGoals"),
        MatchesCurrentTeam = p.OptInt("MatchesCurrentTeam"),
        GoalsCurrentTeam = p.OptInt("GoalsCurrentTeam"),
        AssistsCurrentTeam = p.OptInt("AssistsCurrentTeam"),
        CareerAssists = p.OptInt("CareerAssists"),
        TransferListed = p.OptBool("TransferListed"),
        TransferDetails = p.OptChild("TransferDetails") is { HasElements: true } td
            ? new PlayerDetailsTransferDetails
            {
                AskingPrice = td.OptDecimal("AskingPrice"),
                Deadline = td.OptDate("Deadline"),
                HighestBid = td.OptDecimal("HighestBid"),
                BidderTeam = MapTeam(td.OptChild("BidderTeam"))
            }
            : null,
        TransferCompareAverage = p.OptDecimal("TransferCompareAverage"),
        TransferCompareAverageDate = p.OptDate("TransferCompareAverageDate"),
        LastMatch = p.OptChild("LastMatch") is { HasElements: true } m
            ? new PlayerDetailsLastMatch
            {
                Date = m.OptDate("Date"),
                MatchId = m.OptLong("MatchId"),
                PositionCode = m.OptInt("PositionCode"),
                PlayedMinutes = m.OptInt("PlayedMinutes"),
                Rating = m.OptDecimal("Rating"),
                RatingEndOfGame = m.OptDecimal("RatingEndOfGame")
            }
            : null,
        Trophies = p.List("TrophyList", "Trophy", MapTrophy)
    };

    private static PlayerDetailsTeam? MapTeam(XElement? team) =>
        team?.OptLong("TeamID") is { } id ? new PlayerDetailsTeam(id, team.OptStr("TeamName")) : null;

    private static PlayerDetailsTrophy MapTrophy(XElement t) => new()
    {
        TrophyTypeId = t.OptInt("TrophyTypeId"),
        TrophySeason = t.OptInt("TrophySeason"),
        LeagueLevel = t.OptInt("LeagueLevel"),
        LeagueLevelUnitId = t.OptLong("LeagueLevelUnitId"),
        LeagueLevelUnitName = t.OptStr("LeagueLevelUnitName"),
        GainedDate = t.OptDate("GainedDate"),
        ImageUrl = t.OptStr("ImageUrl"),
        TeamId = t.OptLong("TeamId"),
        TeamName = t.OptStr("TeamName")
    };
}
