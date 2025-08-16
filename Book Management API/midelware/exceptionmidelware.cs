using System.Net;
using System.Text.Json;

namespace Book_Management_API.midelware
{
    public class Exceptionmidelware
    {

        private readonly RequestDelegate _next;

        public Exceptionmidelware (RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {

            try
            {
                await _next(context);
            }
            catch(Exception ex)
            {
                context.Response.ContentType = "application/json";
                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

                var response = new { message = ex.Message };
                await context.Response.WriteAsync(JsonSerializer.Serialize(response));
            }

        }

    }
}
