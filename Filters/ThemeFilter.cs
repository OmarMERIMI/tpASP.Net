using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using tpASP.Net.Enums;
using tpASP.Net.Services.Interfaces;

namespace tpASP.Net.Filters
{
    public class ThemeFilter : IActionFilter
    {
        private readonly ISessionService _sessionService;
        private const string ThemeSessionKey = "AppTheme";

        public ThemeFilter(ISessionService sessionService)
        {
            _sessionService = sessionService;
        }

        public void OnActionExecuting(ActionExecutingContext context)
        {
            var currentTheme = _sessionService.Get<Theme?>(ThemeSessionKey) ?? Theme.Light;
            if (context.HttpContext.Request.Query.ContainsKey("theme"))
            {
                var themeParam = context.HttpContext.Request.Query["theme"].ToString();
                if (Enum.TryParse<Theme>(themeParam, true, out var newTheme))
                {
                    currentTheme = newTheme;
                    _sessionService.Set(ThemeSessionKey, currentTheme);
                }
            }
            var controller = context.Controller as Controller;
            if (controller != null)
            {
                controller.ViewData["CurrentTheme"] = currentTheme;
                controller.ViewData["ThemeClass"] = currentTheme == Theme.Dark ? "dark-theme" : "light-theme";
                controller.ViewData["IsDarkTheme"] = currentTheme == Theme.Dark;
            }
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
        }
    }
}