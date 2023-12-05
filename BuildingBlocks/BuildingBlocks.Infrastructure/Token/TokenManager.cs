using BuildingBlocks.Domain.Models.Configuration;
using BuildingBlocks.Domain.Models.Request;
using IdentityModel.Client;
using Microsoft.Extensions.Options;
using Microsoft.Net.Http.Headers;

namespace BuildingBlocks.Infrastructure.Token
{

    public class TokenManager : ITokenManager
    {
        private readonly IdentityConfig _identityServerSettings;
        private readonly HttpClient _httpClientFactory;

        public TokenManager(IOptions<IdentityConfig> identityServerSettings, 
                            IHttpClientFactory httpClientFactory)
        {
            _identityServerSettings = identityServerSettings.Value ?? throw new Exception("please provide id server credentials");
            _httpClientFactory = httpClientFactory.CreateClient("IDPClient");
        }

        #region Authentication Methods

        /// <summary>
        /// Retrieves an authentication token for the given login credentials.
        /// </summary>
        /// <param name="login">The login input model containing the user's email and password.</param>
        /// <returns>A token response containing the authentication token.</returns>
        public async Task<TokenResponse> GetApiAuthTokenAsync(ClientTokenRequest request)  
        {
            var tokenResponse = await RequestApiClientCredentialsTokenAsync(); 
            return tokenResponse;
        }

        /// <summary>
        /// Refreshes an authentication token using the provided refresh token.
        /// </summary>
        /// <param name="refreshToken">The refresh token model containing the old refresh token.</param>
        /// <returns>A token response containing the refreshed authentication token.</returns>
        public async Task<TokenResponse> RefreshTokenAsync(RefreshTokenRequest refreshToken)
        {
            var tokenResponse = await RequestRefreshTokenAsync(refreshToken.RefreshToken!);
            return tokenResponse;
        }

        /// <summary>
        /// Validates the authenticity and validity of an authentication token.
        /// </summary>
        /// <param name="request">The token validation request containing the token to be validated.</param>
        /// <returns>A token introspection response containing the validation result.</returns>
        public async Task<TokenIntrospectionResponse> ValidateTokenAsync(TokenValidationRequest request)
        {
            var introspectionResponse = await IntrospectTokenAsync(request);
            return introspectionResponse;
        }
        #endregion

        #region Private Methods

        private async Task<TokenResponse> RequestApiClientCredentialsTokenAsync()
        {
            var tokenResponse = await _httpClientFactory.RequestClientCredentialsTokenAsync(new ClientCredentialsTokenRequest
            {
                Address = _identityServerSettings.DiscoveryUrl,
                ClientId = _identityServerSettings.ClientId ?? "", 
                ClientSecret = _identityServerSettings.ClientSecret,
                GrantType = _identityServerSettings.GrantType ?? "",
                Scope = _identityServerSettings.ApiScope
            });
            return tokenResponse;
        }

        private async Task<TokenResponse> RequestRefreshTokenAsync(string refreshToken)
        {
            var tokenResponse = await _httpClientFactory.RequestRefreshTokenAsync(new IdentityModel.Client.RefreshTokenRequest
            {
                Address = _identityServerSettings.DiscoveryUrl,
                ClientId = _identityServerSettings.ClientId ?? "",
                ClientSecret = _identityServerSettings.ClientSecret,
                GrantType = _identityServerSettings.GrantType ?? "",
                Scope = _identityServerSettings.ApiScope,
                RefreshToken = refreshToken
            });
            return tokenResponse;
        }

        private async Task<TokenIntrospectionResponse> IntrospectTokenAsync(TokenValidationRequest request)
        {
            var introspectionResponse = await _httpClientFactory.IntrospectTokenAsync(new TokenIntrospectionRequest
            {
                Address = _identityServerSettings.DiscoveryUrl,
                AuthorizationHeaderStyle = BasicAuthenticationHeaderStyle.Rfc2617,
                Headers =
                {
                    { HeaderNames.Accept, "application/json" },
                    { HeaderNames.Authorization, $"Basic {request.ClientData}" },
                },
                Token = request.Token!
            });

            return introspectionResponse;
        }
        #endregion
    }
}
