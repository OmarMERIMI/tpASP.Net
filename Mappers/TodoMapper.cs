using tpASP.Net.Models;
using tpASP.Net.ViewModels;

namespace tpASP.Net.Mappers
{
    public static class TodoMapper
    {
        public static TodoViewModel ToViewModel(this Todo todo)
        {
            if (todo == null)
            {
                throw new ArgumentNullException(nameof(todo));
            }

            return new TodoViewModel
            {
                Id = todo.Id,
                Libelle = todo.Libelle,
                Description = todo.Description,
                DateLimite = todo.DateLimite,
                Status = todo.Status
            };
        }

        public static Todo ToModel(this CreateTodoViewModel viewModel)
        {
            if (viewModel == null)
            {
                throw new ArgumentNullException(nameof(viewModel));
            }

            return new Todo
            {
                Libelle = viewModel.Libelle,
                Description = viewModel.Description,
                DateLimite = viewModel.DateLimite,
                Status = viewModel.Status
            };
        }

        public static void UpdateFromViewModel(this Todo todo, UpdateTodoViewModel viewModel)
        {
            if (todo == null)
            {
                throw new ArgumentNullException(nameof(todo));
            }

            if (viewModel == null)
            {
                throw new ArgumentNullException(nameof(viewModel));
            }

            todo.Libelle = viewModel.Libelle;
            todo.Description = viewModel.Description;
            todo.DateLimite = viewModel.DateLimite;
            todo.Status = viewModel.Status;
        }


        public static UpdateTodoViewModel ToUpdateViewModel(this Todo todo)
        {
            if (todo == null)
            {
                throw new ArgumentNullException(nameof(todo));
            }

            return new UpdateTodoViewModel
            {
                Id = todo.Id,
                Libelle = todo.Libelle,
                Description = todo.Description,
                DateLimite = todo.DateLimite,
                Status = todo.Status
            };
        }

      
        public static List<TodoViewModel> ToViewModelList(this List<Todo> todos)
        {
            if (todos == null)
            {
                throw new ArgumentNullException(nameof(todos));
            }

            return todos.Select(t => t.ToViewModel()).ToList();
        }
    }
}