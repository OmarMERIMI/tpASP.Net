using System.ComponentModel.DataAnnotations;
using tpASP.Net.Enums;

namespace tpASP.Net.ViewModels
{
    public class TodoViewModel
    {
        public int Id { get; set; }

        [Display(Name = "Libellé")]
        public string Libelle { get; set; } = string.Empty;

        [Display(Name = "Description")]
        public string? Description { get; set; }

        [Display(Name = "Date limite")]
        public DateTime DateLimite { get; set; }

        [Display(Name = "Statut")]
        public TodoStatus Status { get; set; }

        public string StatusBadgeClass => Status switch
        {
            TodoStatus.TODO => "secondary",
            TodoStatus.DOING => "warning",
            TodoStatus.DONE => "success",
            _ => "secondary"
        };

        public string StatusText => Status switch
        {
            TodoStatus.TODO => "À faire",
            TodoStatus.DOING => "En cours",
            TodoStatus.DONE => "Terminée",
            _ => "Inconnu"
        };

        public bool IsExpired => DateLimite < DateTime.Now && Status != TodoStatus.DONE;

        public string DateLimiteBadgeClass => IsExpired ? "danger" : "info";
    }
}