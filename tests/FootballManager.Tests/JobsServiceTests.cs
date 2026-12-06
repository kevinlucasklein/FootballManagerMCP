using FootballManager.Application.Exceptions;
using FootballManager.Application.Interfaces;
using FootballManager.Application.ResultErrors;
using FootballManager.Application.Services;
using FootballManager.Domain.Jobs;
using FootballManager.Domain.Scouting;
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

    [Fact]
    public async Task The_dry_run_returns_the_games_question_and_sends_nothing()
    {
        Offered(1836, "FC Gute", JobAction.Apply, canRun: true, "Apply to be manager of FC Gute?");

        var application = (await _jobs.ActAsync(1836, JobAction.Apply)).Value;

        Assert.Equal("Apply to be manager of FC Gute?", application.Confirmation);
        Assert.False(application.Sent);
        await _game.DidNotReceiveWithAnyArgs().RunJobActionAsync(default, default);
    }

    [Fact]
    public async Task Applying_sends_the_action_and_reports_the_applications_before_and_after()
    {
        Offered(1836, "FC Gute", JobAction.Apply, canRun: true, "Apply to be manager of FC Gute?");
        _game.GetAppliedCountAsync(Arg.Any<CancellationToken>()).Returns(0, 1);
        _game.RunJobActionAsync(1836, JobAction.Apply, Arg.Any<CancellationToken>()).Returns(true);

        var application = (await _jobs.ActAsync(1836, JobAction.Apply, apply: true)).Value;

        Assert.True(application.Sent);
        Assert.Equal(0, application.AppliedBefore);
        Assert.Equal(1, application.AppliedAfter);
    }

    [Fact]
    public async Task A_team_that_isnt_hiring_fails_and_sends_nothing()
    {
        _game.FindJobActionAsync(42, JobAction.Apply, Arg.Any<CancellationToken>()).Returns((JobActionTarget?)null);

        Assert.True((await _jobs.ActAsync(42, JobAction.Apply, apply: true)).IsFailed);
        await _game.DidNotReceiveWithAnyArgs().RunJobActionAsync(default, default);
    }

    [Fact]
    public async Task A_job_already_applied_for_fails_and_says_so()
    {
        _game.FindJobActionAsync(68020055, JobAction.Apply, Arg.Any<CancellationToken>())
            .Returns(new JobActionTarget { TeamId = 68020055, Team = "IFK Berga", AlreadyApplied = true });

        var result = await _jobs.ActAsync(68020055, JobAction.Apply, apply: true);

        var error = Assert.IsType<ValidationError>(result.Errors.Single());
        Assert.Contains("already applied", error.ErrorMessages.Single());
        await _game.DidNotReceiveWithAnyArgs().RunJobActionAsync(default, default);
    }

    [Fact]
    public async Task An_action_the_game_doesnt_offer_now_fails_and_sends_nothing()
    {
        Offered(1836, "FC Gute", JobAction.Apply, canRun: false, null);

        Assert.True((await _jobs.ActAsync(1836, JobAction.Apply, apply: true)).IsFailed);
        await _game.DidNotReceiveWithAnyArgs().RunJobActionAsync(default, default);
    }

    [Fact]
    public async Task A_job_that_moves_before_sending_fails_without_claiming_it_was_sent()
    {
        Offered(1836, "FC Gute", JobAction.DeclareInterest, canRun: true, "Declare interest in FC Gute job?");
        _game.RunJobActionAsync(1836, JobAction.DeclareInterest, Arg.Any<CancellationToken>()).Returns(false);

        Assert.True((await _jobs.ActAsync(1836, JobAction.DeclareInterest, apply: true)).IsFailed);
    }

    private void Offered(int teamId, string team, JobAction action, bool canRun, string? confirmation)
    {
        _game.FindJobActionAsync(teamId, action, Arg.Any<CancellationToken>()).Returns(new JobActionTarget
        {
            TeamId = teamId,
            Team = team,
            Entry = new MenuEntry { Label = "entry", CanRun = canRun, Confirmation = confirmation }
        });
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
