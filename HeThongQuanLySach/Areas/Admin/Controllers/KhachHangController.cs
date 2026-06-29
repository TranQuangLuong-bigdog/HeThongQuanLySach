using HeThongQuanLySach.Attributes;
using HeThongQuanLySach.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HeThongQuanLySach.Areas.Admin.Controllers
{
    [Area("Admin")]
    [AdminAuthorize]
    public class KhachHangController : Controller
    {
        private readonly QlsachContext _context;

        public KhachHangController(QlsachContext context)
        {
            _context = context;
        }

        public IActionResult Index(string keyword)
        {
            var query = _context.KhachHangs
                .Include(x => x.MaTkNavigation)
                .AsQueryable();

            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(x =>
                    x.HoTen.Contains(keyword) ||
                    x.Email.Contains(keyword) ||
                    x.Sdt.Contains(keyword));
            }

            ViewBag.Keyword = keyword;

            return View(query
                .OrderByDescending(x => x.MaKh)
                .ToList());
        }
        public IActionResult Details(int id)
        {
            var kh = _context.KhachHangs
                .Include(x => x.MaTkNavigation)
                .Include(x => x.DonHangs)
                .FirstOrDefault(x => x.MaKh == id);

            if (kh == null)
                return NotFound();

            return View(kh);
        }
        public IActionResult ToggleStatus(int id)
        {
            var kh = _context.KhachHangs
                .Include(x => x.MaTkNavigation)
                .FirstOrDefault(x => x.MaKh == id);

            if (kh == null)
                return NotFound();

            kh.MaTkNavigation.TrangThai =
                !kh.MaTkNavigation.TrangThai;

            _context.SaveChanges();

            TempData["Success"] = "Cập nhật trạng thái thành công.";

            return RedirectToAction(nameof(Index));
        }
    }
}