using System.ComponentModel;
using ModelContextProtocol.Server;

namespace McpServer.Tools;

[McpServerToolType]
public static class JobsTools
{
    [McpServerTool(Name = "get_jobs")]
    [Description("Get the job market for the user's manager from their running Football Manager 27 save, read live " +
                 "from the game, to judge which jobs he could get and which would suit him. The manager: name, age, " +
                 "current job, club and division (none if unemployed), his reputation and his club's (both 0 to " +
                 "10,000, the scale boards compare), the tactical style the game says he leans to, his personality and " +
                 "languages, his coaching attributes (Attacking, Defending, Fitness, Goalkeeping, Possession, " +
                 "SetPieces, Tactical, Technical, WorkingWithYoungsters) and mental attributes (Adaptability, " +
                 "Authority, Determination, Motivating, PeopleManagement), each 1 to 20 (his profile shows 1 to 3 as " +
                 "Unsuited, 4 as Reasonable; the higher bands go Competent, Average, Good, Very Good, Outstanding, " +
                 "Elite), and his career, newest first (season, team, division, " +
                 "league finish, trophies, awards). Then every job the game lists as available (club or national " +
                 "team): team id, team, division, nation, current league position, club and division reputation, " +
                 "reputationGap (the club's reputation less his) and fit: Comfortable (gap at most 0), Realistic " +
                 "(up to 1,000 above him), Stretch (up to 2,500), LongShot (more), or Unknown (a national team, or " +
                 "no reputation). Fit is a rough guide from reputation alone; weigh it with his attributes, his " +
                 "record and the club's situation (a team low in its table needs rescuing, a high one has " +
                 "expectations). Listed the most attainable first. Also the jobs he has applied " +
                 "for and is waiting to hear about (appliedJobs), which the game no longer lists as open. This only reads: it doesn't apply for anything. " +
                 "Fails with a 503 when the game isn't running or no save is loaded.")]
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
    [Description("Apply for an open job in the user's running Football Manager 27 save, or declare interest in it, " +
                 "through the team's menu in the game, as the user would. A dry run unless apply is true: it checks " +
                 "the game offers it for that team and returns the game's own confirmation question (for declaring " +
                 "interest, the game warns that the media will hear of it and the user's current club may not be " +
                 "happy). Show the user that question and only apply once they've agreed to this job and action. " +
                 "On apply, returns how many jobs he'd applied for before and after: an application raises it by " +
                 "one. Fails with a 400 when the team isn't among the available jobs (take the teamId from " +
                 "get_jobs), he has already applied for it, or the game doesn't offer the action for it (a few " +
                 "clubs only take declarations of interest), and with a 503 " +
                 "when the game isn't running.")]
    public static async Task<string> ApplyForJob(
        IHttpClientFactory httpFactory,
        [Description("The team's id, as get_jobs lists it.")]
        int teamId,
        [Description("Declare interest in the job instead of applying. The game makes it public.")]
        bool declareInterest = false,
        [Description("Send it to the game. Leave false for the dry run, and only set it after the user agrees.")]
        bool apply = false)
    {
        var http = httpFactory.CreateClient("FootballManagerApi");

        var action = declareInterest ? "DeclareInterest" : "Apply";
        var response = await http.PostAsync(
            $"/api/v1/jobs/{teamId}?action={action}&apply={apply.ToString().ToLowerInvariant()}", content: null);
        return await response.ReadContentOrError();
    }
}
