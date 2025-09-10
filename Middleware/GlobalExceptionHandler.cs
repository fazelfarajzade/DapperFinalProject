using System.Diagnostics;

namespace DapperFinalProject.Middleware
{
    public class GlobalExceptionHandler
    {
        private readonly RequestDelegate _next;

        public GlobalExceptionHandler(RequestDelegate next)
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
                var eventLog = new
                {
                    Message = ex.Message,
                    StackTrace = ex.StackTrace,
                    RegDateTime = DateTime.Now
                };
                context.Response.StatusCode = 500;
                await context.Response.WriteAsJsonAsync(eventLog);
            }
        }
    }
}
