using System.ComponentModel;
using System.Net.Http.Json;
using ModelContextProtocol.Server;

namespace McpServer.Tools;

[McpServerToolType]
public static class TrainingTools
{
    [McpServerTool(Name = "get_training")]
    [Description("The team's training: the schedule followed, this and next week's sessions by day and slot " +
                 "(session id, category, canEdit, match days), the sessions each category offers, the focus and " +
                 "intensity options, and each player's training position and role, focus, intensity, rating and " +
                 "workload (focusLocked or intensityLocked when staff set them). The ids are what set_training " +
                 "takes.")]
    public static async Task<string> GetTraining(IHttpClientFactory httpFactory)
    {
        var http = httpFactory.CreateClient("FootballManagerApi");
        var response = await http.GetAsync("/api/v1/training");
        return await response.ReadContentOrError();
    }

    [McpServerTool(Name = "set_training")]
    [Description("Change players' additional focus and intensity (or rest) and sessions of this or next week, by " +
                 "ids from get_training, each checked against what the game offers. The dry run lists each " +
                 "change from and to. Applying sends them one by one and reads each back; the first one the game " +
                 "doesn't take stops the rest. Training positions, roles and match preparation can't be set yet.")]
    public static async Task<string> SetTraining(
        IHttpClientFactory httpFactory,
        [Description("Players whose own training changes (at most 50).")]
        List<PlayerTrainingArgument>? players = null,
        [Description("Sessions to replace.")]
        List<TrainingSessionArgument>? sessions = null,
        [Description("True makes the changes: only once the user agrees.")]
        bool apply = false)
    {
        var http = httpFactory.CreateClient("FootballManagerApi");

        var response = await http.PostAsJsonAsync(
            $"/api/v1/training?apply={apply.ToString().ToLowerInvariant()}",
            new { players, sessions });

        return await response.ReadContentOrError();
    }
}
