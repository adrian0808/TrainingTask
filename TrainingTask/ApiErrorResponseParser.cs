using System.Net;
using System.Text.Json;

namespace TrainingTask;

/// <summary>
/// Parser odpowiedzi błędów z API — wyciąga komunikaty z <c>errors[].message</c>.
/// </summary>
public static class ApiErrorResponseParser
{
    /// <summary>
    /// Zwraca czytelny komunikat z odpowiedzi API (konkatenacja wszystkich <c>errors[].message</c>).
    /// </summary>
    public static async Task<string> GetErrorMessageAsync(
        HttpResponseMessage response,
        CancellationToken cancellationToken = default)
    {
        var body = await response.Content.ReadAsStringAsync(cancellationToken);
        if (string.IsNullOrWhiteSpace(body))
            return "Żądanie nie powiodło się.";

        try
        {
            using var doc = JsonDocument.Parse(body);
            var root = doc.RootElement;
            if (root.TryGetProperty("errors", out var errorsEl) && errorsEl.ValueKind == JsonValueKind.Array)
            {
                var messages = new List<string>();
                foreach (var err in errorsEl.EnumerateArray())
                {
                    if (err.TryGetProperty("message", out var msgEl))
                    {
                        var text = msgEl.GetString();
                        if (!string.IsNullOrWhiteSpace(text))
                            messages.Add(text.Trim());
                    }
                }

                if (messages.Count > 0)
                    return string.Join(Environment.NewLine, messages);
            }
        }
        catch (JsonException)
        {
        }

        return body.Length <= 400 ? body.Trim() : "Żądanie nie powiodło się.";
    }
}
