using FootballManager.Api.Controllers;
using FootballManager.Api.Requests;
using FootballManager.Api.Requests.MatchDay;
using FootballManager.Api.Responses.Finances;
using FootballManager.Api.Responses.MatchDay;
using FootballManager.Application.Services;
using FootballManager.Domain.Finances;
using FootballManager.Domain.MatchDay;
using FootballManager.Domain.Tactics;

namespace FootballManager.Tests;

public class AnalysisTests
{
    // ---- Profitability ----

    private static MonthTotals Month(string month, long income, long expenditure) =>
        new() { Month = month, Income = income, Expenditure = expenditure, PlayerSalaries = 1000 };

    [Fact]
    public void The_monthly_gap_comes_from_the_whole_months_leaving_out_the_one_in_progress()
    {
        var finances = new ClubFinances
        {
            Club = "Caersws",
            MonthlyHistory =
            [
                Month("2027-06-01", 2000, 5000), Month("2027-07-01", 3000, 4000), Month("2027-08-01", 9000, 5000),
                Month("2027-09-01", 500, 700) // the month so far
            ],
            ThisMonth = new MonthFinances { Income = 500, Expenditure = 700 },
            Forecasts = [new SeasonForecast { Season = "2027/28", ProfitLoss = 48000 }]
        };

        var profitability = ProfitabilityService.From(finances);

        Assert.Equal(new PeriodNet(3, 14000, 14000, 0, 0), profitability.LastTwelveMonths);
        Assert.Equal(0, profitability.MonthlyGap);
        Assert.Equal(-200, profitability.ThisMonthSoFar);
        Assert.Equal(new MonthNet("2027-06-01", -3000), profitability.WorstMonths[0]);
        Assert.Equal(new MonthNet("2027-08-01", 4000), profitability.BestMonths[0]);
        Assert.Equal(1000, profitability.AverageMonthlyPlayerSalaries);
        Assert.Contains("Only 3 whole months", Assert.Single(profitability.Notes));
        Assert.Contains("plan on the record", profitability.ForecastCheck);
    }

    [Fact]
    public void A_losing_club_has_a_gap_and_its_spending_is_split_into_levers_and_fixed_costs()
    {
        var finances = new ClubFinances
        {
            Club = "Caersws",
            MonthlyHistory = Enumerable.Range(1, 12).Select(month => Month($"2027-{month:00}-01", 3000, 6000)).ToList(),
            LastMonth = new MonthFinances
            {
                ExpenditureLines =
                [
                    new FinanceLine { Name = "Player Salaries", Value = 3000 },
                    new FinanceLine { Name = "Ground Maintenance", Value = 1000 },
                    new FinanceLine { Name = "Staff Salaries", Value = 1000 },
                    new FinanceLine { Name = "Nothing", Value = 0 }
                ]
            }
        };

        var profitability = ProfitabilityService.From(finances);

        Assert.Equal(3000, profitability.MonthlyGap);
        Assert.Empty(profitability.Notes);
        Assert.Equal(
            [new CostLine("Player Salaries", 3000, 60, true), new CostLine("Ground Maintenance", 1000, 20, false), new CostLine("Staff Salaries", 1000, 20, true)],
            profitability.LastMonthSpending);
        Assert.Equal(4000, profitability.LastMonthControllable);
        Assert.Equal(1000, profitability.LastMonthFixed);
    }

    // ---- Call-ups ----

    private static Rating Stars(int stars) => new(stars, stars);

    private static PlayerRoleRating Rated(int id, string name, int stars, bool youth = false) =>
        new() { PlayerId = id, Name = name, Rating = Stars(stars), IsYouth = youth, Team = youth ? "Caersws U19s" : null };

    private static LineupPosition Slot(int id, string name, TacticalPosition position, int stars) => new()
    {
        PlayerId = id,
        PlayerName = name,
        InPossession = new PositionAssignment { Position = position, RoleKey = "Winger", Role = "Winger", Rating = Stars(stars) }
    };

    [Theory]
    [InlineData(14, 12, 10, CallUpVerdict.BetterThanStarter)]
    [InlineData(12, 12, 10, CallUpVerdict.LevelWithStarter)]
    [InlineData(11, 12, 10, CallUpVerdict.BetterThanCover)]
    [InlineData(10, 12, 10, CallUpVerdict.LevelWithCover)]
    [InlineData(9, 12, 10, null)]
    public void A_youth_player_is_measured_against_the_starter_then_the_cover(int youth, int starter, int cover, CallUpVerdict? verdict)
    {
        Assert.Equal(verdict, CallUpsService.Verdict(Stars(youth), Stars(starter), Stars(cover)));
    }

    [Fact]
    public void Each_youth_player_is_listed_once_at_the_slot_where_he_compares_best()
    {
        // Joe Bowkett rates 12 on both wings: level with the right winger, better than the left winger's cover.
        List<LineupPosition> lineup =
        [
            Slot(1, "Gavin Rowlands", new TacticalPosition(PitchPosition.MR), 12),
            Slot(2, "Arwyn Walby", new TacticalPosition(PitchPosition.ML), 14)
        ];
        var fits = new Dictionary<PitchPosition, RoleFit>
        {
            [PitchPosition.MR] = new()
            {
                Position = PitchPosition.MR,
                Roles = [new RoleCandidates { Key = "Winger", Role = "Winger", Players = [Rated(1, "Gavin Rowlands", 12), Rated(3, "James Williams", 12), Rated(9, "Joe Bowkett", 12, youth: true)] }]
            },
            [PitchPosition.ML] = new()
            {
                Position = PitchPosition.ML,
                Roles = [new RoleCandidates { Key = "Winger", Role = "Winger", Players = [Rated(2, "Arwyn Walby", 14), Rated(4, "Matty Watkins", 9), Rated(9, "Joe Bowkett", 12, youth: true), Rated(8, "Tom Price", 5, youth: true)] }]
            }
        };

        var callUps = CallUpsService.Compare("4-4-2", inPossession: true, lineup, fits);

        var bowkett = Assert.Single(callUps.Candidates);
        Assert.Equal("Joe Bowkett", bowkett.Name);
        Assert.Equal("MR", bowkett.Slot);
        Assert.Equal(CallUpVerdict.LevelWithStarter, bowkett.Verdict);
        Assert.Equal("Caersws U19s", bowkett.Team);
        Assert.Equal(new RivalRating("James Williams", Stars(12)), bowkett.Cover);
        Assert.Equal(["MR Winger (Gavin Rowlands 12)", "ML Winger (Arwyn Walby 14)"], callUps.SlotsChecked);
    }

    // ---- Match alerts ----

    private static LivePlayer Player(int id, string name, string? position, int condition = 95, double rating = 6.8) => new()
    {
        Id = id, Name = name, Position = position, OnPitch = position is not null, Condition = condition, Rating = rating,
        BodyLanguage = "Normal"
    };

    private static LiveMatch Match(List<LivePlayer> ours, List<LivePlayer> theirs, int minute = 65) => new()
    {
        Minute = minute,
        UserIsHome = true,
        Us = new LiveTeam { Name = "Caersws", Goals = 1, Players = ours, Stats = new() { ["ExpectedGoals"] = 0.4, ["OppositionPassesPerDefensiveAction"] = 20 } },
        Them = new LiveTeam { Name = "Cardiff Draconians", Goals = 0, Players = theirs, Stats = new() { ["ExpectedGoals"] = 1.3, ["OppositionPassesPerDefensiveAction"] = 8.5 } },
        Tactic = new LiveTactic { SubsRemaining = 3 },
        AssistantAdvice = [new MatchAdvice(1, "Press Sam Cawley.", "Always press")]
    };

    [Fact]
    public void Alerts_come_most_pressing_first_with_their_evidence()
    {
        var walby = Player(9, "Arwyn Walby", "ML", condition: 58);
        walby.YellowCard = true;
        var osborne = Player(5, "Jed Osborne", "DL", rating: 6.2);
        osborne.BodyLanguage = "Nervous";
        var cawley = Player(30, "Sam Cawley", "AMR", rating: 7.4);
        cawley.Stats = new() { ["KeyPasses"] = 3, ["DribblesMade"] = 4 };
        var bench = Player(12, "Jake Carroll", null, condition: 40);

        var alerts = MatchAlertsBuilder.Build(Match([walby, osborne, Player(10, "Joe Teall", "STR"), bench], [cawley, Player(31, "Cole Mace", "AML")]));

        Assert.Equal("Caersws 1-0 Cardiff Draconians", alerts.Score);
        Assert.Equal(
            [AlertKind.Exhausted, AlertKind.DangerMan, AlertKind.Booked, AlertKind.Struggling, AlertKind.Unsettled, AlertKind.Chances, AlertKind.Press, AlertKind.Assistant],
            alerts.Alerts.Select(alert => alert.Kind));

        // Their right winger faces our left side: Walby and Osborne, not the striker.
        var danger = alerts.Alerts.Single(alert => alert.Kind == AlertKind.DangerMan);
        Assert.Contains("Sam Cawley (AMR)", danger.Text);
        Assert.Contains("3 key passes", danger.Text);
        Assert.Contains("Arwyn Walby (ML", danger.Text);
        Assert.Contains("Jed Osborne (DL", danger.Text);
        Assert.DoesNotContain("Teall", danger.Text);

        // The bench isn't flagged, however tired.
        Assert.DoesNotContain(alerts.Alerts, alert => alert.Player == "Jake Carroll");
        Assert.Contains("They're making the better chances", alerts.Alerts.Single(alert => alert.Kind == AlertKind.Chances).Text);
    }

    [Fact]
    public void Ratings_aren_t_judged_before_twenty_minutes()
    {
        var alerts = MatchAlertsBuilder.Build(Match([Player(5, "Jed Osborne", "DL", rating: 6.2)], [], minute: 7));

        Assert.DoesNotContain(alerts.Alerts, alert => alert.Kind == AlertKind.Struggling);
    }

    [Theory]
    [InlineData("AMR", "R")]
    [InlineData("DCL", "L")]
    [InlineData("WBL", "L")]
    [InlineData("AMC", "C")]
    [InlineData("DM", "C")]
    [InlineData("ST", "C")]
    [InlineData("GK", "C")]
    public void A_positions_flank_is_read_from_its_code(string position, string flank)
    {
        Assert.Equal(flank, MatchAlertsBuilder.Flank(position));
    }

    // ---- Filters ----

    [Fact]
    public void The_live_match_can_be_cut_to_one_side_and_the_players_on_the_pitch()
    {
        var match = new LiveMatchResponse
        {
            Us = new LiveTeamResponse { Name = "Caersws", Players = [new() { Name = "On", OnPitch = true }, new() { Name = "Bench" }] },
            Them = new LiveTeamResponse { Name = "Cardiff Draconians" }
        };

        var trimmed = MatchesController.Trim(match, LiveMatchSide.Us, LiveMatchPlayers.Pitch);

        Assert.Null(trimmed.Them);
        Assert.Equal(["On"], trimmed.Us!.Players.Select(player => player.Name));
    }

    [Fact]
    public void The_finances_can_be_cut_to_the_parts_asked_for()
    {
        var finances = new ClubFinancesResponse
        {
            Club = "Caersws",
            Payroll = new PayrollResponse(),
            ThisMonth = new MonthFinancesResponse(),
            Debts = new DebtsResponse()
        };

        var trimmed = FinancesController.Trim(finances, FinanceSections.Months);

        Assert.NotNull(trimmed.ThisMonth);
        Assert.NotNull(trimmed.MonthlyHistory);
        Assert.Null(trimmed.IncomeThisSeason);
        Assert.Null(trimmed.Forecasts);
        Assert.Null(trimmed.Debts);
        Assert.NotNull(trimmed.Payroll);
    }
}
