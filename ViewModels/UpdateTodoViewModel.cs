// ViewModels/UpdateTodoViewModel.cs
using System.ComponentModel.DataAnnotations;
using tpASP.Net.Enums;

namespace tpASP.Net.ViewModels
{
    public class UpdateTodoViewModel
    {
        [Required]
        public int Id { get; set; }

        [Required(ErrorMessage = "Le libellé est obligatoire")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Le libellé doit contenir entre 3 et 100 caractères")]
        [Display(Name = "Libellé")]
        public string Libelle { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "La description ne peut pas dépasser 500 caractères")]
        [Display(Name = "Description")]
        [DataType(DataType.MultilineText)]
        public string? Description { get; set; }

        [Required(ErrorMessage = "La date limite est obligatoire")]
        [Display(Name = "Date limite")]
        [DataType(DataType.Date)]
        public DateTime DateLimite { get; set; }

        [Required(ErrorMessage = "Le statut est obligatoire")]
        [Display(Name = "Statut")]
        public TodoStatus Status { get; set; }
    }
}