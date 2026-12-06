using Asp.Versioning;
using FootballManager.Api.Extensions;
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
public class StaffController(IStaffService staffService) : ControllerBase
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
}
