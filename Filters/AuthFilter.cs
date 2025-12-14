using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using tpASP.Net.Services.Interfaces;

namespace tpASP.Net.Filters
{
    public class AuthFilter : IAuthorizationFilter
    {
        private readonly ISessionService _sessionService;
        private readonly ILogger<AuthFilter> _logger;
        private const string UserSessionKey = "AuthenticatedUser";

        public AuthFilter(ISessionService sessionService, ILogger<AuthFilter> logger)
        {
            _sessionService = sessionService;
            _logger = logger;
        }

        public void OnAuthorization(AuthorizationFilterContext context)
        {
            
            var authenticatedUser = _sessionService.Get<string>(UserSessionKey);

            if (string.IsNullOrEmpty(authenticatedUser))
            {
                _logger.LogWarning("Tentative d'accès non autorisé à {Path}", context.HttpContext.Request.Path);

                
                context.Result = new RedirectToActionResult("Login", "Auth", null);
                return;
            }

            _logger.LogDebug("Utilisateur authentifié : {User}", authenticatedUser);
            if (context.HttpContext.Items != null)
            {
                context.HttpContext.Items["AuthenticatedUser"] = authenticatedUser;
            }
        }
    }
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false)]
    public class RequireAuthAttribute : TypeFilterAttribute
    {
        public RequireAuthAttribute() : base(typeof(AuthFilter))
        {
        }
    }
}