using FootballManager.Domain.Jobs;

namespace FootballManager.Application.Interfaces;

/// <summary>
/// Reads the user's manager and the job market in the running game. Throws
/// <see cref="Exceptions.GameUnavailableException"/> when the game can't be reached.
/// </summary>
public interface IJobsGameClient
{
    /// <summary>The manager's profile and career, and every job the game lists as available to him.</summary>
    Task<JobMarket> GetJobMarketAsync(CancellationToken cancellationToken = default);
}
