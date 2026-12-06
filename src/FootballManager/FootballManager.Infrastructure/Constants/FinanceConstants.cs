namespace FootballManager.Infrastructure.Constants;

// The user's club's finances, on his contract's club (Human.ContractClub) with his manager and team as contexts. The
// club is read through his contract, not Human.Club: that follows the "Club" context, which reading another club
// passes. Raw amounts (OverallBalance, TransferBudget, a breakdown line's PropertyValue) are in the game's own
// currency (pounds); the text it writes (DisplayValue, WagesData) is in the user's display currency.
internal static class FinanceConstants
{
    public const string Club = "ContractClub";

    public const string Status = "FinancialStatus";
    public const string Balance = "OverallBalance";
    public const string TransferBudget = "TransferBudget";
    public const string TransferBudgetNextSeason = "TransferBudgetNextSeason";

    // Per week, in the game's currency; WagesData writes the same budget per year in the display currency, which
    // gives the rate between them.
    public const string WageBudget = "WageBudget";
    public const string Wages = "WagesData";

    public const string Projections = "ProjectionBalance";
    public const string BalanceHistory = "FinanceBalanceHistory";
    public const string IncomeThisSeason = "IncomeBreakdownThisSeason";
    public const string ExpenditureThisSeason = "ExpenditureBreakdownThisSeason";
    public const string IncomeLastSeason = "IncomeBreakdownLastSeason";
    public const string ExpenditureLastSeason = "ExpenditureBreakdownLastSeason";
    public const string Debts = "DebtsAndLoansData";

    // The month view: totals and lines for this month (so far) and last month, and the history graphs, one point a
    // month, dated its first day.
    public const string IncomeThisMonth = "TotalIncomeThisMonth";
    public const string ExpenditureThisMonth = "TotalExpenditureThisMonth";
    public const string IncomeLastMonth = "TotalIncomeLastMonth";
    public const string ExpenditureLastMonth = "TotalExpenditureLastMonth";
    public const string IncomeLinesThisMonth = "IncomeBreakdownThisMonth";
    public const string ExpenditureLinesThisMonth = "ExpenditureBreakdownThisMonth";
    public const string IncomeLinesLastMonth = "IncomeBreakdownLastMonth";
    public const string ExpenditureLinesLastMonth = "ExpenditureBreakdownLastMonth";
    public const string IncomeHistory = "TotalIncomeGraph";
    public const string ExpenditureHistory = "TotalExpenditureGraph";
    public const string WageHistory = "FinanceWageExpenditureHistory";

    // The projections screen: each a season's forecast, like ProjectionBalance.
    public const string ForecastTurnover = "ProjectionTurnover";
    public const string ForecastExpenditure = "ProjectionExpenditure";
    public const string ForecastWages = "ProjectionTotalWageCosts";
    public const string ForecastProfitLoss = "ProjectionProfitLoss";

    // In the game's own currency.
    public const string MatchTicketPrice = "MatchTicketPrice";
    public const string SeasonTicketPrice = "SeasonTicketPrice";

    public const string Sponsorships = "SponsorshipsData";

    public static readonly string[] Properties =
    [
        GameConstants.Name, Status, Balance, TransferBudget, TransferBudgetNextSeason, WageBudget, Wages, Projections,
        BalanceHistory, IncomeThisSeason, ExpenditureThisSeason, IncomeLastSeason, ExpenditureLastSeason, Debts,
        IncomeThisMonth, ExpenditureThisMonth, IncomeLastMonth, ExpenditureLastMonth, IncomeLinesThisMonth,
        ExpenditureLinesThisMonth, IncomeLinesLastMonth, ExpenditureLinesLastMonth, IncomeHistory, ExpenditureHistory,
        WageHistory, ForecastTurnover, ForecastExpenditure, ForecastWages, ForecastProfitLoss, MatchTicketPrice,
        SeasonTicketPrice, Sponsorships
    ];

    public const int WeeksPerYear = 52;
}
