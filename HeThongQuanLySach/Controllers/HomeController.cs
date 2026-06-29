using HeThongQuanLySach.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HeThongQuanLySach.Controllers
{
    public class HomeController : Controller
    {
        private readonly QlsachContext _context;

        public HomeController(QlsachContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            ViewBag.TheLoai = _context.TheLoais
                .OrderBy(x => x.TenTheLoai)
                .ToList();

            ViewBag.SachNoiBat = _context.Saches
                .Include(x => x.MaTacGiaNavigation)
                .Take(8)
                .ToList();

            ViewBag.SachMoi = _context.Saches
                .OrderByDescending(x => x.NgayThem)
                .Take(8)
                .ToList();

            ViewBag.TatCaSach = _context.Saches
                .Include(x => x.MaTheLoaiNavigation)
                .Include(x => x.MaTacGiaNavigation)
                .ToList();
            ViewBag.TopBanChay = _context.ChiTietDonHangs
                .GroupBy(x => x.MaSach)
                .Select(x => new
                {
                    MaSach = x.Key,
                    SoLuong = x.Sum(y => y.SoLuong)
                })
                .OrderByDescending(x => x.SoLuong)
                .Take(8)
                .ToList();

            ViewBag.DanhGia = _context.DanhGia.ToList();
            ViewBag.TacGia = _context.TacGia.ToList();
            var dsSach = _context.Saches
                .Include(x => x.MaTacGiaNavigation)
                .Include(x => x.MaTheLoaiNavigation)
                .Include(x => x.DanhGia)
                .ToList();

            return View(dsSach);
            return View();
        }
        public IActionResult TheoTheLoai(int id)
        {
            var ds = _context.Saches
                .Where(x => x.MaTheLoai == id)
                .ToList();

            return View(ds);
        }
    }
}