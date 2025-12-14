
using Microsoft.AspNetCore.Mvc;
using tpASP.Net.Filters;
using tpASP.Net.Services.Interfaces;
using tpASP.Net.ViewModels;

namespace tpASP.Net.Controllers
{
    
    [ServiceFilter(typeof(LoggingFilter))]
    [ServiceFilter(typeof(ExceptionFilter))]
    [ServiceFilter(typeof(ThemeFilter))]
    public class AuthController : Controller
    {
        private readonly ISessionService _sessionService;
        private readonly ILogger<AuthController> _logger;
        private const string UserSessionKey = "AuthenticatedUser";

        public AuthController(ISessionService sessionService, ILogger<AuthController> logger)
        {
            _sessionService = sessionService;
            _logger = logger;
        }
        public IActionResult Login()
        {
            var currentUser = _sessionService.Get<string>(UserSessionKey);
            if (!string.IsNullOrEmpty(currentUser))
            {
                return RedirectToAction("Index", "Todo");
            }

            return View(new LoginViewModel());
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ServiceFilter(typeof(ValidationFilter))]
        public IActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            
            if (!string.IsNullOrWhiteSpace(model.Username) && !string.IsNullOrWhiteSpace(model.Password))
            {
                _sessionService.Set(UserSessionKey, model.Username);

                _logger.LogInformation("Utilisateur connecté: {Username}", model.Username);

                TempData["Success"] = $"Bienvenue {model.Username}!";
                return RedirectToAction("Index", "Todo");
            }

            ModelState.AddModelError("", "Nom d'utilisateur ou mot de passe incorrect");
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            var username = _sessionService.Get<string>(UserSessionKey);

            _sessionService.Remove(UserSessionKey);

            _logger.LogInformation("Utilisateur déconnecté: {Username}", username);

            TempData["Success"] = "Vous avez été déconnecté avec succès.";
            return RedirectToAction(nameof(Login));
        }

        public IActionResult Register()
        {
            return View(new RegisterViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [ServiceFilter(typeof(ValidationFilter))]
        public IActionResult Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            _logger.LogInformation("Nouvel utilisateur enregistré: {Username}", model.Username);

            TempData["Success"] = "Inscription réussie! Vous pouvez maintenant vous connecter.";
            return RedirectToAction(nameof(Login));
        }
    }
}