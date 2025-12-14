// Filters/ExceptionFilter.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Mvc.Controllers;

namespace tpASP.Net.Filters
{
    public class ExceptionFilter : IExceptionFilter
    {
        private readonly ILogger<ExceptionFilter> _logger;
        private readonly IWebHostEnvironment _environment;
        private readonly ITempDataDictionaryFactory _tempDataFactory;

        public ExceptionFilter(
            ILogger<ExceptionFilter> logger,
            IWebHostEnvironment environment,
            ITempDataDictionaryFactory tempDataFactory)
        {
            _logger = logger;
            _environment = environment;
            _tempDataFactory = tempDataFactory;
        }

        public void OnException(ExceptionContext context)
        {
            var exception = context.Exception;
            var actionName = context.ActionDescriptor.DisplayName;
            var path = context.HttpContext.Request.Path;
            _logger.LogError(
                exception,
                "Exception non gérée - Action: {Action}, Chemin: {Path}, Message: {Message}",
                actionName, path, exception.Message);

            var errorMessage = _environment.IsDevelopment()
                ? $"Erreur: {exception.Message}\n\nStack Trace:\n{exception.StackTrace}"
                : "Une erreur s'est produite lors du traitement de votre demande.";
            if (context.ActionDescriptor is ControllerActionDescriptor)
            {
                var tempData = _tempDataFactory.GetTempData(context.HttpContext);
                tempData["Error"] = errorMessage;

                context.Result = new RedirectToActionResult("Index", "Todo", null);
            }
            else
            {
                context.Result = new ObjectResult(new
                {
                    error = "Une erreur interne s'est produite",
                    message = errorMessage,
                    timestamp = DateTime.Now
                })
                {
                    StatusCode = 500
                };
            }

            context.ExceptionHandled = true;
        }
    }
}