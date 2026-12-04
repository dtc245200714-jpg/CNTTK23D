using System.Text.Json;
using System.Text.RegularExpressions;

sealed class SimpleGraphqlExecutor(IReadOnlyList<Assignment> assignments)
{
    private static readonly string[] SupportedFields =
        ["id", "title", "description", "dueDate", "isOpen", "submissionCount", "maxPoints"];

    public GraphqlResponse Execute(string? query)
    {
        if (string.IsNullOrWhiteSpace(query))
            return GraphqlResponse.Failure("Truy van GraphQL khong duoc rong.");

        var selection = Regex.Match(query, @"\bassignments\s*\{(?<fields>[^{}]*)\}", RegexOptions.CultureInvariant);
        if (!selection.Success)
            return GraphqlResponse.Failure("Truy van can co dang: query { assignments { id title } }.");

        var requested = Regex.Matches(selection.Groups["fields"].Value, @"[A-Za-z_][A-Za-z0-9_]*")
            .Select(m => m.Value).Distinct(StringComparer.Ordinal).ToArray();
        if (requested.Length == 0)
            return GraphqlResponse.Failure("Truy van can chon it nhat mot truong.");

        var unsupported = requested.Except(SupportedFields, StringComparer.Ordinal).ToArray();
        if (unsupported.Length > 0)
            return GraphqlResponse.Failure($"Truong khong ho tro: {string.Join(", ", unsupported)}.");

        var rows = assignments.Select(a => Shape(a, requested)).ToArray();
        return GraphqlResponse.Success(new Dictionary<string, object?> { ["assignments"] = rows });
    }

    private static Dictionary<string, object?> Shape(Assignment a, IEnumerable<string> fields)
    {
        var result = new Dictionary<string, object?>();
        foreach (var field in fields)
            result[field] = field switch
            {
                "id" => a.Id,
                "title" => a.Title,
                "description" => a.Description,
                "dueDate" => a.DueDate.ToString("yyyy-MM-dd"),
                "isOpen" => a.IsOpen,
                "submissionCount" => a.Submissions.Count,
                "maxPoints" => a.MaxPoints,
                _ => null
            };
        return result;
    }
}
