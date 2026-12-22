using System.Globalization;
using System.Text.Json;

const string url = "https://api.met.no/weatherapi/locationforecast/2.0/compact?lat=59.4370&lon=24.7536";
try
{
    string json;
    if (args.Length == 2 && args[0] == "--file")
    {
        json = await File.ReadAllTextAsync(args[1]);
    }
    else if (args.Length == 0)
    {
        using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };
        client.DefaultRequestHeaders.UserAgent.ParseAdd("TallinnWeatherApp/1.1 (+https://github.com/ArtemipavlJusovski/Program.cs)");
        json = await client.GetStringAsync(url);
    }
    else
    {
        Console.Error.WriteLine("Kasutamine: dotnet run -- [--file fixture.json]");
        return 2;
    }
    using var document = JsonDocument.Parse(json);
    var timeseries = document.RootElement.GetProperty("properties").GetProperty("timeseries");
    if (timeseries.GetArrayLength() == 0)
        throw new InvalidDataException("Prognoos puudub.");
    Console.WriteLine("Tallinna ilmaennustus:");
    for (int i = 0; i < Math.Min(10, timeseries.GetArrayLength()); i++)
    {
        var item = timeseries[i];
        var time = item.GetProperty("time").GetString();
        var temperature = item.GetProperty("data").GetProperty("instant")
            .GetProperty("details").GetProperty("air_temperature").GetDecimal();
        Console.WriteLine($"{time} {temperature.ToString(CultureInfo.InvariantCulture)}C");
    }
    return 0;
}
catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or IOException or JsonException or KeyNotFoundException or InvalidOperationException or FormatException)
{
    Console.Error.WriteLine($"Viga andmete lugemisel: {ex.Message}");
    return 1;
}
