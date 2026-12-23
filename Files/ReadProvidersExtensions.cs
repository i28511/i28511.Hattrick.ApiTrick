namespace i28511.Hattrick.ApiTrick;

/// <summary>Registration of every CHPP file provider at once.</summary>
public static class ReadProvidersExtensions
{
    /// <summary>
    /// Adds the provider of every CHPP file ApiTrick supports (56 files, each in its latest version). The
    /// providers of files with write actions (training, playerdetails, matchorders, live, challenges,
    /// youthplayerlist) also expose those actions; see <see cref="ChppWriteActions"/>.
    /// </summary>
    public static IHattrickApiBuilder AddAllReadProviders(this IHattrickApiBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        return builder
            // Team and club
            .AddTeamDetailsFile()
            .AddClubFile()
            .AddEconomyFile()
            .AddFansFile()
            .AddSupportersFile()
            .AddAvatarsFile()
            .AddStaffAvatarsFile()
            .AddStaffListFile()
            .AddArenaDetailsFile()
            .AddAchievementsFile()
            .AddBookmarksFile()
            .AddManagerCompendiumFile()
            .AddHofPlayersFile()
            .AddCurrentBidsFile()
            // Players and training
            .AddPlayersFile()
            .AddPlayerDetailsFile()
            .AddPlayerEventsFile()
            .AddTrainingEventsFile()
            .AddTrainingFile()
            .AddTransfersPlayerFile()
            .AddTransfersTeamFile()
            .AddTransferSearchFile()
            .AddNationalPlayersFile()
            // Matches
            .AddMatchesFile()
            .AddMatchesArchiveFile()
            .AddMatchDetailsFile()
            .AddMatchLineupFile()
            .AddMatchOrdersFile()
            .AddLiveFile()
            .AddChallengesFile()
            // Leagues, world and competitions
            .AddLeagueDetailsFile()
            .AddLeagueFixturesFile()
            .AddLeagueLevelsFile()
            .AddRegionDetailsFile()
            .AddWorldDetailsFile()
            .AddWorldLanguagesFile()
            .AddTranslationsFile()
            .AddWorldCupFile()
            .AddNationalTeamsFile()
            .AddNationalTeamDetailsFile()
            .AddSearchFile()
            .AddAlliancesFile()
            .AddAllianceDetailsFile()
            .AddLadderListFile()
            .AddLadderDetailsFile()
            .AddTournamentListFile()
            .AddTournamentDetailsFile()
            .AddTournamentLeagueTablesFile()
            .AddTournamentFixturesFile()
            .AddCupMatchesFile()
            // Youth
            .AddYouthTeamDetailsFile()
            .AddYouthPlayerListFile()
            .AddYouthPlayerDetailsFile()
            .AddYouthAvatarsFile()
            .AddYouthLeagueDetailsFile()
            .AddYouthLeagueFixturesFile();
    }
}
