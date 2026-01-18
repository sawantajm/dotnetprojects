using Microsoft.AspNetCore.Mvc.Filters;
using System.Text.Json;

namespace FilterImplemetation_using_dont_Api.Filter
{
    public class RequestResponseLoggingFilter : IActionFilter
    {
        private readonly ILogger<RequestResponseLoggingFilter> _logger;
        // Constructor receives ILogger<RequestResponseLoggingFilter> via Dependency Injection
        public RequestResponseLoggingFilter(ILogger<RequestResponseLoggingFilter> logger)
        {
            _logger = logger; // Assign logger instance to private field
        }
        // This method executes just before the action method runs
        public void OnActionExecuting(ActionExecutingContext context)
        {
            // Get HttpContext from the current action context
            var httpContext = context.HttpContext;
            // Get the incoming HTTP request from HttpContext
            var request = httpContext.Request;
            // Serialize the query string parameters to JSON string for logging
            var query = JsonSerializer.Serialize(request.Query);
            // Serialize the route data (like URL parameters) to JSON string for logging
            var routeData = JsonSerializer.Serialize(context.RouteData.Values);
            // Serialize all HTTP request headers to JSON string for logging
            var headers = JsonSerializer.Serialize(request.Headers);
            // Log detailed information about the incoming HTTP request
            // Including HTTP method (GET, POST, etc.), request path, query parameters, route data, and headers
            _logger.LogInformation($"Request Incoming: Method={request.Method}, Path={request.Path}, Query={query}, RouteData={routeData}, Headers={headers}");
        }
        // This method executes immediately after the action method has run
        public void OnActionExecuted(ActionExecutedContext context)
        {
            // Get HttpContext from the current action context
            var httpContext = context.HttpContext;
            // Get the HTTP response that will be sent to the client
            var response = httpContext.Response;
            // Log the HTTP status code of the outgoing response (e.g., 200, 404, 500)
            _logger.LogInformation($"Response Outgoing: StatusCode={response.StatusCode}");
        }
    }
}
