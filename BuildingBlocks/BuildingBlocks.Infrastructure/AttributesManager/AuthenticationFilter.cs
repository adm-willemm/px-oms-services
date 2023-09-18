using BuildingBlocks.Domain.Models.Configuration;
using BuildingBlocks.Domain.Models.Request;
using BuildingBlocks.Domain.Models.Response;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.Helpers;
using BuildingBlocks.Infrastructure.Token;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Primitives;
using System.Net;

namespace BuildingBlocks.Infrastructure.AttributesManager
{
    public class AuthenticationFilter : IAsyncAuthorizationFilter
    {
        private ClientTokenResponse authClient;
        private readonly ITokenManager _tokenMgr;

        private readonly IdentityConfig _identityConfig;

        public AuthenticationFilter(IOptions<IdentityConfig> identityConfig,
            ITokenManager tokenService)
        {
            _identityConfig = identityConfig.Value;
            _tokenMgr = tokenService;
            authClient = new ClientTokenResponse();
        }

        public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
        {
            bool isAuthenticated = await ValidateTokenAsync();

            if (isAuthenticated)
            {
                return;
            }
            else
            {
                context.Result = new UnauthorizedObjectResult(new
                {
                    Message = HttpStatusCode.Unauthorized.GetEnumDescription(),
                    StatusCode = HttpStatusCode.Unauthorized,
                });

            }
        }


        public async Task<bool> ValidateTokenAsync()
        {
            string token = GetAccessToken(); 

            if (token.IsNullOrEmpty())
            {
                return false;
            }

            var client_data = (_identityConfig.ClientId + ":" + _identityConfig?.ClientSecret).Base64Encode();

            var response = await _tokenMgr.ValidateTokenAsync(new TokenValidationRequest
            {
                ClientData = client_data,
                Token = token,
            });

            var result = response?.Raw?.DeserializeJson<TokenValidationResponse>();

            if (result.IsNotNull() && result.IsActive)
            {
                HttpContextHelper.Current.Items.Add("authClient", authClient);
                return true;
            }

            else
            {
                return false;
            }

        }

        public static string GetAccessToken()  
        {
            // Retrieve the Authorization header from the request 
            string accessToken = string.Empty;
            if (HttpContextHelper.Current.Request.Headers.TryGetValue("Authorization", out StringValues authHeaderValues))
            {
                accessToken = authHeaderValues.FirstOrDefault("access_token") ?? string.Empty;
            }

            return accessToken;
        }
    }
}
