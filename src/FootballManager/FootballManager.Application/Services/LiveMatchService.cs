using FluentResults;
using FootballManager.Application.Exceptions;
using FootballManager.Application.Interfaces;
using FootballManager.Application.ResultErrors;
using FootballManager.Domain.MatchDay;

namespace FootballManager.Application.Services;

public interface ILiveMatchService
{
    /// <summary>The match the user's team is playing, read live from the game.</summary>
    Task<Result<LiveMatch>> GetLiveMatchAsync(CancellationToken cancellationToken = default);

    /// <summary>What needs the manager's attention in the live match, most pressing first.</summary>
    Task<Result<MatchAlerts>> GetAlertsAsync(CancellationToken cancellationToken = default);
}

public class LiveMatchService(ILiveMatchGameClient gameClient) : ILiveMatchService
{
    public const string NoMatch =
        "No match is being played. Start the match in the game (and pause it, or wait for half-time), then ask again.";

    public async Task<Result<LiveMatch>> GetLiveMatchAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            return await gameClient.GetLiveMatchAsync(cancellationToken) is { } match
                ? Result.Ok(match)
                : Result.Fail<LiveMatch>(new ValidationError("match", [NoMatch]));
        }
        catch (GameUnavailableException exception)
        {
            return Result.Fail<LiveMatch>(new GameUnavailableError(exception.Message));
        }
    }

    public async Task<Result<MatchAlerts>> GetAlertsAsync(CancellationToken cancellationToken = default)
    {
        var match = await GetLiveMatchAsync(cancellationToken);
        return match.IsSuccess ? Result.Ok(MatchAlertsBuilder.Build(match.Value)) : Result.Fail<MatchAlerts>(match.Errors);
    }
}
