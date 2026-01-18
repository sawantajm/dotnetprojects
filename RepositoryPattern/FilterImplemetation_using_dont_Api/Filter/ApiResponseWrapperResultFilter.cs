using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;

namespace FilterImplemetation_using_dont_Api.Filter
{
    public class ApiResponseWrapperResultFilter : IResultFilter
    {
        public void OnResultExecuting(ResultExecutingContext context)
        {
            // Check if the result returned by the action is an ObjectResult (typically JSON data)
            if (context.Result is ObjectResult objectResult)
            {
                // Create a new anonymous object to wrap the original response
                // Status: HTTP status code (default 200 if not set)
                // Message: "Success" for 200 status, otherwise "Error"
                // Data: The original value returned by the action method
                var wrappedResponse = new
                {
                    Status = objectResult.StatusCode ?? 200,
                    Message = objectResult.StatusCode == 200 ? "Success" : "Error",
                    Data = objectResult.Value
                };
                // Replace the original action result with a new JsonResult wrapping the above structure
                // Maintain the original status code on the new JsonResult
                context.Result = new JsonResult(wrappedResponse)
                {
                    StatusCode = objectResult.StatusCode
                };
            }
            // If the result is EmptyResult (no content returned)
            else if (context.Result is EmptyResult)
            {
                // Wrap it with a standard response indicating no content
                var wrappedResponse = new
                {
                    Status = 204,               // HTTP 204 No Content status code
                    Message = "No Content",    // Informative message
                    Data = (object?)null       // Data is null
                };
                // Replace EmptyResult with a JsonResult to maintain consistent response format
                context.Result = new JsonResult(wrappedResponse)
                {
                    StatusCode = 204           // Set HTTP status to 204 No Content
                };
            }
            // Additional result types (e.g., ContentResult, FileResult) could be handled similarly if needed
        }
        // This method runs after the result has been executed (after response is sent)
        public void OnResultExecuted(ResultExecutedContext context)
        {
            // This is optional for post-result processing and currently left empty
        }
    }
}
