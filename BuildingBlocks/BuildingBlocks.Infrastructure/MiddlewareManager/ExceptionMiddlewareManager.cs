using BuildingBlocks.Domain.Constants;
using BuildingBlocks.Domain.Models.Response;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;

namespace BuildingBlocks.Infrastructure.MiddlewareManager
{
    public static class ExceptionMiddlewareManager
    {
        public static void ConfigureExceptionHandler(this IApplicationBuilder app)
        {
            app.UseExceptionHandler(
                appError =>
                {
                    appError.Run(async context =>
                    {
                        context.Response.StatusCode = ApiStatusConstants.InternalServerError;
                        context.Response.ContentType = "application/json";

                        var contextFeature = context.Features.Get<IExceptionHandlerFeature>();
                        if (contextFeature != null)
                        {
                            await context.Response.WriteAsync(
                                OMSResponse.ExceptionResponse("Unable to process your request at this time").ToString());
                        }
                    });
                });
        }
    }
}
