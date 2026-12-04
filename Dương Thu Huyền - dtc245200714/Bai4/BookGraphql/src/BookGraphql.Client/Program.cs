using System.Net.Http.Json;
using System.Text.Json;

using var http = new HttpClient(new HttpClientHandler { UseProxy = false })
{
    BaseAddress = new Uri("http://127.0.0.1:5200"),
    Timeout = TimeSpan.FromSeconds(5)
};
var queries = new (string Title, string Query)[]
{
    ("Truy van rut gon - id va title", "query { books { id title } }"),
    ("Truy van day du - ca 5 truong", "query { books { id title author year genre } }"),
    ("Truy van loi - truong price", "query { books { id title price } }")
};

foreach (var (title, query) in queries)
    await SendQueryAsync(http, title, query);

static async Task SendQueryAsync(HttpClient http, string title, string query)
{
    Console.WriteLine($"\n{title}");
    try
    {
        using var response = await http.PostAsJsonAsync("/graphql", new GraphqlRequest(query));
        var body = await response.Content.ReadAsStringAsync();
        using var document = JsonDocument.Parse(body);
        if (!response.IsSuccessStatusCode)
        {
            var errors = document.RootElement.TryGetProperty("errors", out var errorElement)
                ? errorElement.ToString()
                : body;
            Console.WriteLine($"Loi {(int)response.StatusCode}: {errors}");
            return;
        }

        Console.WriteLine(JsonSerializer.Serialize(document.RootElement.GetProperty("data"), new JsonSerializerOptions { WriteIndented = true }));
    }
    catch (HttpRequestException ex)
    {
        Console.WriteLine($"Khong ket noi duoc may chu: {ex.Message}");
    }
    catch (TaskCanceledException)
    {
        Console.WriteLine("Het thoi gian cho ket noi; hay kiem tra API dang chay tren cong 5200.");
    }
}

record GraphqlRequest(string Query);
