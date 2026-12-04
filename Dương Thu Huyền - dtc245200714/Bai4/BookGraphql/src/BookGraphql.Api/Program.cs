using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseUrls("http://127.0.0.1:5200");
var app = builder.Build();

var books = new List<Book>
{
    new(1, "C# in Depth", "Jon Skeet", 2019, "Programming"),
    new(2, "Designing Data-Intensive Applications", "Martin Kleppmann", 2017, "Architecture"),
    new(3, "Clean Code", "Robert C. Martin", 2008, "Programming"),
    new(4, "The Pragmatic Programmer", "David Thomas", 2019, "Programming"),
    new(5, "Web API Design", "Brian Mulloy", 2012, "Web")
};

app.MapGet("/", () => Results.Ok(new { service = "BookGraphqlApi", graphqlEndpoint = "/graphql" }));
app.MapPost("/graphql", (GraphqlRequest request) =>
{
    var result = ExecuteQuery(request.Query, books);
    return result.HasErrors ? Results.BadRequest(result) : Results.Ok(result);
});
app.Run();

static GraphqlResponse ExecuteQuery(string? query, IReadOnlyList<Book> books)
{
    if (string.IsNullOrWhiteSpace(query))
        return GraphqlResponse.FromError("Truy van GraphQL khong duoc rong.");

    var fields = ParseBookFields(query);
    if (fields.Count == 0)
        return GraphqlResponse.FromError("Truy van can co dang: query { books { id title } }.");

    var supportedFields = new HashSet<string>(["id", "title", "author", "year", "genre"], StringComparer.Ordinal);
    var unsupported = fields.Where(field => !supportedFields.Contains(field)).ToArray();
    if (unsupported.Length > 0)
        return GraphqlResponse.FromError($"Truong khong ho tro: {string.Join(", ", unsupported)}.");

    var shapedBooks = books.Select(book => ShapeBook(book, fields)).ToArray();
    return GraphqlResponse.FromData(new Dictionary<string, object?> { ["books"] = shapedBooks });
}

static List<string> ParseBookFields(string query)
{
    var normalized = Regex.Replace(query, @"\s+", " ");
    var match = Regex.Match(normalized, @"books\s*\{\s*(?<fields>[A-Za-z\s]+?)\s*\}", RegexOptions.CultureInvariant);
    if (!match.Success)
        return [];

    return match.Groups["fields"].Value
        .Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
        .Distinct(StringComparer.Ordinal)
        .ToList();
}

static Dictionary<string, object?> ShapeBook(Book book, IEnumerable<string> fields)
{
    var shaped = new Dictionary<string, object?>();
    foreach (var field in fields)
        shaped[field] = field switch
        {
            "id" => book.Id,
            "title" => book.Title,
            "author" => book.Author,
            "year" => book.Year,
            "genre" => book.Genre,
            _ => null
        };
    return shaped;
}

record Book(int Id, string Title, string Author, int Year, string Genre);
record GraphqlRequest(string? Query);
record GraphqlResponse(Dictionary<string, object?>? Data, string[]? Errors)
{
    [JsonIgnore]
    public bool HasErrors => Errors is { Length: > 0 };

    public static GraphqlResponse FromData(Dictionary<string, object?> data) => new(data, null);
    public static GraphqlResponse FromError(string message) => new(null, [message]);
}
