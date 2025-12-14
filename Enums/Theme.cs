
using System.ComponentModel.DataAnnotations;

namespace tpASP.Net.Enums
{
    public enum Theme
    {
        [Display(Name = "Clair")]
        Light = 0,

        [Display(Name = "Sombre")]
        Dark = 1
    }
}