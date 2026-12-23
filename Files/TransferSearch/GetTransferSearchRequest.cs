using i28511.Hattrick.ApiTrick.Enums;

namespace i28511.Hattrick.ApiTrick.Files.TransferSearch;

/// <summary>
/// Request for the transfersearch file: players on the transfer market. Unset criteria are not sent.
/// Note: the server accepts an age range of at most one year (<c>ageMax - ageMin &lt;= 1</c>); a wider range
/// makes CHPP return error 10 on <c>ageMin</c>.
/// </summary>
public sealed record GetTransferSearchRequest : HattrickRequest
{
    internal override string FileName => "transfersearch";

    /// <summary>Minimum age in years. <c>AgeMax - AgeMin</c> must be 0 or 1, or CHPP returns error 10.</summary>
    [QueryParameter("ageMin")]
    public int? AgeMin { get; init; }

    /// <summary>Minimum days past <see cref="AgeMin"/> (0-111).</summary>
    [QueryParameter("ageDaysMin")]
    public int? AgeDaysMin { get; init; }

    /// <summary>Maximum age in years. <c>AgeMax - AgeMin</c> must be 0 or 1, or CHPP returns error 10.</summary>
    [QueryParameter("ageMax")]
    public int? AgeMax { get; init; }

    /// <summary>Maximum days past <see cref="AgeMax"/> (0-111).</summary>
    [QueryParameter("ageDaysMax")]
    public int? AgeDaysMax { get; init; }

    /// <summary>Skill of search criterion 1.</summary>
    [QueryParameter("skillType1")]
    public SkillType? SkillType1 { get; init; }

    /// <summary>Minimum level of <see cref="SkillType1"/>.</summary>
    [QueryParameter("minSkillValue1")]
    public int? MinSkillValue1 { get; init; }

    /// <summary>Maximum level of <see cref="SkillType1"/>.</summary>
    [QueryParameter("maxSkillValue1")]
    public int? MaxSkillValue1 { get; init; }

    /// <summary>Skill of search criterion 2.</summary>
    [QueryParameter("skillType2")]
    public SkillType? SkillType2 { get; init; }

    /// <summary>Minimum level of <see cref="SkillType2"/>.</summary>
    [QueryParameter("minSkillValue2")]
    public int? MinSkillValue2 { get; init; }

    /// <summary>Maximum level of <see cref="SkillType2"/>.</summary>
    [QueryParameter("maxSkillValue2")]
    public int? MaxSkillValue2 { get; init; }

    /// <summary>Skill of search criterion 3.</summary>
    [QueryParameter("skillType3")]
    public SkillType? SkillType3 { get; init; }

    /// <summary>Minimum level of <see cref="SkillType3"/>.</summary>
    [QueryParameter("minSkillValue3")]
    public int? MinSkillValue3 { get; init; }

    /// <summary>Maximum level of <see cref="SkillType3"/>.</summary>
    [QueryParameter("maxSkillValue3")]
    public int? MaxSkillValue3 { get; init; }

    /// <summary>Skill of search criterion 4.</summary>
    [QueryParameter("skillType4")]
    public SkillType? SkillType4 { get; init; }

    /// <summary>Minimum level of <see cref="SkillType4"/>.</summary>
    [QueryParameter("minSkillValue4")]
    public int? MinSkillValue4 { get; init; }

    /// <summary>Maximum level of <see cref="SkillType4"/>.</summary>
    [QueryParameter("maxSkillValue4")]
    public int? MaxSkillValue4 { get; init; }

    /// <summary>Specialty the players must have.</summary>
    [QueryParameter("specialty")]
    public SpecialtyType? Specialty { get; init; }

    /// <summary>Native country (country ID, not league ID).</summary>
    [QueryParameter("nativeCountryId")]
    public long? NativeCountryId { get; init; }

    /// <summary>Minimum TSI.</summary>
    [QueryParameter("tsiMin")]
    public int? TsiMin { get; init; }

    /// <summary>Maximum TSI.</summary>
    [QueryParameter("tsiMax")]
    public int? TsiMax { get; init; }

    /// <summary>Minimum asking price or current bid, in the user's currency.</summary>
    [QueryParameter("priceMin")]
    public decimal? PriceMin { get; init; }

    /// <summary>Maximum asking price or current bid, in the user's currency.</summary>
    [QueryParameter("priceMax")]
    public decimal? PriceMax { get; init; }

    /// <summary>Results per page (CHPP default 25, maximum 100).</summary>
    [QueryParameter("pageSize")]
    public int? PageSize { get; init; }

    /// <summary>Page of results, starting at 0.</summary>
    [QueryParameter("pageIndex")]
    public int? PageIndex { get; init; }
}
