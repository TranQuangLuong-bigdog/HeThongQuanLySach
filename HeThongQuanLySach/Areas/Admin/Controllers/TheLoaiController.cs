using HeThongQuanLySach.Attributes;
using HeThongQuanLySach.Data;
using HeThongQuanLySach.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HeThongQuanLySach.Areas.Admin.Controllers
{
    [Area("Admin")]
    [AdminAuthorize]
    public class TheLoaiController : Controller
    {
        private readonly QlsachContext _context;

        public TheLoaiController(QlsachContext context)
        {
            _context = context;
        }

        public IActionResult Index(string keyword)
        {
            var query = _context.TheLoais
                .Include(x => x.Saches)
                .AsQueryable();

            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(x => x.TenTheLoai.Contains(keyword));
            }

            ViewBag.Keyword = keyword;

            return View(query.ToList());
        }
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(TheLoai model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            _context.TheLoais.Add(model);

            _context.SaveChanges();

            TempData["Success"] = "Thêm thể loại thành công.";

            return RedirectToAction(nameof(Index));
        }
        public IActionResult Edit(int id)
        {
            var tl = _context.TheLoais.Find(id);

            if (tl == null)
                return NotFound();

            return View(tl);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(TheLoai model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            _context.TheLoais.Update(model);

            _context.SaveChanges();

            TempData["Success"] = "Cập nhật thành công.";

            return RedirectToAction(nameof(Index));
        }
        public IActionResult Delete(int id)
        {
            var tl = _context.TheLoais.Find(id);

            if (tl == null)
                return NotFound();

            _context.TheLoais.Remove(tl);

            _context.SaveChanges();

            TempData["Success"] = "Đã xóa.";

            return RedirectToAction(nameof(Index));
        }
    }
}