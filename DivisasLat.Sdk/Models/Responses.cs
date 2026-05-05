using System.Text.Json.Serialization;

namespace DivisasLat.Sdk.Models;

public record RateData(
    [property: JsonPropertyName("currency_code")] string CurrencyCode,
    [property: JsonPropertyName("buy")] double Buy,
    [property: JsonPropertyName("sell")] double Sell
);

public record TodayRatesResponse(
    [property: JsonPropertyName("country")] string Country,
    [property: JsonPropertyName("base_currency")] string BaseCurrency,
    [property: JsonPropertyName("date")] string Date,
    [property: JsonPropertyName("source")] string Source,
    [property: JsonPropertyName("cached")] bool Cached,
    [property: JsonPropertyName("rate")] RateData Rate,
    [property: JsonPropertyName("rates")] Dictionary<string, RateData>? Rates = null
);

public record CurrencyAmount(
    [property: JsonPropertyName("currency")] string Currency,
    [property: JsonPropertyName("amount")] double Amount
);

public record ConversionResponse(
    [property: JsonPropertyName("from")] CurrencyAmount From,
    [property: JsonPropertyName("to")] CurrencyAmount To,
    [property: JsonPropertyName("amount")] double Amount,
    [property: JsonPropertyName("result")] double Result,
    [property: JsonPropertyName("effective_rate")] double EffectiveRate,
    [property: JsonPropertyName("via")] string Via,
    [property: JsonPropertyName("date")] string Date,
    [property: JsonPropertyName("note")] string Note
);

public record HistoricalRateResponse(
    [property: JsonPropertyName("country")] string Country,
    [property: JsonPropertyName("base_currency")] string BaseCurrency,
    [property: JsonPropertyName("currency")] string Currency,
    [property: JsonPropertyName("from")] string From,
    [property: JsonPropertyName("to")] string To,
    [property: JsonPropertyName("data")] Dictionary<string, RateData> Data
);

public record StatsResponse(
    [property: JsonPropertyName("country")] string Country,
    [property: JsonPropertyName("base_currency")] string BaseCurrency,
    [property: JsonPropertyName("currency")] string Currency,
    [property: JsonPropertyName("period")] string Period,
    [property: JsonPropertyName("min")] RateData Min,
    [property: JsonPropertyName("max")] RateData Max,
    [property: JsonPropertyName("avg")] RateData Avg
);

public record ForecastResponse(
    [property: JsonPropertyName("country")] string Country,
    [property: JsonPropertyName("base_currency")] string BaseCurrency,
    [property: JsonPropertyName("currency")] string Currency,
    [property: JsonPropertyName("forecast")] Dictionary<string, RateData> Forecast
);

public record PercentileResponse(
    [property: JsonPropertyName("country")] string Country,
    [property: JsonPropertyName("base_currency")] string BaseCurrency,
    [property: JsonPropertyName("currency")] string Currency,
    [property: JsonPropertyName("period")] string Period,
    [property: JsonPropertyName("percentile")] double Percentile
);

public record ErrorResponse(
    [property: JsonPropertyName("error")] string Error,
    [property: JsonPropertyName("docs")] string Docs
);
