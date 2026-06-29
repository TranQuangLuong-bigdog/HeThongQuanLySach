using System.ComponentModel.DataAnnotations;

namespace HeThongQuanLySach.ViewModels
{
    public class LoginVM
    {
        [Required]
        public string TenDangNhap { get; set; }

        [Required]
        public string MatKhau { get; set; }
    }
}