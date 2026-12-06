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

    /// <summary>
    /// Applies for the job at a team (as get_jobs lists it), or declares interest in it, through the team's menu in
    /// the game. A dry run unless apply=true: it checks the game offers the action and returns its confirmation.
    /// </summary>
    /// <param name="teamId">The team's id, from the jobs list.</param>
    /// <param name="action">Apply (the default) or DeclareInterest.</param>
    /// <param name="apply">Send it to the game; otherwise only check.</param>
    [HttpPost("{teamId:int}")]
    public async Task<Results<Ok<JobApplicationResponse>, BadRequest, NotFound, ProblemHttpResult>> ActAsync(
        int teamId,
        [FromQuery] JobAction action = JobAction.Apply,
        [FromQuery] bool apply = false,
        CancellationToken cancellationToken = default)
    {
        var result = await jobsService.ActAsync(teamId, action, apply, cancellationToken);
        return result.ToGetResult<JobApplication, JobApplicationResponse>(done => done.Adapt<JobApplicationResponse>());
    }
}
