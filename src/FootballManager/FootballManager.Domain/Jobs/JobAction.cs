namespace FootballManager.Domain.Jobs;

/// <summary>What the user's manager can do about an open job, from the team's menu in the game.</summary>
public enum JobAction
{
    /// <summary>"Apply For Job": the club adds him to its candidates.</summary>
    Apply,

    /// <summary>
    /// "Declare Interest In Job": the media hear of it and so does the club; his own club may not take it well.
    /// </summary>
    DeclareInterest
}
