using System.Net.Http.Json;
using System.Text.Json;

using var http = new HttpClient(new HttpClientHandler { UseProxy = false })
{
    BaseAddress = new Uri("http://127.0.0.1:5000"),
    Timeout = TimeSpan.FromSeconds(5)
};
var queries = new (string Title, string Query)[]
{
    ("Truy van gon cho danh sach bai tap", "query { assignments { id title isOpen } }"),
    ("Truy van cho bang dieu khien giang vien", "query { assignments { id title dueDate submissionCount maxPoints } }"),
    ("Truy van loi - truong khong ho tro", "query { assignments { id title score } }")
};

foreach (var (title, query) in queries)
{
    Console.WriteLine($"\n{title}");
    try
    {
        using var response = await http.PostAsJsonAsync("/graphql", new { query });
        var json = await response.Content.ReadAsStringAsync();
        Console.WriteLine($"HTTP {(int)response.StatusCode}");
        using var document = JsonDocument.Parse(json);
        Console.WriteLine(JsonSerializer.Serialize(document.RootElement, new JsonSerializerOptions { WriteIndented = true }));
    }
    catch (HttpRequestException ex)
    {
        Console.WriteLine($"Khong ket noi duoc API: {ex.Message}");
    }
}

try
{
    var restResponse = await http.GetAsync("/api/assignments");
    if (restResponse.IsSuccessStatusCode)
    {
        var restJson = await restResponse.Content.ReadAsStringAsync();
        using var graphResponse = await http.PostAsJsonAsync("/graphql", new { query = queries[0].Query });
        var graphText = await graphResponse.Content.ReadAsStringAsync();
        Console.WriteLine($"\nSo sanh byte (UTF-8): REST {System.Text.Encoding.UTF8.GetByteCount(restJson)}; GraphQL {System.Text.Encoding.UTF8.GetByteCount(graphText)}");
    }
    else
    {
        Console.WriteLine("\nREST comparison endpoint is unavailable; start the API from this assignment first.");
    }
}
catch (HttpRequestException ex)
{
    Console.WriteLine($"\nKhong do duoc so byte: {ex.Message}");
}
catch (TaskCanceledException)
{
    Console.WriteLine("\nHet thoi gian cho ket noi; hay kiem tra API dang chay tren cong 5000.");
}
