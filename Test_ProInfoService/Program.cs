using Microsoft.Extensions.Configuration;
using System.Text.Json;
using Test_ProInfoService;

internal class Program
{
    static async Task Main(string[] args)
    {
        var config = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json", optional: false)
            .Build();

        var websites = config.GetSection("Checks:WebSites").Get<string[]>() ?? Array.Empty<string>();
        var sqlConnections = config.GetSection("Checks:SqlConnections").Get<string[]>() ?? Array.Empty<string>();
        var outputFile = config["OutputFile"] ?? "check_result.json";

        var checks = new List<ICheck>();

        foreach (var site in websites)
            checks.Add(new URLCheck(site));

        foreach (var conn in sqlConnections)
            checks.Add(new DbConnectionCheck(conn));

        var results = new List<CheckResult>();

        foreach (var check in checks)
        {
            var result = await check.ExecuteAsync();
            Console.WriteLine($"{result.Name} - {(result.Success ? "✅ OK" : "❌ FAIL")} ({result.Message})");
            results.Add(result);
        }

        var json = JsonSerializer.Serialize(results, new JsonSerializerOptions { WriteIndented = true });
        await File.WriteAllTextAsync(outputFile, json);

        Console.WriteLine($"\nРезультаты сохранены в {outputFile}");
    }
}