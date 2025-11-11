namespace TaskManagerApp.Middleware
{
    public class TenantResolver
    {
        private readonly RequestDelegate _next;

        public TenantResolver(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            if (context.Request.Headers.TryGetValue("tenant", out var tenantFromHeader))
            {
                context.Items["TenantId"] = tenantFromHeader.ToString();
            }

            await _next(context);
        }
    }
}
