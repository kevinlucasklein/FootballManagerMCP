using System.Globalization;
using FootballManager.Domain.MatchDay;

namespace FootballManager.Application.Services;

/// <summary>
/// Turns the live match into what needs the manager's attention: injuries and red cards, tired legs, bookings, their
/// dangerous players and who of ours faces them, ours who are struggling or rattled, the balance of chances, a hard
/// press, and the assistant's latest advice. Most pressing first.
/// </summary>
public static class MatchAlertsBuilder
{
    public const int TiredBelow = 70;
    public const int ExhaustedBelow = 60;
    public const double StrugglingBelow = 6.4;
    public const double DangerRating = 7.0;
    public const int RatingsSettleMinute = 20;
    public const double ChanceGap = 0.5;
    public const double HardPress = 10;

    // Body language the game shows for a player who isn't coping.
    private static readonly string[] Rattled = ["nervous", "anxious", "frustrat", "angry", "panic", "uninterested", "lacking belief"];

    public static MatchAlerts Build(LiveMatch match)
    {
        var alerts = new List<MatchAlert>();
        var minute = match.Minute ?? 0;
        var ours = match.Us.Players.Where(player => player.OnPitch).ToList();
        var theirs = match.Them.Players.Where(player => player.OnPitch).ToList();

        foreach (var player in ours)
        {
            if (player.Injured)
            {
                alerts.Add(Alert(AlertKind.Injured, AlertSide.Us, player, $"{player.Name} ({player.Position}) is injured: replace him."));
            }

            if (player.Condition is < ExhaustedBelow)
            {
                alerts.Add(Alert(AlertKind.Exhausted, AlertSide.Us, player,
                    $"{player.Name} ({player.Position}) is at {player.Condition}% condition: injury risk, take him off."));
            }
            else if (player.Condition is < TiredBelow)
            {
                alerts.Add(Alert(AlertKind.Tired, AlertSide.Us, player,
                    $"{player.Name} ({player.Position}) is tiring ({player.Condition}%{Text(player.ConditionText)})."));
            }

            if (player.YellowCard)
            {
                var risk = IsDefensive(player.Position) ? ": a defender on a yellow, at risk of a second" : "";
                alerts.Add(Alert(AlertKind.Booked, AlertSide.Us, player, $"{player.Name} ({player.Position}) is on a yellow card{risk}."));
            }

            if (minute >= RatingsSettleMinute && player.Rating is < StrugglingBelow)
            {
                alerts.Add(Alert(AlertKind.Struggling, AlertSide.Us, player,
                    $"{player.Name} ({player.Position}) is struggling: rated {Number(player.Rating!.Value)}{Text(player.Performance)}."));
            }

            if (IsRattled(player.BodyLanguage))
            {
                alerts.Add(Alert(AlertKind.Unsettled, AlertSide.Us, player,
                    $"{player.Name} ({player.Position}) looks {player.BodyLanguage!.ToLowerInvariant()}: a word or a shout may settle him."));
            }
        }

        foreach (var player in match.Us.Players.Where(player => player.RedCard))
        {
            alerts.Add(Alert(AlertKind.SentOff, AlertSide.Us, player, $"{player.Name} was sent off: we're a man down."));
        }

        foreach (var player in match.Them.Players.Where(player => player.RedCard))
        {
            alerts.Add(Alert(AlertKind.SentOff, AlertSide.Them, player, $"Their {player.Name} was sent off: they're a man down."));
        }

        foreach (var danger in theirs.Where(IsDangerous).OrderByDescending(player => player.Rating ?? 0).Take(2))
        {
            var facing = Facing(danger.Position, ours);
            var against = facing.Count == 0 ? "" : $", against our {string.Join(" and ", facing.Select(player => $"{player.Name} ({player.Position}, {Rated(player)})"))}";
            alerts.Add(Alert(AlertKind.DangerMan, AlertSide.Them, danger,
                $"Their {danger.Name} ({danger.Position}) is their danger: {Evidence(danger)}{against}."));
        }

        foreach (var player in theirs)
        {
            if (player.YellowCard)
            {
                alerts.Add(Alert(AlertKind.Booked, AlertSide.Them, player, $"Their {player.Name} ({player.Position}) is on a yellow: run at him."));
            }

            if (player.Condition is < TiredBelow)
            {
                alerts.Add(Alert(AlertKind.Tired, AlertSide.Them, player,
                    $"Their {player.Name} ({player.Position}) is tiring ({player.Condition}%): a fresh runner against him could tell."));
            }
        }

        var ourXg = Stat(match.Us, "ExpectedGoals");
        var theirXg = Stat(match.Them, "ExpectedGoals");
        if (ourXg is not null && theirXg is not null && Math.Abs(ourXg.Value - theirXg.Value) >= ChanceGap)
        {
            alerts.Add(new MatchAlert(AlertKind.Chances, theirXg > ourXg ? AlertSide.Them : AlertSide.Us,
                theirXg > ourXg
                    ? $"They're making the better chances: xG {Number(theirXg.Value)} to our {Number(ourXg.Value)}."
                    : $"We're making the better chances: xG {Number(ourXg.Value)} to their {Number(theirXg.Value)}."));
        }

        var theirPress = Stat(match.Them, "OppositionPassesPerDefensiveAction");
        if (minute >= RatingsSettleMinute / 2 && theirPress is > 0 and < HardPress)
        {
            alerts.Add(new MatchAlert(AlertKind.Press, AlertSide.Them,
                $"They're pressing hard (PPDA {Number(theirPress.Value)}): space behind their press, or play over it."));
        }

        if (match.AssistantAdvice.LastOrDefault() is { } advice)
        {
            alerts.Add(new MatchAlert(AlertKind.Assistant, AlertSide.Match,
                $"Assistant{(advice.Minute is { } at ? $" ({at}')" : "")}: {advice.Text}" + (advice.Change is null ? "" : $" ({advice.Change})")));
        }

        return new MatchAlerts
        {
            Period = match.Period,
            Minute = match.Minute,
            Score = match.UserIsHome
                ? $"{match.Us.Name} {match.Us.Goals}-{match.Them.Goals} {match.Them.Name}"
                : $"{match.Them.Name} {match.Them.Goals}-{match.Us.Goals} {match.Us.Name}",
            SubsRemaining = match.Tactic?.SubsRemaining,
            Alerts = alerts.OrderBy(alert => alert.Kind).ThenBy(alert => alert.Side).ToList()
        };
    }

    /// <summary>A position's flank from its own team's view: "R", "L" or "C".</summary>
    public static string Flank(string? position)
    {
        if (string.IsNullOrEmpty(position) || position is "GK" or "DM" or "ST" or "SW")
        {
            return "C";
        }

        return position[^1] switch
        {
            'R' => "R",
            'L' => "L",
            _ => "C"
        };
    }

    /// <summary>Our players who face an opponent in a position: the mirrored flank (their right is our left), else our centre's defenders.</summary>
    public static List<LivePlayer> Facing(string? theirPosition, IReadOnlyList<LivePlayer> ours)
    {
        var flank = Flank(theirPosition) switch
        {
            "R" => "L",
            "L" => "R",
            _ => "C"
        };

        return flank == "C"
            ? ours.Where(player => player.Position is { } code && (code.StartsWith("DC", StringComparison.Ordinal) || code.StartsWith("DM", StringComparison.Ordinal) || code == "SW")).ToList()
            : ours.Where(player => player.Position is { } code && code != "GK" && Flank(code) == flank && !code.StartsWith("ST", StringComparison.Ordinal)).ToList();
    }

    private static bool IsDangerous(LivePlayer player)
    {
        double Get(string name) => player.Stats.GetValueOrDefault(name);
        return player.Rating >= DangerRating
               || Get("KeyPasses") + Get("ChancesCreated") >= 3
               || Get("ExpectedGoals") + Get("ExpectedAssists") >= 0.5
               || Get("Goals") + Get("Assists") >= 1;
    }

    private static string Evidence(LivePlayer player)
    {
        string[] names = ["Goals", "Assists", "KeyPasses", "ChancesCreated", "DribblesMade", "ExpectedGoals", "ExpectedAssists"];
        var parts = names.Where(name => player.Stats.GetValueOrDefault(name) > 0)
            .Select(name => $"{Number(player.Stats[name])} {Label(name)}")
            .Prepend(player.Rating is { } rating ? $"rated {Number(rating)}" : null)
            .Where(part => part is not null);
        return string.Join(", ", parts);
    }

    private static string Label(string stat) => stat switch
    {
        "KeyPasses" => "key passes",
        "ChancesCreated" => "chances created",
        "DribblesMade" => "dribbles",
        "ExpectedGoals" => "xG",
        "ExpectedAssists" => "xA",
        _ => stat.ToLowerInvariant()
    };

    private static bool IsDefensive(string? position)
    {
        return position is { } code && (code.StartsWith('D') || code.StartsWith("WB", StringComparison.Ordinal) || code == "SW");
    }

    private static bool IsRattled(string? bodyLanguage)
    {
        return bodyLanguage is { } text && Rattled.Any(word => text.Contains(word, StringComparison.OrdinalIgnoreCase));
    }

    private static double? Stat(LiveTeam team, string name)
    {
        return team.Stats.TryGetValue(name, out var value) ? value : null;
    }

    private static string Rated(LivePlayer player)
    {
        var parts = new[]
        {
            player.Rating is { } rating ? $"rated {Number(rating)}" : null,
            player.Condition is { } condition ? $"{condition}%" : null,
            player.YellowCard ? "booked" : null
        }.Where(part => part is not null);
        return string.Join(", ", parts);
    }

    private static MatchAlert Alert(AlertKind kind, AlertSide side, LivePlayer player, string text)
    {
        return new MatchAlert(kind, side, text, player.Id, player.Name);
    }

    private static string Text(string? value) => string.IsNullOrWhiteSpace(value) ? "" : $", {value.Trim().TrimEnd('.')}";

    private static string Number(double value) => value.ToString("0.##", CultureInfo.InvariantCulture);
}
