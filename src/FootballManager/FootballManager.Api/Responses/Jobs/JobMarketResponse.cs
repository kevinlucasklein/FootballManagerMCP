namespace FootballManager.Api.Responses.Jobs;

public class JobMarketResponse
{
    public required ManagerProfileResponse Manager { get; set; }

    /// <summary>How many jobs the game lists as available, before any filter or limit.</summary>
    public int TotalAvailable { get; set; }

    /// <summary>How many jobs the user has applied for.</summary>
    public int? Applied { get; set; }

    /// <summary>The jobs listed here.</summary>
    public int Count { get; set; }

    /// <summary>The most attainable first.</summary>
    public List<AvailableJobResponse> Jobs { get; set; } = [];

    /// <summary>The jobs he has applied for, waiting on the club.</summary>
    public List<AppliedJobResponse> AppliedJobs { get; set; } = [];
}
