using System.ComponentModel;
using System.Net.Http.Json;
using ModelContextProtocol.Server;

namespace McpServer.Tools;

[McpServerToolType]
public static class TacticsTools
{
    [McpServerTool(Name = "get_tactics")]
    [Description("The user's three tactic slots (name, which is active, the game's tactical effectiveness " +
                 "assessment with the assistant's advice, each slot's positions and players) and the active " +
                 "tactic in full: formations, mentality, style, team instructions, and per slot the player, " +
                 "position and role in each phase with his rating there and in the position's other roles. " +
                 "Effectiveness is 0-100. Inactive slots are rated with the current eleven moved in by slot " +
                 "index, so players can look misplaced there.")]
    public static async Task<string> GetTactics(IHttpClientFactory httpFactory)
    {
        var http = httpFactory.CreateClient("FootballManagerApi");

        var response = await http.GetAsync("/api/v1/tactics");
        return await response.ReadContentOrError();
    }

    [McpServerTool(Name = "get_role_fit")]
    [Description("For one position, every role the game offers (in or out of possession) with its key, the " +
                 "attributes it relies on, and the squad's best players in it. With includeYouth, the best of " +
                 "the club's other teams too (isYouth, on the first team's scale). For filling a slot, matching " +
                 "a player to a role or finding where the squad is thin.")]
    public static async Task<string> GetRoleFit(
        IHttpClientFactory httpFactory,
        [Description("FM's position code: GK, SW, DR, DL, DC, WBR, WBL, DM, MR, ML, MC, AMR, AML, AMC or ST. For a " +
                     "central slot like DCL or MCR, use the code without the side (DC, MC).")]
        string position,
        [Description("True for the in-possession roles, false for the out-of-possession ones.")]
        bool inPossession = true,
        [Description("How many players to list per role, best first (1-40); with includeYouth, as many of the youth " +
                     "team's again.")]
        int top = 5,
        [Description("Also list the best per role of the club's other teams (youth and reserve), on the first team's scale.")]
        bool includeYouth = false)
    {
        var http = httpFactory.CreateClient("FootballManagerApi");

        var query = $"position={Uri.EscapeDataString(position)}" +
                    $"&inPossession={inPossession.ToString().ToLowerInvariant()}" +
                    $"&top={top}" +
                    $"&includeYouth={includeYouth.ToString().ToLowerInvariant()}";

        var response = await http.GetAsync($"/api/v1/tactics/role-fit?{query}");
        return await response.ReadContentOrError();
    }

    [McpServerTool(Name = "get_call_ups")]
    [Description("Youth and reserve players worth calling up: for each slot of the active tactic, players of the " +
                 "club's other teams rated level with or above the starter, or the best first-teamer outside the " +
                 "eleven (the cover), each listed once at his best slot with a verdict and who he's measured " +
                 "against. An empty list means nobody is ready. Calling up is the user's to do in the game.")]
    public static async Task<string> GetCallUps(
        IHttpClientFactory httpFactory,
        [Description("True (default) to compare in the in-possession roles, false for the out-of-possession ones.")]
        bool inPossession = true)
    {
        var http = httpFactory.CreateClient("FootballManagerApi");
        var response = await http.GetAsync($"/api/v1/tactics/call-ups?inPossession={inPossession.ToString().ToLowerInvariant()}");
        return await response.ReadContentOrError();
    }

    [McpServerTool(Name = "get_tactic_options")]
    [Description("Everything a tactic can be set to: styles, mentalities, formations per phase, team " +
                 "instructions with their options and current choice, player instruction groups, role keys; each " +
                 "as a key (what set_tactic takes) with the game's label. Formation keys don't always match the " +
                 "shape: go by the label (343DMWide is 5-2-3). Fails with a 503 until the tactics screen has " +
                 "been opened once in the game session.")]
    public static async Task<string> GetTacticOptions(IHttpClientFactory httpFactory)
    {
        var http = httpFactory.CreateClient("FootballManagerApi");

        var response = await http.GetAsync("/api/v1/tactics/options");
        return await response.ReadContentOrError();
    }

    [McpServerTool(Name = "set_tactic")]
    [Description("Create or change a tactic in one of the user's three slots, by key (get_tactic_options, " +
                 "get_role_fit, get_tactics, get_squad); anything left out stays. Applied in order: slot, style, " +
                 "mentality, team instructions, formations, lineup, bench; the first failed step stops the rest " +
                 "(each step reports Done, Failed or Skipped). Tell the user: writing a slot makes it the active " +
                 "tactic; a new style resets mentality and team instructions to its own (those given are set " +
                 "after); a formation change moves players and resets roles, so give the lineup in the same " +
                 "call; the starting eleven is shared by all slots. A dry run can't see an inactive slot's " +
                 "settings, nor positions after a formation change: those steps are planned at apply time.")]
    public static async Task<string> SetTactic(
        IHttpClientFactory httpFactory,
        [Description("The slot to write, 1 to 3. Use slot 2 unless the user asked for another; if slot 2 holds no " +
                     "tactic or the user keeps one of their own there, ask the user which slot to use.")]
        int slot,
        [Description("Tactical style key, e.g. BlankSlate or Gegenpress.")]
        string? style = null,
        [Description("Mentality key: VeryDefensive, Defensive, Cautious, Balanced, Positive, Attacking or VeryAttacking.")]
        string? mentality = null,
        [Description("Team instruction key to option key, e.g. {\"Tempo\": \"HigherTempo\", \"LineOfEngagement\": " +
                     "\"LineOfEngagementHigh\"}. Instructions not given keep their option.")]
        Dictionary<string, string>? teamInstructions = null,
        [Description("Formation keys for each phase, e.g. 433DMWide in possession and 4141DM out of it.")]
        PhaseValues? formation = null,
        [Description("Starting-eleven players to place. To change who plays, list all eleven, each with a " +
                     "position for both phases; otherwise only those to change. Exactly one goalkeeper, in GK. " +
                     "First-team players only.")]
        List<LineupEntry>? lineup = null,
        [Description("Substitutes by FM id in bench order from the first place (not starters or trialists); " +
                     "places after the last one keep whoever holds them. Left out, the bench stays as it is: " +
                     "always set it when setting up a match.")]
        List<int>? bench = null,
        [Description("True writes to the game: only once the user agrees to the plan.")]
        bool apply = false)
    {
        var http = httpFactory.CreateClient("FootballManagerApi");

        var response = await http.PostAsJsonAsync(
            $"/api/v1/tactics?apply={apply.ToString().ToLowerInvariant()}",
            new { slot, style, mentality, teamInstructions, formation, lineup, bench });

        return await response.ReadContentOrError();
    }
}
