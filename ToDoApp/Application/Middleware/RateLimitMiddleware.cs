
using System.Diagnostics;

namespace ToDoApp.Application.Middleware
{
    public class RateLimitMiddleware : IMiddleware
    {
        private int cnt = 0;
        private Stopwatch stopwatch = Stopwatch.StartNew();
        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            cnt++;
            if (cnt > 10 && stopwatch.ElapsedMilliseconds < 30000)
            {
                throw new Exception("Can not over 10 requests per 30s");
            }
            else if (stopwatch.ElapsedMilliseconds > 30000)
            {
                cnt = 0;
                stopwatch.Restart();
            }
            else
            {
                await next(context);
            }
        }
    }
}
