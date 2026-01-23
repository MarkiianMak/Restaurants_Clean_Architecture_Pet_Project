
using System.Diagnostics;

namespace Restaurants.API.Middleware;

public class TimeTrackingMiddleware(ILogger<TimeTrackingMiddleware> logger) : IMiddleware
{
    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        Stopwatch stopwatch = Stopwatch.StartNew();
        await next.Invoke(context);
        
            stopwatch.Stop();

        if(stopwatch.ElapsedMilliseconds >= 4000)
        {
            logger.LogInformation("Request took 4 or more seconds, [{Verb}], {Path}, {Time}",
                context.Request.Method,
                context.Request.Path,
                stopwatch.ElapsedMilliseconds);
        }
        else
        {
            logger.LogInformation("Request took 4 or more seconds, [{Verb}], {Path}, {Time}",
                context.Request.Method,
                context.Request.Path,
                stopwatch.ElapsedMilliseconds);
        }
    }
}
