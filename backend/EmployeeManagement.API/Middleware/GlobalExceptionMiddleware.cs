namespace EmployeeManagement.API.Middleware
{
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionMiddleware> _logger;
        public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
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
            catch (Exception ex)
            {
                if (context.Response.HasStarted)
                {
                    _logger.LogError(ex,"An exception occurred after the response started.");

                    throw;
                }
                var statusCode = ex switch
                {
                    ArgumentException => StatusCodes.Status400BadRequest,
                    KeyNotFoundException => StatusCodes.Status404NotFound,
                    UnauthorizedAccessException => StatusCodes.Status403Forbidden,
                    _ => StatusCodes.Status500InternalServerError
                };

                if(statusCode >= 500)
                {
                    _logger.LogError(ex, "An unhandled exception occurred while processing the request.");
                }
                else
                {
                    _logger.LogWarning(ex, "A client error occurred while processing the request. StatusCode: {StatusCode}",statusCode);
                }
                context.Response.Clear();
                context.Response.StatusCode = statusCode;
                context.Response.ContentType = "application/json";
              
                var response = new
                {
                    message = statusCode switch
                    {
                        400 => "Invalid request",
                        404 => "Resource not found",
                        403 => "You are not authorized to perform this action.",
                        _ => "An unexpected error occurred. Please try again later."
                    },
                };
                await context.Response.WriteAsJsonAsync(response);
            }
            
        }
    }
}
