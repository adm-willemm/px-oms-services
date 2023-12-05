using BuildingBlocks.Domain.Models.Request;
using IdentityModel.Client;

namespace BuildingBlocks.Infrastructure.Token
{
    public interface ITokenManager
    {
        Task<TokenResponse> GetApiAuthTokenAsync(ClientTokenRequest request);
        Task<TokenResponse> RefreshTokenAsync(RefreshTokenRequest refreshToken);
        Task<TokenIntrospectionResponse> ValidateTokenAsync(TokenValidationRequest request);
    }
}