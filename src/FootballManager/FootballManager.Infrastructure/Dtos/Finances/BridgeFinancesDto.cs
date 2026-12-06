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
}
