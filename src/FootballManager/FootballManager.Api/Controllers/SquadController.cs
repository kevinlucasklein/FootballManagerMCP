using Asp.Versioning;
using FootballManager.Api.Extensions;
using FootballManager.Api.Responses.Players;
using FootballManager.Application.Services;
using FootballManager.Domain.Players;
using Mapster;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace FootballManager.Api.Controllers;

[ApiController]
[ApiVersion(Versions.V1)]
[Route("api/v{version:apiVersion}/[controller]")]
public class SquadController(ISquadService squadService) : ControllerBase
{
    /// <summary>The user's first-team squad, or the club's youth team, read live from the running game.</summary>
    /// <param name="includeAttributes">Add each player's visible attributes.</param>
    /// <param name="includeHidden">Add hidden attributes and current/potential ability (masked without the In-Game Editor).</param>
    /// <param name="includeStats">Add each player's numbers this season (goals, xG, key passes, ...).</param>
    /// <param name="includeContracts">Add each player's contract: wage, end date, squad status, value.</param>
    /// <param name="team">FirstTeam (the default), or Youth for the club's other teams (youth and reserve).</param>
    /// <param name="youthTeam">With Youth, only the teams whose name contains this, e.g. "U21".</param>
    [HttpGet]
    public async Task<Results<Ok<SquadResponse>, BadRequest, NotFound, ProblemHttpResult>> GetAsync(
        [FromQuery] bool includeAttributes = false,
        [FromQuery] bool includeHidden = false,
        [FromQuery] bool includeStats = false,
        [FromQuery] bool includeContracts = false,
        [FromQuery] SquadTeam team = SquadTeam.FirstTeam,
        [FromQuery] string? youthTeam = null,
        CancellationToken cancellationToken = default)
    {
        var result = await squadService.GetSquadAsync(includeAttributes, includeHidden, includeStats, includeContracts, team, youthTeam, cancellationToken);
        return result.ToGetResult<Squad, SquadResponse>(s => s.Adapt<SquadResponse>());
    }
}
