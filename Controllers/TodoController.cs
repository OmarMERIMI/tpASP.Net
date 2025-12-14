using Microsoft.AspNetCore.Mvc;
using tpASP.Net.Enums;
using tpASP.Net.Filters;
using tpASP.Net.Mappers;
using tpASP.Net.Models;
using tpASP.Net.Services.Interfaces;
using tpASP.Net.ViewModels;

namespace tpASP.Net.Controllers
{
    
    [ServiceFilter(typeof(LoggingFilter))]
    [ServiceFilter(typeof(ExceptionFilter))]
    [ServiceFilter(typeof(ThemeFilter))]
    [RequireAuth] 
    public class TodoController : Controller
    {
        private readonly ISessionService _sessionService;
        private const string TodosSessionKey = "TodosList";
        private readonly ILogger<TodoController> _logger;

        public TodoController(ISessionService sessionService, ILogger<TodoController> logger)
        {
            _sessionService = sessionService ?? throw new ArgumentNullException(nameof(sessionService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));

            InitializeSession();
        }

        
        private void InitializeSession()
        {
            if (!_sessionService.Exists(TodosSessionKey))
            {
                var initialTodos = new List<Todo>
                {
                    new Todo
                    {
                        Id = 1,
                        Libelle = "Apprendre ASP.NET Core MVC",
                        Description = "Comprendre l'architecture MVC et les bonnes pratiques",
                        DateLimite = DateTime.Now.AddDays(7),
                        Status = TodoStatus.DOING
                    },
                    new Todo
                    {
                        Id = 2,
                        Libelle = "Implémenter les principes SOLID",
                        Description = "Appliquer les 5 principes SOLID dans le projet",
                        DateLimite = DateTime.Now.AddDays(14),
                        Status = TodoStatus.TODO
                    },
                    new Todo
                    {
                        Id = 3,
                        Libelle = "Créer des filtres personnalisés",
                        Description = "Développer des filtres pour validation, logging et gestion d'erreurs",
                        DateLimite = DateTime.Now.AddDays(-2),
                        Status = TodoStatus.DONE
                    }
                };

                _sessionService.Set(TodosSessionKey, initialTodos);
                _logger.LogInformation("Session initialisée avec {Count} todos", initialTodos.Count);
            }
        }

      
        private List<Todo> GetTodosFromSession()
        {
            return _sessionService.Get<List<Todo>>(TodosSessionKey) ?? new List<Todo>();
        }

        private void SaveTodosToSession(List<Todo> todos)
        {
            _sessionService.Set(TodosSessionKey, todos);
        }

        private int GetNextId(List<Todo> todos)
        {
            return todos.Any() ? todos.Max(t => t.Id) + 1 : 1;
        }

        public IActionResult Index()
        {
            var todos = GetTodosFromSession();
            var viewModels = todos.ToViewModelList();

            _logger.LogInformation("Affichage de {Count} todos", viewModels.Count);

            return View(viewModels);
        }

        public IActionResult Create()
        {
            return View(new CreateTodoViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [ServiceFilter(typeof(ValidationFilter))]
        public IActionResult Create(CreateTodoViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                return View(viewModel);
            }

            var todos = GetTodosFromSession();
            var newTodo = viewModel.ToModel();
            newTodo.Id = GetNextId(todos);

            todos.Add(newTodo);
            SaveTodosToSession(todos);

            _logger.LogInformation("Todo créé avec succès - ID: {Id}, Libellé: {Libelle}", newTodo.Id, newTodo.Libelle);

            TempData["Success"] = "La tâche a été créée avec succès!";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            var todos = GetTodosFromSession();
            var todo = todos.FirstOrDefault(t => t.Id == id);

            if (todo == null)
            {
                _logger.LogWarning("Todo non trouvé - ID: {Id}", id);
                TempData["Error"] = "La tâche demandée n'existe pas.";
                return RedirectToAction(nameof(Index));
            }

            var viewModel = todo.ToUpdateViewModel();
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [ServiceFilter(typeof(ValidationFilter))]
        public IActionResult Edit(int id, UpdateTodoViewModel viewModel)
        {
            if (id != viewModel.Id)
            {
                _logger.LogWarning("Incohérence d'ID - URL: {UrlId}, ViewModel: {ViewModelId}", id, viewModel.Id);
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return View(viewModel);
            }

            var todos = GetTodosFromSession();
            var todo = todos.FirstOrDefault(t => t.Id == id);

            if (todo == null)
            {
                _logger.LogWarning("Todo non trouvé pour modification - ID: {Id}", id);
                TempData["Error"] = "La tâche demandée n'existe pas.";
                return RedirectToAction(nameof(Index));
            }

            todo.UpdateFromViewModel(viewModel);
            SaveTodosToSession(todos);

            _logger.LogInformation("Todo modifié avec succès - ID: {Id}, Libellé: {Libelle}", todo.Id, todo.Libelle);

            TempData["Success"] = "La tâche a été modifiée avec succès!";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete(int id)
        {
            var todos = GetTodosFromSession();
            var todo = todos.FirstOrDefault(t => t.Id == id);

            if (todo == null)
            {
                _logger.LogWarning("Todo non trouvé pour suppression - ID: {Id}", id);
                TempData["Error"] = "La tâche demandée n'existe pas.";
                return RedirectToAction(nameof(Index));
            }

            var viewModel = todo.ToViewModel();
            return View(viewModel);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var todos = GetTodosFromSession();
            var todo = todos.FirstOrDefault(t => t.Id == id);

            if (todo == null)
            {
                _logger.LogWarning("Todo non trouvé pour suppression - ID: {Id}", id);
                TempData["Error"] = "La tâche demandée n'existe pas.";
                return RedirectToAction(nameof(Index));
            }

            todos.Remove(todo);
            SaveTodosToSession(todos);

            _logger.LogInformation("Todo supprimé avec succès - ID: {Id}, Libellé: {Libelle}", todo.Id, todo.Libelle);

            TempData["Success"] = "La tâche a été supprimée avec succès!";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ChangeStatus(int id, TodoStatus newStatus)
        {
            var todos = GetTodosFromSession();
            var todo = todos.FirstOrDefault(t => t.Id == id);

            if (todo == null)
            {
                _logger.LogWarning("Todo non trouvé pour changement de statut - ID: {Id}", id);
                return Json(new { success = false, message = "Tâche non trouvée" });
            }

            todo.Status = newStatus;
            SaveTodosToSession(todos);

            _logger.LogInformation("Statut du todo changé - ID: {Id}, Nouveau statut: {Status}", todo.Id, newStatus);

            return Json(new { success = true, status = newStatus.ToString() });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ClearCompleted()
        {
            var todos = GetTodosFromSession();
            var completedCount = todos.RemoveAll(t => t.Status == TodoStatus.DONE);
            SaveTodosToSession(todos);

            _logger.LogInformation("Todos terminés supprimés - Nombre: {Count}", completedCount);

            TempData["Success"] = $"{completedCount} tâche(s) terminée(s) supprimée(s)!";
            return RedirectToAction(nameof(Index));
        }
    }
}