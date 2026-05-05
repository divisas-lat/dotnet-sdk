# Divisas.lat .NET SDK

The official SDK for interacting with the Divisas.lat API using .NET (C# / F# / VB.NET).
This SDK provides a highly idiomatic, strongly-typed, and high-performance client with **zero external dependencies**. It relies entirely on the robust native classes provided by .NET (`HttpClient`, `System.Text.Json`).

## Requirements
- .NET 8.0 or later

## Installation

Via NuGet Package Manager Console:
```powershell
Install-Package DivisasLat.Sdk
```

Via .NET CLI:
```bash
dotnet add package DivisasLat.Sdk
```

## Features
- **Strongly Typed Models**: Complete representations using modern C# `record` types for immutability and performance.
- **Fluent API Builder**: An intuitive, chainable interface (`client.Query().ForCountry()`).
- **Zero Dependencies**: Uses native `HttpClient` and `System.Text.Json` (no Newtonsoft.Json, no RestSharp).
- **Thread-Safe Caching**: Built-in, zero-dependency, highly-concurrent MemoryCache (`ConcurrentDictionary`).
- **Async First**: Full support for asynchronous programming and `CancellationToken` for reliable network timeouts.

## Basic Usage

```csharp
using System;
using System.Threading.Tasks;
using DivisasLat.Sdk;
using DivisasLat.Sdk.Enums;

class Program
{
    static async Task Main()
    {
        // Initialize the client
        // It will automatically read from the environment variable DIVISAS_API_KEY
        var client = new DivisasClient(new DivisasClientOptions 
        {
            ApiKey = "your_api_key_here" 
        });

        // Get today's exchange rate for Guatemala
        var rates = await client.Query()
            .ForCountry(Country.Guatemala)
            .GetTodayAsync();

        Console.WriteLine($"Currency: {rates.Rate.CurrencyCode}");
        Console.WriteLine($"Buy: {rates.Rate.Buy} | Sell: {rates.Rate.Sell}");

        // Perform a conversion
        var conversion = await client.Query()
            .ForCountry(Country.Mexico)
            .WithCurrency(Currency.USD)
            .ConvertAsync(Currency.MXN, 100.50);

        Console.WriteLine($"100.50 USD is {conversion.Result} MXN");
    }
}
```

## CLI Tool

The SDK also includes a native, ready-to-use console application that can be installed globally:

```bash
# Install globally
dotnet tool install -g DivisasLat.Cli

# Check the exchange rate
divisas today GT USD

# Convert currencies
divisas convert 100 USD to GTQ in GT
```
