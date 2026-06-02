namespace StudentWorshopPortal.Middleware
{
    public class MaintenanceMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IConfiguration _configuration;

        public MaintenanceMiddleware(
            RequestDelegate next,
            IConfiguration configuration)
        {
            _next = next;
            _configuration = configuration;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            bool maintenanceMode =
                _configuration.GetValue<bool>("MaintenanceMode");

            if (maintenanceMode &&
                !context.Request.Path.StartsWithSegments("/Home/Maintenance"))
            {
                context.Response.Redirect("/Home/Maintenance");
                return;
            }

            await _next(context);
        }
    }
}
