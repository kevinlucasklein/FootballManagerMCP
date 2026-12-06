using FluentResults;
using FootballManager.Application.Exceptions;
using FootballManager.Application.Interfaces;
using FootballManager.Application.ResultErrors;
using FootballManager.Domain.Jobs;

namespace FootballManager.Application.Services;

public interface IJobsService
{
    /// <summary>
    /// The manager's profile and the available jobs, each rated against his reputation, the most attainable first.
    /// </summary>
    Task<Result<JobMarket>> GetJobMarketAsync(
        string? nation = null, int? limit = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Applies for the job at a team, or declares interest in it, through the team's menu in the game. Without
    /// <paramref name="apply"/> it only checks the game offers it and returns the game's confirmation question.
    /// </summary>
    Task<Result<JobApplication>> ActAsync(
        int teamId, JobAction action, bool apply = false, CancellationToken cancellationToken = default);
}

public class JobsService(IJobsGameClient gameClient) : IJobsService
{
    public const int MaxLimit = 200;

    // Reputation runs 0 to 10,000 for managers and clubs alike. A board will look at a manager somewhat below its
    // club's standing; well beyond that it wants a record or a name.
    public const int RealisticGap = 1000;
    public const int StretchGap = 2500;

    public async Task<Result<JobMarket>> GetJobMarketAsync(
        string? nation = null, int? limit = null, CancellationToken cancellationToken = default)
    {
        if (limit is < 1 or > MaxLimit)
        {
            return Result.Fail<JobMarket>(new ValidationError("limit", [$"The limit runs 1 to {MaxLimit}."]));
        }

        JobMarket market;
        try
        {
            market = await gameClient.GetJobMarketAsync(cancellationToken);
        }
        catch (GameUnavailableException exception)
        {
            return Result.Fail<JobMarket>(new GameUnavailableError(exception.Message));
        }

        foreach (var job in market.Jobs)
        {
            Rate(job, market.Manager.Reputation);
        }

        IEnumerable<AvailableJob> jobs = market.Jobs;
        if (!string.IsNullOrWhiteSpace(nation))
        {
            jobs = jobs.Where(job => string.Equals(job.Nation, nation.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        // The most attainable first: within his reach the biggest club leads, above it the nearest. Jobs the game
        // gives no reputation go last.
        jobs = jobs
            .OrderBy(job => job.Fit == JobFit.Unknown)
            .ThenBy(job => job.Fit)
            .ThenBy(job => job.Fit == JobFit.Comfortable ? -job.ClubReputation : job.ReputationGap);

        if (limit is { } max)
        {
            jobs = jobs.Take(max);
        }

        market.Jobs = jobs.ToList();
        return Result.Ok(market);
    }

    public async Task<Result<JobApplication>> ActAsync(
        int teamId, JobAction action, bool apply = false, CancellationToken cancellationToken = default)
    {
        if (teamId <= 0)
        {
            return Result.Fail<JobApplication>(new ValidationError("teamId", ["Give the team id get_jobs lists."]));
        }

        try
        {
            if (await gameClient.FindJobActionAsync(teamId, action, cancellationToken) is not { } target)
            {
                return Result.Fail<JobApplication>(new ValidationError("teamId", [
                    $"Team {teamId} isn't among the jobs the game lists as available (see get_jobs)."
                ]));
            }

            if (target.AlreadyApplied)
            {
                return Result.Fail<JobApplication>(new ValidationError("teamId", [
                    $"He has already applied for the {target.Team} job; the game is waiting on the club."
                ]));
            }

            if (target.Entry is not { CanRun: true } entry)
            {
                return Result.Fail<JobApplication>(new ValidationError("action", [
                    $"The game doesn't offer \"{Label(action)}\" for {target.Team} now" +
                    (action == JobAction.Apply ? " (he may have applied already)." : ".")
                ]));
            }

            var result = new JobApplication
            {
                TeamId = target.TeamId,
                Team = target.Team,
                Action = action,
                Confirmation = entry.Confirmation
            };

            if (!apply)
            {
                return Result.Ok(result);
            }

            result.AppliedBefore = await gameClient.GetAppliedCountAsync(cancellationToken);
            if (!await gameClient.RunJobActionAsync(teamId, action, cancellationToken))
            {
                return Result.Fail<JobApplication>(new ValidationError("teamId", [
                    $"{target.Team} changed in the jobs list before it could be sent; nothing was sent. Try again."
                ]));
            }

            result.Sent = true;
            result.AppliedAfter = await gameClient.GetAppliedCountAsync(cancellationToken);
            return Result.Ok(result);
        }
        catch (GameUnavailableException exception)
        {
            return Result.Fail<JobApplication>(new GameUnavailableError(exception.Message));
        }
    }

    private static string Label(JobAction action)
    {
        return action == JobAction.Apply ? "Apply For Job" : "Declare Interest In Job";
    }

    public static void Rate(AvailableJob job, int? managerReputation)
    {
        if (job.ClubReputation is not > 0 || managerReputation is not { } manager)
        {
            job.ReputationGap = null;
            job.Fit = JobFit.Unknown;
            return;
        }

        var gap = job.ClubReputation.Value - manager;
        job.ReputationGap = gap;
        job.Fit = gap switch
        {
            <= 0 => JobFit.Comfortable,
            <= RealisticGap => JobFit.Realistic,
            <= StretchGap => JobFit.Stretch,
            _ => JobFit.LongShot
        };
    }
}
