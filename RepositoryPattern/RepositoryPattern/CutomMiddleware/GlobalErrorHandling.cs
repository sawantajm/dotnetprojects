using System.Text.Json.Serialization;
using Azure.Core;
using Microsoft.AspNetCore.Routing;
using Newtonsoft.Json;


namespace RepositoryPattern.CutomMiddleware
{
    public class GlobalErrorHandling
    {
        private readonly RequestDelegate _nextRequest;

        public GlobalErrorHandling(RequestDelegate requestDelegate)
        {
            _nextRequest = requestDelegate;
        }
        
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _nextRequest(context);
                
            }
            catch 
            {
                context.Response.ContentType = "application/Problem+json";
                context.Response.StatusCode = StatusCodes.Status500InternalServerError;
               
                var errorResponse = new Error
                {
                    error = " Internal Server Error ",
                    ErrorDescription = "An unexpected error occurred. Please try again later."
                };
                var errorJson = JsonConvert.SerializeObject(errorResponse);
                await context.Response.WriteAsync(errorJson);
            }
        }
    }
}
