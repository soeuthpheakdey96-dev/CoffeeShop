using CoffeShopApi.Exceptions;

namespace CoffeShopApi.Middleware
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;

        public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (NotFoundException ex) { await Write(context, 404, ex.Message); }
            catch (BadRequestException ex) { await Write(context, 400, ex.Message); }
            catch (ConflictException ex) { await Write(context, 409, ex.Message); }
            catch (InvalidOperationException ex) { await Write(context, 400, ex.Message); }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled exception");
                await Write(context, 500, "An unexpected error occurred.");
            }
        }

        private static async Task Write(HttpContext context, int status, string message)
        {
            context.Response.StatusCode = status;
            await context.Response.WriteAsJsonAsync(new { status, message });
        }
    }
}
