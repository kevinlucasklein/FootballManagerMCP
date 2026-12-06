using FluentResults;
using FootballManager.Application.Exceptions;
using FootballManager.Application.Interfaces;
using FootballManager.Application.ResultErrors;
using FootballManager.Domain.Tactics;

namespace FootballManager.Application.Services;

public interface ICallUpsService
{
    /// <summary>The youth and reserve players who would improve the active tactic, slot by slot.</summary>
    Task<Result<CallUps>> GetCallUpsAsync(bool inPossession = true, CancellationToken cancellationToken = default);
}

public class CallUpsService(ITacticsGameClient gameClient) : ICallUpsService
{
    public async Task<Result<CallUps>> GetCallUpsAsync(bool inPossession = true, CancellationToken cancellationToken = default)
    {
        try
        {
            var tactics = await gameClient.GetTacticsAsync(cancellationToken);
            var slots = tactics.Active.Lineup
                .Select(slot => (Slot: slot, Assignment: inPossession ? slot.InPossession : slot.OutOfPossession))
                .Where(slot => slot.Assignment.Position is not null && slot.Assignment.RoleKey is not null)
                .ToList();

            if (slots.Count == 0)
            {
                return Result.Fail<CallUps>(new ValidationError("tactic", ["The active tactic has no lineup to compare with."]));
            }

            // One role table per position the tactic uses (DCL and DCR share DC's), read side by side.
            var positions = slots.Select(slot => slot.Assignment.Position!.Position).Distinct().ToList();
            var fits = await Task.WhenAll(positions.Select(position =>
                gameClient.GetRoleFitAsync(position, inPossession, includeYouth: true, cancellationToken)));

            return Result.Ok(Compare(
                tactics.Slots.FirstOrDefault(slot => slot.IsActive)?.Name, inPossession, tactics.Active.Lineup,
                fits.ToDictionary(fit => fit.Position)));
        }
        catch (GameUnavailableException exception)
        {
            return Result.Fail<CallUps>(new GameUnavailableError(exception.Message));
        }
    }

    /// <summary>
    /// For each slot, the youth players in its role who rate above or level with the starter, else with the best
    /// first-teamer outside the eleven (the cover). A player is listed once, at the slot where he compares best.
    /// </summary>
    public static CallUps Compare(
        string? tactic, bool inPossession, IReadOnlyList<LineupPosition> lineup, IReadOnlyDictionary<PitchPosition, RoleFit> fits)
    {
        var eleven = lineup.Where(slot => slot.PlayerId is not null).Select(slot => slot.PlayerId!.Value).ToHashSet();
        var candidates = new List<CallUpCandidate>();
        var checkedSlots = new List<string>();

        foreach (var slot in lineup)
        {
            var assignment = inPossession ? slot.InPossession : slot.OutOfPossession;

            if (assignment.Position is null || assignment.RoleKey is null || !fits.TryGetValue(assignment.Position.Position, out var fit))
            {
                continue;
            }

            var role = fit.Roles.FirstOrDefault(table => table.Key == assignment.RoleKey);
            if (role is null)
            {
                continue;
            }

            var starter = slot.PlayerName is not null && assignment.Rating is not null
                ? new RivalRating(slot.PlayerName, assignment.Rating)
                : null;
            var cover = role.Players
                .Where(player => !player.IsYouth && !eleven.Contains(player.PlayerId))
                .OrderByDescending(player => player.Rating.Max).ThenByDescending(player => player.Rating.Min)
                .Select(player => new RivalRating(player.Name, player.Rating))
                .FirstOrDefault();

            var roleName = assignment.Role ?? role.Role;
            checkedSlots.Add($"{assignment.Position.Code} {roleName}" + (starter is null ? " (empty)" : $" ({starter.Name} {starter.Rating.Display})"));

            foreach (var youth in role.Players.Where(player => player.IsYouth))
            {
                var verdict = Verdict(youth.Rating, starter?.Rating, cover?.Rating);
                if (verdict is null)
                {
                    continue;
                }

                candidates.Add(new CallUpCandidate
                {
                    PlayerId = youth.PlayerId,
                    Name = youth.Name,
                    Team = youth.Team,
                    Slot = assignment.Position.Code,
                    Role = roleName,
                    Rating = youth.Rating,
                    Verdict = verdict.Value,
                    Starter = starter,
                    Cover = cover
                });
            }
        }

        return new CallUps
        {
            Tactic = tactic,
            InPossession = inPossession,
            SlotsChecked = checkedSlots,
            Candidates = candidates
                .GroupBy(candidate => candidate.PlayerId)
                .Select(player => player.OrderBy(candidate => candidate.Verdict).ThenByDescending(candidate => candidate.Rating.Max).First())
                .OrderBy(candidate => candidate.Verdict)
                .ThenByDescending(candidate => candidate.Rating.Max)
                .ThenByDescending(candidate => candidate.Rating.Min)
                .ToList()
        };
    }

    internal static CallUpVerdict? Verdict(Rating youth, Rating? starter, Rating? cover)
    {
        if (starter is not null)
        {
            var against = Compare(youth, starter);
            if (against > 0)
            {
                return CallUpVerdict.BetterThanStarter;
            }

            if (against == 0)
            {
                return CallUpVerdict.LevelWithStarter;
            }
        }

        if (cover is null)
        {
            // An empty slot with no cover: anyone who can play the role fills a gap.
            return starter is null ? CallUpVerdict.BetterThanCover : null;
        }

        return Compare(youth, cover) switch
        {
            > 0 => CallUpVerdict.BetterThanCover,
            0 => CallUpVerdict.LevelWithCover,
            _ => null
        };
    }

    // By the top of the range, then its bottom: a 12-14 is above a 13, below a 14.
    private static int Compare(Rating left, Rating right)
    {
        return left.Max != right.Max ? left.Max.CompareTo(right.Max) : left.Min.CompareTo(right.Min);
    }
}
