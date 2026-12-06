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
            ThisMonth = new MonthFinances
            {
                Income = Display(finances.IncomeThisMonth),
                Expenditure = Display(finances.ExpenditureThisMonth),
                IncomeLines = Lines(finances.IncomeLinesThisMonth),
                ExpenditureLines = Lines(finances.ExpenditureLinesThisMonth)
            },
            LastMonth = new MonthFinances
            {
                Income = Display(finances.IncomeLastMonth),
                Expenditure = Display(finances.ExpenditureLastMonth),
                IncomeLines = Lines(finances.IncomeLinesLastMonth),
                ExpenditureLines = Lines(finances.ExpenditureLinesLastMonth)
            },
            MonthlyHistory = MonthlyHistory(finances.IncomeHistory, finances.ExpenditureHistory, finances.WageHistory, Display),
            Forecasts = Forecasts(
                finances.ForecastTurnover, finances.ForecastExpenditure, finances.ForecastWages, finances.ForecastProfitLoss, Display),
            MatchTicketPrice = Display(finances.MatchTicketPrice),
            SeasonTicketPrice = Display(finances.SeasonTicketPrice),
            Sponsorships = (finances.Sponsorships ?? [])
                .Where(deal => !string.IsNullOrWhiteSpace(deal.Name))
                .Select(deal => new Sponsorship
                {
                    Name = deal.Name!,
                    PerSeason = deal.SponsorshipValuePerSeason,
                    TotalValue = Display(deal.PropertyValue),
                    Duration = deal.Duration,
                    EndDate = deal.EndDate
                })
                .ToList(),
            Debts = (finances.Debts?.FirstOrDefault(debt => debt.Title == OverallRow) ?? finances.Debts?.FirstOrDefault())
                .Adapt<Debts>() ?? new Debts()
        };
    }

    /// <summary>
    /// The history graphs joined by month, oldest first. The wage graph has no point for
    /// a month it doesn't know, so a month can lack its player salaries.
    /// </summary>
    internal static List<MonthTotals> MonthlyHistory(
        List<BridgeGraphPointDto>? income, List<BridgeGraphPointDto>? expenditure, List<BridgeGraphPointDto>? playerSalaries,
        Func<long?, long?> display)
    {
        static Dictionary<string, long?> ByMonth(List<BridgeGraphPointDto>? points) => (points ?? [])
            .Where(point => point.GraphPointX is not null)
            .GroupBy(point => point.GraphPointX!)
            .ToDictionary(month => month.Key, month => month.Last().GraphPointY);

        var earned = ByMonth(income);
        var spent = ByMonth(expenditure);
        var paid = ByMonth(playerSalaries);
        return (income ?? [])
            .Select(point => point.GraphPointX)
            .Concat((expenditure ?? []).Select(point => point.GraphPointX))
            .OfType<string>()
            .Distinct()
            .Order(StringComparer.Ordinal)
            .Select(month => new MonthTotals
            {
                Month = month,
                Income = display(earned.GetValueOrDefault(month)),
                Expenditure = display(spent.GetValueOrDefault(month)),
                PlayerSalaries = display(paid.GetValueOrDefault(month))
            })
            .ToList();
    }

    /// <summary>The season forecasts joined by season: this one and the two after, each as far as the game forecasts it.</summary>
    internal static List<SeasonForecast> Forecasts(
        BridgeProjectionsDto? turnover, BridgeProjectionsDto? expenditure, BridgeProjectionsDto? wages,
        BridgeProjectionsDto? profitLoss, Func<long?, long?> display)
    {
        static BridgeProjectionDto?[] Seasons(BridgeProjectionsDto? forecast) =>
            [forecast?.ProjectionEndOfSeasonOne, forecast?.ProjectionEndOfSeasonTwo, forecast?.ProjectionEndOfSeasonThree];

        var (sales, costs, pay, result) = (Seasons(turnover), Seasons(expenditure), Seasons(wages), Seasons(profitLoss));
        return Enumerable.Range(0, 3)
            .Select(index => new
            {
                Season = new[] { result[index], sales[index], costs[index], pay[index] }
                    .Select(forecast => forecast?.ThisSeason)
                    .FirstOrDefault(season => !string.IsNullOrWhiteSpace(season)),
                index
            })
            .Where(season => season.Season is not null)
            .Select(season => new SeasonForecast
            {
                Season = season.Season!,
                Turnover = display(sales[season.index]?.PropertyValue),
                Expenditure = display(costs[season.index]?.PropertyValue),
                WageCosts = display(pay[season.index]?.PropertyValue),
                ProfitLoss = display(result[season.index]?.PropertyValue)
            })
            .ToList();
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
