using Asp.Versioning;
using FootballManager.Api.Extensions;
using FootballManager.Api.Requests.Staff;
using FootballManager.Api.Responses.Staff;
using FootballManager.Application.Services;
using FootballManager.Domain.Staff;
using Mapster;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace FootballManager.Api.Controllers;

[ApiController]
[ApiVersion(Versions.V1)]
[Route("api/v{version:apiVersion}/[controller]")]
public class StaffController(IStaffService staffService, IStaffSearchService searchService) : ControllerBase
{
    /// <summary>
    /// The user's club's staff, read live from the running game: each department against the board's limit, with
    /// its vacancies and the board's view, and each member of staff's job, contract and attributes.
    /// </summary>
    [HttpGet]
    public async Task<Results<Ok<StaffReportResponse>, BadRequest, NotFound, ProblemHttpResult>> GetAsync(
        CancellationToken cancellationToken = default)
    {
        var result = await staffService.GetStaffAsync(cancellationToken);
        return result.ToGetResult<StaffReport, StaffReportResponse>(staff => staff.Adapt<StaffReportResponse>());
    }

    /// <summary>
    /// Runs the game's staff search with these filters, replacing the role, employment and reputation rules its search
    /// screen held. Checks first and returns what the search holds; only runs it when <paramref name="apply"/> is set.
    /// </summary>
    [HttpPut("search")]
    public async Task<Results<Ok<StaffSearchChangeResponse>, BadRequest, NotFound, ProblemHttpResult>> RunSearchAsync(
        [FromBody] RunStaffSearchRequest request,
        [FromQuery] bool apply = false,
        CancellationToken cancellationToken = default)
    {
        var result = await searchService.RunAsync(request.Adapt<StaffSearchCriteria>(), apply, cancellationToken);
        return result.ToGetResult<StaffSearchChange, StaffSearchChangeResponse>(change => change.Adapt<StaffSearchChangeResponse>());
    }

    /// <summary>
    /// The staff search's results, best for the job first, beside the club's own staff in it.
    /// </summary>
    /// <param name="limit">At most this many people (1-100).</param>
    /// <param name="includeAttributes">Each person's attributes too, not only those that matter for the job.</param>
    [HttpGet("search")]
    public async Task<Results<Ok<StaffCandidatesResponse>, BadRequest, NotFound, ProblemHttpResult>> GetCandidatesAsync(
        [FromQuery] int limit = 25,
        [FromQuery] bool includeAttributes = false,
        CancellationToken cancellationToken = default)
    {
        var result = await searchService.GetCandidatesAsync(limit, includeAttributes, cancellationToken);
        return result.ToGetResult<StaffCandidates, StaffCandidatesResponse>(candidates => candidates.Adapt<StaffCandidatesResponse>());
    }
}
