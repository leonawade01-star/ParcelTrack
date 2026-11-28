using System.Diagnostics;

namespace ParcelTrack.Middleware
{
    public class RequestLogMiddleware
    {
        private readonly RequestDelegate _next;

        private static int request_count = 0;

        public RequestLogMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            request_count = request_count + 1;
            string id = request_count.ToString();
            Stopwatch watch = Stopwatch.StartNew();

            context.Response.Headers["X-Request-Id"] = id;

            await _next(context);

            watch.Stop();
            Console.WriteLine("[" + id + "]" + context.Request.Method + " " + context.Request.Path
                + "->" + context.Response.StatusCode + "in" + watch.ElapsedMilliseconds + "ms");
        }
    }
}
