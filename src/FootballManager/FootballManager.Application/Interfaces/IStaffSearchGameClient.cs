using FootballManager.Domain.Staff;

namespace FootballManager.Application.Interfaces;

/// <summary>
/// The game's staff search (its search screen over every member of staff in the database): what it filters on,
/// running it with other filters, and its results. Throws <see cref="Exceptions.GameUnavailableException"/> when the
/// game can't be reached, and <see cref="Exceptions.GameRejectedException"/> when it refuses or doesn't take a change,
/// or when the search hasn't been opened in the game yet.
/// </summary>
public interface IStaffSearchGameClient
{
    Task<StaffSearchFilters> GetFiltersAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Sets the search's role, employment and reputation rules to <paramref name="criteria"/> (switching off those it
    /// doesn't give) and runs it. <paramref name="current"/> is what it held, put back should the game refuse part of it.
    /// </summary>
    Task RunAsync(StaffSearchCriteria criteria, StaffSearchFilters current, CancellationToken cancellationToken = default);

    /// <summary>
    /// The search's results once it has run to the end: how many it found, and the first <paramref name="limit"/>
    /// in its own order, each with all his attributes.
    /// </summary>
    Task<(int Total, List<StaffCandidate> Candidates)> GetCandidatesAsync(int limit, CancellationToken cancellationToken = default);
}
