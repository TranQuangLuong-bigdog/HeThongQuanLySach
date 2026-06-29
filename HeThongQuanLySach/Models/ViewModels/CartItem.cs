using HeThongQuanLySach.Models;

namespace HeThongQuanLySach.ViewModels
{
    public class CartItem
    {
        public int MaSach { get; set; }

        public string TenSach { get; set; } = "";

        public string? AnhBia { get; set; }

        public decimal GiaBan { get; set; }

        public int SoLuong { get; set; }

        public decimal ThanhTien
        {
            get
            {
                return GiaBan * SoLuong;
            }
        }

    }
}