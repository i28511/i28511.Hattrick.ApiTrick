using i28511.Hattrick.ApiTrick.Files.Challenges;

namespace i28511.Hattrick.ApiTrick;

/// <summary>Registration of the challenges file.</summary>
public static class ChallengesExtensions
{
    /// <summary>Adds the challenges provider (<see cref="IChallengesProvider"/>), version 1.6.</summary>
    public static IHattrickApiBuilder AddChallengesFile(this IHattrickApiBuilder builder) =>
        builder.AddChppFile<IChallengesProvider, ChallengesProvider, ChallengesData, i28511.Hattrick.ApiTrick.Files.Challenges.V1_6.ChallengesParser>();
}
