using System.Text.Json;
using MISA.Web06.Common;

namespace Misa.Web.API.Middlewares
{
    /// <summary>
    /// Middleware bat loi toan cuc cho toan bo request.
    /// Neu co exception chua duoc xu ly, middleware se log va tra JSON loi thong nhat.
    /// </summary>
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionMiddleware> _logger;

        /// <summary>
        /// Khoi tao middleware voi next delegate va logger.
        /// </summary>
        public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        /// <summary>
        /// Di qua request pipeline va bat cac loi khong duoc xu ly.
        /// </summary>
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Business validation failed. TraceId: {TraceId}", context.TraceIdentifier);
                context.Response.StatusCode = StatusCodes.Status409Conflict;
                context.Response.ContentType = "application/json";

                var payload = new
                {
                    devMsg = ex.Message,
                    userMsg = ex.Message,
                    traceId = context.TraceIdentifier
                };

                await context.Response.WriteAsync(JsonSerializer.Serialize(payload));
            }
            catch (Exception ex)
            {
                // Ghi log kem traceId de de truy vet.
                _logger.LogError(ex, "Unhandled exception. TraceId: {TraceId}", context.TraceIdentifier);
                context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                context.Response.ContentType = "application/json";

                // Payload loi chung cho client.
                var payload = new
                {
                    devMsg = ex.Message,
                    userMsg = Resource1.Error_General,
                    traceId = context.TraceIdentifier
                };

                await context.Response.WriteAsync(JsonSerializer.Serialize(payload));
            }
        }
    }
}
