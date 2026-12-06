namespace FootballManager.Domain.Finances;

/// <summary>
/// The user's club's finances, as its finances screens show them. Amounts are in the user's display currency: the
/// game's own text where it gives one, otherwise converted at the rate the game uses for that text.
/// </summary>
public class ClubFinances
{
    public string Club { get; set; } = string.Empty;

    /// <summary>The game's verdict on the club's finances, e.g. "Okay" or "Insecure".</summary>
    public string? Status { get; set; }

    /// <summary>The symbol the game shows amounts with, e.g. "$".</summary>
    public string? Currency { get; set; }

    /// <summary>Display currency per unit of the game's own (pounds); null when it can't be worked out.</summary>
    public decimal? ExchangeRate { get; set; }

    public long? Balance { get; set; }
    public long? TransferBudget { get; set; }
    public long? TransferBudgetNextSeason { get; set; }

    public Payroll Payroll { get; set; } = new();

    /// <summary>The board's forecast of the balance at the end of this season and the next two.</summary>
    public List<BalancePoint> Projections { get; set; } = [];

    /// <summary>The balance at the start of each month, oldest first.</summary>
    public List<BalancePoint> BalanceHistory { get; set; } = [];

    public List<FinanceLine> IncomeThisSeason { get; set; } = [];
    public List<FinanceLine> ExpenditureThisSeason { get; set; } = [];
    public List<FinanceLine> IncomeLastSeason { get; set; } = [];
    public List<FinanceLine> ExpenditureLastSeason { get; set; } = [];

    public Debts Debts { get; set; } = new();
}
