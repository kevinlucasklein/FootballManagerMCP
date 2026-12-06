using System.Text.Json;
using System.Text.Json.Serialization;
using FootballManager.Infrastructure.Constants;

namespace FootballManager.Infrastructure.Dtos.LiveMatch;

internal sealed class BridgeLeagueRowDto
{
    public int? TablePosition { get; set; }
    public int? LeagueGamesPlayed { get; set; }
    public int? LeagueGamesWon { get; set; }
    public int? LeagueGamesDrawn { get; set; }
    public int? LeagueGamesLost { get; set; }
    public int? LeagueGoalsFor { get; set; }
    public int? LeagueGoalsAgainst { get; set; }
    public int? LeaguePoints { get; set; }
}
