using FootballManager.Application.Interfaces;
using FootballManager.Domain.Players;
using FootballManager.Infrastructure.Constants;
using FootballManager.Infrastructure.Dtos;
using FootballManager.Infrastructure.Dtos.Competitions;
using FootballManager.Infrastructure.Dtos.Players;
using FootballManager.Infrastructure.Mappings;
using Mapster;

namespace FootballManager.Infrastructure.Clients;

// Reads the squad through the MCPFM plugin. Which paths make up a player lives here, so new fields never need a plugin
// release.
internal sealed class SquadBridgeClient(GameBridge bridge, GameVocabulary vocabulary) : ISquadGameClient
{
    public async Task<Squad?> GetSquadAsync(
        IReadOnlyCollection<AttributeDefinition> attributes,
        bool includeAbility,
        bool includeStats,
        bool includeContracts,
        SquadTeam team = SquadTeam.FirstTeam,
        string? youthTeam = null,
        CancellationToken cancellationToken = default)
    {
        var statusKeys = vocabulary.StatusKeysAsync(cancellationToken);
        var paths = PlayerPaths(attributes, includeAbility, includeStats);

        if (team == SquadTeam.FirstTeam)
        {
            var human = await bridge.GetRecordAsync<BridgeHumanDto>(
                BridgeQuery.FromHuman().Props([GameConstants.TeamName]), cancellationToken);
            var squad = await bridge.GetSquadAsync<BridgePlayerDto>(paths, cancellationToken);
            var contracts = includeContracts
                ? await bridge.GetSquadAsync<BridgePlayerContractDto>(CompetitionConstants.SquadContractProperties, cancellationToken)
                : null;

            return new Squad
            {
                TeamName = human.Values.TeamName ?? string.Empty,
                Team = team,
                Players = Players(squad, contracts, null, await statusKeys)
            };
        }

        var teams = await ClubTeams.OthersAsync(bridge, youthTeam, cancellationToken);

        if (teams.Count == 0)
        {
            return null;
        }

        // Each team read on its own; a player listed in two (a youth player also in the reserves) is kept once.
        var players = new List<Player>();
        var seen = new HashSet<int>();

        foreach (var (id, name) in teams)
        {
            var onTeam = () => BridgeQuery.FromHuman().List(GameConstants.ClubTeamPlayers(id)).WithHumanAndTeam();
            var squad = await bridge.GetListAsync<BridgePlayerDto>(onTeam().Props(paths), cancellationToken);
            var contracts = includeContracts
                ? await bridge.GetListAsync<BridgePlayerContractDto>(
                    onTeam().Props(CompetitionConstants.SquadContractProperties), cancellationToken)
                : null;

            players.AddRange(Players(squad, contracts, name, await statusKeys).Where(player => seen.Add(player.Id)));
        }

        return new Squad
        {
            TeamName = string.Join(", ", teams.Select(t => t.Name)),
            Team = team,
            Teams = teams.Select(t => t.Name).ToList(),
            Players = players
        };
    }

    // A team's players, each with his contract (a separate read of the same list, paired by id: a contract adds a
    // dozen paths per player) and, off the first team, the team's name.
    private static List<Player> Players(
        BridgeListDto<BridgePlayerDto> squad, BridgeListDto<BridgePlayerContractDto>? contracts, string? teamName,
        Dictionary<long, string> statusKeys)
    {
        var players = squad.Items
            .Select(p => p.Values)
            .ToList()
            .BuildAdapter()
            .AddParameters(MappingConfig.StatusKeysParameter, statusKeys)
            .AdaptToType<List<Player>>();

        var byPlayer = (contracts?.Items ?? [])
            .Where(contract => contract.Values.Id is not null)
            .GroupBy(contract => contract.Values.Id!.Value)
            .ToDictionary(contract => contract.Key, contract => contract.First().Values.Adapt<PlayerContract>());

        foreach (var player in players)
        {
            player.Team = teamName;
            player.Contract = contracts is null ? null : byPlayer.GetValueOrDefault(player.Id);
        }

        return players;
    }

    private static List<string> PlayerPaths(
        IReadOnlyCollection<AttributeDefinition> attributes, bool includeAbility, bool includeStats)
    {
        var paths = new List<string>(GameConstants.PlayerBasics) { GameConstants.TrialIsValid, GameConstants.TrialEndDate };

        foreach (var attribute in attributes)
        {
            paths.Add(GameConstants.AttributeMin(attribute));
            paths.Add(GameConstants.AttributeMax(attribute));
        }

        if (includeAbility)
        {
            paths.Add(GameConstants.CurrentAbility);
            paths.Add(GameConstants.PotentialAbility);
        }

        if (includeStats)
        {
            paths.AddRange(GameConstants.PlayerSeasonStats);
        }

        return paths;
    }
}
