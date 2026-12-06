using FluentResults;
using FootballManager.Application.Exceptions;
using FootballManager.Application.Interfaces;
using FootballManager.Application.ResultErrors;
using FootballManager.Domain.Staff;

namespace FootballManager.Application.Services;

public interface IStaffService
{
    /// <summary>The user's club's staff and departments, read live from the game.</summary>
    Task<Result<StaffReport>> GetStaffAsync(CancellationToken cancellationToken = default);
}

public class StaffService(IStaffGameClient gameClient) : IStaffService
{
    public async Task<Result<StaffReport>> GetStaffAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            return await gameClient.GetStaffAsync(cancellationToken) is { } staff
                ? Result.Ok(staff)
                : Result.Fail<StaffReport>(new ValidationError("club", ["He isn't at a club: there's no staff to read."]));
        }
        catch (GameUnavailableException exception)
        {
            return Result.Fail<StaffReport>(new GameUnavailableError(exception.Message));
        }
    }
}
