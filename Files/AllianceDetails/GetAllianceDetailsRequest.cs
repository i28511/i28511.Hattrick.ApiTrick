namespace i28511.Hattrick.ApiTrick.Files.AllianceDetails;

/// <summary>Request for the alliancedetails file: details of an alliance (federation).</summary>
public sealed record GetAllianceDetailsRequest : HattrickRequest
{
    internal override string FileName => "alliancedetails";

    /// <summary>
    /// What to return. CHPP values: <c>view</c> (default: the alliance details, the response this library maps),
    /// <c>members</c> (the member list), <c>membersSubset</c> (members whose name starts with a letter) and
    /// <c>roles</c> (the alliance roles). Other values change the response; only the <c>view</c> data is mapped.
    /// </summary>
    [QueryParameter("actionType")]
    public string? ActionType { get; init; }

    /// <summary>Alliance ID. When null, the user's own alliance.</summary>
    [QueryParameter("allianceID")]
    public long? AllianceId { get; init; }

    /// <summary>For <c>members</c>: only members currently online.</summary>
    [QueryParameter("onlyOnline")]
    public bool? OnlyOnline { get; init; }

    /// <summary>For <c>members</c>: zero-based page of members.</summary>
    [QueryParameter("pageIndex")]
    public int? PageIndex { get; init; }

    /// <summary>For <c>members</c>: only members with this role.</summary>
    [QueryParameter("roleID")]
    public long? RoleId { get; init; }
}
