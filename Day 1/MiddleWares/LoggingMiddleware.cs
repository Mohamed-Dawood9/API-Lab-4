using System.Diagnostics;

namespace Day_1.MiddleWares
{
    public class LoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<LoggingMiddleware> _logger;

        public LoggingMiddleware(
            RequestDelegate next,
            ILogger<LoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            Stopwatch sw = new();
            sw.Start();
            string method = context.Request.Method;
            string path = context.Request.Path;

            string userName = context.User.Identity?.IsAuthenticated == true?context.User.Identity.Name :"Anonymous";

            string ipAddress = context.Connection.RemoteIpAddress?.ToString() ?? "Unknown";

            _logger.LogInformation(
                $"Request Started || Method: {method} | Path: {path} | User: {userName} | IP: {ipAddress}"
            );


            await _next(context);

            sw.Stop();

            int statusCode = context.Response.StatusCode;
            long elapsedMs = sw.ElapsedMilliseconds;

            _logger.LogInformation(
                $"Request Finished || Status Code: {statusCode} | Time Taken: {elapsedMs} ms"
            );
        }
    }
}
