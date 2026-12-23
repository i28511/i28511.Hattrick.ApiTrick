using System.Xml.Linq;
using FluentAssertions;
using i28511.Hattrick.ApiTrick.Files.StaffList;
using i28511.Hattrick.ApiTrick.Files.StaffList.V1_3;
using i28511.Hattrick.ApiTrick.Tests.TestHelpers;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using i28511.Hattrick.ApiTrick.Enums;

namespace i28511.Hattrick.ApiTrick.Tests.Files;

public class StaffListTests
{
    private const string Sample = "stafflist-1.3";

    [Fact]
    public void Parses_RealSample()
    {
        var data = Samples.Parse<StaffListParser, StaffListData>(Sample);

        var t = data.Trainer!;
        t.TrainerId.Should().Be(454711769);
        t.Name.Should().Be("Dinis Martins");
        t.Age.Should().Be(52);
        t.AgeDays.Should().Be(62);
        t.ContractDate.Should().Be(new DateTime(2023, 3, 7, 17, 50, 0));
        t.Cost.Should().Be(2500m);
        t.CountryId.Should().Be(23);
        t.TrainerType.Should().Be(StaffListTrainerType.Offensive);
        t.Leadership.Should().Be(SkillLevel.Wretched);
        t.TrainerSkillLevel.Should().Be(4);
        t.TrainerStatus.Should().Be(1);

        data.Staff.Should().HaveCount(4);
        var s = data.Staff[0];
        s.StaffId.Should().Be(2488123);
        s.Name.Should().Be("Carlos Frederico Lordelos");
        s.StaffType.Should().Be(StaffType.AssistantTrainer);
        s.StaffLevel.Should().Be(5);
        s.HiredDate.Should().Be(new DateTime(2023, 3, 7, 16, 24, 0));
        s.Cost.Should().Be(163200m);
        s.HofPlayerId.Should().BeNull();
        s.ContractExpires.Should().Be(new DateTime(2027, 3, 2, 16, 24, 0));
        data.Staff.Select(x => x.StaffType).Should().Equal(StaffType.AssistantTrainer, StaffType.AssistantTrainer, StaffType.Medic, StaffType.FormCoach);
        data.TotalStaffMembers.Should().Be(5);
        data.TotalCost.Should().Be(655300m);
    }

    [Fact]
    public void Tolerates_MissingOptionalElements()
    {
        var data = Samples.ParseWithout<StaffListParser, StaffListData>(Sample, "Trainer", "StaffMembers", "TotalCost");

        data.Trainer.Should().BeNull();
        data.Staff.Should().BeEmpty();
        data.TotalCost.Should().BeNull();
        data.TotalStaffMembers.Should().Be(5);
    }

    [Fact]
    public async Task Provider_SendsChppParameters()
    {
        var chpp = new FakeChpp().RespondWithSample(Sample).RespondWithSample(Sample);
        using var sp = chpp.BuildServices(b => b.AddStaffListFile());
        var provider = sp.GetRequiredService<IStaffListProvider>();

        await provider.GetStaffListAsync(new GetStaffListRequest { AccessToken = TestToken.Token, AccessTokenSecret = TestToken.Secret, TeamId = 1000002 });
        chpp.Last.Query.Should().Contain("file", "stafflist").And.Contain("version", "1.3").And.Contain("teamID", "1000002");

        await provider.GetStaffListAsync(new GetStaffListRequest { AccessToken = TestToken.Token, AccessTokenSecret = TestToken.Secret });
        chpp.Last.Query.Should().Contain("file", "stafflist").And.NotContainKey("teamID");
    }
}
