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
                 "value, duration, end). sections trims the answer to the parts needed; for profitability " +
                 "get_profitability is shorter. This only reads. Fails with a 400 " +
                 "when the manager has no club and a 503 when the game isn't running.")]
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
    [Description("Work out whether the user's club pays its way, from its monthly figures in their running Football " +
                 "Manager 27 save, in their display currency. Returns the last 12 and last 3 whole months (income, " +
                 "spending, net, average month), the monthly gap to break even (0 when the club makes money), this " +
                 "month so far, the 3 worst and best months, last month's spending by line biggest first with each " +
                 "line's share and whether it's the user's lever (wages, bonuses, staff, youth, scouting) or fixed, " +
                 "the lever and fixed totals, last month's income by line, an average month's player salaries, the " +
                 "board's profit or loss forecast for this season checked against the record, the wage budget left, " +
                 "and caveats (e.g. too few months: football money is seasonal). Use it for 'how do I make the club " +
                 "profitable?' before reading the full get_finances. This only reads.")]
    public static async Task<string> GetProfitability(IHttpClientFactory httpFactory)
    {
        var http = httpFactory.CreateClient("FootballManagerApi");
        var response = await http.GetAsync("/api/v1/finances/profitability");
        return await response.ReadContentOrError();
    }
}
