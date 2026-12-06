namespace FootballManager.Domain.Jobs;

/// <summary>
/// How a job sits against the manager's reputation, the first thing a board weighs. A rough guide: the board also
/// looks at his badges, record and what he'd promise at interview.
/// </summary>
public enum JobFit
{
    /// <summary>A national team, or a club the game gives no reputation.</summary>
    Unknown,

    /// <summary>The club's standing is no higher than his.</summary>
    Comfortable,

    /// <summary>A little above him: a board could well take him.</summary>
    Realistic,

    /// <summary>Well above him: it would take a strong interview or a good run of results.</summary>
    Stretch,

    /// <summary>Far above him: very unlikely for now.</summary>
    LongShot
}
