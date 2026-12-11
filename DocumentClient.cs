using System.Text.Json;

namespace LabCollection;

public sealed class DocumentClient(HttpClient http)
{
    public async Task<object> CheckAsync(byte[] image)
    {
        var payload = new
        {
            images = new[] { new { image = Convert.ToBase64String(image) } },
            options = new { },
        };

        using var response = await http.PostAsJsonAsync("/api/v1/documents/process", payload);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        var code = body.TryGetProperty("errorCode", out var e) ? e.GetInt32() : -1;
        return new { passed = code == 0, errorCode = code, data = body };
    }
}
