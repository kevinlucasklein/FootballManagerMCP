using System.Text.Json.Serialization;
using FootballManager.Infrastructure.Constants;

namespace FootballManager.Infrastructure.Dtos.StaffSearch;

/// <summary>The staff search's own state: the edit button's label, which counts the filter's conditions.</summary>
internal sealed class BridgeStaffSearchStateDto
{
    [JsonPropertyName(StaffSearchConstants.EditFilterLabel)]
    public string? EditFilterLabel { get; set; }
}
