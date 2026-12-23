using i28511.Hattrick.ApiTrick.Files.Training;

namespace i28511.Hattrick.ApiTrick;

/// <summary>Registration of the training file.</summary>
public static class TrainingExtensions
{
    /// <summary>Adds the training provider (<see cref="ITrainingProvider"/>), version 2.3.</summary>
    public static IHattrickApiBuilder AddTrainingFile(this IHattrickApiBuilder builder) =>
        builder.AddChppFile<ITrainingProvider, TrainingProvider, TrainingData, i28511.Hattrick.ApiTrick.Files.Training.V2_3.TrainingParser>();
}
