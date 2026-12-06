using System.ComponentModel;
using System.Net.Http.Json;
using ModelContextProtocol.Server;

namespace McpServer.Tools;

[McpServerToolType]
public static class StaffTools
{
    [McpServerTool(Name = "get_staff")]
    [Description("The club's backroom staff: each department's numbers against what the board allows, roles " +
                 "filled, vacancies and the board's view; then every member (the user's manager too, isUser) " +
                 "with FM id, age, job, personality, contract and attributes 1-20 (coaching, mental, medical, " +
                 "knowledge). Fails with a 400 when the manager has no club.")]
    public static async Task<string> GetStaff(IHttpClientFactory httpFactory)
    {
        var http = httpFactory.CreateClient("FootballManagerApi");
        var response = await http.GetAsync("/api/v1/staff");
        return await response.ReadContentOrError();
    }

    [McpServerTool(Name = "run_staff_search")]
    [Description("Set and run the game's staff search (every member of staff in the database) by job, out of " +
                 "work only and minimum reputation. It replaces those three rules on the user's Staff Search " +
                 "screen (conditions added in its filter editor stay, and are reported). The dry run returns " +
                 "what the search holds now and the plan: tell the user what it held. Read the results with " +
                 "get_staff_candidates. Fails until the user has opened the Staff Search screen once. " +
                 "Approaching and hiring stay with the user.")]
    public static async Task<string> RunStaffSearch(
        IHttpClientFactory httpFactory,
        [Description("The job: HeadCoach, AssistantCoach, HeadOfYouthDevelopment, Coach, GoalkeepingCoach, " +
                     "SetPieceCoach, FitnessCoach, HeadPerformanceAnalyst, PerformanceAnalyst, GeneralManager, " +
                     "TechnicalDirector, Scout (also for a chief scout), RecruitmentAnalyst, LoanManager, Physio (also " +
                     "for a head physio) or SportsScientist. Leave out for any job.")]
        string? role = null,
        [Description("Only people out of work, who can start at once without compensation to a club.")]
        bool outOfWorkOnly = false,
        [Description("The lowest reputation: Minimal, Nominal, Decent, Okay, FairlyGood, Good, VeryGood, Superb or " +
                     "Exceptional. A higher reputation usually means a higher wage; at a small club few people out of " +
                     "work are above Nominal.")]
        string? minReputation = null,
        [Description("True runs the search, replacing the user's filters: only once they agree.")]
        bool apply = false)
    {
        var http = httpFactory.CreateClient("FootballManagerApi");

        var response = await http.PutAsJsonAsync(
            $"/api/v1/staff/search?apply={apply.ToString().ToLowerInvariant()}",
            new { role, outOfWorkOnly, minReputation });

        return await response.ReadContentOrError();
    }

    [McpServerTool(Name = "get_staff_candidates")]
    [Description("The people the game's staff search found, best for the job first, beside the club's own staff " +
                 "in it: the job's key attributes, each candidate's keyScore, betterThanCurrent and advice " +
                 "against wageToBeat (what the club's best in the job is paid; the game doesn't show what " +
                 "someone out of work would ask). Pass the advice on. Fails until the user has opened the Staff " +
                 "Search screen.")]
    public static async Task<string> GetStaffCandidates(
        IHttpClientFactory httpFactory,
        [Description("How many to return, 1 to 100 (25 by default), the best first.")]
        int limit = 25,
        [Description("Each candidate's attributes too, all of them by group, not only those that matter for the job.")]
        bool includeAttributes = false)
    {
        var http = httpFactory.CreateClient("FootballManagerApi");
        var response = await http.GetAsync(
            $"/api/v1/staff/search?limit={limit}&includeAttributes={includeAttributes.ToString().ToLowerInvariant()}");
        return await response.ReadContentOrError();
    }
}
