using System.ComponentModel;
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
}
