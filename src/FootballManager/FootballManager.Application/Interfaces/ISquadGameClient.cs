using FootballManager.Domain.Players;

namespace FootballManager.Application.Interfaces;

/// <summary>Reads the squad from the running game. Throws <see cref="Exceptions.GameUnavailableException"/> when it can't.</summary>
public interface ISquadGameClient
{
    /// <summary>
    /// Returns the user's first-team squad (or, with <paramref name="team"/> Youth, the club's other teams: its youth
    /// teams and any reserve team, only those whose name contains <paramref name="youthTeam"/> when it's given) with the given <paramref name="attributes"/> for each player, plus current
    /// and potential ability when <paramref name="includeAbility"/> is set and this season's numbers when
    /// <paramref name="includeStats"/> is, and each player's contract when <paramref name="includeContracts"/> is.
    /// Only what is asked for is fetched. Null when the club has no such team.
    /// </summary>
    Task<Squad?> GetSquadAsync(
        IReadOnlyCollection<AttributeDefinition> attributes,
        bool includeAbility,
        bool includeStats,
        bool includeContracts,
        SquadTeam team = SquadTeam.FirstTeam,
        string? youthTeam = null,
        CancellationToken cancellationToken = default);
}
