using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Logging;
using System.Linq;

namespace OMSApp.WebAPI.Filters
{
    public class LogFilter : IActionFilter
    {
        private readonly ILogger<LogFilter> _logger;

        public LogFilter(ILogger<LogFilter> logger)
        {
            _logger = logger;
        }

        public void OnActionExecuting(ActionExecutingContext context)
        {
            var request = context.HttpContext.Request;

            var headers = request.Headers.ToDictionary(h => h.Key, h => string.Join(";", h.Value.ToArray()));

            _logger.LogInformation("Incoming request {Method} {Path}{QueryString} from {RemoteIp}. Headers: {Headers}",
                request.Method,
                request.Path,
                request.QueryString,
                context.HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                headers);

            if (context.ActionArguments != null && context.ActionArguments.Count > 0)
            {
                _logger.LogInformation("Action arguments: {@ActionArguments}", context.ActionArguments);
            }
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
            var response = context.HttpContext.Response;

            object resultValue = null;
            int? statusCode = null;

            if (context.Result is ObjectResult objectResult)
            {
                statusCode = objectResult.StatusCode ?? response.StatusCode;
                resultValue = objectResult.Value;
            }
            else if (context.Result is JsonResult jsonResult)
            {
                statusCode = response.StatusCode;
                resultValue = jsonResult.Value;
            }
            else if (context.Result is StatusCodeResult statusCodeResult)
            {
                statusCode = statusCodeResult.StatusCode;
            }
            else
            {
                statusCode = response?.StatusCode;
            }

            _logger.LogInformation("Outgoing response {StatusCode} for {Path}. Result: {@Result}",
                statusCode,
                context.HttpContext.Request.Path,
                resultValue);

            if (context.Exception != null && !context.ExceptionHandled)
            {
                _logger.LogError(context.Exception, "An unhandled exception occurred while executing the action.");
            }
        }
    }
}
