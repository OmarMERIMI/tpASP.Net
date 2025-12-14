using System.ComponentModel.DataAnnotations;

namespace tpASP.Net.Enums
{
    public enum TodoStatus
    {
        [Display(Name = "À faire")]
        TODO = 0,
        
        [Display(Name = "En cours")]
        DOING = 1,
        
        [Display(Name = "Terminée")]
        DONE = 2
    }
}