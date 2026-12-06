namespace FootballManager.Api.Requests;

/// <summary>
/// The parts of the finances to send besides the summary (status, balance, budgets, payroll), any combination, e.g.
/// "Months, Forecasts". All of them by default.
/// </summary>
[Flags]
public enum FinanceSections
{
    /// <summary>Income and spending by line, this season and last.</summary>
    Seasons = 1,

    /// <summary>This month and last month by line, and the monthly history.</summary>
    Months = 2,

    /// <summary>The balance forecast, the balance by month and the board's season forecasts.</summary>
    Forecasts = 4,

    /// <summary>Ticket prices, sponsorships and debts.</summary>
    Deals = 8,

    All = Seasons | Months | Forecasts | Deals
}
