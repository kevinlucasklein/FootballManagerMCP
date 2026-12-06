using System.Text.Json.Serialization;
using FootballManager.Infrastructure.Constants;

namespace FootballManager.Infrastructure.Dtos.Finances;

/// <summary>The user's club's finances, as the finances screens bind them.</summary>
internal sealed class BridgeFinancesDto
{
    [JsonPropertyName(GameConstants.Name)]
    public string? Club { get; set; }

    [JsonPropertyName(FinanceConstants.Status)]
    public BridgeFinanceValueDto? Status { get; set; }

    [JsonPropertyName(FinanceConstants.Balance)]
    public long? Balance { get; set; }

    [JsonPropertyName(FinanceConstants.TransferBudget)]
    public long? TransferBudget { get; set; }

    [JsonPropertyName(FinanceConstants.TransferBudgetNextSeason)]
    public long? TransferBudgetNextSeason { get; set; }

    [JsonPropertyName(FinanceConstants.WageBudget)]
    public long? WeeklyWageBudget { get; set; }

    [JsonPropertyName(FinanceConstants.Wages)]
    public BridgeWagesDto? Wages { get; set; }

    [JsonPropertyName(FinanceConstants.Projections)]
    public BridgeProjectionsDto? Projections { get; set; }

    [JsonPropertyName(FinanceConstants.BalanceHistory)]
    public List<BridgeGraphPointDto>? BalanceHistory { get; set; }

    [JsonPropertyName(FinanceConstants.IncomeThisSeason)]
    public List<BridgeFinanceValueDto>? IncomeThisSeason { get; set; }

    [JsonPropertyName(FinanceConstants.ExpenditureThisSeason)]
    public List<BridgeFinanceValueDto>? ExpenditureThisSeason { get; set; }

    [JsonPropertyName(FinanceConstants.IncomeLastSeason)]
    public List<BridgeFinanceValueDto>? IncomeLastSeason { get; set; }

    [JsonPropertyName(FinanceConstants.ExpenditureLastSeason)]
    public List<BridgeFinanceValueDto>? ExpenditureLastSeason { get; set; }

    [JsonPropertyName(FinanceConstants.Debts)]
    public List<BridgeDebtDto>? Debts { get; set; }

    [JsonPropertyName(FinanceConstants.IncomeThisMonth)]
    public long? IncomeThisMonth { get; set; }

    [JsonPropertyName(FinanceConstants.ExpenditureThisMonth)]
    public long? ExpenditureThisMonth { get; set; }

    [JsonPropertyName(FinanceConstants.IncomeLastMonth)]
    public long? IncomeLastMonth { get; set; }

    [JsonPropertyName(FinanceConstants.ExpenditureLastMonth)]
    public long? ExpenditureLastMonth { get; set; }

    [JsonPropertyName(FinanceConstants.IncomeLinesThisMonth)]
    public List<BridgeFinanceValueDto>? IncomeLinesThisMonth { get; set; }

    [JsonPropertyName(FinanceConstants.ExpenditureLinesThisMonth)]
    public List<BridgeFinanceValueDto>? ExpenditureLinesThisMonth { get; set; }

    [JsonPropertyName(FinanceConstants.IncomeLinesLastMonth)]
    public List<BridgeFinanceValueDto>? IncomeLinesLastMonth { get; set; }

    [JsonPropertyName(FinanceConstants.ExpenditureLinesLastMonth)]
    public List<BridgeFinanceValueDto>? ExpenditureLinesLastMonth { get; set; }

    [JsonPropertyName(FinanceConstants.IncomeHistory)]
    public List<BridgeGraphPointDto>? IncomeHistory { get; set; }

    [JsonPropertyName(FinanceConstants.ExpenditureHistory)]
    public List<BridgeGraphPointDto>? ExpenditureHistory { get; set; }

    [JsonPropertyName(FinanceConstants.WageHistory)]
    public List<BridgeGraphPointDto>? WageHistory { get; set; }

    [JsonPropertyName(FinanceConstants.ForecastTurnover)]
    public BridgeProjectionsDto? ForecastTurnover { get; set; }

    [JsonPropertyName(FinanceConstants.ForecastExpenditure)]
    public BridgeProjectionsDto? ForecastExpenditure { get; set; }

    [JsonPropertyName(FinanceConstants.ForecastWages)]
    public BridgeProjectionsDto? ForecastWages { get; set; }

    [JsonPropertyName(FinanceConstants.ForecastProfitLoss)]
    public BridgeProjectionsDto? ForecastProfitLoss { get; set; }

    [JsonPropertyName(FinanceConstants.MatchTicketPrice)]
    public long? MatchTicketPrice { get; set; }

    [JsonPropertyName(FinanceConstants.SeasonTicketPrice)]
    public long? SeasonTicketPrice { get; set; }

    [JsonPropertyName(FinanceConstants.Sponsorships)]
    public List<BridgeSponsorshipDto>? Sponsorships { get; set; }
}
