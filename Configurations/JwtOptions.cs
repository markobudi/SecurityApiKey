namespace SecurityApiKey.Configurations;

public record JwtOptions
{
    public const string SECTION_NAME = nameof(JwtOptions);

    public required string Issuer { get; init; }
    public required string Audience { get; init; }
    public required string SecretKey { get; init; }
}
