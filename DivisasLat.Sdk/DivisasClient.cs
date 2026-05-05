using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using DivisasLat.Sdk.Builder;
using DivisasLat.Sdk.Cache;
using DivisasLat.Sdk.Exceptions;
using DivisasLat.Sdk.Models;
using DivisasLat.Sdk.Enums;

namespace DivisasLat.Sdk;

public class DivisasClientOptions
{
    public string? ApiKey { get; set; }
    public string BaseUrl { get; set; } = "https://api.divisas.lat/v1";
    public TimeSpan CacheTtl { get; set; } = TimeSpan.FromHours(1);
}

public class DivisasClient
{
    private readonly HttpClient _httpClient;
    private readonly MemoryCache _cache;
    private readonly string? _apiKey;

    public DivisasClient(DivisasClientOptions? options = null, HttpClient? httpClient = null)
    {
        options ??= new DivisasClientOptions();

        _apiKey = options.ApiKey ?? Environment.GetEnvironmentVariable("DIVISAS_API_KEY");
        
        _httpClient = httpClient ?? new HttpClient();
        if (_httpClient.BaseAddress == null && !string.IsNullOrWhiteSpace(options.BaseUrl))
        {
            var baseUrl = options.BaseUrl.EndsWith("/") ? options.BaseUrl : options.BaseUrl + "/";
            _httpClient.BaseAddress = new Uri(baseUrl);
        }

        _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("DivisasLat-DotNetSDK/1.0");

        if (!string.IsNullOrWhiteSpace(_apiKey))
        {
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);
        }

        _cache = new MemoryCache(options.CacheTtl);
    }

    public QueryBuilder Query()
    {
        return new QueryBuilder(this);
    }

    public Task<IEnumerable<CountryResponse>> GetCountriesAsync(CancellationToken cancellationToken = default)
    {
        return RequestAsync<IEnumerable<CountryResponse>>("countries", null, cancellationToken);
    }

    public Task<IEnumerable<string>> GetCurrenciesAsync(Country country, CancellationToken cancellationToken = default)
    {
        return RequestAsync<IEnumerable<string>>($"{country.ToCode()}/currencies", null, cancellationToken);
    }

    internal async Task<T> RequestAsync<T>(string endpoint, Dictionary<string, string> queryParams = null, CancellationToken cancellationToken = default)
    {
        var queryString = queryParams != null ? string.Join("&", queryParams.Select(kvp => $"{Uri.EscapeDataString(kvp.Key)}={Uri.EscapeDataString(kvp.Value)}")) : string.Empty;
        var url = string.IsNullOrWhiteSpace(queryString) ? endpoint : $"{endpoint}?{queryString}";

        if (_cache.TryGet<T>(url, out var cachedData) && cachedData != null)
        {
            return cachedData;
        }

        using var response = await _httpClient.GetAsync(url, cancellationToken).ConfigureAwait(false);
        var content = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);

        if (!response.IsSuccessStatusCode)
        {
            try
            {
                var errorObj = JsonSerializer.Deserialize<ErrorResponse>(content);
                if (errorObj != null && !string.IsNullOrEmpty(errorObj.Error))
                {
                    throw new DivisasException($"API error: {(int)response.StatusCode} - {errorObj.Error}", (int)response.StatusCode);
                }
            }
            catch (JsonException)
            {
                // Fallback to general exception if it's not JSON
            }
            throw new DivisasException($"API error: {(int)response.StatusCode} - {content}", (int)response.StatusCode);
        }

        var result = JsonSerializer.Deserialize<T>(content);
        if (result == null)
        {
            throw new DivisasException("Failed to deserialize response from API.");
        }

        _cache.Set(url, result);
        return result;
    }
}
