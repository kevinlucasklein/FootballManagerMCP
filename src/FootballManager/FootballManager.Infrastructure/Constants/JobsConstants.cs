namespace FootballManager.Infrastructure.Constants;

// The jobs screen and the manager's profile, on the user's manager with the user's manager and team as contexts
// (without them the lists aren't sent). Each job is a team without a manager.
internal static class JobsConstants
{
    public const string AvailableJobs = "ManagerAvailableJobsList";

    // Every job in the game, each with its status. The game lists the user's applications first, then the open jobs,
    // then the filled ones (2,900 or so, slow to read whole): the first applied + available rows hold the first two.
    public const string AllJobs = "ManagerAllJobsList";
    public const string AppliedStatus = "Applied";
    public const string AppliedCount = "ManagerAppliedJobsCount";
    public const string History = "JobHistory";

    // On the manager. His club is read as his contract's: Human.Club follows the "Club" context, which reading another
    // club passes, and would then read that club.
    public const string IsUnemployed = "IsUnemployed";
    public const string Job = "JobString";
    public const string Club = "ContractClub.Name";
    public const string ClubDivision = "ContractClub.Division.Name";
    public const string ClubReputation = "ContractClub.Reputation";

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

    // An open job's team menu (game.Actions with the team as its record) offers these FM.GamePlugin.ActionID
    // values: one entry each, sending EventFmxDoAction with the payload the game built, its confirmation included.
    // The menu is only read for the team at its place in the list ([index]): the game doesn't answer it through a
    // [Team.UniqueId=...] lookup.
    public const uint ApplyAction = 1801935176;
    public const uint DeclareInterestAction = 1983989850;

    public static uint ActionIdOf(Domain.Jobs.JobAction action)
    {
        return action == Domain.Jobs.JobAction.Apply ? ApplyAction : DeclareInterestAction;
    }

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
