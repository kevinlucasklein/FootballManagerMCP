using System.ComponentModel;
using ModelContextProtocol.Server;

namespace McpServer.Tools;

[McpServerToolType]
public static class SquadTools
{
    [McpServerTool(Name = "get_squad")]
    [Description("The user's first-team squad: per player FM id, age, positions, best role, personality, morale, " +
                 "condition, sharpness, injury, average rating and the game's status icons (TransferListed, " +
                 "Wanted, promises, needing a rest...). Trialists are included with trialUntil (end_trials lets " +
                 "them go). Attributes, season numbers and contracts on request.")]
    public static async Task<string> GetSquad(
        IHttpClientFactory httpFactory,
        [Description("Each player's visible attributes (1-20; a range means scouting is incomplete). About 20 KB " +
                     "for a full squad: only when attributes matter.")]
        bool includeAttributes = false,
        [Description("Hidden data (personality attributes, current/potential ability). FM hides these on " +
                     "purpose: you MUST get the user's explicit agreement before setting this. Without FM's " +
                     "In-Game Editor they come back null with hiddenDataMasked.")]
        bool includeHidden = false,
        [Description("This season's numbers, all competitions: appearances, minutes, goals, assists, xG and its " +
                     "over/underperformance, xG per shot, xA, shots, key passes, chances created, pass " +
                     "completion.")]
        bool includeStats = false,
        [Description("Each contract: kind, end date, wage with its period, squad status, happiness with playing " +
                     "time, value, transfer status. Compare with get_finances' advised wages by status.")]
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
    [Description("The club's youth teams (U21s, U19s...) and any reserve or B team, all by default, as get_squad " +
                 "gives the first team, each player with his team. To judge who's ready, use get_call_ups, or " +
                 "get_role_fit with includeYouth (rated on the first team's scale). Moving players between teams " +
                 "is the user's to do. Fails with a 400 when the club has no youth team.")]
    public static async Task<string> GetYouthSquad(
        IHttpClientFactory httpFactory,
        [Description("Each player's visible attributes (1-20).")]
        bool includeAttributes = false,
        [Description("Hidden data (personality attributes, current/potential ability). FM hides these on " +
                     "purpose: you MUST get the user's explicit agreement before setting this. Without FM's " +
                     "In-Game Editor they come back null with hiddenDataMasked.")]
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
