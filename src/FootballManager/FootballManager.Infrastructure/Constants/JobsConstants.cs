namespace FootballManager.Infrastructure.Constants;

// The jobs screen and the manager's profile, on the user's manager with the user's manager and team as contexts
// (without them the lists aren't sent). Each job is a team without a manager.
internal static class JobsConstants
{
    public const string AvailableJobs = "ManagerAvailableJobsList";
    public const string AppliedCount = "ManagerAppliedJobsCount";
    public const string History = "JobHistory";

    // On the manager.
    public const string IsUnemployed = "IsUnemployed";
    public const string Job = "JobString";
    public const string Club = "Club.Name";
    public const string ClubDivision = "Club.Division.Name";
    public const string ClubReputation = "Club.Reputation";

    // A person's reputation on the 0 to 10,000 scale clubs use. "Reputation" itself is the profile's star band.
    public const string Reputation = "NonPlayerDisplayableReputation";
    public const string TacticalStyle = "MostLikelyTacticalStyle";

    public static readonly string[] ManagerProperties =
    [
        GameConstants.Name, GameConstants.Age, IsUnemployed, Job, Club, ClubDivision, ClubReputation, Reputation,
        TacticalStyle, Personality, Languages, AppliedCount
    ];

    public const string Personality = "Personality";
    public const string Languages = "LanguagesSpokenText";

    // His coaching and mental attributes, 1 to 20, as his profile lists them (it shows each as a band: 1 to 3 is
    // "Unsuited", 4 "Reasonable"), by the game's property and the name the profile gives it.
    public static readonly (string Property, string Name)[] Attributes =
    [
        ("Attacking", "Attacking"), ("Defending", "Defending"), ("CoachingFitness", "Fitness"),
        ("GoalkeepingCoaching", "Goalkeeping"), ("Possession", "Possession"), ("SetPieces", "SetPieces"),
        ("Tactical", "Tactical"), ("Technical", "Technical"), ("WorkingWithYoungster", "WorkingWithYoungsters"),
        ("Adaptability", "Adaptability"), ("Authority", "Authority"), ("Determination", "Determination"),
        ("Motivating", "Motivating"), ("PeopleManagement", "PeopleManagement")
    ];

    // On a job: its team, and the team's club, league and nation.
    public const string TeamId = "Team.UniqueId";
    public const string Team = "Team.Name";
    public const string Division = "Team.Division.Name";
    public const string Nation = "Team.Nation.Name";
    public const string LeaguePosition = "Team.LeaguePosition";
    public const string TeamClubReputation = "Team.Club.Reputation";
    public const string DivisionReputation = "Team.Division.Reputation";

    public static readonly string[] JobProperties =
    [
        TeamId, Team, Division, Nation, LeaguePosition, TeamClubReputation, DivisionReputation
    ];

    // On a history entry.
    public const string Season = "ManagerHistoryYear";
    public const string HistoryTeam = "ManagerHistoryTeam.Name";
    public const string HistoryDivision = "ManagerHistoryLeague.Name";
    public const string HistoryPosition = "ManagerHistoryPosition";
    public const string Trophies = "ManagerHistoryTrophies";
    public const string Awards = "ManagerHistoryAwards";

    public static readonly string[] HistoryProperties =
    [
        Season, HistoryTeam, HistoryDivision, HistoryPosition, Trophies, Awards
    ];
}
