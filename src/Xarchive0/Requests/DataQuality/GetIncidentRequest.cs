namespace Xarchive0.Requests.DataQuality;

/// <summary>
/// The inputs of the GetIncident operation.
/// </summary>
public sealed record GetIncidentRequest
{
    /// <summary>
    /// Incident ID
    /// </summary>
    public required string Id { get; init; }
}
