using System.Text.Json;
using FootballManager.Application.Interfaces;
using FootballManager.Application.Services;
using FootballManager.Domain.Players;
using FootballManager.Domain.Staff;
using FootballManager.Infrastructure.Clients;
using FootballManager.Infrastructure.Dtos.Scouting;
using FootballManager.Infrastructure.Dtos.StaffSearch;
using NSubstitute;

namespace FootballManager.Tests;

public class StaffSearchTests
{
    private static readonly StaffSearchFilters PhysioSearch = new() { Role = StaffSearchRole.Physio, RoleName = "Physio" };

    private static Dictionary<string, Dictionary<string, int>> Medical(int physiotherapy, int sportsScience) =>
        new() { ["Medical"] = new() { ["Physiotherapy"] = physiotherapy, ["SportsScience"] = sportsScience } };

    private static StaffCandidate Candidate(string name, int physiotherapy, int sportsScience, int reputation = 0) =>
        new() { Name = name, Attributes = Medical(physiotherapy, sportsScience), Reputation = reputation, IsOutOfWork = true };

    [Fact]
    public void Candidates_rank_on_the_jobs_key_attributes_against_the_clubs_best_in_it()
    {
        // Caersws's physio has Physiotherapy 3; the search's best physios are out of work.
        var staff = new List<StaffMember>
        {
            new() { Name = "Rhys Dawson", Job = "Physio", Attributes = Medical(3, 2), Contract = new PlayerContract { Wage = "$3K p/a" } },
            new() { Name = "Neil Morris", Job = "Under 19s Assistant Coach" },
            new() { Name = "Kevin Klein", Job = "Physio", IsUser = true }
        };
        var found = new List<StaffCandidate> { Candidate("Chelsea Birch", 2, 2), Candidate("Keith Crump", 10, 1), Candidate("Ryan Graves", 6, 1) };

        var result = StaffSearchService.Rank(PhysioSearch, 101, found, staff, limit: 2, includeAttributes: false);

        Assert.Equal(["Physiotherapy", "SportsScience"], result.KeyAttributes);
        var current = Assert.Single(result.Current);
        Assert.Equal(2.5m, current.KeyScore);
        Assert.Equal("$3K p/a", current.Wage);
        Assert.Equal(["Keith Crump", "Ryan Graves"], result.Candidates.Select(candidate => candidate.Name));
        Assert.Equal(5.5m, result.Candidates[0].KeyScore);
        Assert.True(result.Candidates[0].BetterThanCurrent);
        Assert.Null(result.Candidates[0].Attributes);
        Assert.Equal(101, result.Total);
        Assert.Equal("$3K p/a", result.WageToBeat);
        Assert.Equal("Better than Rhys Dawson (5.5 against 2.5): worth hiring for up to $3K p/a, what Rhys Dawson is paid now.",
            result.Candidates[0].Advice);
    }

    [Theory]
    [InlineData(3, "About as good as Rhys Dawson (3 against 2.5): worth it only for less than $3K p/a, what Rhys Dawson is paid now, as a saving.")]
    [InlineData(2, "About as good as Rhys Dawson (2 against 2.5): worth it only for less than $3K p/a, what Rhys Dawson is paid now, as a saving.")]
    [InlineData(1, null)]
    public void A_candidate_about_as_good_is_worth_it_only_for_less_and_a_worse_one_not_at_all(int both, string? advice)
    {
        var holder = new StaffIncumbent { Name = "Rhys Dawson", Wage = "$3K p/a", KeyScore = 2.5m };

        Assert.Equal(advice, StaffSearchService.Advice(new StaffCandidate { KeyScore = both }, holder, "Physio"));
    }

    [Theory]
    [InlineData("N/A")]
    [InlineData("$0")]
    [InlineData(null)]
    public void An_unpaid_holder_sets_the_price_at_nothing(string? wage)
    {
        var holder = new StaffIncumbent { Name = "Dylan Owen", Wage = wage, KeyScore = 3m };

        Assert.Equal("Better than Dylan Owen (6 against 3): worth hiring for up to nothing: Dylan Owen is unpaid.",
            StaffSearchService.Advice(new StaffCandidate { KeyScore = 6 }, holder, "Physio"));
    }

    [Fact]
    public void A_vacant_job_has_no_wage_to_beat()
    {
        var result = StaffSearchService.Rank(
            new StaffSearchFilters { Role = StaffSearchRole.Scout, RoleName = "Scout" }, 1,
            [new StaffCandidate { Name = "A", Attributes = new() { ["Knowledge"] = new() { ["JudgingPlayerAbility"] = 8 } } }],
            [], 25, false);

        Assert.Null(result.WageToBeat);
        Assert.Equal("The club has no Scout: he fills a vacant job, at whatever the budget allows.", result.Candidates[0].Advice);
    }

    [Fact]
    public void Everyone_rated_beats_a_vacant_job()
    {
        var result = StaffSearchService.Rank(PhysioSearch, 1, [Candidate("Chelsea Birch", 2, 2)], [], 25, includeAttributes: true);

        Assert.Empty(result.Current);
        Assert.True(result.Candidates[0].BetterThanCurrent);
        Assert.NotNull(result.Candidates[0].Attributes);
    }

    [Fact]
    public void Without_a_role_the_search_keeps_its_order_and_rates_nothing()
    {
        var found = new List<StaffCandidate> { Candidate("B", 2, 2), Candidate("A", 10, 10) };

        var result = StaffSearchService.Rank(new StaffSearchFilters(), 2, found, [], 25, includeAttributes: false);

        Assert.Equal(["B", "A"], result.Candidates.Select(candidate => candidate.Name));
        Assert.Null(result.Candidates[0].KeyScore);
        Assert.Null(result.Candidates[0].BetterThanCurrent);
    }

    [Theory]
    [InlineData("Physio", "Physio", true)]
    [InlineData("Head Physio", "Physio", true)]
    [InlineData("Chief Scout", "Scout", true)]
    [InlineData("Under 19s Assistant Coach", "Assistant Coach", false)]
    [InlineData("Goalkeeping Coach", "Coach", false)]
    public void A_staff_job_matches_the_role_or_its_senior_form(string job, string role, bool matches)
    {
        Assert.Equal(matches, StaffJobs.IsJob(job, role));
    }

    [Fact]
    public void The_filters_read_from_the_rules_and_count_what_they_dont_show()
    {
        static BridgeSearchRuleDto Rule(bool on, string name, decimal id) =>
            new() { Enabled = on, Value = new BridgeFilterItemDto { Name = name, Id = id } };

        var filters = StaffSearchBridgeClient.Filters(
            Rule(true, "Goalkeeping Coach", 34), Rule(true, "No", 1), Rule(false, "Nominal", 11), "Edit Search (3)");

        Assert.Equal(StaffSearchRole.GoalkeepingCoach, filters.Role);
        Assert.Equal("Goalkeeping Coach", filters.RoleName);
        Assert.True(filters.OutOfWorkOnly);
        Assert.Null(filters.Employment);
        Assert.Null(filters.MinReputation);
        Assert.Equal(1, filters.OtherConditions);
    }

    [Fact]
    public void An_employment_setting_other_than_out_of_work_is_kept_as_the_game_writes_it()
    {
        var filters = StaffSearchBridgeClient.Filters(
            new BridgeSearchRuleDto { Enabled = false },
            new BridgeSearchRuleDto { Enabled = true, Value = new BridgeFilterItemDto { Name = "By Club", Id = 2 } },
            new BridgeSearchRuleDto { Enabled = true, Value = new BridgeFilterItemDto { Name = "Decent", Id = 12 } },
            "Edit Search (2)");

        Assert.Null(filters.Role);
        Assert.False(filters.OutOfWorkOnly);
        Assert.Equal("By Club", filters.Employment);
        Assert.Equal(StaffReputation.Decent, filters.MinReputation);
        Assert.Equal(0, filters.OtherConditions);
    }

    [Fact]
    public void A_person_found_keeps_only_real_ratings_and_no_club_when_out_of_work()
    {
        var person = new BridgeStaffCandidateDto
        {
            Id = 17330275, Name = "Keith Crump", Age = 54, Job = "Physio", Club = "Old Club", IsUnemployed = true,
            Attributes = new()
            {
                ["Physiotherapy"] = JsonSerializer.SerializeToElement(10),
                ["SportsScience"] = JsonSerializer.SerializeToElement(1),
                ["Negotiating"] = JsonSerializer.SerializeToElement(0)
            }
        };

        var candidate = StaffSearchBridgeClient.Candidate(person);

        Assert.Null(candidate.Club);
        Assert.True(candidate.IsOutOfWork);
        Assert.Equal(10, candidate.Attributes!["Medical"]["Physiotherapy"]);
        Assert.False(candidate.Attributes.ContainsKey("Knowledge"));
    }

    [Fact]
    public async Task A_dry_run_reads_the_search_and_changes_nothing()
    {
        var search = Substitute.For<IStaffSearchGameClient>();
        search.GetFiltersAsync(Arg.Any<CancellationToken>()).Returns(PhysioSearch);
        var service = new StaffSearchService(search, Substitute.For<IStaffGameClient>());

        var result = await service.RunAsync(new StaffSearchCriteria { Role = StaffSearchRole.GoalkeepingCoach }, apply: false);

        Assert.True(result.IsSuccess);
        Assert.Equal(StaffSearchRole.Physio, result.Value.Before.Role);
        await search.DidNotReceiveWithAnyArgs().RunAsync(default!, default!, default);
    }

    [Fact]
    public async Task The_limit_is_checked_before_the_game_is_read()
    {
        var search = Substitute.For<IStaffSearchGameClient>();
        var service = new StaffSearchService(search, Substitute.For<IStaffGameClient>());

        var result = await service.GetCandidatesAsync(101, false);

        Assert.True(result.IsFailed);
        await search.DidNotReceiveWithAnyArgs().GetFiltersAsync(default);
    }
}
