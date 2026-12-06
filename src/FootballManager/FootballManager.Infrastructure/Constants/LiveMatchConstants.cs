namespace FootballManager.Infrastructure.Constants;

// The match being played, as the game's match screen binds it: a root of its own ("Match") that is there only during
// a match. Each side's numbers take the context isHomeTeam; the summary (its dugout timeline) and the user's
// in-match tactic take the user's contexts.
internal static class LiveMatchConstants
{
    public const string Root = "Match";

    // On the user's manager: true during his team's match, null otherwise (as the plugin's write guard reads it).
    public const string IsLive = "Team.NextFixture.IsLiveMatch";

    public const string Period = "MatchStatePeriod";
    public const string Clock = "MatchTimeWithoutAddedTime";
    public const string AddedTime = "MatchInjuryTime";
    public const string IsExtraTime = "IsInExtraTime";
    public const string HomeScore = "HomeScore";
    public const string AwayScore = "AwayScore";
    public const string HomeName = "HomeTeam." + GameConstants.Name;
    public const string AwayName = "AwayTeam." + GameConstants.Name;
    public const string UserIsHome = "IsHomeTeamHuman";
    public const string Competition = "Competition." + GameConstants.Name;
    public const string Weather = "Weather.WeatherDescriptionString";
    public const string Odds = "Odds";
    public const string Commentary = "MatchHighlightCommentary";
    public const string AssistantAdvice = "MatchDugoutTimelineEvents";
    public const string ActionZones = "ActionZonesVisualisation";
    public const string Standing = "MatchLiveLeagueTableHumanTeamRow";

    public static readonly string[] Summary =
    [
        Period, Clock, AddedTime, IsExtraTime, HomeScore, AwayScore, HomeName, AwayName, UserIsHome, Competition, Weather,
        Odds, Commentary, AssistantAdvice, ActionZones, Standing
    ];

    // The user's tactic in the match.
    public const string TacticName = "Tactic.CurrentTacticSlotName";
    public const string Mentality = "Tactic.MentalityString";
    public const string Effectiveness = "Tactic.TacticalEffectiveness.OverallEffectiveness";
    public const string SubsRemaining = "Tactic.SubsRemaining";
    public const string StoppagesRemaining = "Tactic.StoppagesRemaining";
    public const string OppositionSuggestions = "Tactic.AllOppositionInstructionSuggestions";

    public static readonly string[] Tactic =
    [
        TacticName, Mentality, Effectiveness, SubsRemaining, StoppagesRemaining, OppositionSuggestions
    ];

    // One side's team numbers (context isHomeTeam). AverageRating is AverageRatingFloat times 100: left out.
    public const string IsHomeTeam = "isHomeTeam";
    public const string TeamStats = "Stats";
    public static readonly string[] TeamStatsLeftOut = ["AverageRating"];

    // Each side's players in the match, the bench included: position (0 on the bench), selection index (-1 on the
    // bench) and numbers.
    public const string HomePlayers = "MatchHomeTeamPlayers";
    public const string AwayPlayers = "MatchAwayTeamPlayers";
    public const string LineId = "Player." + GameConstants.UniqueId;
    public const string LineName = "Player." + GameConstants.Name;
    public const string LinePosition = "Position";
    public const string LineSelectionIndex = "PlayerTeamSelectionIndex";
    public const string LineYellowCard = "YellowCardedInMatch";
    public const string LineRedCard = "RedCardedInMatch";

    // The numbers read for each player, by the game's names.
    public static readonly string[] PlayerStats =
    [
        "Goals", "Assists", "ShotAttempts", "ShotsOnTarget", "ExpectedGoals", "ExpectedAssists", "KeyPasses",
        "ChancesCreated", "ClearCutChances", "PassAttempts", "PassCompleted", "ProgressivePasses", "OpenPlayFinalThirdPasses",
        "CrossAttempts", "CrossesCompleted", "DribblesMade", "TackleAttempts", "TackleCompleted", "KeyTackles",
        "Interceptions", "Clearances", "PossessionWon", "PossessionLost", "PressuresCompleted", "AerialDuelsAttempted",
        "AerialDuelsCompleted", "FoulsMade", "FoulsAgainst", "GoalMistakes", "DistanceRan", "Sprints", "ShotsFaced",
        "TotalSaves", "Conceded"
    ];

    public static readonly string[] Line =
    [
        LineId, LineName, LinePosition, LineSelectionIndex, LineYellowCard, LineRedCard, .. PlayerStats
    ];

    // Every player of both sides in the match, with his state.
    public const string Players = "MatchPlayers";
    public const string StateId = "player.Person." + GameConstants.UniqueId;
    public const string Condition = "player.Condition";
    public const string ConditionText = "player.ConditionString";
    public const string Rating = "player.MatchRating";
    public const string Sharpness = "player.Sharpness";
    public const string Morale = "player.Morale";
    public const string BodyLanguage = "player.BodyLanguage.InteractionBodyLanguageString";
    public const string Performance = "player.Performance";
    public const string Injury = "player.MatchInjuryType";
    public const string CameOn = "player.CameOnMinute";
    public const string CameOff = "player.CameOffMinute";

    public static readonly string[] State =
    [
        StateId, Condition, ConditionText, Rating, Sharpness, Morale, BodyLanguage, Performance, Injury, CameOn, CameOff
    ];

    // Each side's average positions, from its own view: X across (positive to its right), Y along (its own goal
    // negative). The pitch is taken as 105 by 68.
    public static string AveragePositions(bool home, bool inPossession) =>
        $"{(home ? "Home" : "Away")}AveragePositionMap.{(inPossession ? "InPossession" : "OutOfPossession")}PlayerData";

    public const string SpotId = "player." + GameConstants.UniqueId;
    public const string Spot = "AveragePosition";
    public static readonly string[] SpotProps = [SpotId, Spot];
    public const double HalfLength = 52.5;
    public const double HalfWidth = 34;

    // The round's matches, this one included.
    public const string OtherScores = "MatchLatestScores";
    public static readonly string[] OtherScoreProps = [HomeName, AwayName, HomeScore, AwayScore];

    public const int MaxPlayers = 30;
}
