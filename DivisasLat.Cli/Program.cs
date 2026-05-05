using System;
using System.Threading.Tasks;
using DivisasLat.Sdk;
using DivisasLat.Sdk.Enums;
using DivisasLat.Sdk.Exceptions;

namespace DivisasLat.Cli;

class Program
{
    static async Task Main(string[] args)
    {
        if (args.Length == 0)
        {
            PrintUsage();
            return;
        }

        var command = args[0].ToLowerInvariant();
        var client = new DivisasClient();

        try
        {
            switch (command)
            {
                case "today":
                    await HandleTodayCommand(client, args);
                    break;
                case "convert":
                    await HandleConvertCommand(client, args);
                    break;
                case "stats":
                    await HandleStatsCommand(client, args);
                    break;
                default:
                    Console.WriteLine($"Unknown command: {command}");
                    PrintUsage();
                    break;
            }
        }
        catch (DivisasException ex)
        {
            Console.WriteLine($"API Error: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    static async Task HandleTodayCommand(DivisasClient client, string[] args)
    {
        if (args.Length < 2)
        {
            Console.WriteLine("Usage: divisas today <COUNTRY_CODE> [CURRENCY_CODE]");
            return;
        }

        if (!Enum.TryParse<Country>(args[1], true, out var country))
        {
            // Fallback for codes like GT
            country = args[1].ToUpper() switch
            {
                "GT" => Country.Guatemala,
                "HN" => Country.Honduras,
                "SV" => Country.ElSalvador,
                "CR" => Country.CostaRica,
                "NI" => Country.Nicaragua,
                "MX" => Country.Mexico,
                "DO" => Country.RepublicaDominicana,
                _ => throw new ArgumentException($"Unsupported country code: {args[1]}")
            };
        }

        var query = client.Query().ForCountry(country);

        if (args.Length >= 3 && Enum.TryParse<Currency>(args[2], true, out var currency))
        {
            query.WithCurrency(currency);
        }

        var res = await query.GetTodayAsync();
        Console.WriteLine($"Country: {res.Country} | Base: {res.BaseCurrency} | Date: {res.Date}");
        Console.WriteLine($"Rate: {res.Rate.CurrencyCode} - Buy: {res.Rate.Buy:F2} / Sell: {res.Rate.Sell:F2}");
    }

    static async Task HandleConvertCommand(DivisasClient client, string[] args)
    {
        // format: divisas convert 100 USD to GTQ in GT
        if (args.Length < 6 || args[3].ToLower() != "to" || args[5].ToLower() != "in")
        {
            Console.WriteLine("Usage: divisas convert <AMOUNT> <FROM_CURRENCY> to <TO_CURRENCY> in <COUNTRY_CODE>");
            return;
        }

        if (!double.TryParse(args[1], out var amount))
        {
            Console.WriteLine("Invalid amount.");
            return;
        }

        if (!Enum.TryParse<Currency>(args[2], true, out var fromCurrency))
        {
            Console.WriteLine("Invalid FROM currency.");
            return;
        }

        if (!Enum.TryParse<Currency>(args[4], true, out var toCurrency))
        {
            Console.WriteLine("Invalid TO currency.");
            return;
        }

        var countryCode = args[6].ToUpper();
        var country = countryCode switch
        {
            "GT" => Country.Guatemala,
            "HN" => Country.Honduras,
            "SV" => Country.ElSalvador,
            "CR" => Country.CostaRica,
            "NI" => Country.Nicaragua,
            "MX" => Country.Mexico,
            "DO" => Country.RepublicaDominicana,
            _ => throw new ArgumentException($"Unsupported country code: {countryCode}")
        };

        var res = await client.Query()
            .ForCountry(country)
            .WithCurrency(fromCurrency)
            .ConvertAsync(toCurrency, amount);

        Console.WriteLine($"Conversion: {res.Amount} {res.From.Currency} -> {res.Result:F2} {res.To.Currency}");
        Console.WriteLine($"Effective Rate: {res.EffectiveRate:F2} (Via {res.Via})");
    }

    static async Task HandleStatsCommand(DivisasClient client, string[] args)
    {
        if (args.Length < 2)
        {
            Console.WriteLine("Usage: divisas stats <COUNTRY_CODE> [CURRENCY_CODE] [PERIOD]");
            return;
        }

        var countryCode = args[1].ToUpper();
        var country = countryCode switch
        {
            "GT" => Country.Guatemala,
            "HN" => Country.Honduras,
            "SV" => Country.ElSalvador,
            "CR" => Country.CostaRica,
            "NI" => Country.Nicaragua,
            "MX" => Country.Mexico,
            "DO" => Country.RepublicaDominicana,
            _ => throw new ArgumentException($"Unsupported country code: {countryCode}")
        };

        var query = client.Query().ForCountry(country);
        var period = "30d";

        if (args.Length >= 3)
        {
            if (Enum.TryParse<Currency>(args[2], true, out var currency))
            {
                query.WithCurrency(currency);
            }
            else
            {
                period = args[2];
            }
        }

        if (args.Length >= 4)
        {
            period = args[3];
        }

        var res = await query.GetStatsAsync(period);
        Console.WriteLine($"Stats for {res.Country} ({res.Period})");
        Console.WriteLine($"Avg: {res.Avg.Buy:F2} / Min: {res.Min.Buy:F2} / Max: {res.Max.Buy:F2}");
    }

    static void PrintUsage()
    {
        Console.WriteLine("Divisas.lat CLI");
        Console.WriteLine("Commands:");
        Console.WriteLine("  today <COUNTRY> [CURRENCY]                        Get today's exchange rate.");
        Console.WriteLine("  convert <AMOUNT> <FROM> to <TO> in <COUNTRY>      Convert currencies.");
        Console.WriteLine("  stats <COUNTRY> [CURRENCY] [PERIOD]               Get statistics.");
    }
}
