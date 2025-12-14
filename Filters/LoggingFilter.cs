using Microsoft.AspNetCore.Mvc.Filters;
using System.Diagnostics;
using System.Text.Json;

namespace tpASP.Net.Filters
{
    
    public class LoggingFilter : IActionFilter
    {
        private readonly ILogger<LoggingFilter> _logger;
        private Stopwatch? _stopwatch;
        private string? _requestId;

        public LoggingFilter(ILogger<LoggingFilter> logger)
        {
            _logger = logger;
        }

        public void OnActionExecuting(ActionExecutingContext context)
        {
            _stopwatch = Stopwatch.StartNew();
            _requestId = Guid.NewGuid().ToString("N")[..8];

            var controllerName = context.Controller.GetType().Name;
            var actionName = context.ActionDescriptor.DisplayName;
            var httpMethod = context.HttpContext.Request.Method;
            var path = context.HttpContext.Request.Path;
            var queryString = context.HttpContext.Request.QueryString.ToString();
            var ipAddress = context.HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown";
            var userAgent = context.HttpContext.Request.Headers["User-Agent"].ToString();

            _logger.LogInformation(
                "[{RequestId}] ▶️ DÉBUT - {HttpMethod} {Path}{QueryString} | Contrôleur: {Controller} | Action: {Action} | IP: {IP}",
                _requestId, httpMethod, path, queryString, controllerName, actionName, ipAddress);

            if (context.ActionArguments.Any())
            {
                try
                {
                    var parametersJson = JsonSerializer.Serialize(context.ActionArguments, new JsonSerializerOptions
                    {
                        WriteIndented = false,
                        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                    });
                    _logger.LogDebug("[{RequestId}] 📝 Paramètres: {Parameters}", _requestId, parametersJson);
                }
                catch (Exception ex)
                {
                    _logger.LogDebug("[{RequestId}] ⚠️ Impossible de sérialiser les paramètres: {Error}", _requestId, ex.Message);
                }
            }

           
            if (!string.IsNullOrEmpty(userAgent))
            {
                _logger.LogDebug("[{RequestId}] 🌐 User-Agent: {UserAgent}", _requestId, userAgent);
            }

           
            context.HttpContext.Items["RequestId"] = _requestId;
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
            _stopwatch?.Stop();

            var controllerName = context.Controller.GetType().Name;
            var actionName = context.ActionDescriptor.DisplayName;
            var elapsedTime = _stopwatch?.ElapsedMilliseconds ?? 0;
            var statusCode = context.HttpContext.Response.StatusCode;

         
            var logLevel = elapsedTime switch
            {
                > 5000 => LogLevel.Warning,
                > 2000 => LogLevel.Information, 
                _ => LogLevel.Debug
            };

            if (context.Exception != null)
            {
                _logger.LogError(
                    context.Exception,
                    "[{RequestId}] ❌ ERREUR - Contrôleur: {Controller} | Action: {Action} | Temps: {ElapsedTime}ms | Exception: {ExceptionMessage}",
                    _requestId, controllerName, actionName, elapsedTime, context.Exception.Message);
            }
            else
            {
                var statusEmoji = statusCode switch
                {
                    200 => "✅",
                    201 => "✅",
                    204 => "✅",
                    400 => "⚠️",
                    401 => "🔒",
                    403 => "🚫",
                    404 => "❓",
                    500 => "❌",
                    _ => "ℹ️"
                };

                var performanceEmoji = elapsedTime switch
                {
                    > 5000 => "🐌",
                    > 2000 => "⏱️",
                    > 1000 => "⚡",
                    _ => "🚀"
                };

                _logger.Log(
                    logLevel,
                    "[{RequestId}] {StatusEmoji} FIN - Contrôleur: {Controller} | Action: {Action} | Temps: {ElapsedTime}ms {PerformanceEmoji} | Status: {StatusCode}",
                    _requestId, statusEmoji, controllerName, actionName, elapsedTime, performanceEmoji, statusCode);
                if (context.Result != null)
                {
                    var resultType = context.Result.GetType().Name;
                    _logger.LogDebug("[{RequestId}] 📤 Type de résultat: {ResultType}", _requestId, resultType);
                }
            }
        }
    }
}