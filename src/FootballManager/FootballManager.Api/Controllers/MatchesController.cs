using Asp.Versioning;
using FootballManager.Api.Extensions;
using FootballManager.Api.Requests.MatchDay;
using FootballManager.Api.Responses.MatchDay;
using FootballManager.Api.Responses.Matches;
using FootballManager.Application.Services;
using FootballManager.Domain.MatchDay;
using FootballManager.Domain.Matches;
using Mapster;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace FootballManager.Api.Controllers;

[ApiController]
[ApiVersion(Versions.V1)]
[Route("api/v{version:apiVersion}/[controller]")]
public class MatchesController(IMatchesService matchesService, ILiveMatchService liveMatchService) : ControllerBase
{
    /// <summary>
    /// The user's season so far, read live from the running game: the record over competitive matches (overall, home
    /// and away), every match played and the next few.
    /// </summary>
    /// <param name="includeFriendlies">List friendlies among the matches played (they never count in the record).</param>
    [HttpGet]
    public async Task<Results<Ok<SeasonMatchesResponse>, BadRequest, NotFound, ProblemHttpResult>> GetAsync(
        [FromQuery] bool includeFriendlies = false,
        CancellationToken cancellationToken = default)
    {
        var result = await matchesService.GetMatchesAsync(includeFriendlies, cancellationToken);
        return result.ToGetResult<SeasonMatches, SeasonMatchesResponse>(m => m.Adapt<SeasonMatchesResponse>());
    }

    /// <summary>
    /// The match the user's team is playing, read live: clock, score, both teams' shapes, numbers, action zones and
    /// players (position, condition, rating, sharpness, morale, body language, cards, numbers, average spots), the
    /// user's tactic and options left, the assistant's advice, the weather, the odds, the live table row and the round's
    /// other scores. A 400 when no match is being played. side and players trim the answer to what's asked.
    /// </summary>
    [HttpGet("live")]
    public async Task<Results<Ok<LiveMatchResponse>, BadRequest, NotFound, ProblemHttpResult>> GetLiveAsync(
        [FromQuery] LiveMatchSide side = LiveMatchSide.Both, [FromQuery] LiveMatchPlayers players = LiveMatchPlayers.All,
        CancellationToken cancellationToken = default)
    {
        var result = await liveMatchService.GetLiveMatchAsync(cancellationToken);
        return result.ToGetResult<LiveMatch, LiveMatchResponse>(match => Trim(match.Adapt<LiveMatchResponse>(), side, players));
    }

    /// <summary>
    /// What needs the manager's attention in the live match, most pressing first: injuries and red cards, tired players,
    /// bookings, their dangerous players and who of ours faces them, ours struggling or rattled, the balance of chances,
    /// a hard press, and the assistant's latest advice. A 400 when no match is being played.
    /// </summary>
    [HttpGet("live/alerts")]
    public async Task<Results<Ok<MatchAlertsResponse>, BadRequest, NotFound, ProblemHttpResult>> GetLiveAlertsAsync(
        CancellationToken cancellationToken = default)
    {
        var result = await liveMatchService.GetAlertsAsync(cancellationToken);
        return result.ToGetResult<MatchAlerts, MatchAlertsResponse>(alerts => alerts.Adapt<MatchAlertsResponse>());
    }

    public static LiveMatchResponse Trim(LiveMatchResponse match, LiveMatchSide side, LiveMatchPlayers players)
    {
        match.Us = side == LiveMatchSide.Them ? null : match.Us;
        match.Them = side == LiveMatchSide.Us ? null : match.Them;

        foreach (var team in new[] { match.Us, match.Them }.OfType<LiveTeamResponse>())
        {
            team.Players = players switch
            {
                LiveMatchPlayers.None => [],
                LiveMatchPlayers.Pitch => team.Players.Where(player => player.OnPitch).ToList(),
                _ => team.Players
            };
        }

        return match;
    }

    /// <summary>One match in depth: both teams' numbers, the goals, and the user's players with positions, roles and stats.</summary>
    /// <param name="date">The match date, yyyy-MM-dd.</param>
    [HttpGet("{date}")]
    public async Task<Results<Ok<MatchDetailResponse>, BadRequest, NotFound, ProblemHttpResult>> GetMatchAsync(
        string date,
        CancellationToken cancellationToken = default)
    {
        var result = await matchesService.GetMatchAsync(date, cancellationToken);
        return result.ToGetResult<MatchDetail, MatchDetailResponse>(m => m.Adapt<MatchDetailResponse>());
    }
}
