using FootballManager.Domain.MatchDay;

namespace FootballManager.Application.Interfaces;

/// <summary>
/// Reads the match the user's team is playing in the running game. Throws <see cref="Exceptions.GameUnavailableException"/>
/// when the game can't be reached.
/// </summary>
public interface ILiveMatchGameClient
{
    /// <summary>The match as it stands, or null when no match is being played.</summary>
    Task<LiveMatch?> GetLiveMatchAsync(CancellationToken cancellationToken = default);
}
