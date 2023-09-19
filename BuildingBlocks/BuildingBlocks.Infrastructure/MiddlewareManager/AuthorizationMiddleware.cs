using BuildingBlocks.Domain.Constants;
using BuildingBlocks.Domain.Models.Response;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace BuildingBlocks.Infrastructure.MiddlewareManager
{
    public class AuthorizationMiddleware
    {
        private readonly RequestDelegate _next;

        public AuthorizationMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, IAuthorizationService authorizationService)
        {
            if (IsClientCredentialToken(context.User))
            {
                // Handle client credential token here (e.g., return Forbidden)
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                context.Response.ContentType = "application/json";
                await context.Response.WriteAsync(
                                OMSResponse.UnauthorizedResponse(ApiStatusConstants.Forbidden, "Forbidden Message for Client Credential Code Flow").ToString());
                return;
            }

            // Continue with normal authorization logic for other token types
            var authorizationResult = await authorizationService.AuthorizeAsync(context.User, null, new CustomAuthorizationRequirement());

            if (!authorizationResult.Succeeded)
            {
                var response = new { Message = "Custom Unauthorized Message" };

                if (context.User.Identity?.IsAuthenticated == false)
                {
                    // Handle Unauthorized requests
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    context.Response.ContentType = "application/json";
                    await context.Response.WriteAsync(
                                OMSResponse.UnauthorizedResponse(ApiStatusConstants.Unauthorized, "You are unauthorized, Please make sure you are signed in").ToString());
                }
                else
                {
                    // Handle Forbidden requests for non-client credential tokens
                    context.Response.StatusCode = StatusCodes.Status403Forbidden;
                    context.Response.ContentType = "application/json";
                    await context.Response.WriteAsync(
                                OMSResponse.UnauthorizedResponse(ApiStatusConstants.Forbidden, "Forbidden Message for Authorization Code Flow").ToString());
                }
                return;
            }

            // Request is authorized, continue to the next middleware
            await _next(context);
        }

        private static bool IsClientCredentialToken(ClaimsPrincipal user)
        {
            // Check if the token is associated with the client credential flow
            // You may need to adjust this logic based on your token structure
            return user.HasClaim(c => c.Type == "token_type" && c.Value == "client_credentials");
        }
    }

    public class CustomAuthorizationRequirement : IAuthorizationRequirement
    {
    }
}


