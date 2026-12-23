using System.Net;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.Json;
using FluentAssertions;
using i28511.Hattrick.ApiTrick.Enums;
using i28511.Hattrick.ApiTrick.Files.Challenges;
using i28511.Hattrick.ApiTrick.Files.Live;
using i28511.Hattrick.ApiTrick.Files.MatchOrders;
using i28511.Hattrick.ApiTrick.Files.PlayerDetails;
using i28511.Hattrick.ApiTrick.Files.Training;
using i28511.Hattrick.ApiTrick.Files.YouthPlayerList;
using i28511.Hattrick.ApiTrick.Tests.TestHelpers;
using i28511.Hattrick.OAuth.Models;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace i28511.Hattrick.ApiTrick.Tests.Core;

public class WriteActionsTests
{
    private static readonly IReadOnlyList<Type> WriteRequestTypes = typeof(HattrickRequest).Assembly.GetTypes()
        .Where(t => !t.IsAbstract && typeof(HattrickRequest).IsAssignableFrom(t))
        .Where(t => ActionTypeOf(t) is { } action && ChppWriteActions.Find(FileNameOf(t), action) is not null)
        .ToList();

    private static HattrickRequest Uninitialized(Type type) => (HattrickRequest)RuntimeHelpers.GetUninitializedObject(type);

    private static string FileNameOf(Type type) =>
        (string)type.GetProperty("FileName", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(Uninitialized(type))!;

    private static string? ActionTypeOf(Type type) =>
        type.GetProperty("ActionType") is { CanWrite: false } p ? p.GetValue(Uninitialized(type)) as string : null;

    private static OAuthScope? ScopeOf(Type type) =>
        (OAuthScope?)type.GetProperty("RequiredScope", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(Uninitialized(type));

    private static ServiceProvider Services(FakeChpp chpp) => chpp.BuildServices(b => b
        .AddTrainingFile().AddPlayerDetailsFile().AddYouthPlayerListFile().AddMatchOrdersFile().AddLiveFile().AddChallengesFile());

    [Fact]
    public void Catalog_DeclaresTheScopeOfEachAction()
    {
        ChppWriteActions.RequiredScope("training", "setTraining").Should().Be(OAuthScope.SetTraining);
        ChppWriteActions.RequiredScope("matchorders", "setmatchorder").Should().Be(OAuthScope.SetMatchOrder);
        ChppWriteActions.RequiredScope("playerdetails", "placeBid").Should().Be(OAuthScope.PlaceBid);
        ChppWriteActions.RequiredScope("youthplayerlist", "unlockskills").Should().Be(OAuthScope.ManageYouthPlayers);
        ChppWriteActions.RequiredScope("challenges", "accept").Should().Be(OAuthScope.ManageChallenges);
        ChppWriteActions.Find("live", "addMatch")!.RequiredScope.Should().BeNull();
        ChppWriteActions.Find("matchorders", "predictratings")!.RequiredScope.Should().BeNull();
        ChppWriteActions.Find("training", "view").Should().BeNull("reading is not a write action");
        OAuthScope.SetTraining.ToScopeString().Should().Be("set_training");
    }

    [Fact]
    public void EveryCatalogAction_HasOneRequestType_WithTheSameScope()
    {
        foreach (var action in ChppWriteActions.All)
        {
            var types = WriteRequestTypes.Where(t => FileNameOf(t) == action.FileName && ActionTypeOf(t) == action.ActionType).ToList();
            types.Should().ContainSingle($"{action.FileName}/{action.ActionType} needs a request type");
            ScopeOf(types[0]).Should().Be(action.RequiredScope, $"{types[0].Name} declares the catalog scope");
        }
    }

    [Fact]
    public async Task Http401_OnAWriteAction_ThrowsInsufficientPermission()
    {
        var chpp = new FakeChpp().RespondWith("<html>401</html>", HttpStatusCode.Unauthorized);
        using var sp = Services(chpp);

        var act = () => sp.GetRequiredService<IMatchOrdersProvider>().SetMatchOrderAsync(new SetMatchOrderRequest
        {
            AccessToken = TestToken.Token,
            AccessTokenSecret = TestToken.Secret,
            MatchId = 773231013,
            Lineup = new MatchOrdersLineupInput { Positions = [new(1)] }
        });

        var ex = (await act.Should().ThrowAsync<InsufficientPermissionException>()).Which;
        ex.RequiredScope.Should().Be(OAuthScope.SetMatchOrder);
        ex.HttpStatus.Should().Be(HttpStatusCode.Unauthorized);
        ex.Message.Should().Contain("set_matchorder").And.NotContain(TestToken.Token);
    }

    [Fact]
    public async Task Http401_OnARead_IsAPlainApiException()
    {
        var chpp = new FakeChpp().RespondWith("<html>401</html>", HttpStatusCode.Unauthorized);
        using var sp = Services(chpp);

        var act = () => sp.GetRequiredService<ITrainingProvider>().GetTrainingAsync(
            new GetTrainingRequest { AccessToken = TestToken.Token, AccessTokenSecret = TestToken.Secret });

        var ex = (await act.Should().ThrowAsync<HattrickApiException>()).Which;
        ex.Should().NotBeOfType<InsufficientPermissionException>();
    }

    [Fact]
    public async Task ReadingMatchOrders_SendsNoOrders()
    {
        var chpp = new FakeChpp().RespondWithSample("matchorders-3.1");
        using var sp = Services(chpp);

        await sp.GetRequiredService<IMatchOrdersProvider>().GetMatchOrdersAsync(
            new GetMatchOrdersRequest { AccessToken = TestToken.Token, AccessTokenSecret = TestToken.Secret, MatchId = 773231013 });

        chpp.Last.Method.Should().Be(HttpMethod.Get);
        chpp.Last.Body.Should().BeNull();
        chpp.Last.Query["actionType"].Should().Be("view");
    }

    [Fact]
    public async Task SetTraining_SendsTheActionAndReturnsTheTraining()
    {
        var chpp = new FakeChpp().RespondWithSample("training-2.3");
        using var sp = Services(chpp);

        var training = await sp.GetRequiredService<ITrainingProvider>().SetTrainingAsync(new SetTrainingRequest
        {
            AccessToken = TestToken.Token,
            AccessTokenSecret = TestToken.Secret,
            TrainingType = (TrainingType)4,
            TrainingLevel = 100,
            StaminaTrainingPart = 10
        });

        chpp.Last.Method.Should().Be(HttpMethod.Get);
        chpp.Last.Query.Should().Contain("file", "training").And.Contain("actionType", "setTraining")
            .And.Contain("trainingType", "4").And.Contain("trainingLevel", "100").And.Contain("trainingLevelStamina", "10")
            .And.NotContainKey("teamId");
        training.Should().NotBeNull();
    }

    [Fact]
    public async Task PlaceBid_SendsPlayerAndAmount()
    {
        var chpp = new FakeChpp().RespondWithSample("playerdetails-3.3");
        using var sp = Services(chpp);

        await sp.GetRequiredService<IPlayerDetailsProvider>().PlaceBidAsync(new PlaceBidRequest
        {
            AccessToken = TestToken.Token,
            AccessTokenSecret = TestToken.Secret,
            PlayerId = 475253790,
            BidAmount = 15000.5m
        });

        chpp.Last.Query.Should().Contain("file", "playerdetails").And.Contain("actionType", "placeBid")
            .And.Contain("playerID", "475253790").And.Contain("placeBid", "15000.5").And.NotContainKey("maxBidAmount");
    }

    [Fact]
    public async Task UnlockSkills_SendsTheAction()
    {
        var chpp = new FakeChpp().RespondWithSample("youthplayerlist-1.4");
        using var sp = Services(chpp);

        var data = await sp.GetRequiredService<IYouthPlayerListProvider>().UnlockSkillsAsync(
            new UnlockYouthSkillsRequest { AccessToken = TestToken.Token, AccessTokenSecret = TestToken.Secret, ShowScoutCall = true });

        chpp.Last.Query.Should().Contain("file", "youthplayerlist").And.Contain("actionType", "unlockskills").And.Contain("showScoutCall", "true");
        data.Should().NotBeNull();
    }

    [Fact]
    public async Task SetMatchOrder_PostsTheLineupJson()
    {
        var chpp = new FakeChpp().RespondWith("""
            <?xml version="1.0" encoding="utf-8"?>
            <HattrickData>
              <FileName>matchorders.xml</FileName>
              <Version>3.1</Version>
              <UserID>1000001</UserID>
              <FetchedDate>2026-12-23 10:00:00</FetchedDate>
              <MatchID>773231013</MatchID>
              <SourceSystem>Hattrick</SourceSystem>
              <MatchData OrdersSet="True" />
            </HattrickData>
            """);
        using var sp = Services(chpp);
        var lineup = new MatchOrdersLineupInput
        {
            Positions = Enumerable.Range(0, 14).Select(i => new MatchOrdersPositionInput(i < 11 ? 1000 + i : 0, i == 6 ? 1 : 0)).ToList(),
            Bench = [new(2000), new(2001)],
            Kickers = [new(1010), new(1009)],
            CaptainPlayerId = 1005,
            SetPiecesPlayerId = 1009,
            Attitude = 1,
            Tactic = 2,
            CoachModifier = -10,
            Substitutions = [new MatchOrdersSubstitutionInput(PlayerOutId: 1010, PlayerInId: 2001, OrderType: 1, Minute: 70)]
        };

        var result = await sp.GetRequiredService<IMatchOrdersProvider>().SetMatchOrderAsync(new SetMatchOrderRequest
        {
            AccessToken = TestToken.Token,
            AccessTokenSecret = TestToken.Secret,
            MatchId = 773231013,
            SourceSystem = SourceSystem.Hattrick,
            Lineup = lineup
        });

        result.OrdersSet.Should().BeTrue();
        result.MatchId.Should().Be(773231013);
        chpp.Last.Method.Should().Be(HttpMethod.Post);
        chpp.Last.ContentType.Should().Be("application/x-www-form-urlencoded");
        chpp.Last.Query.Should().Contain("file", "matchorders").And.Contain("version", "3.1").And.Contain("actionType", "setmatchorder")
            .And.Contain("matchID", "773231013").And.Contain("sourceSystem", "hattrick").And.NotContainKey("lineup");

        using var json = JsonDocument.Parse(chpp.Last.Form["lineup"]);
        var root = json.RootElement;
        root.GetProperty("positions").GetArrayLength().Should().Be(14);
        root.GetProperty("positions")[0].GetProperty("id").GetInt64().Should().Be(1000);
        root.GetProperty("positions")[6].GetProperty("behaviour").GetInt32().Should().Be(1);
        root.GetProperty("bench").GetArrayLength().Should().Be(2);
        root.GetProperty("kickers")[0].GetProperty("id").GetInt64().Should().Be(1010);
        root.GetProperty("captain").GetInt64().Should().Be(1005);
        root.GetProperty("setPieces").GetInt64().Should().Be(1009);
        var settings = root.GetProperty("settings");
        settings.GetProperty("speechLevel").GetInt32().Should().Be(1);
        settings.GetProperty("tactic").GetInt32().Should().Be(2);
        settings.GetProperty("coachModifier").GetInt32().Should().Be(-10);
        settings.GetProperty("newLineup").GetString().Should().BeEmpty();
        var substitution = root.GetProperty("substitutions")[0];
        substitution.GetProperty("playerout").GetInt64().Should().Be(1010);
        substitution.GetProperty("playerin").GetInt64().Should().Be(2001);
        substitution.GetProperty("orderType").GetInt32().Should().Be(1);
        substitution.GetProperty("min").GetInt32().Should().Be(70);
        substitution.GetProperty("pos").GetInt32().Should().Be(-1);
        substitution.GetProperty("standing").GetInt32().Should().Be(-1);
    }

    [Fact]
    public async Task PredictRatings_WithLineup_PostsItAndReturnsTheRatings()
    {
        var chpp = new FakeChpp().RespondWithSample("matchorders-3.1-predictratings");
        using var sp = Services(chpp);

        var prediction = await sp.GetRequiredService<IMatchOrdersProvider>().PredictRatingsAsync(new PredictRatingsRequest
        {
            AccessToken = TestToken.Token,
            AccessTokenSecret = TestToken.Secret,
            MatchId = 773231013,
            Lineup = new MatchOrdersLineupInput { Positions = [new(1000)] }
        });

        chpp.Last.Method.Should().Be(HttpMethod.Post);
        chpp.Last.Query["actionType"].Should().Be("predictratings");
        chpp.Last.Form.Should().ContainKey("lineup");
        prediction.MatchId.Should().Be(773231013);
        prediction.TacticType.Should().Be(2);
        prediction.RatingMidfield.Should().Be(13);
        prediction.RatingMidDef.Should().Be(61);
        prediction.RatingLeftAtt.Should().Be(50);
    }

    [Fact]
    public async Task PredictRatings_WithoutLineup_IsAGet()
    {
        var chpp = new FakeChpp().RespondWithSample("matchorders-3.1-predictratings");
        using var sp = Services(chpp);

        await sp.GetRequiredService<IMatchOrdersProvider>().PredictRatingsAsync(
            new PredictRatingsRequest { AccessToken = TestToken.Token, AccessTokenSecret = TestToken.Secret, MatchId = 773231013 });

        chpp.Last.Method.Should().Be(HttpMethod.Get);
        chpp.Last.Body.Should().BeNull();
    }

    [Fact]
    public async Task LiveActions_SendTheMatch()
    {
        var chpp = new FakeChpp().RespondWithSample("live-2.4").RespondWithSample("live-2.4");
        using var sp = Services(chpp);
        var live = sp.GetRequiredService<ILiveProvider>();

        await live.AddMatchAsync(new AddLiveMatchRequest { AccessToken = TestToken.Token, AccessTokenSecret = TestToken.Secret, MatchId = 776092189 });
        chpp.Last.Query.Should().Contain("actionType", "addMatch").And.Contain("matchID", "776092189");

        await live.DeleteMatchAsync(new DeleteLiveMatchRequest { AccessToken = TestToken.Token, AccessTokenSecret = TestToken.Secret, MatchId = 776092189 });
        chpp.Last.Query.Should().Contain("actionType", "deleteMatch").And.Contain("matchID", "776092189");
    }

    [Fact]
    public async Task ChallengeActions_SendTheirParameters()
    {
        var chpp = new FakeChpp();
        for (var i = 0; i < 4; i++)
        {
            chpp.RespondWithSample("challenges-1.6");
        }

        using var sp = Services(chpp);
        var challenges = sp.GetRequiredService<IChallengesProvider>();

        await challenges.ChallengeAsync(new ChallengeTeamRequest
        {
            AccessToken = TestToken.Token,
            AccessTokenSecret = TestToken.Secret,
            OpponentTeamId = 83901,
            MatchPlace = ChallengesMatchPlace.Away,
            MatchRules = ChallengesMatchRules.CupRules,
            IsWeekendFriendly = true
        });
        chpp.Last.Query.Should().Contain("actionType", "challenge").And.Contain("opponentTeamId", "83901")
            .And.Contain("matchPlace", "1").And.Contain("matchType", "1").And.Contain("isWeekendFriendly", "true")
            .And.NotContainKey("neutralArenaId");

        await challenges.AcceptAsync(new AcceptChallengeRequest { AccessToken = TestToken.Token, AccessTokenSecret = TestToken.Secret, TrainingMatchId = 42 });
        chpp.Last.Query.Should().Contain("actionType", "accept").And.Contain("trainingMatchId", "42");

        await challenges.DeclineAsync(new DeclineChallengeRequest { AccessToken = TestToken.Token, AccessTokenSecret = TestToken.Secret, TrainingMatchId = 42 });
        chpp.Last.Query["actionType"].Should().Be("decline");

        await challenges.WithdrawAsync(new WithdrawChallengeRequest { AccessToken = TestToken.Token, AccessTokenSecret = TestToken.Secret, TrainingMatchId = 42 });
        chpp.Last.Query["actionType"].Should().Be("withdraw");
    }
}
