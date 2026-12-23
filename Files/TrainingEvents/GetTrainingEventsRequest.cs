namespace i28511.Hattrick.ApiTrick.Files.TrainingEvents;

/// <summary>Request for the trainingevents file: the skill changes of a player.</summary>
public sealed record GetTrainingEventsRequest : HattrickRequest
{
    internal override string FileName => "trainingevents";

    /// <summary>Player ID (mandatory for CHPP).</summary>
    [QueryParameter("playerID")]
    public long? PlayerId { get; init; }
}
