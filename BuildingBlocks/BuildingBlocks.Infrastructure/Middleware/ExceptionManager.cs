using BuildingBlocks.Domain.Constants;
using BuildingBlocks.Domain.Models.Response;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Data.SqlClient;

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
                                await context.Response.WriteAsync(
                                    OMSResponse.ExceptionResponse("Invalid data or constraint violation.").ToString());
                            }
                            else
                            {
                                // Handle other exceptions
                                await context.Response.WriteAsync(
                                    OMSResponse.ExceptionResponse("Unable to process your request at this time.").ToString());
                            }
                        }
                    });
                });
        }

        private static bool IsConstraintViolation(Exception exception)
        {
            // Check if the exception or its inner exceptions are related to constraint violations
            while (exception != null)
            {
                if (exception is DbUpdateException dbUpdateException)
                {
                    // Check the specific exception types related to constraint violations
                    if (dbUpdateException.InnerException is SqlException sqlException &&
                        (sqlException.Number == 547 || sqlException.Number == 2601))
                    {
                        return true;
                    }
                }

                exception = exception.InnerException;
            }

            return false;
        }
    }
}
