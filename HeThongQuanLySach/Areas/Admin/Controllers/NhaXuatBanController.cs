using HeThongQuanLySach.Attributes;
using HeThongQuanLySach.Data;
using HeThongQuanLySach.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HeThongQuanLySach.Areas.Admin.Controllers
{
    [Area("Admin")]
    [AdminAuthorize]
    public class NhaXuatBanController : Controller
    {
        private readonly QlsachContext _context;

        public NhaXuatBanController(QlsachContext context)
        {
            _context = context;
        }

        public IActionResult Index(string keyword)
        {
            var query = _context.NhaXuatBans
                .Include(x => x.Saches)
                .AsQueryable();

            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(x => x.TenNxb.Contains(keyword));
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
        public IActionResult Create(NhaXuatBan model)
        {
            if (!ModelState.IsValid)
                return View(model);

            _context.NhaXuatBans.Add(model);

            _context.SaveChanges();

            TempData["Success"] = "Thêm nhà xuất bản thành công.";

            return RedirectToAction(nameof(Index));
        }
        public IActionResult Edit(int id)
        {
            var nxb = _context.NhaXuatBans.Find(id);

            if (nxb == null)
                return NotFound();

            return View(nxb);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(NhaXuatBan model)
        {
            if (!ModelState.IsValid)
                return View(model);

            _context.NhaXuatBans.Update(model);

            _context.SaveChanges();

            TempData["Success"] = "Cập nhật thành công.";

            return RedirectToAction(nameof(Index));
        }
        public IActionResult Delete(int id)
        {
            var nxb = _context.NhaXuatBans.Find(id);

            if (nxb == null)
                return NotFound();

            _context.NhaXuatBans.Remove(nxb);

            _context.SaveChanges();

            TempData["Success"] = "Đã xóa.";

            return RedirectToAction(nameof(Index));
        }
    }
}