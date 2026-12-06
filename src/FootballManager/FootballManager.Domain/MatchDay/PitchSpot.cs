namespace FootballManager.Domain.MatchDay;

/// <summary>
/// An average spot on the pitch, from the player's own team's view: UpPitch 0 is its own goal line and 100 the
/// opponent's; Across -100 is its left touchline and 100 its right. Approximate: the game's pitch size varies.
/// </summary>
public sealed record PitchSpot(int UpPitch, int Across);
