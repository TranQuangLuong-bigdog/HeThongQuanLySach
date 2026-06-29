namespace HeThongQuanLySach.ViewModels
{
    public class OrderDetailVM
    {
        public string TenSach { get; set; } = "";

        public string? AnhBia { get; set; }

        public int SoLuong { get; set; }

        public decimal DonGia { get; set; }

        public decimal ThanhTien
        {
            get
            {
                return DonGia * SoLuong;
            }
        }
    }
}