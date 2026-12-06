using FootballManager.Domain.Staff;

namespace FootballManager.Application.Services;

/// <summary>
/// What each job the staff search looks for is judged on (attribute names as get_staff gives them), and the job's
/// name on a club's staff list.
/// </summary>
public static class StaffJobs
{
    public static readonly IReadOnlyDictionary<StaffSearchRole, string[]> KeyAttributes = new Dictionary<StaffSearchRole, string[]>
    {
        [StaffSearchRole.HeadCoach] = ["TacticalKnowledge", "JudgingPlayerAbility", "Motivating", "PeopleManagement"],
        [StaffSearchRole.AssistantCoach] = ["TacticalKnowledge", "JudgingPlayerAbility", "Motivating", "PeopleManagement"],
        [StaffSearchRole.HeadOfYouthDevelopment] = ["WorkingWithYoungsters", "JudgingPlayerPotential", "PeopleManagement"],
        [StaffSearchRole.Coach] = ["Attacking", "Defending", "Fitness", "Possession", "Tactical", "Technical"],
        [StaffSearchRole.GoalkeepingCoach] = ["Goalkeeping"],
        [StaffSearchRole.SetPieceCoach] = ["SetPieces"],
        [StaffSearchRole.FitnessCoach] = ["Fitness"],
        [StaffSearchRole.HeadPerformanceAnalyst] = ["AnalysingData", "TacticalKnowledge"],
        [StaffSearchRole.PerformanceAnalyst] = ["AnalysingData", "TacticalKnowledge"],
        [StaffSearchRole.GeneralManager] = ["JudgingPlayerAbility", "JudgingStaffAbility", "Negotiating"],
        [StaffSearchRole.TechnicalDirector] = ["JudgingPlayerAbility", "JudgingPlayerPotential", "JudgingStaffAbility"],
        [StaffSearchRole.Scout] = ["JudgingPlayerAbility", "JudgingPlayerPotential"],
        [StaffSearchRole.RecruitmentAnalyst] = ["JudgingPlayerAbility", "JudgingPlayerPotential", "AnalysingData"],
        [StaffSearchRole.LoanManager] = ["Negotiating", "PeopleManagement"],
        [StaffSearchRole.Physio] = ["Physiotherapy", "SportsScience"],
        [StaffSearchRole.SportsScientist] = ["SportsScience"]
    };

    /// <summary>
    /// Whether a job on the club's staff list is <paramref name="role"/>, or its senior form ("Head Physio",
    /// "Chief Scout"); a youth team's ("Under 19s Assistant Coach") is not.
    /// </summary>
    public static bool IsJob(string? job, string? roleName)
    {
        if (string.IsNullOrWhiteSpace(job) || string.IsNullOrWhiteSpace(roleName))
        {
            return false;
        }

        return string.Equals(job, roleName, StringComparison.OrdinalIgnoreCase)
            || string.Equals(job, $"Head {roleName}", StringComparison.OrdinalIgnoreCase)
            || string.Equals(job, $"Chief {roleName}", StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>The key attributes <paramref name="attributes"/> has (grouped as get_staff gives them), and their average.</summary>
    public static (Dictionary<string, int> Key, decimal? Score) Rate(
        Dictionary<string, Dictionary<string, int>>? attributes, IReadOnlyCollection<string> keys)
    {
        var all = (attributes ?? [])
            .SelectMany(group => group.Value)
            .GroupBy(attribute => attribute.Key)
            .ToDictionary(attribute => attribute.Key, attribute => attribute.First().Value);
        var key = keys.Where(all.ContainsKey).ToDictionary(name => name, name => all[name]);

        return (key, key.Count > 0 ? decimal.Round((decimal)key.Values.Average(), 1) : null);
    }
}
