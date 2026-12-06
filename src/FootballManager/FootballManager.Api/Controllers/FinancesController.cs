using Asp.Versioning;
using FootballManager.Api.Extensions;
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
public class FinancesController(IFinancesService financesService) : ControllerBase
{
    /// <summary>
    /// The user's club's finances, read live from the running game: status, balance, transfer and wage budgets, the
    /// board's projections, the monthly balance, income and expenditure by line, and debts; this month and last month
    /// by line, the monthly history, the season forecasts, ticket prices and sponsorships.
    /// </summary>
    [HttpGet]
    public async Task<Results<Ok<ClubFinancesResponse>, BadRequest, NotFound, ProblemHttpResult>> GetAsync(
        CancellationToken cancellationToken = default)
    {
        var result = await financesService.GetFinancesAsync(cancellationToken);
        return result.ToGetResult<ClubFinances, ClubFinancesResponse>(finances => finances.Adapt<ClubFinancesResponse>());
    }
}
