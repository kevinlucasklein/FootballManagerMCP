using FluentResults;
using FootballManager.Application.Exceptions;
using FootballManager.Application.Interfaces;
using FootballManager.Application.ResultErrors;
using FootballManager.Domain.Finances;

namespace FootballManager.Application.Services;

public interface IFinancesService
{
    /// <summary>The user's club's finances, read live from the game.</summary>
    Task<Result<ClubFinances>> GetFinancesAsync(CancellationToken cancellationToken = default);
}

public class FinancesService(IFinancesGameClient gameClient) : IFinancesService
{
    public async Task<Result<ClubFinances>> GetFinancesAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            return await gameClient.GetFinancesAsync(cancellationToken) is { } finances
                ? Result.Ok(finances)
                : Result.Fail<ClubFinances>(new ValidationError("club", ["He isn't at a club: there are no club finances to read."]));
        }
        catch (GameUnavailableException exception)
        {
            return Result.Fail<ClubFinances>(new GameUnavailableError(exception.Message));
        }
    }
}
