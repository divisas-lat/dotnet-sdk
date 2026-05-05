namespace DivisasLat.Sdk.Enums;

/// <summary>
/// Supported countries in Divisas.lat
/// </summary>
public enum Country
{
    Guatemala,
    Honduras,
    ElSalvador,
    CostaRica,
    Nicaragua,
    Mexico,
    RepublicaDominicana
}

public static class CountryExtensions
{
    public static string ToCode(this Country country)
    {
        return country switch
        {
            Country.Guatemala => "GT",
            Country.Honduras => "HN",
            Country.ElSalvador => "SV",
            Country.CostaRica => "CR",
            Country.Nicaragua => "NI",
            Country.Mexico => "MX",
            Country.RepublicaDominicana => "DO",
            _ => throw new System.ArgumentOutOfRangeException(nameof(country), country, null)
        };
    }
}
