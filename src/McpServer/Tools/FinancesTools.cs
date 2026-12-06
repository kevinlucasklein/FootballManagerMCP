using System.ComponentModel;
using ModelContextProtocol.Server;

namespace McpServer.Tools;

[McpServerToolType]
public static class FinancesTools
{
    [McpServerTool(Name = "get_finances")]
    [Description("Get the finances of the user's club from their running Football Manager 27 save, read live from the " +
                 "game. Every amount is in the user's display currency (currency gives its symbol). The club's " +
                 "financial status as the game rates it (e.g. Okay, Insecure), its bank balance (negative when " +
                 "overdrawn), this and next season's transfer budget, and the payroll per year: budget, current " +
                 "total, committed, remaining, next season's budget, share used, and basic wages by squad " +
                 "status, over the same period as the game writes wages in (players, average, highest, and the most " +
                 "the game advises paying). Also the board's balance " +
                 "forecast for the end of this season and the next two, the balance month by month, income and " +
                 "expenditure this season and last by line (gate receipts, sponsorship, grants, salaries...; amount " +
                 "as the game writes it and the exact value), and debts and loans. Month by month: this month so far " +
                 "and last month, each with income, expenditure, net and their lines; the history of income, " +
                 "expenditure, player salaries (not staff or bonuses) and net for each month the game keeps (about " +
                 "15, oldest first); and the " +
                 "board's forecast of turnover, expenditure, wage costs and profit or loss for this season and the " +
                 "next two. Also the match and season ticket prices and the sponsorship deals (per season, whole " +
                 "value, duration, end). This only reads. Fails with a 400 " +
                 "when the manager has no club and a 503 when the game isn't running.")]
    public static async Task<string> GetFinances(IHttpClientFactory httpFactory)
    {
        var http = httpFactory.CreateClient("FootballManagerApi");
        var response = await http.GetAsync("/api/v1/finances");
        return await response.ReadContentOrError();
    }
}
