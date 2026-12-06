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

    /// <summary>
    /// The open job at the team <paramref name="teamId"/>, with the menu entry the game offers for
    /// <paramref name="action"/> on it (none, with AlreadyApplied set, for a job he has applied for); null when the
    /// team is neither among the available jobs nor his applications.
    /// </summary>
    Task<JobActionTarget?> FindJobActionAsync(int teamId, JobAction action, CancellationToken cancellationToken = default);

    /// <summary>
    /// Picks the entry for <paramref name="action"/> in the team's menu, as a click and the game's confirmation
    /// would. Returns false, sending nothing, when the job is no longer listed or the game no longer offers it.
    /// </summary>
    Task<bool> RunJobActionAsync(int teamId, JobAction action, CancellationToken cancellationToken = default);

    /// <summary>How many jobs the manager has applied for.</summary>
    Task<int?> GetAppliedCountAsync(CancellationToken cancellationToken = default);
}
