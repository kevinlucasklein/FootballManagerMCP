using System.ComponentModel;
using System.Net.Http.Json;
using ModelContextProtocol.Server;

namespace McpServer.Tools;

[McpServerToolType]
public static class StaffTools
{
    [McpServerTool(Name = "get_staff")]
    [Description("Get the backroom staff of the user's club from their running Football Manager 27 save, read live " +
                 "from the game. Its departments (coaching, medical, recruitment): how many staff each has against " +
                 "what the board allows, the roles with how many are filled, the vacancies, and the board's view of " +
                 "each as the game words it (e.g. it wants a Head Physio). Then every member of staff, the user's " +
                 "manager included (isUser): FM id, name, age, job, personality, contract (kind, term, end date, wage " +
                 "as the game writes it with its period, e.g. \"$7.25K p/a\") and attributes 1 to 20 grouped as " +
                 "Coaching (Attacking, Defending, Fitness, Goalkeeping, Possession, SetPieces, Tactical, Technical, " +
                 "WorkingWithYoungsters), Mental (Adaptability, Authority, Determination, Motivating, " +
                 "PeopleManagement), Medical (Physiotherapy, SportsScience) and Knowledge (JudgingPlayerAbility, " +
                 "JudgingPlayerPotential, JudgingStaffAbility, TacticalKnowledge, AnalysingData, Negotiating). For " +
                 "judging staff value for money and gaps, beside get_finances (staff salaries). This only reads. " +
                 "Fails with a 400 when the manager has no club and a 503 when the game isn't running.")]
    public static async Task<string> GetStaff(IHttpClientFactory httpFactory)
    {
        var http = httpFactory.CreateClient("FootballManagerApi");
        var response = await http.GetAsync("/api/v1/staff");
        return await response.ReadContentOrError();
    }

    [McpServerTool(Name = "run_staff_search")]
    [Description("Run the game's staff search (its Staff Search screen, over every member of staff in the database) " +
                 "with these filters, in the user's running game: the job, out of work only, and a minimum " +
                 "reputation. It replaces those three rules on the user's staff search screen; whatever isn't given " +
                 "is switched off (conditions added by hand in the game's filter editor stay, and are reported). By " +
                 "default a dry run: it returns what the search holds now (before) and the plan, changing nothing. " +
                 "Tell the user what their search held, and only call again with apply=true once they have agreed; " +
                 "the answer then has the search as the game holds it and total, how many people it found. Read them " +
                 "with get_staff_candidates. The game builds its staff search once the user has opened that screen; " +
                 "until then this fails and says so. It only searches: approaching and hiring stay with the user in " +
                 "the game.")]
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
        [Description("False (the default) only plans. True runs the search, replacing the user's filters: only once " +
                     "the user has agreed.")]
        bool apply = false)
    {
        var http = httpFactory.CreateClient("FootballManagerApi");

        var response = await http.PutAsJsonAsync(
            $"/api/v1/staff/search?apply={apply.ToString().ToLowerInvariant()}",
            new { role, outOfWorkOnly, minReputation });

        return await response.ReadContentOrError();
    }

    [McpServerTool(Name = "get_staff_candidates")]
    [Description("Get the people the game's staff search found (as run_staff_search or the user set it), best for " +
                 "the job first, beside the user's own staff in that job. The search's filters; total, how many it " +
                 "found (up to 400 are read and ranked); keyAttributes, what the job is judged on (e.g. Physiotherapy " +
                 "and SportsScience for a physio, Goalkeeping for a goalkeeping coach, JudgingPlayerAbility and " +
                 "JudgingPlayerPotential for a scout); current, the club's staff in the job (a head physio counts as " +
                 "a physio, a youth team's coach doesn't), with wage, key attributes and keyScore, their average; " +
                 "and each candidate: FM id, name, age, job, club (none when out of work), isOutOfWork, reputation " +
                 "(the game's figure: higher is better known, and dearer), key attributes 1 to 20, keyScore and " +
                 "betterThanCurrent (above the best the club has in the job; true when it's vacant). The game " +
                 "doesn't show what someone out of work would ask to be paid, so the answer gives the price to judge " +
                 "it by: wageToBeat, what the club's best in the job is paid, and each candidate's advice: better " +
                 "(worth hiring for up to that wage), about as good (worth it only for less, as a saving), or filling " +
                 "a vacant job. Pass the advice on: the user sees the actual ask when they offer a contract. This " +
                 "only reads. Fails and says so when the user hasn't opened the game's staff search yet.")]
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
