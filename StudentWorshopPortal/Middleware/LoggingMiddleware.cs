namespace StudentWorshopPortal.Middleware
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
            _logger.LogInformation("========== REQUEST ==========");
            _logger.LogInformation("Method: {Method}", context.Request.Method);
            _logger.LogInformation("Path: {Path}", context.Request.Path);
            _logger.LogInformation("QueryString: {QueryString}", context.Request.QueryString);

            await _next(context);

            _logger.LogInformation("Status Code: {StatusCode}", context.Response.StatusCode);
            _logger.LogInformation("=============================");
        }
    }
}