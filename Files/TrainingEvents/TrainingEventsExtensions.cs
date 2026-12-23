using i28511.Hattrick.ApiTrick.Files.TrainingEvents;

namespace i28511.Hattrick.ApiTrick;

/// <summary>Registration of the trainingevents file.</summary>
public static class TrainingEventsExtensions
{
    /// <summary>Adds the trainingevents provider (<see cref="ITrainingEventsProvider"/>), version 1.3.</summary>
    public static IHattrickApiBuilder AddTrainingEventsFile(this IHattrickApiBuilder builder) =>
        builder.AddChppFile<ITrainingEventsProvider, TrainingEventsProvider, TrainingEventsData, i28511.Hattrick.ApiTrick.Files.TrainingEvents.V1_3.TrainingEventsParser>();
}
