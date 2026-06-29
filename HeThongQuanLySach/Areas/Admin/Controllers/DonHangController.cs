using HeThongQuanLySach.Attributes;
using HeThongQuanLySach.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HeThongQuanLySach.Areas.Admin.Controllers
{
    [Area("Admin")]
    [AdminAuthorize]
    public class DonHangController : Controller
    {
        private readonly QlsachContext _context;

        public DonHangController(QlsachContext context)
        {
            _context = context;
        }

        public IActionResult Index(string keyword, string trangThai)
        {
            var query = _context.DonHangs
                .Include(x => x.MaKhNavigation)
                .AsQueryable();

            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(x =>
                    x.MaKhNavigation.HoTen.Contains(keyword));
            }

            if (!string.IsNullOrEmpty(trangThai))
            {
                query = query.Where(x =>
                    x.TrangThai == trangThai);
            }

            ViewBag.Keyword = keyword;
            ViewBag.TrangThai = trangThai;

            return View(query
                .OrderByDescending(x => x.NgayDat)
                .ToList());
        }
        public IActionResult Details(int id)
        {
            var donHang = _context.DonHangs
                .Include(x => x.MaKhNavigation)
                .Include(x => x.ChiTietDonHangs)
                    .ThenInclude(x => x.MaSachNavigation)
                .Include(x => x.ThanhToans)
                .FirstOrDefault(x => x.MaDonHang == id);

            if (donHang == null)
                return NotFound();

            return View(donHang);
        }
        public IActionResult EditStatus(int id)
        {
            var donHang = _context.DonHangs
                .Include(x => x.MaKhNavigation)
                .FirstOrDefault(x => x.MaDonHang == id);

            if (donHang == null)
                return NotFound();

            return View(donHang);
        }
        [HttpPost]
        public IActionResult EditStatus(int id, string trangThai)
        {
            var donHang = _context.DonHangs.FirstOrDefault(x => x.MaDonHang == id);

            if (donHang == null)
                return NotFound();

            var current = donHang.TrangThai;

            bool hopLe =
                (current == "Chờ xác nhận" && (trangThai == "Đang xử lý" || trangThai == "Đã hủy")) ||
                (current == "Đang xử lý" && trangThai == "Đang giao") ||
                (current == "Đang giao" && trangThai == "Đã giao");

            if (!hopLe)
            {
                TempData["Error"] = "Không thể chuyển trạng thái này.";
                return RedirectToAction(nameof(Index));
            }

            donHang.TrangThai = trangThai;

            _context.SaveChanges();

            TempData["Success"] = "Cập nhật thành công.";

            return RedirectToAction(nameof(Index));
        }
        public IActionResult Invoice(int id)
        {
            var donHang = _context.DonHangs
                .Include(x => x.MaKhNavigation)
                .Include(x => x.ChiTietDonHangs)
                    .ThenInclude(x => x.MaSachNavigation)
                .Include(x => x.ThanhToans)
                .FirstOrDefault(x => x.MaDonHang == id);

            if (donHang == null)
                return NotFound();

            return View(donHang);
        }
        public IActionResult Duyet(int id)
        {
            var donHang = _context.DonHangs.Find(id);

            if (donHang == null)
                return NotFound();

            if (donHang.TrangThai == "Chờ xác nhận")
            {
                donHang.TrangThai = "Đang xử lý";

                _context.SaveChanges();
            }

            TempData["Success"] = "Đã duyệt đơn hàng.";

            return RedirectToAction(nameof(Index));
        }
        public IActionResult GiaoHang(int id)
        {
            var donHang = _context.DonHangs.Find(id);

            if (donHang == null)
                return NotFound();

            if (donHang.TrangThai == "Đang xử lý")
            {
                donHang.TrangThai = "Đang giao";

                _context.SaveChanges();
            }

            TempData["Success"] = "Đơn hàng đang được giao.";

            return RedirectToAction(nameof(Index));
        }
        public IActionResult HoanThanh(int id)
        {
            var donHang = _context.DonHangs.Find(id);

            if (donHang == null)
                return NotFound();

            if (donHang.TrangThai == "Đang giao")
            {
                donHang.TrangThai = "Đã giao";

                _context.SaveChanges();
            }

            TempData["Success"] = "Đơn hàng đã hoàn thành.";

            return RedirectToAction(nameof(Index));
        }
        public IActionResult Huy(int id)
        {
            var donHang = _context.DonHangs
                .Include(x => x.ChiTietDonHangs)
                .FirstOrDefault(x => x.MaDonHang == id);

            if (donHang == null)
                return NotFound();

            if (donHang.TrangThai == "Chờ xác nhận")
            {
                donHang.TrangThai = "Đã hủy";

                foreach (var ct in donHang.ChiTietDonHangs)
                {
                    var sach = _context.Saches.Find(ct.MaSach);

                    if (sach != null)
                    {
                        sach.SoLuongTon += ct.SoLuong;
                    }
                }

                _context.SaveChanges();
            }

            TempData["Success"] = "Đã hủy đơn hàng.";

            return RedirectToAction(nameof(Index));
        }
    }
}