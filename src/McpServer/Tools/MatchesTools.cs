using System.ComponentModel;
using ModelContextProtocol.Server;

namespace McpServer.Tools;

[McpServerToolType]
public static class MatchesTools
{
    [McpServerTool(Name = "get_matches")]
    [Description("Get the user's season so far from their running Football Manager 27 save, read live from the game. " +
                 "Returns the record over competitive matches (played, won, drawn, lost, goals and xG for and " +
                 "against), overall and split home/away; every match played in date order; and the next few fixtures. " +
                 "Each match reads from the user's side: date, competition, venue, opponent and their current league " +
                 "position, outcome, goals, xG, possession, shots and shots on target for and against, and the shape " +
                 "the user's team lined up in with the ball (e.g. '4-2-2-2'), which tells which of their tactics was " +
                 "used. Use get_match for one game in depth. Competition names and league positions are in the game's " +
                 "display language. Fails with a 503 when the game isn't running or no save is loaded.")]
    public static async Task<string> GetMatches(
        IHttpClientFactory httpFactory,
        [Description("Also list friendlies among the matches played. They never count in the record.")]
        bool includeFriendlies = false)
    {
        var http = httpFactory.CreateClient("FootballManagerApi");

        var response = await http.GetAsync($"/api/v1/matches?includeFriendlies={includeFriendlies.ToString().ToLowerInvariant()}");
        return await response.ReadContentOrError();
    }

    [McpServerTool(Name = "get_match")]
    [Description("Get one of the user's matches in depth: the summary (as in get_matches), both teams' numbers (xG, " +
                 "possession, shots, chances created, crosses, passes, progressive and final-third passes, PPDA, " +
                 "tackles, headers, offsides, cards, average rating), both sides' goals with minute, scorer and " +
                 "assister (kind 'Penalty' or 'OwnGoal' when it is one; an own goal counts for the side it was scored " +
                 "for, its scorer is the player who put it into his own net), red cards with minute and player, a " +
                 "penalty shoot-out kick by kick, the player of the match, the user's substitutions (minute, who came " +
                 "off and on, the slot's position, injuries), and the user's players who took part: rating, when a " +
                 "substitute came on and when a player went off (injured, or sent off at his red card's minute), cards, " +
                 "position and role in and out of possession, and their numbers (goals, assists, xG, xA, shots, key " +
                 "passes, clear-cut chances, passes, dribbles, crosses, tackles, interceptions, possession won and " +
                 "lost, aerial duels, distance). For the last five matches it also gives 'analysis', the game's own " +
                 "post-match findings (in its display language). The game keeps no record of tactical changes made " +
                 "during a match: 'lineupRearranged' true says only that it moved starters to other slots (a change of " +
                 "shape, or players swapping places); positions are those the players started in, and a substitute's " +
                 "those of the player he replaced. So ask the user what they changed during the match before judging " +
                 "a tactic on its numbers. Nothing says who replaced whom either: substitutions are paired by minute, " +
                 "and when several were made in the same minute and the slots can't tell them apart they're marked " +
                 "'uncertain' (the players are right, the pairing may not be) and give no position. A substitute who " +
                 "came on and went off again is traced when only one fits, else his minute on is left out. The game " +
                 "doesn't link a player's slots in the two phases either: out-of-possession positions are paired with " +
                 "the starters so that the eleven move least, which matches the tactic's own links. An upcoming match " +
                 "returns just its summary. Roles come as keys (the game's English identifiers, as set_tactic takes " +
                 "them) and names in the game's display language; the name is missing for a player in a position he " +
                 "can't play.")]
    public static async Task<string> GetMatch(
        IHttpClientFactory httpFactory,
        [Description("The match date as yyyy-MM-dd, as get_matches lists it.")]
        string date)
    {
        var http = httpFactory.CreateClient("FootballManagerApi");

        var response = await http.GetAsync($"/api/v1/matches/{Uri.EscapeDataString(date)}");
        return await response.ReadContentOrError();
    }

    [McpServerTool(Name = "get_live_match")]
    [Description("Read the match the user's team is playing right now in their Football Manager 27 save, as a manager " +
                 "on the touchline sees it, live from the game. Best called with the match paused or at half-time. " +
                 "Returns: competition, period (FirstHalf, HalfTime, SecondHalf...), clock, minute and added time, " +
                 "the score; both teams side by side (us and them): the shape their positions make (e.g. 4-1-2-2-1), " +
                 "team numbers by the game's names (BallShare, TotalPossession, TotalShots, ShotsOnTarget, " +
                 "ExpectedGoals, PassCompletionPercentage, ProgressivePasses, FinalThirdPasses, CrossAttempts, " +
                 "HeaderCompletionPercentage, TackleCompletionPercentage, OppositionPassesPerDefensiveAction (PPDA: " +
                 "lower means a harder press), FoulsMade, YellowCards, condition and rating counts...), their share " +
                 "of the ball by third, and every player, on the pitch in position order, then those who went off, " +
                 "then the bench: position code, condition (0-100) and its text, match rating, sharpness, morale, " +
                 "body language, the game's verdict on his match, cards, injury, came on or went off minute, his " +
                 "non-zero numbers (goals, xG, key passes, dribbles, tackles, interceptions, pressures, possession " +
                 "won and lost, aerial duels, distance...), and his average spot with and without the ball " +
                 "(upPitch 0-100 from his own goal, across -100 left to 100 right, from his team's view). Also the " +
                 "user's tactic in the match (name, mentality, effectiveness, subs and stoppages left), the " +
                 "assistant's advice so far with the change each proposes, the game's suggested opposition " +
                 "instructions, the analysts' action zones summary, the latest commentary line, the weather, the " +
                 "pre-match odds, the user's league row as it would stand now, and the round's other scores. The " +
                 "opponent's tactic settings and roles aren't shown by the game. This only reads: the user makes " +
                 "every change in the game. For a quick check of what needs attention, get_match_alerts is much " +
                 "shorter; side and players trim this answer. Fails with a 400 when no match is being played and a " +
                 "503 when the game isn't running.")]
    public static async Task<string> GetLiveMatch(
        IHttpClientFactory httpFactory,
        [Description("Which teams to send: Both (default), Us or Them.")] string side = "Both",
        [Description("Which players: All (default, the bench included), Pitch (only those on the pitch) or None.")]
        string players = "All")
    {
        var http = httpFactory.CreateClient("FootballManagerApi");
        var response = await http.GetAsync(
            $"/api/v1/matches/live?side={Uri.EscapeDataString(side)}&players={Uri.EscapeDataString(players)}");
        return await response.ReadContentOrError();
    }

    [McpServerTool(Name = "get_match_alerts")]
    [Description("What needs the manager's attention in the match the user's team is playing right now, worked out " +
                 "from the live match in their Football Manager 27 save: a short list, most pressing first, each " +
                 "with its evidence: injuries and red cards, players under 60% condition (injury risk) or under 70% " +
                 "(tiring), bookings (ours at risk of a second, theirs to run at), their most dangerous players and " +
                 "which of ours face them (their right is our left), ours struggling (rated under 6.4 after 20') or " +
                 "rattled (body language), a gap in chances (xG), a hard press (PPDA under 10), and the assistant's " +
                 "latest advice; with the minute, score and subs left. Much shorter than get_live_match: call it " +
                 "first, then get_live_match for the detail a decision needs. This only reads. Fails with a 400 when " +
                 "no match is being played.")]
    public static async Task<string> GetMatchAlerts(IHttpClientFactory httpFactory)
    {
        var http = httpFactory.CreateClient("FootballManagerApi");
        var response = await http.GetAsync("/api/v1/matches/live/alerts");
        return await response.ReadContentOrError();
    }
}
