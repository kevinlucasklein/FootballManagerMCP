using FluentResults;
using FootballManager.Application.Exceptions;
using FootballManager.Application.Interfaces;
using FootballManager.Application.ResultErrors;
using FootballManager.Domain.Players;

namespace FootballManager.Application.Services;

public interface ISquadService
{
    Task<Result<Squad>> GetSquadAsync(
        bool includeAttributes = false,
        bool includeHidden = false,
        bool includeStats = false,
        bool includeContracts = false,
        SquadTeam team = SquadTeam.FirstTeam,
        string? youthTeam = null,
        CancellationToken cancellationToken = default);
}

public class SquadService(ISquadGameClient gameClient) : ISquadService
{
    public async Task<Result<Squad>> GetSquadAsync(
        bool includeAttributes = false,
        bool includeHidden = false,
        bool includeStats = false,
        bool includeContracts = false,
        SquadTeam team = SquadTeam.FirstTeam,
        string? youthTeam = null,
        CancellationToken cancellationToken = default)
    {
        // Hidden values are never fetched unless asked for, so they can't leak into an answer by accident.
        var attributes = new List<AttributeDefinition>();

        if (includeAttributes)
        {
            attributes.AddRange(PlayerAttributes.Visible);
        }

        if (includeHidden)
        {
            attributes.AddRange(PlayerAttributes.Hidden);
        }

        Squad? read;

        try
        {
            read = await gameClient.GetSquadAsync(attributes, includeHidden, includeStats, includeContracts, team, youthTeam, cancellationToken);
        }
        catch (GameUnavailableException exception)
        {
            return Result.Fail<Squad>(new GameUnavailableError(exception.Message));
        }

        if (read is not { } squad)
        {
            var missing = team == SquadTeam.FirstTeam ? "team"
                : string.IsNullOrWhiteSpace(youthTeam) ? "youth team"
                : $"youth team called '{youthTeam}'";
            return Result.Fail<Squad>(new ValidationError(string.IsNullOrWhiteSpace(youthTeam) ? "team" : "youthTeam", [$"The club has no {missing}."]));
        }

        squad.HiddenDataMasked = includeHidden && !squad.Players.Any(p => p.HasHiddenValues);
        return Result.Ok(squad);
    }
}
