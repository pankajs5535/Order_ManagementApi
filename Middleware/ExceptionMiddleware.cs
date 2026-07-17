using System.Text.Json;                  // Converts C# objects to JSON.
using Order_ManagementApi.Models;        // Imports the ErrorResponse model.

namespace Order_ManagementApi.Middleware
{
    public class ExceptionMiddleware
    {
        // Executes the next middleware in the request pipeline.
        private readonly RequestDelegate _next;

        // Logs exception details.
        private readonly ILogger<ExceptionMiddleware> _logger;

        // Gets the current application environment.
        private readonly IWebHostEnvironment _environment;

        public ExceptionMiddleware(
            RequestDelegate next,
            ILogger<ExceptionMiddleware> logger,
            IWebHostEnvironment environment)
        {
            _next = next;
            _logger = logger;
            _environment = environment;
        }

        // Executes for every incoming HTTP request.
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                // Passes the request to the next middleware.
                await _next(context);
            }
            catch (Exception ex)
            {
                // Writes exception details to the log.
                _logger.LogError(ex, ex.Message);

                // Handles the exception and returns a JSON response.
                await HandleExceptionAsync(context, ex);
            }
        }

        // Creates a standardized error response.
        private async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            // Sets the response content type.
            context.Response.ContentType = "application/json";

            int statusCode;
            string message;

            // Maps exceptions to HTTP status codes.
            switch (exception)
            {
                case ArgumentException:
                    statusCode = StatusCodes.Status400BadRequest;
                    message = exception.Message;
                    break;

                case KeyNotFoundException:
                    statusCode = StatusCodes.Status404NotFound;
                    message = exception.Message;
                    break;

                case UnauthorizedAccessException:
                    statusCode = StatusCodes.Status401Unauthorized;
                    message = "Unauthorized access.";
                    break;

                default:
                    statusCode = StatusCodes.Status500InternalServerError;

                    // Returns detailed errors only in Development.
                    message = _environment.IsDevelopment()
                        ? exception.Message
                        : "An unexpected error occurred.";

                    break;
            }

            // Sets the HTTP status code.
            context.Response.StatusCode = statusCode;

            // Creates the error response object.
            var response = new ErrorResponse
            {
                StatusCode = statusCode,
                Success = false,
                Message = message,
                Timestamp = DateTime.UtcNow
            };

            // Converts the object into JSON.
            var jsonResponse = JsonSerializer.Serialize(response);

            // Sends the JSON response to the client.
            await context.Response.WriteAsync(jsonResponse);
        }
    }
}





/*
 
Middleware Name : ExceptionMiddleware

        Purpose:
        Handles all unhandled exceptions occurring anywhere in the application.
        Instead of returning ASP.NET Core's default error response, it returns
        a standardized JSON response.

        Flow:
        Client
            │
            ▼
        Exception Middleware
            │
            ▼
        Authentication
            │
            ▼
        Authorization
            │
            ▼
        Controller
            │
            ▼
        Service
            │
            ▼
        Repository
            │
            ▼
        Database

        If any layer throws an exception, control comes back to this middleware.






using System.Text.Json;

We'll use this namespace later to convert our error object into JSON before sending it to the client.

namespace Order_ManagementApi.Middleware

This places the class inside the Middleware namespace, matching the folder structure.

public class ExceptionMiddleware

This is our custom middleware class. Every incoming request will pass through this class once we register it in Program.cs.




Client
   │
   ▼
ExceptionMiddleware
   │
   ▼
Authentication
   │
   ▼
Authorization
   │
   ▼
Controller
   │
   ▼
Service


*/