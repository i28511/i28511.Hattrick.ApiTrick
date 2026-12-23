using System.Xml.Linq;
using i28511.Hattrick.ApiTrick.Parsing;

namespace i28511.Hattrick.ApiTrick.Files.MatchOrders.V3_1;

/// <summary>Parser for the matchorders 3.1 response to <c>setmatchorder</c>.</summary>
public sealed class MatchOrdersSetResultParser : ChppParser<MatchOrdersSetResult>
{
    /// <inheritdoc/>
    public override string FileName => "matchorders";

    /// <inheritdoc/>
    public override string Version => "3.1";

    /// <inheritdoc/>
    protected override MatchOrdersSetResult Map(XElement root)
    {
        var matchData = root.OptChild("MatchData");
        return new MatchOrdersSetResult
        {
            MatchId = root.OptLong("MatchID"),
            OrdersSet = matchData?.OptBoolAttr("OrdersSet") ?? root.OptBool("OrdersSet"),
            Reason = matchData?.OptStr("Reason") ?? root.OptStr("Reason")
        };
    }
}

/// <summary>Parser for the matchorders 3.1 response to <c>predictratings</c>.</summary>
public sealed class MatchOrdersRatingsPredictionParser : ChppParser<MatchOrdersRatingsPrediction>
{
    /// <inheritdoc/>
    public override string FileName => "matchorders";

    /// <inheritdoc/>
    public override string Version => "3.1";

    /// <inheritdoc/>
    protected override MatchOrdersRatingsPrediction Map(XElement root)
    {
        var data = root.Child("MatchData");
        return new MatchOrdersRatingsPrediction
        {
            MatchId = root.OptLong("MatchID"),
            TacticType = data.OptInt("TacticType"),
            TacticSkill = data.OptInt("TacticSkill"),
            RatingMidfield = data.OptInt("RatingMidfield"),
            RatingRightDef = data.OptInt("RatingRightDef"),
            RatingMidDef = data.OptInt("RatingMidDef"),
            RatingLeftDef = data.OptInt("RatingLeftDef"),
            RatingRightAtt = data.OptInt("RatingRightAtt"),
            RatingMidAtt = data.OptInt("RatingMidAtt"),
            RatingLeftAtt = data.OptInt("RatingLeftAtt")
        };
    }
}
