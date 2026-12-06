using System.ComponentModel;
using ModelContextProtocol.Server;

namespace McpServer.Tools;

[McpServerToolType]
public static class TeamsTools
{
    [McpServerTool(Name = "get_team")]
    [Description("A scouting report on any team in the user's competitions, or any club by its search_database " +
                 "id: its record (overall, home, away, xG), its style per match for and against (possession, xG, " +
                 "shots, crosses, passes, PPDA, tackles...), its shapes in and out of possession with how often, " +
                 "regular starters with position and role keys, its squad as the user's scouting knows it, every " +
                 "competitive match with its shapes, and next fixtures. Simulated matches have no numbers. It " +
                 "briefly makes that team the game's current one: don't run it alongside set_tactic.")]
    public static async Task<string> GetTeam(
        IHttpClientFactory httpFactory,
        [Description("The team's name as the game writes it (case, accents and an unambiguous part don't matter) " +
                     "or its FM id. An unknown name returns the closest teams with their ids.")]
        string team)
    {
        var http = httpFactory.CreateClient("FootballManagerApi");

        var response = await http.GetAsync($"/api/v1/teams/{Uri.EscapeDataString(team)}");
        return await response.ReadContentOrError();
    }
}
