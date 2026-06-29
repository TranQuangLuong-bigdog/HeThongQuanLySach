using HeThongQuanLySach.Attributes;
using HeThongQuanLySach.Data;
using HeThongQuanLySach.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HeThongQuanLySach.Areas.Admin.Controllers
{
    [Area("Admin")]
    [AdminAuthorize]
    public class TacGiaController : Controller
    {
        private readonly QlsachContext _context;

        public TacGiaController(QlsachContext context)
        {
            _context = context;
        }

        public IActionResult Index(string keyword)
        {
            var query = _context.TacGia.AsQueryable();

            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(x =>
                    x.TenTacGia.Contains(keyword));
            }

            ViewBag.Keyword = keyword;

            return View(query
                .OrderBy(x => x.TenTacGia)
                .ToList());
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(TacGium tg)
        {
            if (!ModelState.IsValid)
                return RedirectToAction(nameof(Index));

            _context.TacGia.Add(tg);

            _context.SaveChanges();

            TempData["Success"] = "Đã thêm tác giả.";

            return RedirectToAction(nameof(Index));
        }

    }
}