using i28511.Hattrick.ApiTrick.Enums;
using i28511.Hattrick.OAuth.Models;

namespace i28511.Hattrick.ApiTrick.Files.Training;

/// <summary>
/// Write action <c>training/setTraining</c>: sets the training type, intensity and stamina share. Needs the
/// extended permission <c>set_training</c> (<see cref="ChppWriteActions.SetTraining"/>); the response is the
/// training after the change.
/// </summary>
public sealed record SetTrainingRequest : HattrickRequest
{
    internal override string FileName => "training";

    internal override OAuthScope? RequiredScope => ChppWriteActions.SetTraining.RequiredScope;

    /// <summary>The CHPP action: <c>setTraining</c>.</summary>
    [QueryParameter("actionType")]
    public string ActionType => ChppWriteActions.SetTraining.ActionType;

    /// <summary>Team ID. Null uses the user's primary team.</summary>
    [QueryParameter("teamId")]
    public long? TeamId { get; init; }

    /// <summary>New training type. Null keeps the current one.</summary>
    [QueryParameter("trainingType")]
    public TrainingType? TrainingType { get; init; }

    /// <summary>New training intensity, 0 to 100. Null keeps the current one.</summary>
    [QueryParameter("trainingLevel")]
    public int? TrainingLevel { get; init; }

    /// <summary>New stamina share, 10 to 100 (percent). Null keeps the current one.</summary>
    [QueryParameter("trainingLevelStamina")]
    public int? StaminaTrainingPart { get; init; }
}
