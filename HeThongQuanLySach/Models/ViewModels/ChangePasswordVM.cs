using System.ComponentModel.DataAnnotations;

namespace HeThongQuanLySach.ViewModels
{
    public class ChangePasswordVM
    {
        [Required]
        public string OldPassword { get; set; } = "";

        [Required]
        [MinLength(6)]
        public string NewPassword { get; set; } = "";

        [Required]
        [Compare("NewPassword")]
        public string ConfirmPassword { get; set; } = "";
    }
}