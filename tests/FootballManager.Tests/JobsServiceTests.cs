using FootballManager.Application.Exceptions;
using FootballManager.Application.Interfaces;
using FootballManager.Application.Services;
using FootballManager.Domain.Jobs;
using NSubstitute;
using NSubstitute.ExceptionExtensions;

namespace FootballManager.Tests;

public class JobsServiceTests
{
    private readonly IJobsGameClient _game = Substitute.For<IJobsGameClient>();
    private readonly JobsService _jobs;

    public JobsServiceTests()
    {
        _jobs = new JobsService(_game);
    }

    [Theory]
    [InlineData(1000, JobFit.Comfortable)]
    [InlineData(1200, JobFit.Comfortable)]
    [InlineData(2200, JobFit.Realistic)]
    [InlineData(3700, JobFit.Stretch)]
    [InlineData(3701, JobFit.LongShot)]
    public void A_job_is_rated_by_how_far_the_club_stands_above_the_manager(int clubReputation, JobFit fit)
    {
        var job = new AvailableJob { ClubReputation = clubReputation };

        JobsService.Rate(job, managerReputation: 1200);

        Assert.Equal(fit, job.Fit);
        Assert.Equal(clubReputation - 1200, job.ReputationGap);
    }

    [Fact]
    public void A_national_team_without_a_club_reputation_is_unknown()
    {
        var job = new AvailableJob { ClubReputation = null };

        JobsService.Rate(job, managerReputation: 1200);

        Assert.Equal(JobFit.Unknown, job.Fit);
        Assert.Null(job.ReputationGap);
    }

    [Fact]
    public async Task Jobs_come_most_attainable_first_and_unknowns_last()
    {
        Market(1200,
            Job("Bhutan", null, "Bhutan"),
            Job("Gotham FC", 8193, "U.S.A."),
            Job("IFK Berga", 1012, "Sweden"),
            Job("FC Gute", 2159, "Sweden"),
            Job("Stenungsunds IF", 1014, "Sweden"));

        var market = (await _jobs.GetJobMarketAsync()).Value;

        Assert.Equal(["Stenungsunds IF", "IFK Berga", "FC Gute", "Gotham FC", "Bhutan"], market.Jobs.Select(job => job.Team));
    }

    [Fact]
    public async Task Above_his_reach_the_nearest_job_comes_first()
    {
        Market(1200,
            Job("Gotham FC", 8193, "U.S.A."),
            Job("Varbergs BoIS", 4132, "Sweden"),
            Job("Botafogo", 7390, "Brazil"));

        var market = (await _jobs.GetJobMarketAsync()).Value;

        Assert.Equal(["Varbergs BoIS", "Botafogo", "Gotham FC"], market.Jobs.Select(job => job.Team));
    }

    [Fact]
    public async Task Jobs_can_be_narrowed_to_a_nation_and_cut_to_a_limit()
    {
        Market(1200,
            Job("Gotham FC", 8193, "U.S.A."),
            Job("IFK Berga", 1012, "Sweden"),
            Job("FC Gute", 2159, "Sweden"));

        var market = (await _jobs.GetJobMarketAsync(nation: "sweden", limit: 1)).Value;

        Assert.Equal("IFK Berga", Assert.Single(market.Jobs).Team);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(201)]
    public async Task The_limit_runs_1_to_200(int limit)
    {
        Assert.True((await _jobs.GetJobMarketAsync(limit: limit)).IsFailed);
        await _game.DidNotReceiveWithAnyArgs().GetJobMarketAsync();
    }

    [Fact]
    public async Task A_game_that_cant_be_reached_fails_the_request()
    {
        _game.GetJobMarketAsync(Arg.Any<CancellationToken>()).ThrowsAsync(new GameUnavailableException("not running"));

        Assert.True((await _jobs.GetJobMarketAsync()).IsFailed);
    }

    private void Market(int managerReputation, params AvailableJob[] jobs)
    {
        _game.GetJobMarketAsync(Arg.Any<CancellationToken>()).Returns(new JobMarket
        {
            Manager = new ManagerProfile { Name = "Manager", Reputation = managerReputation },
            TotalAvailable = jobs.Length,
            Jobs = [.. jobs]
        });
    }

    private static AvailableJob Job(string team, int? clubReputation, string nation)
    {
        return new AvailableJob { Team = team, ClubReputation = clubReputation, Nation = nation };
    }
}
