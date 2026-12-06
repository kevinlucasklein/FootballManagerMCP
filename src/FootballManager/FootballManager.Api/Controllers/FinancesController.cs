using Asp.Versioning;
using FootballManager.Api.Extensions;
using FootballManager.Api.Requests;
using FootballManager.Api.Responses.Finances;
using FootballManager.Application.Services;
using FootballManager.Domain.Finances;
using Mapster;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace FootballManager.Api.Controllers;

[ApiController]
[ApiVersion(Versions.V1)]
[Route("api/v{version:apiVersion}/[controller]")]
public class FinancesController(IFinancesService financesService, IProfitabilityService profitabilityService) : ControllerBase
{
    /// <summary>
    /// The user's club's finances, read live from the running game: status, balance, transfer and wage budgets, the
    /// board's projections, the monthly balance, income and expenditure by line, and debts; this month and last month
    /// by line, the monthly history, the season forecasts, ticket prices and sponsorships. sections picks the parts sent
    /// besides the summary (all by default).
    /// </summary>
    [HttpGet]
    public async Task<Results<Ok<ClubFinancesResponse>, BadRequest, NotFound, ProblemHttpResult>> GetAsync(
        [FromQuery] FinanceSections sections = FinanceSections.All, CancellationToken cancellationToken = default)
    {
        var result = await financesService.GetFinancesAsync(cancellationToken);
        return result.ToGetResult<ClubFinances, ClubFinancesResponse>(finances => Trim(finances.Adapt<ClubFinancesResponse>(), sections));
    }

    public static ClubFinancesResponse Trim(ClubFinancesResponse finances, FinanceSections sections)
    {
        if (!sections.HasFlag(FinanceSections.Seasons))
        {
            finances.IncomeThisSeason = finances.ExpenditureThisSeason = finances.IncomeLastSeason = finances.ExpenditureLastSeason = null;
        }

        if (!sections.HasFlag(FinanceSections.Months))
        {
            finances.ThisMonth = finances.LastMonth = null;
            finances.MonthlyHistory = null;
        }

        if (!sections.HasFlag(FinanceSections.Forecasts))
        {
            finances.Projections = finances.BalanceHistory = null;
            finances.Forecasts = null;
        }

        if (!sections.HasFlag(FinanceSections.Deals))
        {
            finances.MatchTicketPrice = finances.SeasonTicketPrice = null;
            finances.Sponsorships = null;
            finances.Debts = null;
        }

        return finances;
    }

    /// <summary>
    /// Whether the club pays its way, worked out from its monthly figures: the last 12 and 3 whole months, the monthly
    /// gap to break even, the worst and best months, last month's spending by line (each marked lever or fixed) and
    /// income by line, average player salaries, and the board's forecast against the record.
    /// </summary>
    [HttpGet("profitability")]
    public async Task<Results<Ok<ProfitabilityResponse>, BadRequest, NotFound, ProblemHttpResult>> GetProfitabilityAsync(
        CancellationToken cancellationToken = default)
    {
        var result = await profitabilityService.GetProfitabilityAsync(cancellationToken);
        return result.ToGetResult<Profitability, ProfitabilityResponse>(profitability => profitability.Adapt<ProfitabilityResponse>());
    }
}
