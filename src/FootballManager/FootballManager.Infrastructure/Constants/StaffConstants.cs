namespace FootballManager.Infrastructure.Constants;

// The user's club's staff, on his contract's club's main team (not Human.Team or Human.Club, which follow the contexts
// other reads pass). StaffAllList is a list of person references the plugin reads one at a time ([index]); each
// department's summary (count, limit, roles, the board's view) is a record of its own.
internal static class StaffConstants
{
    public const string Team = "ContractClub.MainTeam";
    public const string All = "StaffAllList";
    public const string Count = "StaffAllCount";

    public static readonly string[] Departments =
    [
        "StaffCoachingSubGroup", "StaffMedicalSubGroup", "StaffRecruitmentSubGroup"
    ];

    // On a member of staff.
    public const string Job = "JobString";

    public static readonly string[] MemberProperties =
    [
        GameConstants.UniqueId, GameConstants.Name, GameConstants.Age, Job, GameConstants.Personality
    ];

    // His attributes, 1 to 20, by group as his profile shows them: by the game's property and the name it shows.
    public static readonly (string Group, string Property, string Name)[] Attributes =
    [
        ("Coaching", "Attacking", "Attacking"), ("Coaching", "Defending", "Defending"),
        ("Coaching", "CoachingFitness", "Fitness"), ("Coaching", "GoalkeepingCoaching", "Goalkeeping"),
        ("Coaching", "Possession", "Possession"), ("Coaching", "SetPieces", "SetPieces"),
        ("Coaching", "Tactical", "Tactical"), ("Coaching", "Technical", "Technical"),
        ("Coaching", "WorkingWithYoungster", "WorkingWithYoungsters"),
        ("Mental", "Adaptability", "Adaptability"), ("Mental", "Authority", "Authority"),
        ("Mental", "Determination", "Determination"), ("Mental", "Motivating", "Motivating"),
        ("Mental", "PeopleManagement", "PeopleManagement"),
        ("Medical", "Physiotherapy", "Physiotherapy"), ("Medical", "SportsScience", "SportsScience"),
        ("Knowledge", "JudgingPlayerAbility", "JudgingPlayerAbility"),
        ("Knowledge", "JudgingPlayerPotential", "JudgingPlayerPotential"),
        ("Knowledge", "JudgingStaffAbility", "JudgingStaffAbility"),
        ("Knowledge", "TacticalKnowledge", "TacticalKnowledge"), ("Knowledge", "AnalysingData", "AnalysingData"),
        ("Knowledge", "Negotiating", "Negotiating")
    ];

    // The group the user's own profile doesn't show; the game answers it with placeholder values for him.
    public const string UserHiddenGroup = "Knowledge";

    public static string Member(int index)
    {
        return $"{Team}.{All}[{index.ToString(System.Globalization.CultureInfo.InvariantCulture)}]";
    }
}
