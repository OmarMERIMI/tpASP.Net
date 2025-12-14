using tpASP.Net.Enums;  

namespace tpASP.Net.Models
{
    public class Todo
    {
        public int Id { get; set; }
        public string Libelle { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime DateLimite { get; set; }
        public TodoStatus Status { get; set; }
    }
}