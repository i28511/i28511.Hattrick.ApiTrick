namespace i28511.Hattrick.ApiTrick.Files.WorldLanguages;

/// <summary>
/// Request for the list of Hattrick languages. The file takes no parameters.
/// </summary>
public sealed record GetWorldLanguagesRequest : HattrickRequest
{
    internal override string FileName => "worldlanguages";
}
