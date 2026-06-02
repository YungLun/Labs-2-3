using System.Text;

namespace StudentWorshopPortal.Middleware
{
    public class ValidationMiddleware
    {
        private readonly RequestDelegate _next;

        public ValidationMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            if (context.Request.Path == "/Workshop/Create"
                && context.Request.Method == "POST")
            {
                context.Request.EnableBuffering();

                using var reader = new StreamReader(
                    context.Request.Body,
                    Encoding.UTF8,
                    leaveOpen: true);

                var body = await reader.ReadToEndAsync();

                context.Request.Body.Position = 0;

                if (body.Contains("Title=&") ||
                    body.Contains("Instructor=&") ||
                    body.Contains("Location=&") ||
                    body.Contains("Description="))
                {
                    context.Response.ContentType = "text/html";

                    await context.Response.WriteAsync(@"
                        <script>
                            alert('Workshop validation failed.');
                            window.history.back();
                        </script>");

                    return;
                }
            }

            await _next(context);
        }
    }
}
