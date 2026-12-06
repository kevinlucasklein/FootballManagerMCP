using System.ComponentModel;
using ModelContextProtocol.Server;

namespace McpServer.Tools;

[McpServerToolType]
public static class JobsTools
{
    [McpServerTool(Name = "get_jobs")]
    [Description("The job market for the user's manager: his profile (his and his club's reputation on the " +
                 "boards' 0-10,000 scale, tactical style, coaching and mental attributes 1-20, career) and every " +
                 "open job with team id, division, league position, reputations and a fit from the reputation " +
                 "gap: Comfortable (0 or less), Realistic (up to 1,000), Stretch (up to 2,500), LongShot, or " +
                 "Unknown. Fit is a rough guide: weigh it with his attributes, record and the club's situation. " +
                 "Most attainable first; also the jobs applied for (appliedJobs). Doesn't apply for anything.")]
    public static async Task<string> GetJobs(
        IHttpClientFactory httpFactory,
        [Description("Only jobs in this nation, by its name in the game, e.g. \"Sweden\" or \"U.S.A.\".")]
        string? nation = null,
        [Description("At most this many jobs (1-200); all by default. A job is about 250 bytes.")]
        int? limit = null)
    {
        var http = httpFactory.CreateClient("FootballManagerApi");

        var query = new List<string>();
        if (!string.IsNullOrWhiteSpace(nation))
        {
            query.Add($"nation={Uri.EscapeDataString(nation)}");
        }

        if (limit is { } max)
        {
            query.Add($"limit={max}");
        }

        var response = await http.GetAsync($"/api/v1/jobs{(query.Count > 0 ? "?" + string.Join('&', query) : string.Empty)}");
        return await response.ReadContentOrError();
    }

    [McpServerTool(Name = "apply_for_job")]
    [Description("Apply for an open job, or declare interest in it, through the team's menu in the game. The dry " +
                 "run returns the game's confirmation question (declaring interest goes public and may upset his " +
                 "club): show it to the user. Fails with a 400 when the team isn't among get_jobs' jobs, he's " +
                 "already applied, or the game doesn't offer the action for it.")]
    public static async Task<string> ApplyForJob(
        IHttpClientFactory httpFactory,
        [Description("The team's id, as get_jobs lists it.")]
        int teamId,
        [Description("Declare interest in the job instead of applying. The game makes it public.")]
        bool declareInterest = false,
        [Description("True sends it: only once the user agrees.")]
        bool apply = false)
    {
        var http = httpFactory.CreateClient("FootballManagerApi");

        var action = declareInterest ? "DeclareInterest" : "Apply";
        var response = await http.PostAsync(
            $"/api/v1/jobs/{teamId}?action={action}&apply={apply.ToString().ToLowerInvariant()}", content: null);
        return await response.ReadContentOrError();
    }
}
