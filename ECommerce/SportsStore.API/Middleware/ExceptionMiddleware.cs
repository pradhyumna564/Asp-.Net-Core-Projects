using SportsStore.API.Errors;
using System.Text.Json;
namespace SportsStore.API.Middleware
{
    public class ExceptionMiddleware
    {
        RequestDelegate _next;
        ILogger<ExceptionMiddleware> _logger;
        IHostEnvironment _env;

        public ExceptionMiddleware(RequestDelegate _next, ILogger<ExceptionMiddleware> logger, IHostEnvironment env)
        {
            this._next = _next;
            this._logger = logger;
            this._env = env;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                context.Response.ContentType = "application/json";
                context.Response.StatusCode = 500;
                var response = _env.IsDevelopment()?new ApiException(context.Response.StatusCode, ex.Message, ex.StackTrace?.ToString()):new ApiException(context.Response.StatusCode, "Internal Server Error");
                var options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
                await context.Response.WriteAsync(JsonSerializer.Serialize(response, options));
            }

        }
    }
}
