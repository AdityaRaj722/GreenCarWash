using System.Net;
using System.Text.Json;
 
namespace GreenCarWash.Common.Exceptions
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
 
        public ExceptionMiddleware(RequestDelegate next)
        {
            _next = next;
        }
 
        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
 
                var result = JsonSerializer.Serialize(new
                {
                    message = ex.Message
                });
 
                await context.Response.WriteAsync(result);
            }
        }
    }
}
 