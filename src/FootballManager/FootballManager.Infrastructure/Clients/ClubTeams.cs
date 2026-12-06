using FootballManager.Infrastructure.Constants;
using FootballManager.Infrastructure.Dtos;

namespace FootballManager.Infrastructure.Clients;

// The user's club's teams other than the one he manages: its youth teams (U21s, U19s, U18s...) and any reserve or B
// team, in the club's own order. Read through his contract's club, so the team passed as context stays his.
internal static class ClubTeams
{
    public static async Task<List<(int Id, string Name)>> OthersAsync(
        GameBridge bridge, string? nameContains, CancellationToken cancellationToken)
    {
        var managed = bridge.GetRecordAsync<BridgeHumanDto>(BridgeQuery.FromHuman().Props([GameConstants.TeamId]), cancellationToken);
        var teams = bridge.GetListAsync<BridgeClubTeamDto>(
            BridgeQuery.FromHuman().List(GameConstants.ClubTeams).Props([GameConstants.UniqueId, GameConstants.Name]),
            cancellationToken);

        await Task.WhenAll(managed, teams);

        return Others((await teams).Items.Select(item => item.Values), (await managed).Values.TeamId, nameContains);
    }

    /// <summary>The teams other than <paramref name="managedId"/>, only those whose name contains <paramref name="nameContains"/> when given.</summary>
    public static List<(int Id, string Name)> Others(IEnumerable<BridgeClubTeamDto> teams, int? managedId, string? nameContains)
    {
        return teams
            .Where(team => team.Id is not null && team.Id != managedId && !string.IsNullOrWhiteSpace(team.Name))
            .Where(team => string.IsNullOrWhiteSpace(nameContains)
                || team.Name!.Contains(nameContains.Trim(), StringComparison.OrdinalIgnoreCase))
            .Select(team => (team.Id!.Value, team.Name!))
            .ToList();
    }
}
