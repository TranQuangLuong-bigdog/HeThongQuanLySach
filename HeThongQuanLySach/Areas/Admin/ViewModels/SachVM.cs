using HeThongQuanLySach.Models;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace HeThongQuanLySach.ViewModels
{
    public class SachVM
    {
        public int MaSach { get; set; }

        [Required]
        public string TenSach { get; set; }

        public int MaTacGia { get; set; }

        public int MaTheLoai { get; set; }

        public int MaNxb { get; set; }

        public decimal GiaNhap { get; set; }

        public decimal GiaBan { get; set; }

        public int SoLuongTon { get; set; }

        public int NamXuatBan { get; set; }

        public string? MoTa { get; set; }

        public string? AnhBia { get; set; }

        public IFormFile? ImageFile { get; set; }
    }
}