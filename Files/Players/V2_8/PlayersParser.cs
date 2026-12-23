using System.Xml.Linq;
using i28511.Hattrick.ApiTrick.Enums;
using i28511.Hattrick.ApiTrick.Parsing;

namespace i28511.Hattrick.ApiTrick.Files.Players.V2_8;

/// <summary>Parser for players 2.8.</summary>
public sealed class PlayersParser : ChppParser<PlayersData>
{
    /// <inheritdoc/>
    public override string FileName => "players";

    /// <inheritdoc/>
    public override string Version => "2.8";

    /// <inheritdoc/>
    protected override PlayersData Map(XElement root)
    {
        var team = root.Child("Team");
        return new PlayersData
        {
            IsYouth = root.OptBool("IsYouth"),
            ActionType = root.OptStr("ActionType"),
            IsPlayingMatch = root.OptBool("IsPlayingMatch"),
            TeamId = team.Long("TeamID"),
            TeamName = team.OptStr("TeamName"),
            Players = team.List("PlayerList", "Player", MapPlayer)
        };
    }

    private static PlayersPlayer MapPlayer(XElement p) => new()
    {
        PlayerId = p.Long("PlayerID"),
        FirstName = p.OptStr("FirstName"),
        NickName = p.OptStr("NickName"),
        LastName = p.OptStr("LastName"),
        PlayerNumber = p.OptInt("PlayerNumber"),
        Age = p.OptInt("Age"),
        AgeDays = p.OptInt("AgeDays"),
        GenderId = p.OptInt("GenderID"),
        ArrivalDate = p.OptDate("ArrivalDate"),
        OwnerNotes = p.OptStr("OwnerNotes"),
        Tsi = p.OptInt("TSI"),
        PlayerForm = p.OptInt("PlayerForm"),
        Statement = p.OptStr("Statement"),
        Experience = p.OptInt("Experience"),
        Loyalty = p.OptInt("Loyalty"),
        MotherClubBonus = p.OptBool("MotherClubBonus"),
        Leadership = p.OptInt("Leadership"),
        Salary = p.OptDecimal("Salary"),
        IsAbroad = p.OptBool("IsAbroad"),
        Agreeability = p.OptEnum<PlayerAgreeability>("Agreeability"),
        Aggressiveness = p.OptEnum<PlayerAggressiveness>("Aggressiveness"),
        Honesty = p.OptEnum<PlayerHonesty>("Honesty"),
        LeagueGoals = p.OptInt("LeagueGoals"),
        CupGoals = p.OptInt("CupGoals"),
        FriendliesGoals = p.OptInt("FriendliesGoals"),
        CareerGoals = p.OptInt("CareerGoals"),
        CareerHattricks = p.OptInt("CareerHattricks"),
        MatchesCurrentTeam = p.OptInt("MatchesCurrentTeam"),
        GoalsCurrentTeam = p.OptInt("GoalsCurrentTeam"),
        AssistsCurrentTeam = p.OptInt("AssistsCurrentTeam"),
        CareerAssists = p.OptInt("CareerAssists"),
        Specialty = p.OptEnum<SpecialtyType>("Specialty"),
        TransferListed = p.OptBool("TransferListed"),
        NationalTeamId = p.OptLong("NationalTeamID"),
        CountryId = p.OptInt("CountryID"),
        Caps = p.OptInt("Caps"),
        CapsU20 = p.OptInt("CapsU20"),
        Cards = p.OptInt("Cards"),
        InjuryLevel = p.OptInt("InjuryLevel") is { } injury and >= 0 ? injury : null,
        StaminaSkill = p.OptInt("StaminaSkill"),
        KeeperSkill = p.OptInt("KeeperSkill"),
        PlaymakerSkill = p.OptInt("PlaymakerSkill"),
        ScorerSkill = p.OptInt("ScorerSkill"),
        PassingSkill = p.OptInt("PassingSkill"),
        WingerSkill = p.OptInt("WingerSkill"),
        DefenderSkill = p.OptInt("DefenderSkill"),
        SetPiecesSkill = p.OptInt("SetPiecesSkill"),
        PlayerCategory = p.OptEnum<PlayerCategory>("PlayerCategoryId"),
        TrainerData = p.OptChild("TrainerData") is { HasElements: true } t
            ? new PlayersTrainerData(t.OptInt("TrainerType"), t.OptInt("TrainerSkillLevel"))
            : null,
        LastMatch = p.OptChild("LastMatch") is { HasElements: true } m
            ? new PlayersLastMatch
            {
                Date = m.OptDate("Date"),
                MatchId = m.OptLong("MatchId"),
                PositionCode = m.OptInt("PositionCode"),
                PlayedMinutes = m.OptInt("PlayedMinutes"),
                Rating = m.OptDecimal("Rating"),
                RatingEndOfGame = m.OptDecimal("RatingEndOfGame")
            }
            : null
    };
}
