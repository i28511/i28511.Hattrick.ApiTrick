namespace i28511.Hattrick.ApiTrick.Files.LadderList;

/// <summary>ladderlist: the ladders the user's team plays in.</summary>
public sealed record LadderListData
{
    /// <summary>The ladders.</summary>
    public required IReadOnlyList<LadderListLadder> Ladders { get; init; }
}

/// <summary>A ladder and the team's standing in it.</summary>
public sealed record LadderListLadder
{
    /// <summary>Ladder ID.</summary>
    public required long LadderId { get; init; }

    /// <summary>Ladder name.</summary>
    public string? Name { get; init; }

    /// <summary>The team's position.</summary>
    public int? Position { get; init; }

    /// <summary>When the team's next ladder match is.</summary>
    public DateTime? NextMatchDate { get; init; }

    /// <summary>Matches won.</summary>
    public int? Wins { get; init; }

    /// <summary>Matches lost.</summary>
    public int? Lost { get; init; }
}
