using System.Text.Json;
using FootballManager.Application.Interfaces;
using FootballManager.Application.ResultErrors;
using FootballManager.Application.Services;
using FootballManager.Domain.MatchDay;
using FootballManager.Domain.Tactics;
using FootballManager.Infrastructure.Clients;
using FootballManager.Infrastructure.Dtos.LiveMatch;
using NSubstitute;

namespace FootballManager.Tests;

public class LiveMatchTests
{
    private static TacticalPosition At(PitchPosition position, PositionSide side = PositionSide.Centre) => new(position, side);

    [Fact]
    public void A_shape_counts_each_line_from_defence_to_attack_without_the_goalkeeper()
    {
        // Cardiff Draconians at Caersws: a back four, a holding midfielder, two central midfielders, two wide forwards
        // and a striker.
        TacticalPosition[] positions =
        [
            At(PitchPosition.GK), At(PitchPosition.DR), At(PitchPosition.DC, PositionSide.Right),
            At(PitchPosition.DC, PositionSide.Left), At(PitchPosition.DL), At(PitchPosition.DM),
            At(PitchPosition.MC, PositionSide.Right), At(PitchPosition.MC, PositionSide.Left), At(PitchPosition.AMR),
            At(PitchPosition.AML), At(PitchPosition.ST)
        ];

        Assert.Equal("4-1-2-2-1", LiveMatchBridgeClient.Shape(positions));
    }

    [Fact]
    public void Wing_backs_count_in_the_line_of_the_defensive_midfielders()
    {
        TacticalPosition[] positions =
        [
            At(PitchPosition.GK), At(PitchPosition.DC, PositionSide.Left), At(PitchPosition.DC),
            At(PitchPosition.DC, PositionSide.Right), At(PitchPosition.WBL), At(PitchPosition.WBR),
            At(PitchPosition.MC, PositionSide.Left), At(PitchPosition.MC, PositionSide.Right), At(PitchPosition.ST, PositionSide.Left),
            At(PitchPosition.ST, PositionSide.Right)
        ];

        Assert.Equal("3-2-2-2", LiveMatchBridgeClient.Shape(positions));
    }

    [Fact]
    public void A_spot_is_measured_from_the_teams_own_goal_and_its_own_left()
    {
        // The goalkeeper near his goal, a right back pushed up on the right.
        Assert.Equal(new PitchSpot(10, 4), LiveMatchBridgeClient.Spot(1.29, -41.48));
        Assert.Equal(new PitchSpot(61, 46), LiveMatchBridgeClient.Spot(15.76, 11.53));
        Assert.Equal(new PitchSpot(100, -100), LiveMatchBridgeClient.Spot(-50, 60));
    }

    [Theory]
    [InlineData("06:47", 6)]
    [InlineData("90:00", 90)]
    [InlineData(null, null)]
    [InlineData("", null)]
    public void The_minute_is_the_clocks_minutes(string? clock, int? minute)
    {
        Assert.Equal(minute, LiveMatchBridgeClient.Minute(clock));
    }

    [Fact]
    public void Players_on_the_pitch_come_in_position_order_then_those_off_then_the_bench()
    {
        List<BridgeLivePlayerLineDto> lines =
        [
            Line(3, "Bench Player", position: 0, index: -1),
            Line(2, "Subbed Off", position: 0, index: -1),
            Line(4, "Striker", position: 1UL << 14, index: 10),
            Line(1, "Keeper", position: 1, index: 0, stats: new() { ["ShotsFaced"] = 2, ["Goals"] = 0 })
        ];
        var states = new Dictionary<int, BridgeLivePlayerStateDto>
        {
            [1] = new() { Id = 1, Condition = 98, Rating = 6.84, BodyLanguage = "Normal" },
            [2] = new() { Id = 2, Condition = 61, Rating = 6.1, CameOff = 58 },
            [3] = new() { Id = 3, Condition = 100, Rating = 0 },
            [4] = new() { Id = 4, Condition = 77, Rating = 7.42, Injury = 1 }
        };
        var withBall = new Dictionary<int, PitchSpot> { [4] = new(80, 0) };

        var team = LiveMatchBridgeClient.Team("Caersws", isHome: true, goals: 1, stats: null, lines, states, withBall, new Dictionary<int, PitchSpot>(), zones: null);

        Assert.Equal(["Keeper", "Striker", "Subbed Off", "Bench Player"], team.Players.Select(player => player.Name));
        Assert.Equal("1", team.Shape);

        var keeper = team.Players[0];
        Assert.Equal("GK", keeper.Position);
        Assert.True(keeper.OnPitch);
        Assert.Equal(new Dictionary<string, double> { ["ShotsFaced"] = 2 }, keeper.Stats);

        var striker = team.Players[1];
        Assert.True(striker.Injured);
        Assert.Equal(new PitchSpot(80, 0), striker.InPossession);

        var subbedOff = team.Players[2];
        Assert.False(subbedOff.OnPitch);
        Assert.Null(subbedOff.Position);
        Assert.Equal(58, subbedOff.WentOffMinute);

        // A bench player's rating is the game's 0 until he plays: none.
        Assert.Null(team.Players[3].Rating);
    }

    [Fact]
    public void Team_numbers_keep_their_zeros_and_leave_out_the_rating_times_100()
    {
        var stats = new Dictionary<string, JsonElement>
        {
            ["TotalShots"] = JsonSerializer.SerializeToElement(0),
            ["ExpectedGoals"] = JsonSerializer.SerializeToElement(0.2312774658203125),
            ["AverageRating"] = JsonSerializer.SerializeToElement(685),
            ["AverageRatingFloat"] = JsonSerializer.SerializeToElement(6.849999904632568)
        };

        var numbers = LiveMatchBridgeClient.Numbers(stats, keepZeros: true, leftOut: ["AverageRating"]);

        Assert.Equal(new Dictionary<string, double> { ["TotalShots"] = 0, ["ExpectedGoals"] = 0.23, ["AverageRatingFloat"] = 6.85 }, numbers);
    }

    [Fact]
    public void The_other_scores_leave_out_this_match()
    {
        BridgeOtherScoreDto[] scores =
        [
            new() { HomeName = "Caersws", AwayName = "Cardiff Draconians", HomeScore = "1", AwayScore = "0" },
            new() { HomeName = "Holywell Town", AwayName = "Porthmadog", HomeScore = "0", AwayScore = "2" }
        ];

        Assert.Equal(["Holywell Town 0-2 Porthmadog"], LiveMatchBridgeClient.OtherScores(scores, "Caersws", "Cardiff Draconians"));
    }

    [Fact]
    public async Task No_match_being_played_says_how_to_start_one()
    {
        var game = Substitute.For<ILiveMatchGameClient>();
        game.GetLiveMatchAsync(Arg.Any<CancellationToken>()).Returns((LiveMatch?)null);

        var result = await new LiveMatchService(game).GetLiveMatchAsync();

        Assert.True(result.IsFailed);
        var error = Assert.IsType<ValidationError>(result.Errors.Single());
        Assert.Equal("match", error.PropertyName);
        Assert.Contains("No match is being played", error.ErrorMessages.Single());
    }

    private static BridgeLivePlayerLineDto Line(int id, string name, ulong position, int index, Dictionary<string, double>? stats = null) => new()
    {
        Id = id,
        Name = name,
        Position = position,
        SelectionIndex = index,
        Stats = (stats ?? []).ToDictionary(stat => stat.Key, stat => JsonSerializer.SerializeToElement(stat.Value))
    };
}
