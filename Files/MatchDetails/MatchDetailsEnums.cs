namespace i28511.Hattrick.ApiTrick.Files.MatchDetails;

/// <summary>Weather during the match (CHPP <c>WeatherID</c>).</summary>
public enum MatchDetailsWeather
{
    /// <summary>Rain.</summary>
    Rain = 0,

    /// <summary>Overcast.</summary>
    Overcast = 1,

    /// <summary>Partially cloudy.</summary>
    PartiallyCloudy = 2,

    /// <summary>Sunny.</summary>
    Sunny = 3
}

/// <summary>Card type (CHPP <c>BookingType</c>).</summary>
public enum MatchDetailsBookingType
{
    /// <summary>Yellow card.</summary>
    Yellow = 1,

    /// <summary>Red card.</summary>
    Red = 2
}

/// <summary>Injury type (CHPP <c>InjuryType</c>).</summary>
public enum MatchDetailsInjuryType
{
    /// <summary>Bruise (plaster).</summary>
    Bruise = 1,

    /// <summary>Injury.</summary>
    Injury = 2
}
