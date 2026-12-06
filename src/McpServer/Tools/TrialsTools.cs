using System.ComponentModel;
using System.Net.Http.Json;
using ModelContextProtocol.Server;

namespace McpServer.Tools;

[McpServerToolType]
public static class TrialsTools
{
    [McpServerTool(Name = "offer_trials")]
    [Description("Offer players a 1-4 week trial through each player's menu in the game, up to 50 per call, by " +
                 "FM id from get_scouted_players (any source; list the player search's results there first) or " +
                 "search_database. Free agents often accept at once and join the squad (trialUntil in " +
                 "get_squad); a player under contract needs his club's yes. The game also shortlists them. " +
                 "Players it won't offer a trial or warns against are skipped with the reason; unknown ids come " +
                 "back as notFound. Show the user the dry run's count, and apply with expectedPlayers set to it " +
                 "(nothing is sent if the plan changed). It stops at the first refusal, keeping those sent. " +
                 "About a second per player.")]
    public static async Task<string> OfferTrials(
        IHttpClientFactory httpFactory,
        [Description("The players' FM ids (at most 50).")]
        List<int> playerIds,
        [Description("How long each trial lasts: 1, 2, 3 or 4 weeks.")]
        int weeks,
        [Description("True sends the offers: only once the user agrees.")]
        bool apply = false,
        [Description("Needed with apply=true: the number of players the dry run listed (its count), as the user agreed to it.")]
        int? expectedPlayers = null)
    {
        var http = httpFactory.CreateClient("FootballManagerApi");

        var response = await http.PostAsJsonAsync(
            $"/api/v1/trials?apply={apply.ToString().ToLowerInvariant()}",
            new { playerIds, weeks, expectedPlayers });

        return await response.ReadContentOrError();
    }

    [McpServerTool(Name = "end_trials")]
    [Description("Let players go from a trial (End trial), or withdraw a trial offer not yet answered, through " +
                 "each player's menu, up to 50 by FM id (trialists from get_squad's trialUntil, or offers from " +
                 "offer_trials). Judge trialists with the user first (get_squad includeAttributes, " +
                 "get_role_fit). Check the dry run's menu entry is the trial's: the game words a transfer " +
                 "offer's withdrawal the same. Apply with expectedPlayers set to the dry run's count. A player " +
                 "whose trial is ending stays listed until the game's next day. It stops at the first refusal.")]
    public static async Task<string> EndTrials(
        IHttpClientFactory httpFactory,
        [Description("The players' FM ids (at most 50).")]
        List<int> playerIds,
        [Description("True lets them go: only once the user agrees.")]
        bool apply = false,
        [Description("Needed with apply=true: the number of players the dry run listed (its count), as the user agreed to it.")]
        int? expectedPlayers = null)
    {
        var http = httpFactory.CreateClient("FootballManagerApi");

        var response = await http.PostAsJsonAsync(
            $"/api/v1/trials/end?apply={apply.ToString().ToLowerInvariant()}",
            new { playerIds, expectedPlayers });

        return await response.ReadContentOrError();
    }
}
