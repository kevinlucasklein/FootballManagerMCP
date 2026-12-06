namespace FootballManager.Api.Responses.MatchDay;

public class LiveMatchResponse
{
    public string? Competition { get; set; }

    /// <summary>E.g. "FirstHalf", "HalfTime", "SecondHalf".</summary>
    public string? Period { get; set; }

    /// <summary>The match clock without added time, e.g. "67:12".</summary>
    public string? Clock { get; set; }

    public int? Minute { get; set; }
    public int? AddedTime { get; set; }
    public bool? IsExtraTime { get; set; }
    public bool UserIsHome { get; set; }

    /// <summary>E.g. "Caersws 1-0 Cardiff Draconians".</summary>
    public string? Score { get; set; }

    /// <summary>Left out when only their side was asked for.</summary>
    public LiveTeamResponse? Us { get; set; }
    /// <summary>Left out when only our side was asked for.</summary>
    public LiveTeamResponse? Them { get; set; }
    public LiveTacticResponse? Tactic { get; set; }
    public List<MatchAdviceResponse> AssistantAdvice { get; set; } = [];
    public List<string> OppositionInstructionSuggestions { get; set; } = [];
    public string? ActionZonesSummary { get; set; }
    public string? LatestCommentary { get; set; }
    public string? Weather { get; set; }
    public MatchOddsResponse? Odds { get; set; }
    public LeagueStandingResponse? Standing { get; set; }
    public List<string> OtherScores { get; set; } = [];
}
