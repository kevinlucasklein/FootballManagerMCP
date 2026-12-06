namespace FootballManager.Api.Responses.Finances;

public class ClubFinancesResponse
{
    public required string Club { get; set; }

    /// <summary>The game's verdict, e.g. "Okay" or "Insecure".</summary>
    public string? Status { get; set; }

    /// <summary>The display currency's symbol, e.g. "$"; every amount below is in it.</summary>
    public string? Currency { get; set; }

    /// <summary>Display currency per pound, the game's own currency.</summary>
    public decimal? ExchangeRate { get; set; }

    public long? Balance { get; set; }
    public long? TransferBudget { get; set; }
    public long? TransferBudgetNextSeason { get; set; }
    public required PayrollResponse Payroll { get; set; }
    public List<BalancePointResponse> Projections { get; set; } = [];
    public List<BalancePointResponse> BalanceHistory { get; set; } = [];

    /// <summary>Lines with nothing in them are left out.</summary>
    public List<FinanceLineResponse> IncomeThisSeason { get; set; } = [];
    public List<FinanceLineResponse> ExpenditureThisSeason { get; set; } = [];
    public List<FinanceLineResponse> IncomeLastSeason { get; set; } = [];
    public List<FinanceLineResponse> ExpenditureLastSeason { get; set; } = [];

    /// <summary>This month so far, up to today.</summary>
    public required MonthFinancesResponse ThisMonth { get; set; }

    public required MonthFinancesResponse LastMonth { get; set; }

    /// <summary>Month by month, oldest first.</summary>
    public List<MonthTotalsResponse> MonthlyHistory { get; set; } = [];

    /// <summary>The board's forecast of this season's accounts and the next two's.</summary>
    public List<SeasonForecastResponse> Forecasts { get; set; } = [];

    public long? MatchTicketPrice { get; set; }
    public long? SeasonTicketPrice { get; set; }
    public List<SponsorshipResponse> Sponsorships { get; set; } = [];

    public required DebtsResponse Debts { get; set; }
}
