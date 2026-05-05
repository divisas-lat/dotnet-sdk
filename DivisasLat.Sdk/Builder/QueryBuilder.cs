using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using DivisasLat.Sdk.Enums;
using DivisasLat.Sdk.Models;

namespace DivisasLat.Sdk.Builder;

public class QueryBuilder
{
    private readonly DivisasClient _client;
    private Country? _country;
    private Currency? _currency;

    internal QueryBuilder(DivisasClient client)
    {
        _client = client;
    }

    public QueryBuilder ForCountry(Country country)
    {
        _country = country;
        return this;
    }

    public QueryBuilder WithCurrency(Currency currency)
    {
        _currency = currency;
        return this;
    }

    private string GetCountryCode()
    {
        if (_country == null)
        {
            throw new InvalidOperationException("Country is required. Call ForCountry() first.");
        }
        return _country.Value.ToCode();
    }

    public Task<TodayRatesResponse> GetTodayAsync(CancellationToken cancellationToken = default)
    {
        var countryCode = GetCountryCode();
        var endpoint = _currency.HasValue 
            ? $"{countryCode}/rates/{_currency.Value}"
            : $"{countryCode}/rates";
            
        return _client.RequestAsync<TodayRatesResponse>(endpoint, new Dictionary<string, string>(), cancellationToken);
    }

    public Task<ConversionResponse> ConvertAsync(Currency targetCurrency, double amount, CancellationToken cancellationToken = default)
    {
        var endpoint = $"{GetCountryCode()}/rates/convert";
        var query = new Dictionary<string, string>
        {
            { "to", targetCurrency.ToString() },
            { "amount", amount.ToString(CultureInfo.InvariantCulture) }
        };
        
        // C# compiler ToString on enum works perfectly here
        if (_currency.HasValue)
        {
            query.Add("from", _currency.Value.ToString());
        }

        return _client.RequestAsync<ConversionResponse>(endpoint, query, cancellationToken);
    }

    public Task<HistoricalRateResponse> GetHistoryAsync(string startDate, string endDate, CancellationToken cancellationToken = default)
    {
        if (!_currency.HasValue)
        {
            throw new InvalidOperationException("Currency is required for historical data. Call WithCurrency() first.");
        }

        var endpoint = $"{GetCountryCode()}/rates/history";
        var query = new Dictionary<string, string>
        {
            { "currency", _currency.Value.ToString() }
        };
        
        if (!string.IsNullOrWhiteSpace(startDate)) query.Add("from", startDate);
        if (!string.IsNullOrWhiteSpace(endDate)) query.Add("to", endDate);

        return _client.RequestAsync<HistoricalRateResponse>(endpoint, query, cancellationToken);
    }

    public Task<StatsResponse> GetStatsAsync(string period = "30d", CancellationToken cancellationToken = default)
    {
        var endpoint = $"{GetCountryCode()}/rates/stats";
        var query = new Dictionary<string, string>
        {
            { "period", period }
        };
        
        if (_currency.HasValue)
        {
            query.Add("currency", _currency.Value.ToString());
        }

        return _client.RequestAsync<StatsResponse>(endpoint, query, cancellationToken);
    }

    public Task<ForecastResponse> GetForecastAsync(int days = 7, CancellationToken cancellationToken = default)
    {
        var endpoint = $"{GetCountryCode()}/rates/forecast";
        var query = new Dictionary<string, string>
        {
            { "days", days.ToString() }
        };
        
        if (_currency.HasValue)
        {
            query.Add("currency", _currency.Value.ToString());
        }

        return _client.RequestAsync<ForecastResponse>(endpoint, query, cancellationToken);
    }

    public Task<PercentileResponse> GetPercentileAsync(string period = "1y", CancellationToken cancellationToken = default)
    {
        var endpoint = $"{GetCountryCode()}/rates/percentile";
        var query = new Dictionary<string, string>
        {
            { "period", period }
        };
        
        if (_currency.HasValue)
        {
            query.Add("currency", _currency.Value.ToString());
        }

        return _client.RequestAsync<PercentileResponse>(endpoint, query, cancellationToken);
    }
}
