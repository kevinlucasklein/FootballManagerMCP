using FootballManager.Domain.Staff;

namespace FootballManager.Application.Interfaces;

/// <summary>
/// Reads the user's club's staff in the running game. Throws <see cref="Exceptions.GameUnavailableException"/> when the
/// game can't be reached.
/// </summary>
public interface IStaffGameClient
{
    /// <summary>His club's staff and departments, or null when he has no club.</summary>
    Task<StaffReport?> GetStaffAsync(CancellationToken cancellationToken = default);
}
