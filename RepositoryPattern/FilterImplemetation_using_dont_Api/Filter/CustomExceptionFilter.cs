using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Security.Authentication;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace FilterImplemetation_using_dont_Api.Filter
{
    public class CustomExceptionFilter : IExceptionFilter
    {
        private readonly ILogger<CustomExceptionFilter> _logger; // Logger to log exceptions
        private readonly IHostEnvironment _env;                  // Provides info about hosting environment
        // Constructor receives ILogger and IHostEnvironment via Dependency Injection
        public CustomExceptionFilter(ILogger<CustomExceptionFilter> logger, IHostEnvironment env)
        {
            _logger = logger;  // Assign logger instance to private field
            _env = env;        // Assign environment instance to private field
        }
        // This method is called when an unhandled exception occurs during the request pipeline
        public void OnException(ExceptionContext context)
        {
            // Log the exception details with stack trace and message at Error level
            _logger.LogError(context.Exception, "Unhandled exception occurred.");
            // Initialize default HTTP status code as 500 Internal Server Error
            var statusCode = (int)HttpStatusCode.InternalServerError;
            // Initialize default error title
            var error = "Internal Server Error";
            // Initialize default client-friendly error message
            var message = "An unexpected error occurred. Please try again later.";
            // If the application is running in Development environment
            if (_env.IsDevelopment())
            {
                // Provide detailed exception message for easier debugging
                message = context.Exception.Message;
            }
            // Use a switch statement to handle specific exception types differently
            switch (context.Exception)
            {
                // Handle argument validation errors (e.g., invalid method arguments)
                case ArgumentException argEx:
                    statusCode = (int)HttpStatusCode.BadRequest;  // 400 Bad Request
                    error = "Bad Request";
                    message = argEx.Message;                       // Use exception's message
                    break;
                // Handle resource not found errors
                case KeyNotFoundException _:
                    statusCode = (int)HttpStatusCode.NotFound;    // 404 Not Found
                    error = "Not Found";
                    message = "Resource not found.";               // Generic message for client
                    break;
                // Handle authentication failures
                case AuthenticationException _:
                    statusCode = (int)HttpStatusCode.Unauthorized; // 401 Unauthorized
                    error = "Unauthorized";
                    message = "Authentication failed.";
                    break;
                // Handle unauthorized access attempts
                case UnauthorizedAccessException _:
                    statusCode = (int)HttpStatusCode.Unauthorized; // 401 Unauthorized
                    error = "Unauthorized";
                    message = "Unauthorized access.";
                    break;
                // Handle invalid operations (e.g., state conflicts)
                case InvalidOperationException _:
                    statusCode = (int)HttpStatusCode.Conflict;     // 409 Conflict
                    error = "Conflict";
                    message = context.Exception.Message;           // Use detailed message
                    break;
                // Handle SQL Server exceptions (e.g., connection failures)
                case SqlException _:
                // Handle Entity Framework update exceptions (e.g., database update issues)
                case DbUpdateException _:
                    statusCode = (int)HttpStatusCode.ServiceUnavailable; // 503 Service Unavailable
                    error = "Database Error";
                    message = "A database error occurred. Please try again later.";
                    break;
                // Handle unimplemented functionality exceptions
                case NotImplementedException _:
                    statusCode = (int)HttpStatusCode.NotImplemented;    // 501 Not Implemented
                    error = "Not Implemented";
                    message = "This functionality is not implemented.";
                    break;
                // Handle request timeouts
                case TimeoutException _:
                    statusCode = (int)HttpStatusCode.RequestTimeout;    // 408 Request Timeout
                    error = "Request Timeout";
                    message = "The request timed out. Please try again.";
                    break;
                    // You can add more cases here to handle other exception types as needed
            }
            // Create an anonymous object to structure the JSON error response
            var errorResponse = new
            {
                Status = statusCode, // HTTP status code (e.g., 404, 500)
                Error = error,       // Short error title
                Message = message    // Detailed error message for client
            };
            // Assign the constructed JSON response as the HTTP result
            context.Result = new JsonResult(errorResponse)
            {
                StatusCode = statusCode // Set appropriate HTTP status code on the response
            };
            // Mark the exception as handled so ASP.NET Core doesn't rethrow it
            context.ExceptionHandled = true;
        }
    }
}
