using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Http;

namespace CineReserveAPI.Middleware
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;

        public ExceptionMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                context.Response.StatusCode =
                    (int)HttpStatusCode.BadRequest;

                context.Response.ContentType =
                    "application/json";

                var result = JsonSerializer.Serialize(
                    new
                    {
                        message = ex.Message
                    });

                await context.Response.WriteAsync(result);
            }
        }
    }
}