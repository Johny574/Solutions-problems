











using System.Text.Json;
using System.Text.Json.Serialization;

public static class Program
{
    public static void Main(string[] args)
    {
        // var builder = WebApplication.CreateBuilder(args);
        // var app = builder.Build();
        Test();

    }
    public static void Test()
    { 
        HttpClient client = new();
        var baseurl = "https://api.arsha.io/v2/mena/";
        var action = "GetWorldMarketList?mainCategory=1&subCategory=1";
    
        string code = Task.Run(() => client.GetStringAsync(baseurl + action)).GetAwaiter().GetResult();

        var items = JsonSerializer.Deserialize<List<Item>>(code);

        Console.WriteLine(items[0].name);
    }
}

public class Item
{
    [JsonPropertyName("name")]
    public string name {get; set;}
    [JsonPropertyName("id")]
    public int id {get; set;}
    [JsonPropertyName("currentStock")]
    public int currentStock {get; set;}
    [JsonPropertyName("totalTrades")]
    public int totalTrades {get; set;}
    [JsonPropertyName("basePrice")]
    public long basePrice {get; set;}
    [JsonPropertyName("mainCategory")]
    public int mainCategory {get; set;}
    [JsonPropertyName("subCategory")]
    public int subCategory {get; set;}
}

// {"name":"[Drakania] Bloody Shoes","id":608830,"currentStock":0,"totalTrades":59,"basePrice":187000000,"mainCategory":55,"subCategory":4}
// app.MapGet("/", () => client.GetStringAsync(baseurl));

// app.Run();