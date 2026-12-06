using System.ComponentModel;
using ModelContextProtocol.Server;

namespace McpServer.Tools;

[McpServerToolType]
public static class FinancesTools
{
    [McpServerTool(Name = "get_finances")]
    [Description("The club's finances in the user's display currency: financial status, balance, transfer " +
                 "budgets, payroll (budget, used, remaining, wages by squad status with the most the game " +
                 "advises), and by section: income and spending by line this season and last, this and last " +
                 "month, the monthly history (about 15 months), the board's forecasts, ticket prices, " +
                 "sponsorships and debts. For profitability get_profitability is shorter. Fails with a 400 when " +
                 "the manager has no club.")]
    public static async Task<string> GetFinances(
        IHttpClientFactory httpFactory,
        [Description("The parts to send besides the summary (status, balance, budgets, payroll), comma-separated: " +
                     "Seasons (income and spending by line, this season and last), Months (this and last month by " +
                     "line, the monthly history), Forecasts (balance forecast and history, the board's season " +
                     "forecasts), Deals (ticket prices, sponsorships, debts), or All (default).")]
        string sections = "All")
    {
        var http = httpFactory.CreateClient("FootballManagerApi");
        var response = await http.GetAsync($"/api/v1/finances?sections={Uri.EscapeDataString(sections)}");
        return await response.ReadContentOrError();
    }

    [McpServerTool(Name = "get_profitability")]
    [Description("Whether the club pays its way, from its monthly figures: the last 12 and 3 whole months' net, " +
                 "the monthly gap to break even, this month so far, the worst and best months, last month's " +
                 "spending by line split into the user's levers (wages, staff, scouting, youth...) and fixed " +
                 "costs, the board's forecast checked against the record, the wage budget left, and caveats. Use " +
                 "it before get_finances for 'how do I make the club profitable?'.")]
    public static async Task<string> GetProfitability(IHttpClientFactory httpFactory)
    {
        var http = httpFactory.CreateClient("FootballManagerApi");
        var response = await http.GetAsync("/api/v1/finances/profitability");
        return await response.ReadContentOrError();
    }
}
