using System.Text;

namespace i28511.Hattrick.ApiTrick.Core;

/// <summary>
/// Helper for building query strings without external dependencies.
/// </summary>
internal static class QueryStringHelper
{
    /// <summary>
    /// Parses a query string into a dictionary.
    /// </summary>
    public static Dictionary<string, string> ParseQueryString(string? query)
    {
        var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        
        if (string.IsNullOrWhiteSpace(query))
        {
            return result;
        }

        query = query.TrimStart('?');
        var pairs = query.Split('&', StringSplitOptions.RemoveEmptyEntries);

        foreach (var pair in pairs)
        {
            var parts = pair.Split('=', 2);
            var key = Uri.UnescapeDataString(parts[0]);
            var value = parts.Length > 1 ? Uri.UnescapeDataString(parts[1]) : string.Empty;
            result[key] = value;
        }

        return result;
    }

    /// <summary>
    /// Builds a query string from a dictionary.
    /// </summary>
    public static string BuildQueryString(Dictionary<string, string> parameters)
    {
        if (parameters.Count == 0)
        {
            return string.Empty;
        }

        var sb = new StringBuilder();
        var first = true;

        foreach (var kvp in parameters)
        {
            if (!first)
            {
                sb.Append('&');
            }
            first = false;

            sb.Append(Uri.EscapeDataString(kvp.Key));
            sb.Append('=');
            sb.Append(Uri.EscapeDataString(kvp.Value));
        }

        return sb.ToString();
    }

    /// <summary>
    /// Adds a parameter to the query string dictionary.
    /// </summary>
    public static void AddParameter(Dictionary<string, string> parameters, string key, string? value)
    {
        if (!string.IsNullOrWhiteSpace(value))
        {
            parameters[key] = value;
        }
    }
}
