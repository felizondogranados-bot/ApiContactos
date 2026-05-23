namespace ApiContactos.Middleware
{
    public class ApiKeyMiddleware
    {
        private readonly RequestDelegate _next;
        private const string APIKEY = "123456";

        public ApiKeyMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            if (!context.Request.Headers.TryGetValue("ApiKey", out var apiKey))
            {
                context.Response.StatusCode = 401;
                await context.Response.WriteAsync("Api Key requerida");
                return;
            }

            if (apiKey != APIKEY)
            {
                context.Response.StatusCode = 401;
                await context.Response.WriteAsync("Api Key invalida");
                return;
            }

            await _next(context);
        }
    }
}