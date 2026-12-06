using System.ComponentModel;
using ModelContextProtocol.Server;

namespace McpServer.Tools;

[McpServerToolType]
public static class DatabaseTools
{
    [McpServerTool(Name = "search_database")]
    [Description("Search the whole FM database with the game's search box: players, staff, clubs, national " +
                 "teams, nations and competitions anywhere. Results closest first, each with its kind, FM id, " +
                 "name and details (age, nationality, club with its id, league, positions, job...), and the " +
                 "total found. The search is fuzzy ('Ferry' also finds 'Harry Winks'): check the names. " +
                 "Unlicensed clubs go by a short code (Corinthians is 'COR'). The ids work in get_team (a club's " +
                 "id, or a person's clubId), scout_player and shortlist_player.")]
    public static async Task<string> SearchDatabase(
        IHttpClientFactory httpFactory,
        [Description("A name or part of one: 'Memphis Depay', 'Valenciennes'. Accents and case don't matter.")]
        string query,
        [Description("Only these kinds: Player, Staff, Club, NationalTeam, Nation, Competition, Other. All kinds when " +
                     "left out. Only the first 200 results are looked through for them.")]
        List<string>? kinds = null,
        [Description("At most this many results (1-50), 10 by default. A result is about 200 bytes.")]
        int? limit = null)
    {
        var http = httpFactory.CreateClient("FootballManagerApi");

        var parameters = new List<string> { $"query={Uri.EscapeDataString(query)}" };
        parameters.AddRange((kinds ?? []).Select(kind => $"kinds={Uri.EscapeDataString(kind)}"));

        if (limit is { } max)
        {
            parameters.Add($"limit={max}");
        }

        var response = await http.GetAsync($"/api/v1/database/search?{string.Join('&', parameters)}");
        return await response.ReadContentOrError();
    }
}
