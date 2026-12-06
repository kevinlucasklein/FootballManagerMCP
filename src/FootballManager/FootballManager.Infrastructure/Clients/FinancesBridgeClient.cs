using FootballManager.Application.Interfaces;
using FootballManager.Domain.Finances;
using FootballManager.Infrastructure.Constants;
using FootballManager.Infrastructure.Dtos.Finances;
using Mapster;

namespace FootballManager.Infrastructure.Clients;

// Reads the user's club's finances through the plugin, from his contract's club. Raw amounts come in the game's own
// currency; they're converted to the display currency at the rate the game writes the wage budget with.
internal sealed class FinancesBridgeClient(GameBridge bridge) : IFinancesGameClient
{
    private const string OverallRow = "Overall";

    public async Task<ClubFinances?> GetFinancesAsync(CancellationToken cancellationToken = default)
    {
        var read = await bridge.GetRecordAsync<BridgeFinancesDto>(
            BridgeQuery.FromHuman().Base(FinanceConstants.Club).WithHumanAndTeam().Props(FinanceConstants.Properties),
            cancellationToken);

        var finances = read.Values;
        if (string.IsNullOrWhiteSpace(finances.Club))
        {
            return null;
        }

        var currency = DisplayCurrency.FromPair(
            finances.Wages?.CurrentWageBudgetValue, (finances.WeeklyWageBudget ?? 0) * (decimal)FinanceConstants.WeeksPerYear);

        long? Display(long? own) => own is { } amount && currency is { } rate ? rate.Convert(amount) : null;

        List<FinanceLine> Lines(List<BridgeFinanceValueDto>? lines) => (lines ?? [])
            .Where(line => line.PropertyValue is not (null or 0))
            .Select(line => new FinanceLine { Name = line.Name ?? string.Empty, Amount = line.DisplayValue, Value = Display(line.PropertyValue) })
            .ToList();

        var projections = new[]
        {
            finances.Projections?.ProjectionEndOfSeasonOne, finances.Projections?.ProjectionEndOfSeasonTwo,
            finances.Projections?.ProjectionEndOfSeasonThree
        };

        return new ClubFinances
        {
            Club = finances.Club,
            Status = finances.Status?.DisplayValue,
            Currency = currency?.Symbol,
            ExchangeRate = currency?.Rate,
            Balance = Display(finances.Balance),
            TransferBudget = Display(finances.TransferBudget),
            TransferBudgetNextSeason = Display(finances.TransferBudgetNextSeason),
            Payroll = Payroll(finances.Wages),
            Projections = projections
                .Where(projection => projection?.Title is not null)
                .Select(projection => new BalancePoint { When = projection!.Title!, Balance = Display(projection.PropertyValue) })
                .ToList(),
            BalanceHistory = (finances.BalanceHistory ?? [])
                .Where(point => point.GraphPointX is not null)
                .Select(point => new BalancePoint { When = point.GraphPointX!, Balance = Display(point.GraphPointY) })
                .ToList(),
            IncomeThisSeason = Lines(finances.IncomeThisSeason),
            ExpenditureThisSeason = Lines(finances.ExpenditureThisSeason),
            IncomeLastSeason = Lines(finances.IncomeLastSeason),
            ExpenditureLastSeason = Lines(finances.ExpenditureLastSeason),
            Debts = (finances.Debts?.FirstOrDefault(debt => debt.Title == OverallRow) ?? finances.Debts?.FirstOrDefault())
                .Adapt<Debts>() ?? new Debts()
        };
    }

    // The statuses no player has are left out, and so is the "Overall" row, which only sums the others.
    private static Payroll Payroll(BridgeWagesDto? wages)
    {
        if (wages is null)
        {
            return new Payroll();
        }

        var payroll = wages.Adapt<Payroll>();
        payroll.ByStatus = (wages.PlayerTypeWageData ?? [])
            .Where(status => status.Quantity > 0 && status.Name != OverallRow)
            .ToList()
            .Adapt<List<SquadStatusWages>>();
        return payroll;
    }
}
