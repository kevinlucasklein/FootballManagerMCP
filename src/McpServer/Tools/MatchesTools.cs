using System.ComponentModel;
using ModelContextProtocol.Server;

namespace McpServer.Tools;

[McpServerToolType]
public static class MatchesTools
{
    [McpServerTool(Name = "get_matches")]
    [Description("The user's season so far: the competitive record (overall, home, away, with xG), every match " +
                 "played (date, competition, venue, opponent and their league position, result, xG, possession, " +
                 "shots, the user's in-possession shape, which tells the tactic used) and the next fixtures. " +
                 "get_match gives one game in depth.")]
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
    [Description("One of the user's matches in depth: both teams' numbers, goals (own goals count for the side " +
                 "they were scored for), red cards, any shoot-out, player of the match, the user's " +
                 "substitutions, the user's players (rating, minutes, cards, position and role keys in both " +
                 "phases, their numbers), and for the last five matches the game's post-match analysis. The game " +
                 "records no tactical changes made during a match: lineupRearranged only says starters moved " +
                 "slots, positions are those players started in and a substitute takes his replaced player's; so " +
                 "ask the user what they changed before judging a tactic. Substitutions are paired by minute and " +
                 "marked 'uncertain' when that can't tell them apart. An upcoming match returns just its " +
                 "summary.")]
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
    [Description("The match the user's team is playing now, as a manager on the touchline sees it (best with the " +
                 "match paused): period, clock, score; both teams (us, them) with their shape, team stats by the " +
                 "game's names (OppositionPassesPerDefensiveAction is PPDA: lower is a harder press), share of " +
                 "the ball by third, and every player (on the pitch in position order, then those off, then the " +
                 "bench) with condition, rating, sharpness, morale, body language, the game's verdict, cards, " +
                 "his non-zero stats and his average spot with and without the ball (upPitch 0-100 from his own " +
                 "goal, across -100 left to 100 right, from his team's view). Also the user's tactic and subs " +
                 "left, the assistant's advice, suggested opposition instructions, action zones, the latest " +
                 "commentary, weather, odds, the live league row and the other scores. The game doesn't show the " +
                 "opponent's tactic settings. Call get_match_alerts first; side and players trim this answer. " +
                 "Fails with a 400 when no match is being played.")]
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
    [Description("What needs the manager's attention in the match being played now, most pressing first with its " +
                 "evidence: injuries, red cards, tired players (under 70% condition; under 60% risks injury), " +
                 "bookings, their most dangerous players and which of ours face them, ours struggling or " +
                 "rattled, a gap in chances (xG), a hard press, the assistant's latest advice; with the minute, " +
                 "score and subs left. Much shorter than get_live_match: call it first. Fails with a 400 when no " +
                 "match is being played.")]
    public static async Task<string> GetMatchAlerts(IHttpClientFactory httpFactory)
    {
        var http = httpFactory.CreateClient("FootballManagerApi");
        var response = await http.GetAsync("/api/v1/matches/live/alerts");
        return await response.ReadContentOrError();
    }
}
