using Asp.Versioning;
using FootballManager.Api.Extensions;
using FootballManager.Api.Responses.Jobs;
using FootballManager.Application.Services;
using FootballManager.Domain.Jobs;
using Mapster;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace FootballManager.Api.Controllers;

[ApiController]
[ApiVersion(Versions.V1)]
[Route("api/v{version:apiVersion}/[controller]")]
public class JobsController(IJobsService jobsService) : ControllerBase
{
    /// <summary>
    /// The user's manager (reputation, attributes, career) and the jobs the game lists as available, each rated
    /// against his reputation, the most attainable first. Read live from the running game.
    /// </summary>
    /// <param name="nation">Only jobs in this nation, by its name in the game (e.g. "Sweden").</param>
    /// <param name="limit">At most this many jobs (1-200); all of them by default.</param>
    [HttpGet]
    public async Task<Results<Ok<JobMarketResponse>, BadRequest, NotFound, ProblemHttpResult>> GetAsync(
        [FromQuery] string? nation = null,
        [FromQuery] int? limit = null,
        CancellationToken cancellationToken = default)
    {
        var result = await jobsService.GetJobMarketAsync(nation, limit, cancellationToken);
        return result.ToGetResult<JobMarket, JobMarketResponse>(market => market.Adapt<JobMarketResponse>());
    }
}
