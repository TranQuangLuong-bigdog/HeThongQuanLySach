using HeThongQuanLySach.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HeThongQuanLySach.Attributes;

namespace HeThongQuanLySach.Areas.Admin.Controllers
{
    [Area("Admin")]
    [AdminAuthorize]
    public class DashboardController : Controller
    {
        private readonly QlsachContext _context;

        public DashboardController(QlsachContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var doanhThuThang = _context.DonHangs
                .Where(x => x.TrangThai == "Đã giao")
                .GroupBy(x => x.NgayDat.Value.Month)
                .Select(x => new
                {
                    Thang = x.Key,
                    TongTien = x.Sum(d => d.TongTien)
                })
                .OrderBy(x => x.Thang)
                .ToList();
            ViewBag.DoanhThuHomNay = _context.DonHangs
                .Where(x => x.TrangThai == "Đã giao"
                    && x.NgayDat.Value.Date == DateTime.Today)
                .Sum(x => x.TongTien);

            ViewBag.Labels = doanhThuThang.Select(x => "Tháng " + x.Thang).ToList();

            ViewBag.Data = doanhThuThang.Select(x => x.TongTien).ToList();
            ViewBag.TongSach = _context.Saches.Count();

            ViewBag.TongTacGia = _context.TacGia.Count();

            ViewBag.TongTheLoai = _context.TheLoais.Count();

            ViewBag.TongKhachHang = _context.KhachHangs.Count();

            ViewBag.TongDonHang = _context.DonHangs.Count();

            ViewBag.TongNXB = _context.NhaXuatBans.Count();

            ViewBag.DoanhThu = _context.DonHangs
                .Where(x => x.TrangThai == "Đã giao")
                .Sum(x => (decimal?)x.TongTien) ?? 0;
            ViewBag.TopSach = _context.ChiTietDonHangs
                .GroupBy(x => new
                {
                    x.MaSach,
                    x.MaSachNavigation.TenSach,
                    x.MaSachNavigation.AnhBia
                })
                .Select(x => new
                {
                    MaSach = x.Key.MaSach,
                    TenSach = x.Key.TenSach,
                    AnhBia = x.Key.AnhBia,
                    TongBan = x.Sum(s => s.SoLuong)
                })
                .OrderByDescending(x => x.TongBan)
                .Take(5)
                .ToList();
            ViewBag.DonChoXacNhan =
                _context.DonHangs
                .Count(x => x.TrangThai == "Chờ xác nhận");

            ViewBag.DonDangGiao =
                _context.DonHangs
                .Count(x => x.TrangThai == "Đang giao");
            ViewBag.DonMoi = _context.DonHangs
                .Include(x => x.MaKhNavigation)
                .OrderByDescending(x => x.NgayDat)
                .Take(5)
                .ToList();
            ViewBag.DonDaGiao =
                _context.DonHangs
                .Count(x => x.TrangThai == "Đã giao");
            ViewBag.DonHuy =
                _context.DonHangs
                .Count(x => x.TrangThai == "Đã hủy");
            ViewBag.SapHet = _context.Saches
                .Where(x => x.SoLuongTon <= 5)
                .OrderBy(x => x.SoLuongTon)
                .Take(5)
                .ToList();
            ViewBag.DonHangMoi = _context.DonHangs
                .Include(x => x.MaKhNavigation)
                .OrderByDescending(x => x.NgayDat)
                .Take(5)
                .ToList();
            ViewBag.DoanhThuThang = _context.DonHangs
                .Where(x => x.TrangThai == "Đã giao"
                && x.NgayDat.Value.Month == DateTime.Now.Month
                && x.NgayDat.Value.Year == DateTime.Now.Year)
                .Sum(x => (decimal?)x.TongTien);
            ViewBag.TongKhachHang = _context.KhachHangs.Count();
            return View();
        }

    }
}