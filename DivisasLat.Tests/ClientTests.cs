using System.Net;
using System.Text.Json;
using DivisasLat.Sdk;
using DivisasLat.Sdk.Enums;
using DivisasLat.Sdk.Exceptions;
using DivisasLat.Sdk.Models;
using Moq;
using Moq.Protected;

namespace DivisasLat.Tests;

public class ClientTests
{
    private static HttpClient CreateMockHttpClient(HttpStatusCode statusCode, string jsonResponse)
    {
        var handlerMock = new Mock<HttpMessageHandler>(MockBehavior.Strict);
        handlerMock
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>()
            )
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = statusCode,
                Content = new StringContent(jsonResponse)
            })
            .Verifiable();

        return new HttpClient(handlerMock.Object)
        {
            BaseAddress = new Uri("https://api.divisas.lat/v1/")
        };
    }

    [Fact]
    public async Task GetTodayAsync_ReturnsParsedData()
    {
        // Arrange
        var mockResponse = @"
        {
            ""country"": ""GT"",
            ""base_currency"": ""GTQ"",
            ""date"": ""2026-05-05"",
            ""source"": ""Banguat"",
            ""cached"": false,
            ""rate"": {
                ""currency_code"": ""USD"",
                ""buy"": 7.63,
                ""sell"": 7.63
            }
        }";

        var httpClient = CreateMockHttpClient(HttpStatusCode.OK, mockResponse);
        var client = new DivisasClient(new DivisasClientOptions { ApiKey = "test-key" }, httpClient);

        // Act
        var result = await client.Query().ForCountry(Country.Guatemala).GetTodayAsync();

        // Assert
        Assert.NotNull(result);
        Assert.Equal("GT", result.Country);
        Assert.Equal("GTQ", result.BaseCurrency);
        Assert.Equal(7.63, result.Rate.Buy);
    }

    [Fact]
    public async Task ConvertAsync_ReturnsParsedData()
    {
        // Arrange
        var mockResponse = @"
        {
            ""from"": { ""currency"": ""USD"", ""amount"": 100 },
            ""to"": { ""currency"": ""GTQ"", ""amount"": 763 },
            ""amount"": 100,
            ""result"": 763,
            ""effective_rate"": 7.63,
            ""via"": ""Banguat"",
            ""date"": ""2026-05-05"",
            ""note"": """"
        }";

        var httpClient = CreateMockHttpClient(HttpStatusCode.OK, mockResponse);
        var client = new DivisasClient(null, httpClient);

        // Act
        var result = await client.Query()
            .ForCountry(Country.Guatemala)
            .WithCurrency(Currency.USD)
            .ConvertAsync(Currency.GTQ, 100);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(763, result.Result);
        Assert.Equal(7.63, result.EffectiveRate);
    }

    [Fact]
    public async Task ApiError_ThrowsDivisasException()
    {
        // Arrange
        var mockResponse = @"{""error"": ""API key required"", ""docs"": ""https://divisas.lat""}";
        var httpClient = CreateMockHttpClient(HttpStatusCode.Unauthorized, mockResponse);
        var client = new DivisasClient(null, httpClient);

        // Act & Assert
        var ex = await Assert.ThrowsAsync<DivisasException>(() => 
            client.Query().ForCountry(Country.Guatemala).GetTodayAsync());

        Assert.Equal(401, ex.StatusCode);
        Assert.Contains("API key required", ex.Message);
    }
}
