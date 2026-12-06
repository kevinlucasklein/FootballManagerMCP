namespace FootballManager.Domain.Players;

/// <summary>Which of the user's club's teams a squad read is for.</summary>
public enum SquadTeam
{
    /// <summary>The team the user manages.</summary>
    FirstTeam,

    /// <summary>
    /// Every other team of the club (its youth teams, e.g. U21s, U18s, and any reserve or B team): where call-ups come
    /// from.
    /// </summary>
    Youth
}
