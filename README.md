# i28511.Hattrick.ApiTrick

Typed .NET 10 client for the [Hattrick](https://www.hattrick.org) CHPP API. It covers every CHPP XML file
(56 files, each in its latest version) with a provider that returns typed records, plus the write actions
(lineups, training, challenges, bids, live list, youth skills) with the extended permission each one needs.

Requests are signed with OAuth 1.0a by [i28511.Hattrick.OAuth](https://www.nuget.org/packages/i28511.Hattrick.OAuth),
which is a package dependency; the same package gets the user's access token.

[![.NET](https://img.shields.io/badge/.NET-10.0-blue.svg)](https://dotnet.microsoft.com/download/dotnet/10.0)
[![NuGet](https://img.shields.io/nuget/v/i28511.Hattrick.ApiTrick.svg)](https://www.nuget.org/packages/i28511.Hattrick.ApiTrick/)
[![License: GPL v3](https://img.shields.io/badge/License-GPLv3-blue.svg)](https://www.gnu.org/licenses/gpl-3.0)

## Features

- One provider per CHPP file, registered one by one or all at once.
- Typed requests: properties map to the exact CHPP parameter names; unset parameters are not sent; numbers and
  dates use the CHPP formats whatever the process culture.
- Typed responses: dates as `DateTime`, flags as `bool`, money as `decimal`, codes as enums. Elements that are
  missing or marked `Available="False"` are `null`. Codes an enum does not know yet are kept as their number.
- Write actions as explicit methods, with the extended permission declared in `ChppWriteActions`.
- Errors as exceptions: `HattrickApiException` with the HTTP status or the CHPP error code, message and GUID;
  `InsufficientPermissionException` when the token lacks a permission. Messages never contain tokens.
- Tokens are never stored: they travel in each request.
- Every parser is tested against a real CHPP response (anonymized), and an integration test calls every
  provider against the real server.

## Installation

```bash
dotnet add package i28511.Hattrick.ApiTrick
```

You need a CHPP application (consumer key and secret) from Hattrick, and an access token for each user.

## Getting an access token

The OAuth flow comes from i28511.Hattrick.OAuth, which `AddHattrickApiTrick` registers:

```csharp
var oauth = serviceProvider.GetRequiredService<IOAuthService>();

// 1. Request token and authorization URL (ask now for the extended permissions your app needs).
var start = await oauth.RequestTokenAsync([OAuthScope.SetMatchOrder, OAuthScope.SetTraining]);
// Send the user to start.AuthorizeUrl; Hattrick shows a verification code (or calls your callback).

// 2. Exchange the code for the access token, and store it for the user.
var token = await oauth.AuthorizeAsync(start.Token, verifier, start.TokenSecret);
```

Extended permissions are granted only when they are requested in the authorization: a token authorized
without them can read but not write. Hattrick keeps one authorization per user and application, and while the
current token is valid a new authorization returns it unchanged, ignoring the new scopes. To add permissions
later, revoke the token first (`oauth.InvalidateTokenAsync`) and then authorize the user again with the scopes.

## Usage

```csharp
using i28511.Hattrick.ApiTrick;
using i28511.Hattrick.ApiTrick.Files.Players;
using i28511.Hattrick.ApiTrick.Files.TeamDetails;

services.AddHattrickApiTrick(options =>
{
    options.ConsumerKey = configuration["Hattrick:ConsumerKey"]!;
    options.ConsumerSecret = configuration["Hattrick:ConsumerSecret"]!;
})
.AddAllReadProviders();            // or only what you use: .AddTeamDetailsFile().AddPlayersFile()

// ...

var teams = serviceProvider.GetRequiredService<ITeamDetailsProvider>();
var details = await teams.GetTeamDetailsAsync(new GetTeamDetailsRequest
{
    AccessToken = token.Token,
    AccessTokenSecret = token.TokenSecret,
    IncludeFlags = true
});
Console.WriteLine($"{details.Teams[0].TeamName} ({details.User.LoginName})");

var players = serviceProvider.GetRequiredService<IPlayersProvider>();
var squad = await players.GetPlayersAsync(new GetPlayersRequest
{
    AccessToken = token.Token,
    AccessTokenSecret = token.TokenSecret
});
```

Every file follows the same pattern: register it with `Add<File>File()`, resolve `I<File>Provider` and call
`Get<File>Async(new Get<File>Request { ... })`. The namespace is `i28511.Hattrick.ApiTrick.Files.<File>`.
A request without `Version` uses the version in the table; a version the library does not support is rejected
before anything is sent.

### Options (`HattrickApiOptions`)

| Option | Default | |
|---|---|---|
| `ConsumerKey` | | CHPP consumer key (required) |
| `ConsumerSecret` | | CHPP consumer secret (required) |
| `BaseUrl` | `https://chpp.hattrick.org/chppxml.ashx` | CHPP endpoint |
| `RequestTimeout` | 30 s | HTTP timeout |

## CHPP files

| Area | File (version) | Registration | Write actions |
|---|---|---|---|
| Team and club | teamdetails (4.0) | `AddTeamDetailsFile()` | |
| | club (1.5) | `AddClubFile()` | |
| | economy (1.4) | `AddEconomyFile()` | |
| | fans (1.3) | `AddFansFile()` | |
| | supporters (1.1) | `AddSupportersFile()` | |
| | avatars (1.2) | `AddAvatarsFile()` | |
| | staffavatars (1.1) | `AddStaffAvatarsFile()` | |
| | stafflist (1.3) | `AddStaffListFile()` | |
| | arenadetails (1.7) | `AddArenaDetailsFile()` | |
| | achievements (1.4) | `AddAchievementsFile()` | |
| | bookmarks (1.0) | `AddBookmarksFile()` | |
| | managercompendium (1.8) | `AddManagerCompendiumFile()` | |
| | hofplayers (1.3) | `AddHofPlayersFile()` | |
| | currentbids (1.0) | `AddCurrentBidsFile()` | |
| Players and training | players (2.8) | `AddPlayersFile()` | |
| | playerdetails (3.3) | `AddPlayerDetailsFile()` | `PlaceBidAsync` |
| | playerevents (1.3) | `AddPlayerEventsFile()` | |
| | trainingevents (1.3) | `AddTrainingEventsFile()` | |
| | training (2.3) | `AddTrainingFile()` | `SetTrainingAsync` |
| | transfersplayer (1.1) | `AddTransfersPlayerFile()` | |
| | transfersteam (1.2) | `AddTransfersTeamFile()` | |
| | transfersearch (1.1) | `AddTransferSearchFile()` | |
| | nationalplayers (1.5) | `AddNationalPlayersFile()` | |
| Matches | matches (3.1) | `AddMatchesFile()` | |
| | matchesarchive (1.6) | `AddMatchesArchiveFile()` | |
| | matchdetails (3.2) | `AddMatchDetailsFile()` | |
| | matchlineup (2.2) | `AddMatchLineupFile()` | |
| | matchorders (3.1) | `AddMatchOrdersFile()` | `SetMatchOrderAsync`, `PredictRatingsAsync` |
| | live (2.4) | `AddLiveFile()` | `AddMatchAsync`, `DeleteMatchAsync` |
| | challenges (1.6) | `AddChallengesFile()` | `ChallengeAsync`, `AcceptAsync`, `DeclineAsync`, `WithdrawAsync` |
| Leagues and world | leaguedetails (1.6) | `AddLeagueDetailsFile()` | |
| | leaguefixtures (1.3) | `AddLeagueFixturesFile()` | |
| | leaguelevels (1.0) | `AddLeagueLevelsFile()` | |
| | regiondetails (1.2) | `AddRegionDetailsFile()` | |
| | worlddetails (2.1) | `AddWorldDetailsFile()` | |
| | worldlanguages (1.2) | `AddWorldLanguagesFile()` | |
| | translations (1.2) | `AddTranslationsFile()` | |
| | worldcup (1.1) | `AddWorldCupFile()` | |
| | nationalteams (1.6) | `AddNationalTeamsFile()` | |
| | nationalteamdetails (2.0) | `AddNationalTeamDetailsFile()` | |
| | search (1.2) | `AddSearchFile()` | |
| Competitions | alliances (1.5) | `AddAlliancesFile()` | |
| | alliancedetails (1.5) | `AddAllianceDetailsFile()` | |
| | ladderlist (1.0) | `AddLadderListFile()` | |
| | ladderdetails (1.0) | `AddLadderDetailsFile()` | |
| | tournamentlist (1.0) | `AddTournamentListFile()` | |
| | tournamentdetails (1.0) | `AddTournamentDetailsFile()` | |
| | tournamentleaguetables (1.1) | `AddTournamentLeagueTablesFile()` | |
| | tournamentfixtures (1.1) | `AddTournamentFixturesFile()` | |
| | cupmatches (1.4) | `AddCupMatchesFile()` | |
| Youth | youthteamdetails (1.5) | `AddYouthTeamDetailsFile()` | |
| | youthplayerlist (1.4) | `AddYouthPlayerListFile()` | `UnlockSkillsAsync` |
| | youthplayerdetails (1.4) | `AddYouthPlayerDetailsFile()` | |
| | youthavatars (1.2) | `AddYouthAvatarsFile()` | |
| | youthleaguedetails (1.1) | `AddYouthLeagueDetailsFile()` | |
| | youthleaguefixtures (1.0) | `AddYouthLeagueFixturesFile()` | |

A few CHPP rules worth knowing: `transfersearch` accepts an age range of at most one year
(`AgeMax - AgeMin <= 1`); `worldcup` needs an action (the request defaults to the groups).

## Write actions

Write actions are separate methods; reading never changes anything. `ChppWriteActions` lists each action with
the permission it needs, so you can check the token before calling:

| Action | Method | Extended permission |
|---|---|---|
| training / setTraining | `ITrainingProvider.SetTrainingAsync` | `set_training`, and the user must be a Supporter (otherwise CHPP error 6) |
| playerdetails / placeBid | `IPlayerDetailsProvider.PlaceBidAsync` | `place_bid` |
| matchorders / setmatchorder (POST) | `IMatchOrdersProvider.SetMatchOrderAsync` | `set_matchorder` |
| matchorders / predictratings (POST) | `IMatchOrdersProvider.PredictRatingsAsync` | none |
| challenges / challenge, accept, decline, withdraw | `IChallengesProvider.ChallengeAsync`, `AcceptAsync`, `DeclineAsync`, `WithdrawAsync` | `manage_challenges` |
| live / addMatch, deleteMatch | `ILiveProvider.AddMatchAsync`, `DeleteMatchAsync` | none |
| youthplayerlist / unlockskills | `IYouthPlayerListProvider.UnlockSkillsAsync` | `manage_youthplayers` |

```csharp
using i28511.Hattrick.ApiTrick.Files.MatchOrders;

// Does the token allow it? (IOAuthService from i28511.Hattrick.OAuth)
var check = await oauth.CheckTokenAsync(new OAuthAccessToken(token.Token, token.TokenSecret));
var needed = ChppWriteActions.SetMatchOrder.RequiredScope!.Value;
if (!check.ExtendedPermissions.Contains(needed))
{
    // revoke with InvalidateTokenAsync, then authorize again with RequestTokenAsync([needed])
}

var orders = serviceProvider.GetRequiredService<IMatchOrdersProvider>();
var lineup = new MatchOrdersLineupInput
{
    // 14 field positions in role order (100 keeper ... 113 left forward); 0 leaves a position empty.
    Positions = [new(keeperId), new(rightBackId), /* ... */],
    CaptainPlayerId = captainId,
    SetPiecesPlayerId = setPiecesId,
    Tactic = 0
};

var prediction = await orders.PredictRatingsAsync(new PredictRatingsRequest
{
    AccessToken = token.Token, AccessTokenSecret = token.TokenSecret, MatchId = matchId, Lineup = lineup
});
Console.WriteLine($"Midfield {prediction.RatingMidfield}");

var result = await orders.SetMatchOrderAsync(new SetMatchOrderRequest
{
    AccessToken = token.Token, AccessTokenSecret = token.TokenSecret, MatchId = matchId, Lineup = lineup
});
Console.WriteLine(result.OrdersSet == true ? "Orders saved" : result.Reason);
```

When the token lacks the permission, Hattrick answers HTTP 401 and the method throws
`InsufficientPermissionException` with `RequiredScope`.

## Errors

```csharp
try
{
    await matchDetails.GetMatchDetailsAsync(request);
}
catch (InsufficientPermissionException ex)   // write action without the extended permission
{
    Console.WriteLine($"Needs {ex.RequiredScope}");
}
catch (HattrickApiException ex) when (ex.ErrorCode is not null)   // CHPP error element
{
    Console.WriteLine($"CHPP error {ex.ErrorCode}: {ex.Error!.Message} ({ex.Error.Guid})");
}
catch (HattrickApiException ex) when (ex.HttpStatus is not null)  // HTTP error (401: invalid or revoked token)
{
    Console.WriteLine($"HTTP {(int)ex.HttpStatus}");
}
```

## Tests

`dotnet test` runs the unit tests: one per provider over a real CHPP response in `tests/Samples` (anonymized),
plus the client, parsing and write action tests. With CHPP credentials in the user secrets
(`i28511-hattrick-oauth-tests`: `HattrickOAuth:ConsumerKey`, `ConsumerSecret`, `AccessToken`,
`AccessTokenSecret`) an integration test calls every provider against the real server. Write actions against
the server run only with `HATTRICK_ALLOW_WRITE=1`, and only those that change nothing in the end.

## License

GPL-3.0-or-later: see [LICENSE](LICENSE). You may use, change and redistribute the library; an application
you distribute with it must also be released under the GPL, with its source code.

## Links

- NuGet: https://www.nuget.org/packages/i28511.Hattrick.ApiTrick/
- Source: https://github.com/i28511/i28511.Hattrick.ApiTrick
- OAuth package: https://github.com/i28511/i28511.Hattrick.OAuth
- Hattrick CHPP: https://chpp.hattrick.org/
