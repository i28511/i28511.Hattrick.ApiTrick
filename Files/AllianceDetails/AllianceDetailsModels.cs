namespace i28511.Hattrick.ApiTrick.Files.AllianceDetails;

/// <summary>alliancedetails: details of an alliance (the <c>view</c> action).</summary>
public sealed record AllianceDetailsData
{
    /// <summary>The user's supporter tier as Hattrick names it (for example <c>none</c>).</summary>
    public string? UserSupporterTier { get; init; }

    /// <summary>The action the response answers (for example <c>view</c>).</summary>
    public string? ActionType { get; init; }

    /// <summary>The alliance.</summary>
    public required AllianceDetailsAlliance Alliance { get; init; }
}

/// <summary>An alliance.</summary>
public sealed record AllianceDetailsAlliance
{
    /// <summary>Alliance ID.</summary>
    public required long AllianceId { get; init; }

    /// <summary>Alliance name.</summary>
    public string? AllianceName { get; init; }

    /// <summary>Short name.</summary>
    public string? Abbreviation { get; init; }

    /// <summary>Description.</summary>
    public string? Description { get; init; }

    /// <summary>Logo address.</summary>
    public string? LogoUrl { get; init; }

    /// <summary>Name of the top role.</summary>
    public string? TopRole { get; init; }

    /// <summary>User holding the top role (0 when none).</summary>
    public long? TopUserId { get; init; }

    /// <summary>Login name of the user holding the top role.</summary>
    public string? TopLoginName { get; init; }

    /// <summary>When the alliance was created.</summary>
    public DateTime? CreationDate { get; init; }

    /// <summary>Home page address.</summary>
    public string? HomePageUrl { get; init; }

    /// <summary>Number of members.</summary>
    public int? NumberOfMembers { get; init; }

    /// <summary>Membership requests awaiting an answer.</summary>
    public int? AwaitingRequests { get; init; }

    /// <summary>Languages of the alliance.</summary>
    public required IReadOnlyList<AllianceDetailsLanguage> Languages { get; init; }
}

/// <summary>A language of an alliance.</summary>
public sealed record AllianceDetailsLanguage(int LanguageId, string? LanguageName);
