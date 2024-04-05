using BuildingBlocks.Domain.Constants;
using BuildingBlocks.Domain.Models.Response;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Data.SqlClient;
using System.Linq;

namespace BuildingBlocks.Infrastructure.Middleware
{
    public static class ExceptionManager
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
                            var exception = contextFeature.Error;

                            if (IsConstraintViolation(exception))
                            {
                                // Handle constraint violation error
                                context.Response.StatusCode = ApiStatusConstants.BadRequest;
                                string message = exception.InnerException.Message;
                                await context.Response.WriteAsync(
                                    OMSResponse.BadRequestResponse($"Invalid data or constraint violation or Id does not exist in {message[message.IndexOf("table")..]}").ToString());
                            }
                            else
                            {
                                string errorMessage = "Exception Message: " + exception.Message;
                                if (exception.InnerException != null)
                                    errorMessage += " Inner Exception: " + exception.InnerException.Message;
                                // Handle other exceptions
                                await context.Response.WriteAsync(
                                    OMSResponse.ExceptionResponse(exception.Message).ToString());
                            }
                        }
                    });
                });
        }

        private static bool IsConstraintViolation(Exception exception)
        {
            // Check if the exception or its inner exceptions are related to constraint violations
            if (exception != null)
            {
                if (exception is DbUpdateException dbUpdateException)
                {
                    // Check the specific exception types related to constraint violations
                    if (dbUpdateException.InnerException is SqlException sqlException &&
                        (sqlException.Number == 547 || sqlException.Number == 2601)
                        || dbUpdateException.InnerException?.Message.ContainsAny(new string[] { "constraint", "foreign", "conflicted" }) == true)

                    {
                        return true;
                    }
                }

                exception = exception?.InnerException;
            }

            return false;
        }
    }
}
