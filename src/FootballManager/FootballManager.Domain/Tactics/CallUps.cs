namespace FootballManager.Domain.Tactics;

/// <summary>
/// The youth and reserve players who would improve the active tactic: for each slot of its lineup, those who rate
/// above or level with the starter, or with the best cover not in the eleven, in the slot's role.
/// </summary>
public class CallUps
{
    public string? Tactic { get; set; }
    public bool InPossession { get; set; }

    /// <summary>Best first: those who beat a starter, then those level with one, then those who beat the cover.</summary>
    public List<CallUpCandidate> Candidates { get; set; } = [];

    /// <summary>The slots checked, e.g. "DCL Central Defender (Paul Maloney 14)".</summary>
    public List<string> SlotsChecked { get; set; } = [];
}
