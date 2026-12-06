using System.Globalization;
using System.Text.Json;
using FootballManager.Application.Exceptions;
using FootballManager.Application.Interfaces;
using FootballManager.Domain.MatchDay;
using FootballManager.Domain.Tactics;
using FootballManager.Infrastructure.Constants;
using FootballManager.Infrastructure.Dtos;
using FootballManager.Infrastructure.Dtos.LiveMatch;
using FootballManager.Infrastructure.Mappings;

namespace FootballManager.Infrastructure.Clients;

// Reads the match the user's team is playing through the match screen's own record, which the game keeps only during a
// match. Everything is read side by side: the summary, the user's tactic, each side's numbers, players, state and
// average positions, and the round's other scores. Only reads.
internal sealed class LiveMatchBridgeClient(GameBridge bridge) : ILiveMatchGameClient
{
    // The plugin's answer when the game has no match record.
    private const string NoMatchRecord = "No root binding named";

    public async Task<LiveMatch?> GetLiveMatchAsync(CancellationToken cancellationToken = default)
    {
        var flag = await bridge.GetRecordAsync<BridgeLiveFlagDto>(
            BridgeQuery.FromHuman().Props([LiveMatchConstants.IsLive]), cancellationToken);

        if (flag.Values.IsLive != true)
        {
            return null;
        }

        try
        {
            return await ReadAsync(cancellationToken);
        }
        catch (GameUnavailableException exception) when (exception.Message.Contains(NoMatchRecord, StringComparison.Ordinal))
        {
            return null;
        }
    }

    private async Task<LiveMatch> ReadAsync(CancellationToken cancellationToken)
    {
        var summary = bridge.GetRecordAsync<BridgeLiveMatchDto>(
            BridgeQuery.FromMatch().WithHumanAndTeam().Props(LiveMatchConstants.Summary), cancellationToken);
        var tactic = bridge.GetRecordAsync<BridgeLiveTacticDto>(
            BridgeQuery.FromMatch().WithHumanAndTeam().Props(LiveMatchConstants.Tactic), cancellationToken);
        var homeStats = StatsAsync(home: true, cancellationToken);
        var awayStats = StatsAsync(home: false, cancellationToken);
        var homeLines = LinesAsync(LiveMatchConstants.HomePlayers, cancellationToken);
        var awayLines = LinesAsync(LiveMatchConstants.AwayPlayers, cancellationToken);
        var states = bridge.GetListAsync<BridgeLivePlayerStateDto>(
            BridgeQuery.FromMatch().List(LiveMatchConstants.Players).Take(LiveMatchConstants.MaxPlayers * 2)
                .Props(LiveMatchConstants.State),
            cancellationToken);
        var homeWith = SpotsAsync(home: true, inPossession: true, cancellationToken);
        var homeWithout = SpotsAsync(home: true, inPossession: false, cancellationToken);
        var awayWith = SpotsAsync(home: false, inPossession: true, cancellationToken);
        var awayWithout = SpotsAsync(home: false, inPossession: false, cancellationToken);
        var others = bridge.GetListAsync<BridgeOtherScoreDto>(
            BridgeQuery.FromMatch().List(LiveMatchConstants.OtherScores).Take(LiveMatchConstants.MaxPlayers)
                .Props(LiveMatchConstants.OtherScoreProps),
            cancellationToken, gapsExpected: true);

        await Task.WhenAll(summary, tactic, homeStats, awayStats, homeLines, awayLines, states, homeWith, homeWithout,
            awayWith, awayWithout, others);

        var match = (await summary).Values;
        var state = (await states).Items.Select(item => item.Values).Where(value => value.Id is not null)
            .DistinctBy(value => value.Id).ToDictionary(value => value.Id!.Value);
        var zones = match.ActionZones;

        var home = Team(match.HomeName, isHome: true, Score(match.HomeScore), await homeStats, await homeLines, state,
            await homeWith, await homeWithout, zones?.HomeTeamActionZonesData);
        var away = Team(match.AwayName, isHome: false, Score(match.AwayScore), await awayStats, await awayLines, state,
            await awayWith, await awayWithout, zones?.AwayTeamActionZonesData);
        var userIsHome = match.UserIsHome != false;

        return new LiveMatch
        {
            Competition = match.Competition,
            Period = match.Period,
            Clock = match.Clock,
            Minute = Minute(match.Clock),
            AddedTime = match.AddedTime is > 0 ? match.AddedTime : null,
            IsExtraTime = match.IsExtraTime == true,
            UserIsHome = userIsHome,
            Us = userIsHome ? home : away,
            Them = userIsHome ? away : home,
            Tactic = Tactic((await tactic).Values),
            AssistantAdvice = (match.AssistantAdvice ?? [])
                .Where(advice => !string.IsNullOrWhiteSpace(advice.Text))
                .Select(advice => new MatchAdvice(advice.PropertyValue?.AnalysisFeedbackMinute, advice.Text!.Trim(),
                    string.IsNullOrWhiteSpace(advice.Description) ? null : advice.Description.Trim()))
                .ToList(),
            OppositionInstructionSuggestions = ((await tactic).Values.OppositionSuggestions ?? [])
                .Select(suggestion => suggestion.FeedbackString?.Trim())
                .Where(text => !string.IsNullOrEmpty(text))
                .Select(text => text!)
                .Distinct()
                .ToList(),
            ActionZonesSummary = FirstParagraph(zones?.PerformanceSummary),
            LatestCommentary = string.IsNullOrWhiteSpace(match.Commentary) ? null : match.Commentary.Trim(),
            Weather = string.IsNullOrWhiteSpace(match.Weather) ? null : match.Weather.Trim(),
            Odds = match.Odds is { } odds ? new MatchOdds(odds.HomePercentage, odds.DrawPercentage, odds.AwayPercentage) : null,
            Standing = match.Standing is { } row
                ? new LeagueStanding(row.TablePosition, row.LeagueGamesPlayed, row.LeagueGamesWon, row.LeagueGamesDrawn,
                    row.LeagueGamesLost, row.LeagueGoalsFor, row.LeagueGoalsAgainst, row.LeaguePoints)
                : null,
            OtherScores = OtherScores((await others).Items.Select(item => item.Values), match.HomeName, match.AwayName)
        };
    }

    private async Task<Dictionary<string, JsonElement>?> StatsAsync(bool home, CancellationToken cancellationToken)
    {
        var record = await bridge.GetRecordAsync<BridgeTeamStatsDto>(
            BridgeQuery.FromMatch().Context(LiveMatchConstants.IsHomeTeam, home).Props([LiveMatchConstants.TeamStats]),
            cancellationToken);
        return record.Values.Stats;
    }

    private async Task<List<BridgeLivePlayerLineDto>> LinesAsync(string list, CancellationToken cancellationToken)
    {
        var lines = await bridge.GetListAsync<BridgeLivePlayerLineDto>(
            BridgeQuery.FromMatch().List(list).Take(LiveMatchConstants.MaxPlayers).Props(LiveMatchConstants.Line),
            cancellationToken, gapsExpected: true);
        return lines.Items.Select(item => item.Values).ToList();
    }

    private async Task<Dictionary<int, PitchSpot>> SpotsAsync(bool home, bool inPossession, CancellationToken cancellationToken)
    {
        var spots = await bridge.GetListAsync<BridgeAverageSpotDto>(
            BridgeQuery.FromMatch().List(LiveMatchConstants.AveragePositions(home, inPossession))
                .Take(LiveMatchConstants.MaxPlayers).Props(LiveMatchConstants.SpotProps),
            cancellationToken, gapsExpected: true);

        return spots.Items.Select(item => item.Values)
            .Where(spot => spot.Id is not null && spot.Spot?.XaxisData is not null && spot.Spot.YaxisData is not null)
            .DistinctBy(spot => spot.Id)
            .ToDictionary(spot => spot.Id!.Value, spot => Spot(spot.Spot!.XaxisData!.Value, spot.Spot.YaxisData!.Value));
    }

    internal static LiveTeam Team(
        string? name, bool isHome, int? goals, Dictionary<string, JsonElement>? stats, List<BridgeLivePlayerLineDto> lines,
        IReadOnlyDictionary<int, BridgeLivePlayerStateDto> states, IReadOnlyDictionary<int, PitchSpot> withBall,
        IReadOnlyDictionary<int, PitchSpot> withoutBall, BridgeTeamZonesDto? zones)
    {
        var players = lines.Where(line => line.Id is not null).DistinctBy(line => line.Id).Select(line =>
        {
            var id = line.Id!.Value;
            var state = states.GetValueOrDefault(id);
            var position = line.Position is > 0 && line.SelectionIndex is >= 0 ? PositionMasks.ToPosition(line.Position.Value) : null;
            var onPitch = position is not null;

            return (Line: line, Position: position, Player: new LivePlayer
            {
                Id = id,
                Name = line.Name ?? string.Empty,
                Position = position?.Code,
                OnPitch = onPitch,
                CameOnMinute = state?.CameOn is > 0 ? state.CameOn : null,
                WentOffMinute = state?.CameOff is > 0 ? state.CameOff : null,
                Condition = state?.Condition,
                ConditionText = state?.ConditionText,
                Rating = state?.Rating is > 0 ? Math.Round(state.Rating.Value, 2) : null,
                Sharpness = state?.Sharpness,
                Morale = state?.Morale,
                BodyLanguage = state?.BodyLanguage,
                Performance = state?.Performance,
                YellowCard = line.YellowCard == true,
                RedCard = line.RedCard == true,
                Injured = state?.Injury is > 0,
                Stats = Numbers(line.Stats, keepZeros: false),
                InPossession = withBall.GetValueOrDefault(id),
                OutOfPossession = withoutBall.GetValueOrDefault(id)
            });
        }).ToList();

        // On the pitch in the game's selection order, then those who went off, then the bench.
        var ordered = players
            .OrderBy(player => player.Player.OnPitch ? 0 : player.Player.WentOffMinute is not null || player.Player.RedCard ? 1 : 2)
            .ThenBy(player => player.Line.SelectionIndex is >= 0 ? player.Line.SelectionIndex : int.MaxValue)
            .ToList();

        return new LiveTeam
        {
            Name = name ?? string.Empty,
            IsHome = isHome,
            Goals = goals,
            Shape = Shape(ordered.Where(player => player.Position is not null).Select(player => player.Position!)),
            Stats = Numbers(stats, keepZeros: true, leftOut: LiveMatchConstants.TeamStatsLeftOut),
            ActionZones = zones is null ? null : new ActionZones(zones.DefensiveThirdPossession, zones.MiddleThirdPossession, zones.FinalThirdPossession),
            Players = ordered.Select(player => player.Player).ToList()
        };
    }

    // The shape a side's positions make, by line from defence to attack, the goalkeeper left out: e.g. 4-1-2-2-1.
    // Wing-backs count with the defensive midfielders, as their line on the tactics pitch.
    internal static string? Shape(IEnumerable<TacticalPosition> positions)
    {
        var lines = positions.Select(position => position.Position switch
            {
                PitchPosition.GK => -1,
                PitchPosition.SW or PitchPosition.DR or PitchPosition.DL or PitchPosition.DC => 0,
                PitchPosition.WBR or PitchPosition.WBL or PitchPosition.DM => 1,
                PitchPosition.MR or PitchPosition.ML or PitchPosition.MC => 2,
                PitchPosition.AMR or PitchPosition.AML or PitchPosition.AMC => 3,
                _ => 4
            })
            .Where(line => line >= 0)
            .GroupBy(line => line)
            .OrderBy(group => group.Key)
            .Select(group => group.Count().ToString(CultureInfo.InvariantCulture))
            .ToList();

        return lines.Count == 0 ? null : string.Join('-', lines);
    }

    // The game's coordinates (metres from the centre spot, from the team's own view) as percentages of the pitch.
    internal static PitchSpot Spot(double x, double y)
    {
        var upPitch = (y + LiveMatchConstants.HalfLength) / (2 * LiveMatchConstants.HalfLength) * 100;
        var across = x / LiveMatchConstants.HalfWidth * 100;
        return new PitchSpot((int)Math.Round(Math.Clamp(upPitch, 0, 100)), (int)Math.Round(Math.Clamp(across, -100, 100)));
    }

    internal static int? Minute(string? clock)
    {
        var minutes = clock?.Split(':')[0];
        return int.TryParse(minutes, NumberStyles.Integer, CultureInfo.InvariantCulture, out var minute) ? minute : null;
    }

    internal static Dictionary<string, double> Numbers(
        Dictionary<string, JsonElement>? values, bool keepZeros, IReadOnlyCollection<string>? leftOut = null)
    {
        var numbers = new Dictionary<string, double>();

        foreach (var (name, value) in values ?? [])
        {
            if (value.ValueKind != JsonValueKind.Number || leftOut?.Contains(name) == true)
            {
                continue;
            }

            var number = Math.Round(value.GetDouble(), 2);

            if (keepZeros || number != 0)
            {
                numbers[name] = number;
            }
        }

        return numbers;
    }

    internal static List<string> OtherScores(IEnumerable<BridgeOtherScoreDto> scores, string? home, string? away)
    {
        return scores
            .Where(score => score.HomeName is not null && score.AwayName is not null)
            .Where(score => !(score.HomeName == home && score.AwayName == away))
            .Select(score => $"{score.HomeName} {score.HomeScore ?? "?"}-{score.AwayScore ?? "?"} {score.AwayName}")
            .ToList();
    }

    private static LiveTactic Tactic(BridgeLiveTacticDto tactic)
    {
        var effectiveness = tactic.Effectiveness is { MinValue: { } min, MaxValue: { } max }
            ? min == max ? min.ToString(CultureInfo.InvariantCulture) : $"{min}-{max}"
            : null;

        return new LiveTactic
        {
            Name = tactic.Name,
            Mentality = tactic.Mentality,
            Effectiveness = effectiveness,
            SubsRemaining = tactic.SubsRemaining,
            StoppagesRemaining = tactic.StoppagesRemaining
        };
    }

    private static int? Score(string? score)
    {
        return int.TryParse(score, NumberStyles.Integer, CultureInfo.InvariantCulture, out var goals) ? goals : null;
    }

    // The summary runs on into a description of the graph after a blank line.
    private static string? FirstParagraph(string? text)
    {
        var first = text?.Split(["\n\n", "\r\n\r\n"], StringSplitOptions.RemoveEmptyEntries).FirstOrDefault()?.Trim();
        return string.IsNullOrEmpty(first) ? null : first;
    }
}
