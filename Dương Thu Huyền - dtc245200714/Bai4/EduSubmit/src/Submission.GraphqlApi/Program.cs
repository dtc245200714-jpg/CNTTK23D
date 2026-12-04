using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseUrls("http://127.0.0.1:5000");
var app = builder.Build();

var assignments = new List<Assignment>
{
    new(1, "Bai tap REST API", "Xay dung API quan ly bai tap va luot nop.", new DateOnly(2026, 3, 15), true, 10,
        [new Submission("SV001", "received"), new Submission("SV002", "graded")]),
    new(2, "Bai tap SignalR", "Theo doi trang thai bai nop theo thoi gian thuc.", new DateOnly(2026, 4, 10), true, 20,
        [new Submission("SV001", "processing")]),
    new(3, "Bai tap GraphQL", "Chon cac truong can thiet tu mot diem cuoi.", new DateOnly(2026, 5, 1), false, 15, [])
};
var executor = new SimpleGraphqlExecutor(assignments);

app.MapGet("/", () => Results.Ok(new { service = "EduSubmit GraphQL", endpoint = "POST /graphql" }));
app.MapGet("/api/assignments", () => Results.Ok(assignments));
app.MapPost("/graphql", (GraphqlRequest request) =>
{
    var response = executor.Execute(request.Query);
    return response.HasErrors ? Results.BadRequest(response) : Results.Ok(response);
});
app.Run();

record Assignment(int Id, string Title, string Description, DateOnly DueDate, bool IsOpen, int MaxPoints, List<Submission> Submissions);
record Submission(string StudentCode, string Status);
record GraphqlRequest(string? Query);
record GraphqlResponse(object? Data, string[]? Errors)
{
    [JsonIgnore]
    public bool HasErrors => Errors is { Length: > 0 };
    public static GraphqlResponse Success(object data) => new(data, null);
    public static GraphqlResponse Failure(string message) => new(null, [message]);
}
