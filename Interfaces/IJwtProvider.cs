using SecurityApiKey.Models;

namespace SecurityApiKey.Interfaces
{
    public interface IJwtProvider
    {
        Task<TokenResultDto> GenerateTokenAsync(User user, double expirationSecond, string role);
    }
}
