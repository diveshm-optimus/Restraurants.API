
using System.Diagnostics;

namespace Restraurants.API.Middlewares
{
    public class TimeLoggingMiddleware(ILogger<TimeLoggingMiddleware> logger) : IMiddleware
    {
        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            var watch = Stopwatch.StartNew();
            await next.Invoke(context);
            watch.Stop();

            if(watch.ElapsedMilliseconds/1000 > 4)
            {
                logger.LogInformation($"Long Running Request: {context.Request.Method} {context.Request.Path} took {watch.ElapsedMilliseconds} ms");
            }
        }
    }
}
