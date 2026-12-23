namespace i28511.Hattrick.ApiTrick.Files.Training;

/// <summary>Request for the training file (reading, <c>actionType=view</c>): the training settings of a team.</summary>
public sealed record GetTrainingRequest : HattrickRequest
{
    internal override string FileName => "training";

    /// <summary>The CHPP action: always <c>view</c> for reading.</summary>
    [QueryParameter("actionType")]
    public string ActionType => "view";

    /// <summary>Team ID. Null uses the authenticated user's primary team.</summary>
    [QueryParameter("teamId")]
    public long? TeamId { get; init; }
}
