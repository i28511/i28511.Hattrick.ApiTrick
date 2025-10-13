using i28511.Hattrick.ApiTrick.Parsing;
using i28511.Hattrick.ApiTrick.Enums;

namespace i28511.Hattrick.ApiTrick.Files.TeamDetails.V3_7;

/// <summary>
/// Parser for team details XML version 3.7.
/// </summary>
public sealed class TeamDetailsParser : BaseXmlParser<TeamDetailsXml, TeamDetailsData>
{
    /// <inheritdoc/>
    public override string Version => "3.7";

    /// <inheritdoc/>
    protected override TeamDetailsData MapToDomain(TeamDetailsXml xmlModel)
    {
        return new TeamDetailsData
        {
            User = MapUser(xmlModel.User!),
            Teams = xmlModel.Teams.Select(MapTeam).ToList()
        };
    }

    private static UserInfo MapUser(UserXml xml)
    {
        return new UserInfo
        {
            UserId = xml.UserId,
            Language = new LanguageInfo
            {
                LanguageId = xml.Language!.LanguageId,
                LanguageName = xml.Language.LanguageName
            },
            SupporterTier = ParseSupporterTier(xml.SupporterTier),
            Loginname = xml.Loginname,
            Name = xml.Name,
            ICQ = xml.ICQ,
            SignupDate = xml.SignupDate.ToNullableDateTime(),
            ActivationDate = xml.ActivationDate.ToNullableDateTime(),
            LastLoginDate = xml.LastLoginDate.ToNullableDateTime(),
            HasManagerLicense = xml.HasManagerLicense.ToBoolean(),
            NationalTeams = xml.NationalTeams?.Select(MapNationalTeam).ToList()
        };
    }

    private static NationalTeamInfo MapNationalTeam(NationalTeamXml xml)
    {
        return new NationalTeamInfo
        {
            NationalTeamStaffType = xml.NationalTeamStaffType,
            NationalTeamId = xml.NationalTeamId,
            NationalTeamName = xml.NationalTeamName
        };
    }

    private static TeamInfo MapTeam(TeamXml xml)
    {
        return new TeamInfo
        {
            TeamId = xml.TeamId,
            TeamName = xml.TeamName,
            ShortTeamName = xml.ShortTeamName,
            IsPrimaryClub = xml.IsPrimaryClub.ToBoolean(),
            FoundedDate = xml.FoundedDate.ToDateTime(),
            IsDeactivated = xml.IsDeactivated.ToBoolean(),
            Arena = new ArenaInfo
            {
                ArenaId = xml.Arena!.ArenaId,
                ArenaName = xml.Arena.ArenaName
            },
            League = new LeagueInfo
            {
                LeagueId = xml.League!.LeagueId,
                LeagueName = xml.League.LeagueName
            },
            Country = new CountryInfo
            {
                CountryId = xml.Country!.CountryId,
                CountryName = xml.Country.CountryName
            },
            Region = new RegionInfo
            {
                RegionId = xml.Region!.RegionId,
                RegionName = xml.Region.RegionName
            },
            Trainer = new TrainerInfo
            {
                PlayerId = xml.Trainer!.PlayerId
            },
            HomePage = xml.HomePage,
            DressUri = xml.DressUri,
            DressAlternateUri = xml.DressAlternateUri,
            LeagueLevelUnit = new LeagueLevelUnitInfo
            {
                LeagueLevelUnitId = xml.LeagueLevelUnit!.LeagueLevelUnitId,
                LeagueLevelUnitName = xml.LeagueLevelUnit.LeagueLevelUnitName,
                LeagueLevel = xml.LeagueLevelUnit.LeagueLevel
            },
            BotStatus = new BotStatusInfo
            {
                IsBot = xml.BotStatus!.IsBot.ToBoolean(),
                BotSince = xml.BotStatus.BotSince.ToNullableDateTime()
            },
            Cup = xml.Cup != null ? MapCup(xml.Cup) : null,
            PowerRating = xml.PowerRating != null ? MapPowerRating(xml.PowerRating) : null,
            FriendlyTeamId = TryParseInt(xml.FriendlyTeamId),
            NumberOfVictories = TryParseInt(xml.NumberOfVictories),
            NumberOfUndefeated = TryParseInt(xml.NumberOfUndefeated),
            TeamRank = TryParseInt(xml.TeamRank),
            Fanclub = new FanclubInfo
            {
                FanclubId = xml.Fanclub!.FanclubId,
                FanclubName = xml.Fanclub.FanclubName,
                FanclubSize = xml.Fanclub.FanclubSize
            },
            LogoUrl = xml.LogoUrl,
            YouthTeamId = xml.YouthTeamId,
            YouthTeamName = xml.YouthTeamName,
            NumberOfVisits = xml.NumberOfVisits,
            Guestbook = xml.Guestbook != null ? new GuestbookInfo
            {
                NumberOfGuestbookItems = xml.Guestbook.NumberOfGuestbookItems
            } : null,
            PressAnnouncement = xml.PressAnnouncement != null ? new PressAnnouncementInfo
            {
                Subject = xml.PressAnnouncement.Subject,
                Body = xml.PressAnnouncement.Body,
                SendDate = xml.PressAnnouncement.SendDate.ToDateTime()
            } : null,
            TeamColors = xml.TeamColors != null ? new TeamColorsInfo
            {
                BackgroundColor = xml.TeamColors.BackgroundColor,
                Color = xml.TeamColors.Color
            } : null,
            Flags = xml.Flags != null ? MapFlags(xml.Flags) : null,
            Trophies = xml.TrophyList?.Trophies.Select(MapTrophy).ToList(),
            SupportedTeams = xml.SupportedTeams != null ? MapSupportedTeams(xml.SupportedTeams) : null,
            MySupporters = xml.MySupporters != null ? MapMySupporters(xml.MySupporters) : null,
            PossibleToChallengeMidweek = xml.PossibleToChallengeMidweek.ToBoolean(),
            PossibleToChallengeWeekend = xml.PossibleToChallengeWeekend.ToBoolean()
        };
    }

    private static CupInfo MapCup(CupXml xml)
    {
        return new CupInfo
        {
            StillInCup = xml.StillInCup.ToBoolean(),
            CupId = TryParseInt(xml.CupId),
            CupName = xml.CupName,
            CupLeagueLevel = TryParseInt(xml.CupLeagueLevel),
            CupLevel = TryParseInt(xml.CupLevel)?.ToEnum<CupLevel>(),
            CupLevelIndex = TryParseInt(xml.CupLevelIndex)?.ToEnum<CupLevelIndex>(),
            MatchRound = TryParseInt(xml.MatchRound),
            MatchRoundsLeft = TryParseInt(xml.MatchRoundsLeft)
        };
    }

    private static PowerRatingInfo MapPowerRating(PowerRatingXml xml)
    {
        return new PowerRatingInfo
        {
            GlobalRanking = xml.GlobalRanking,
            LeagueRanking = xml.LeagueRanking,
            RegionRanking = xml.RegionRanking,
            PowerRating = xml.PowerRating
        };
    }

    private static FlagsInfo MapFlags(FlagsXml xml)
    {
        return new FlagsInfo
        {
            HomeFlags = xml.HomeFlags?.Select(f => new FlagInfo
            {
                LeagueId = f.LeagueId,
                LeagueName = f.LeagueName,
                CountryCode = f.CountryCode
            }).ToList(),
            AwayFlags = xml.AwayFlags?.Select(f => new FlagInfo
            {
                LeagueId = f.LeagueId,
                LeagueName = f.LeagueName,
                CountryCode = f.CountryCode
            }).ToList()
        };
    }

    private static TrophyInfo MapTrophy(TrophyXml xml)
    {
        return new TrophyInfo
        {
            TrophyTypeId = xml.TrophyTypeId,
            TrophySeason = xml.TrophySeason,
            LeagueLevel = xml.LeagueLevel,
            LeagueLevelUnitId = xml.LeagueLevelUnitId,
            LeagueLevelUnitName = xml.LeagueLevelUnitName,
            GainedDate = xml.GainedDate.ToDateTime(),
            ImageUrl = xml.ImageUrl,
            CupLeagueLevel = TryParseInt(xml.CupLeagueLevel),
            CupLevel = TryParseInt(xml.CupLevel)?.ToEnum<CupLevel>(),
            CupLevelIndex = TryParseInt(xml.CupLevelIndex)?.ToEnum<CupLevelIndex>()
        };
    }

    private static SupportedTeamsInfo MapSupportedTeams(SupportedTeamsXml xml)
    {
        return new SupportedTeamsInfo
        {
            TotalItems = xml.TotalItems,
            MaxItems = xml.MaxItems,
            Teams = xml.Teams.Select(MapSupportedTeam).ToList()
        };
    }

    private static SupportedTeamInfo MapSupportedTeam(SupportedTeamXml xml)
    {
        return new SupportedTeamInfo
        {
            UserId = xml.UserId,
            LoginName = xml.LoginName,
            TeamId = xml.TeamId,
            TeamName = xml.TeamName,
            LeagueId = xml.LeagueId,
            LeagueName = xml.LeagueName,
            LeagueLevelUnitId = xml.LeagueLevelUnitId,
            LeagueLevelUnitName = xml.LeagueLevelUnitName,
            LastMatch = xml.LastMatch != null ? MapLastMatch(xml.LastMatch) : null,
            NextMatch = xml.NextMatch != null ? MapNextMatch(xml.NextMatch) : null,
            PressAnnouncement = xml.PressAnnouncement != null ? new PressAnnouncementSummaryInfo
            {
                SendDate = xml.PressAnnouncement.SendDate.ToDateTime(),
                Subject = xml.PressAnnouncement.Subject,
                Body = xml.PressAnnouncement.Body
            } : null
        };
    }

    private static MatchSummaryInfo MapLastMatch(LastMatchXml xml)
    {
        return new MatchSummaryInfo
        {
            MatchId = xml.MatchId,
            MatchDate = xml.MatchDate.ToDateTime(),
            HomeTeamId = xml.HomeTeamId,
            HomeTeamName = xml.HomeTeamName,
            HomeGoals = TryParseInt(xml.HomeGoals),
            AwayTeamId = xml.AwayTeamId,
            AwayTeamName = xml.AwayTeamName,
            AwayGoals = TryParseInt(xml.AwayGoals)
        };
    }

    private static MatchSummaryInfo MapNextMatch(NextMatchXml xml)
    {
        return new MatchSummaryInfo
        {
            MatchId = xml.MatchId,
            MatchDate = xml.MatchDate.ToDateTime(),
            HomeTeamId = xml.HomeTeamId,
            HomeTeamName = xml.HomeTeamName,
            HomeGoals = null,
            AwayTeamId = xml.AwayTeamId,
            AwayTeamName = xml.AwayTeamName,
            AwayGoals = null
        };
    }

    private static MySupportersInfo MapMySupporters(MySupportersXml xml)
    {
        return new MySupportersInfo
        {
            TotalItems = xml.TotalItems,
            MaxItems = xml.MaxItems,
            Teams = xml.Teams.Select(t => new SupporterTeamInfo
            {
                UserId = t.UserId,
                LoginName = t.LoginName,
                TeamId = t.TeamId,
                TeamName = t.TeamName,
                LeagueId = t.LeagueId,
                LeagueName = t.LeagueName,
                LeagueLevelUnitId = t.LeagueLevelUnitId,
                LeagueLevelUnitName = t.LeagueLevelUnitName
            }).ToList()
        };
    }

    private static SupporterTier? ParseSupporterTier(string? value)
    {
        if (string.IsNullOrWhiteSpace(value) || value.Equals("none", StringComparison.OrdinalIgnoreCase))
            return null;

        return value.ToLowerInvariant() switch
        {
            "silver" => SupporterTier.Silver,
            "gold" => SupporterTier.Gold,
            "platinum" => SupporterTier.Platinum,
            "diamond" => SupporterTier.Diamond,
            _ => null
        };
    }

    private static int? TryParseInt(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return null;

        return int.TryParse(value, out var result) ? result : null;
    }
}

