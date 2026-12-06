using FootballManager.Domain.Staff;

namespace FootballManager.Infrastructure.Constants;

// The game's staff search: the person search of type 2, on the user's manager. Its filter holds a rule for the staff
// role, one for employment and one for reputation, edited like the player search's (PlayerSearchConstants' events),
// except that its reset doesn't clear them: each rule is switched on or off. The game builds the search once its
// screen has been opened; before that a read of it doesn't answer.
internal static class StaffSearchConstants
{
    public const int SearchType = 2;

    public const string Search = "HumanPersonSearch";
    public const string Filter = Search + ".PersonFilter";
    public const string Results = Search + ".PersonList";

    // "Edit Search (3)": how many conditions the filter holds.
    public const string EditFilterLabel = "EditFilterString";

    public const string RoleRule = Filter + ".FilterRuleStaffRole";
    public const string EmploymentRule = Filter + ".FilterRuleEmployed";
    public const string ReputationRule = Filter + ".FilterRuleWorldReputation";

    // The employment rule's "No": out of work.
    public const long OutOfWork = 1;

    // On a person found.
    public const string Club = "ContractClub.Name";
    public const string IsUnemployed = "IsUnemployed";
    public const string Reputation = "NonPlayerDisplayableReputation";

    public static readonly string[] CandidateProperties =
    [
        GameConstants.UniqueId, GameConstants.Name, GameConstants.Age, StaffConstants.Job, Club, IsUnemployed, Reputation,
        .. StaffConstants.Attributes.Select(attribute => attribute.Property)
    ];

    // The role rule's value for each job, as its list gives them.
    public static readonly IReadOnlyDictionary<StaffSearchRole, long> RoleIds = new Dictionary<StaffSearchRole, long>
    {
        [StaffSearchRole.HeadCoach] = 16,
        [StaffSearchRole.AssistantCoach] = 20,
        [StaffSearchRole.HeadOfYouthDevelopment] = 64,
        [StaffSearchRole.Coach] = 2,
        [StaffSearchRole.GoalkeepingCoach] = 34,
        [StaffSearchRole.SetPieceCoach] = 22,
        [StaffSearchRole.FitnessCoach] = 26,
        [StaffSearchRole.HeadPerformanceAnalyst] = 62,
        [StaffSearchRole.PerformanceAnalyst] = 60,
        [StaffSearchRole.GeneralManager] = 10,
        [StaffSearchRole.TechnicalDirector] = 88,
        [StaffSearchRole.Scout] = 14,
        [StaffSearchRole.RecruitmentAnalyst] = 58,
        [StaffSearchRole.LoanManager] = 86,
        [StaffSearchRole.Physio] = 12,
        [StaffSearchRole.SportsScientist] = 48
    };

    // The reputation rule's value for each level ("at least" is its comparison).
    public static readonly IReadOnlyDictionary<StaffReputation, long> ReputationIds = new Dictionary<StaffReputation, long>
    {
        [StaffReputation.Minimal] = 1,
        [StaffReputation.Nominal] = 11,
        [StaffReputation.Decent] = 12,
        [StaffReputation.Okay] = 13,
        [StaffReputation.FairlyGood] = 14,
        [StaffReputation.Good] = 15,
        [StaffReputation.VeryGood] = 16,
        [StaffReputation.Superb] = 17,
        [StaffReputation.Exceptional] = 19
    };
}
