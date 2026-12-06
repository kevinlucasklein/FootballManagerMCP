using FluentResults;
using FootballManager.Application.Exceptions;
using FootballManager.Application.Interfaces;
using FootballManager.Application.ResultErrors;
using FootballManager.Domain.Finances;

namespace FootballManager.Application.Services;

public interface IProfitabilityService
{
    /// <summary>Whether the user's club pays its way, worked out from its monthly figures.</summary>
    Task<Result<Profitability>> GetProfitabilityAsync(CancellationToken cancellationToken = default);
}

public class ProfitabilityService(IFinancesGameClient gameClient) : IProfitabilityService
{
    // Spending lines the user moves in the game, by words in their names (English display names).
    private static readonly string[] LeverWords = ["salar", "wage", "bonus", "scout", "youth", "coach", "staff", "agent", "loan fee"];

    public async Task<Result<Profitability>> GetProfitabilityAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            return await gameClient.GetFinancesAsync(cancellationToken) is { } finances
                ? Result.Ok(From(finances))
                : Result.Fail<Profitability>(new ValidationError("club", ["He isn't at a club: there are no club finances to read."]));
        }
        catch (GameUnavailableException exception)
        {
            return Result.Fail<Profitability>(new GameUnavailableError(exception.Message));
        }
    }

    public static Profitability From(ClubFinances finances)
    {
        var whole = WholeMonths(finances);
        var lastTwelve = Period(whole.TakeLast(12).ToList());
        var lastThree = Period(whole.TakeLast(3).ToList());
        var thisSeason = finances.Forecasts.FirstOrDefault()?.ProfitLoss;
        var spending = Lines(finances.LastMonth.ExpenditureLines, withLever: true);
        var salaries = whole.TakeLast(12).Where(month => month.PlayerSalaries is not null).Select(month => month.PlayerSalaries!.Value).ToList();

        var profitability = new Profitability
        {
            Club = finances.Club,
            Currency = finances.Currency,
            Balance = finances.Balance,
            LastTwelveMonths = lastTwelve,
            LastThreeMonths = lastThree,
            MonthlyGap = lastTwelve is null ? null : Math.Max(0, -lastTwelve.AverageNet),
            ThisMonthSoFar = finances.ThisMonth.Net,
            WorstMonths = whole.TakeLast(12).OrderBy(month => month.Net).Take(3).Select(month => new MonthNet(month.Month, month.Net!.Value)).ToList(),
            BestMonths = whole.TakeLast(12).OrderByDescending(month => month.Net).Take(3).Select(month => new MonthNet(month.Month, month.Net!.Value)).ToList(),
            LastMonthSpending = spending,
            LastMonthControllable = spending.Count == 0 ? null : spending.Where(line => line.Lever == true).Sum(line => line.Amount),
            LastMonthFixed = spending.Count == 0 ? null : spending.Where(line => line.Lever != true).Sum(line => line.Amount),
            LastMonthIncome = Lines(finances.LastMonth.IncomeLines, withLever: false),
            AverageMonthlyPlayerSalaries = salaries.Count == 0 ? null : (long)Math.Round(salaries.Average()),
            BoardForecastThisSeason = thisSeason,
            ForecastCheck = ForecastCheck(thisSeason, lastTwelve),
            WageBudgetRemaining = finances.Payroll.Remaining
        };

        if (lastTwelve is null)
        {
            profitability.Notes.Add("The game has no whole months on record yet: nothing to judge the club's months by.");
        }
        else if (lastTwelve.Months < 12)
        {
            profitability.Notes.Add($"Only {lastTwelve.Months} whole months on record: football money is seasonal (prize money, grants " +
                                    "and summer months without matches), so a part of a season can mislead.");
        }

        return profitability;
    }

    // The months with both totals, oldest first, leaving out the month in progress (the history's last month when its
    // totals are this month's so far).
    internal static List<MonthTotals> WholeMonths(ClubFinances finances)
    {
        var months = finances.MonthlyHistory.Where(month => month.Net is not null).ToList();

        if (months.Count > 0 && months[^1].Income == finances.ThisMonth.Income && months[^1].Expenditure == finances.ThisMonth.Expenditure)
        {
            months.RemoveAt(months.Count - 1);
        }

        return months;
    }

    internal static bool IsLever(string line)
    {
        return LeverWords.Any(word => line.Contains(word, StringComparison.OrdinalIgnoreCase));
    }

    private static PeriodNet? Period(List<MonthTotals> months)
    {
        if (months.Count == 0)
        {
            return null;
        }

        var income = months.Sum(month => month.Income!.Value);
        var expenditure = months.Sum(month => month.Expenditure!.Value);
        var net = income - expenditure;
        return new PeriodNet(months.Count, income, expenditure, net, (long)Math.Round((double)net / months.Count));
    }

    private static List<CostLine> Lines(List<FinanceLine> lines, bool withLever)
    {
        var amounts = lines.Where(line => line.Value is > 0).ToList();
        var total = amounts.Sum(line => line.Value!.Value);

        return amounts
            .OrderByDescending(line => line.Value)
            .Select(line => new CostLine(line.Name, line.Value!.Value, total == 0 ? 0 : (int)Math.Round(100.0 * line.Value!.Value / total),
                withLever ? IsLever(line.Name) : null))
            .ToList();
    }

    // The board's season forecast against the last whole months as a season: they agree within a fifth of the larger.
    private static string? ForecastCheck(long? forecast, PeriodNet? record)
    {
        if (forecast is null || record is null)
        {
            return null;
        }

        var yearly = record.AverageNet * 12;
        var scale = Math.Max(Math.Abs(forecast.Value), Math.Abs(yearly));

        if (scale == 0 || Math.Abs(forecast.Value - yearly) <= scale / 5)
        {
            return $"The board's forecast ({forecast}) agrees with the record (about {yearly} over a year).";
        }

        return $"The board forecasts {forecast} for the season, but the last {record.Months} months run at about {yearly} a " +
               "year: plan on the record, not the forecast.";
    }
}
