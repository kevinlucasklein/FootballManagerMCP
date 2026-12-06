using System.ComponentModel;
using ModelContextProtocol.Server;

namespace McpServer.Tools;

[McpServerToolType]
public static class SquadTools
{
    [McpServerTool(Name = "get_squad")]
    [Description("Get the user's first-team squad from their running Football Manager 27 save, read live from the game. " +
                 "For each player: FM id, name, age, positions, best role, personality, morale, condition (%, absent " +
                 "while injured), match sharpness (%), injury status, average rating this season, and the statuses the " +
                 "game shows for them (its status icons), each with the game's English key, label and details: " +
                 "injuries and fitness tests, TransferListed, PlayerWaitingOnPromiseForHappiness (with the promise), " +
                 "Wanted (the clubs watching them), AvailableForReserveTeam, reactions to press conferences and team " +
                 "talks, needing a rest, language courses, and so on. Players on trial at the club are in the squad " +
                 "too, with trialUntil, the day their trial ends (end_trials lets them go). Optionally each " +
                 "player's visible attributes (1-20), grouped as technical, mental, physical and goalkeeping; a range " +
                 "like '11-14' means scouting is incomplete. Text values (positions, roles, morale, personality) are in " +
                 "the game's display language. Fails with a 503 when the game isn't running or no save is loaded.")]
    public static async Task<string> GetSquad(
        IHttpClientFactory httpFactory,
        [Description("Include every player's visible attributes. A much larger answer (around 20 KB for a full squad), " +
                     "so only ask for it when attributes matter, e.g. picking a lineup or judging a player.")]
        bool includeAttributes = false,
        [Description("Include hidden data: personality attributes (professionalism, ambition, loyalty, pressure, " +
                     "temperament, ...) and current/potential ability. FM keeps these hidden on purpose and seeing them " +
                     "changes how the game is played, so you MUST ask the user and get their explicit agreement before " +
                     "setting this to true. Without FM's In-Game Editor the game masks them: they come back null and " +
                     "hiddenDataMasked is true.")]
        bool includeHidden = false,
        [Description("Include each player's numbers this season, all competitive matches together: appearances, " +
                     "minutes, goals, assists, xG, non-penalty xG, xG overperformance (goals minus xG; below zero means " +
                     "finishing below the chances' worth), xG per shot (chance quality), xA, shots per 90, shots on " +
                     "target, key passes, chances created and pass completion.")]
        bool includeStats = false,
        [Description("Include each player's contract: the kind (non-contract, amateur, part-time, full-time), its " +
                     "term and end date, his wage as the game writes it (with its period, e.g. \"$3.5K p/a\"; none " +
                     "for players not paid), the squad status it agrees (Star Player, Regular Starter, Squad Player, " +
                     "Fringe Player, Breakthrough Prospect...), how happy he is with his playing time, his value and " +
                     "transfer status. For judging value for money, set beside get_finances' advised wages by status.")]
        bool includeContracts = false)
    {
        var http = httpFactory.CreateClient("FootballManagerApi");

        var query = $"includeAttributes={includeAttributes.ToString().ToLowerInvariant()}" +
                    $"&includeHidden={includeHidden.ToString().ToLowerInvariant()}" +
                    $"&includeStats={includeStats.ToString().ToLowerInvariant()}" +
                    $"&includeContracts={includeContracts.ToString().ToLowerInvariant()}";

        var response = await http.GetAsync($"/api/v1/squad?{query}");
        return await response.ReadContentOrError();
    }

    [McpServerTool(Name = "get_youth_squad")]
    [Description("Get the user's club's other teams from their running Football Manager 27 save, read live from the " +
                 "game: every youth team (U21s, U19s, U18s...) and any reserve or B team, all of them by default " +
                 "(teams lists those read). As get_squad gives the first team: for each player his team, FM id, name, " +
                 "age, positions, best role, personality, morale, condition, sharpness, injury status, average rating " +
                 "and statuses (a youth contract shows as such), and on request attributes, season numbers and " +
                 "contracts (youth contracts, their wage and end date, the squad status, e.g. Youngster or Future " +
                 "Prospect). To judge who is ready to call up, set them beside the first team with get_role_fit and " +
                 "includeYouth: those teams' players are rated on the first team's scale there. This only reads; moving " +
                 "a player between teams stays with the user in the game. Fails with a 400 when the club has no youth " +
                 "team and a 503 when the game isn't running.")]
    public static async Task<string> GetYouthSquad(
        IHttpClientFactory httpFactory,
        [Description("Include every player's visible attributes (1-20), grouped as technical, mental, physical and " +
                     "goalkeeping.")]
        bool includeAttributes = false,
        [Description("Include hidden data (personality attributes, current and potential ability). FM keeps these " +
                     "hidden on purpose: you MUST ask the user and get their explicit agreement before setting this " +
                     "to true. Without FM's In-Game Editor they come back null and hiddenDataMasked is true.")]
        bool includeHidden = false,
        [Description("Include each player's numbers this season for the club's competitive matches.")]
        bool includeStats = false,
        [Description("Include each player's contract: kind, end date, wage with its period, squad status, value.")]
        bool includeContracts = false,
        [Description("Only the teams whose name contains this, e.g. \"U21\" or \"U18\". Leave out for all of them.")]
        string? youthTeam = null)
    {
        var http = httpFactory.CreateClient("FootballManagerApi");

        var query = $"team=Youth" +
                    $"&includeAttributes={includeAttributes.ToString().ToLowerInvariant()}" +
                    $"&includeHidden={includeHidden.ToString().ToLowerInvariant()}" +
                    $"&includeStats={includeStats.ToString().ToLowerInvariant()}" +
                    $"&includeContracts={includeContracts.ToString().ToLowerInvariant()}" +
                    (string.IsNullOrWhiteSpace(youthTeam) ? "" : $"&youthTeam={Uri.EscapeDataString(youthTeam)}");

        var response = await http.GetAsync($"/api/v1/squad?{query}");
        return await response.ReadContentOrError();
    }
}
