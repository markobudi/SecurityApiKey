using System.Text.Json.Serialization;

namespace SecurityApiKey.Models;

public record TokenResultDto
{
    [JsonPropertyName("access_token")]
    public required string AccessToken { get; set; }

    [JsonPropertyName("expires_in")]
    public DateTimeOffset ExpiresIn { get; set; }
}
