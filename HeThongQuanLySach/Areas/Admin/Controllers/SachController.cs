using HeThongQuanLySach.Data;
using HeThongQuanLySach.Models;
using HeThongQuanLySach.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HeThongQuanLySach.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class SachController : Controller
    {
        private readonly QlsachContext _context;

        public SachController(QlsachContext context)
        {
            _context = context;
        }

        public IActionResult Index(string keyword, int page = 1)
        {
            int pageSize = 8;

            var query = _context.Saches
                .Include(x => x.MaTacGiaNavigation)
                .Include(x => x.MaTheLoaiNavigation)
                .Include(x => x.MaNxbNavigation)
                .AsQueryable();

            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(x =>
                    x.TenSach.Contains(keyword) ||
                    x.MaTacGiaNavigation.TenTacGia.Contains(keyword));
            }

            int totalBooks = query.Count();

            var books = query
                .OrderBy(x => x.MaSach)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalBooks / pageSize);
            ViewBag.Keyword = keyword;

            return View(books);
        }
        public IActionResult Create()
        {
            ViewBag.TacGia = new SelectList(_context.TacGia, "MaTacGia", "TenTacGia");

            ViewBag.TheLoai = new SelectList(_context.TheLoais, "MaTheLoai", "TenTheLoai");

            ViewBag.NXB = new SelectList(_context.NhaXuatBans, "MaNxb", "TenNxb");

            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SachVM model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            string fileName = "no-image.png";

            if (model.ImageFile != null)
            {
                var ext = Path.GetExtension(model.ImageFile.FileName).ToLower();

                string[] allow =
                {
        ".jpg",
        ".jpeg",
        ".png",
        ".webp"
    };

                if (!allow.Contains(ext))
                {
                    ModelState.AddModelError("", "Chỉ được upload file ảnh.");

                    ViewBag.TacGia = new SelectList(_context.TacGia, "MaTacGia", "TenTacGia");
                    ViewBag.TheLoai = new SelectList(_context.TheLoais, "MaTheLoai", "TenTheLoai");
                    ViewBag.NXB = new SelectList(_context.NhaXuatBans, "MaNxb", "TenNxb");

                    return View(model);
                }

                fileName = Guid.NewGuid() + ext;

                string path = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "wwwroot/images/books",
                    fileName);

                using (var stream = new FileStream(path, FileMode.Create))
                {
                    await model.ImageFile.CopyToAsync(stream);
                }
            }

            Sach sach = new Sach();

            sach.TenSach = model.TenSach;

            sach.MaTacGia = model.MaTacGia;

            sach.MaTheLoai = model.MaTheLoai;

            sach.MaNxb = model.MaNxb;

            sach.GiaNhap = model.GiaNhap;

            sach.GiaBan = model.GiaBan;

            sach.SoLuongTon = model.SoLuongTon;

            sach.NamXuatBan = model.NamXuatBan;

            sach.MoTa = model.MoTa;

            sach.AnhBia = fileName;

            _context.Saches.Add(sach);

            await _context.SaveChangesAsync();

            TempData["Success"] = "Thêm sách thành công.";

            return RedirectToAction(nameof(Index));
        }
        public IActionResult Edit(int id)
        {
            var sach = _context.Saches.Find(id);

            if (sach == null)
                return NotFound();

            SachVM model = new SachVM
            {
                MaSach = sach.MaSach,
                TenSach = sach.TenSach,
                MaTacGia = sach.MaTacGia,
                MaTheLoai = sach.MaTheLoai,
                MaNxb = sach.MaNxb,
                GiaNhap = sach.GiaNhap ?? 0,
                GiaBan = sach.GiaBan ?? 0,
                SoLuongTon = sach.SoLuongTon ?? 0,
                NamXuatBan = sach.NamXuatBan ?? 0,
                MoTa = sach.MoTa,
                AnhBia = sach.AnhBia
            };

            ViewBag.TacGia = new SelectList(_context.TacGia, "MaTacGia", "TenTacGia", model.MaTacGia);
            ViewBag.TheLoai = new SelectList(_context.TheLoais, "MaTheLoai", "TenTheLoai", model.MaTheLoai);
            ViewBag.NXB = new SelectList(_context.NhaXuatBans, "MaNxb", "TenNxb", model.MaNxb);

            return View(model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(SachVM model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.TacGia = new SelectList(_context.TacGia, "MaTacGia", "TenTacGia", model.MaTacGia);
                ViewBag.TheLoai = new SelectList(_context.TheLoais, "MaTheLoai", "TenTheLoai", model.MaTheLoai);
                ViewBag.NXB = new SelectList(_context.NhaXuatBans, "MaNxb", "TenNxb", model.MaNxb);

                return View(model);
            }

            var sach = _context.Saches.Find(model.MaSach);

            if (sach == null)
                return NotFound();

            // Upload ảnh mới
            if (model.ImageFile != null)
            {
                // Xóa ảnh cũ
                if (!string.IsNullOrEmpty(sach.AnhBia)
                    && sach.AnhBia != "no-image.png")
                {
                    string oldPath = Path.Combine(
                        Directory.GetCurrentDirectory(),
                        "wwwroot/images/books",
                        sach.AnhBia);

                    if (System.IO.File.Exists(oldPath))
                        System.IO.File.Delete(oldPath);
                }

                string fileName = Guid.NewGuid() +
                    Path.GetExtension(model.ImageFile.FileName);

                string path = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "wwwroot/images/books",
                    fileName);

                using (var stream = new FileStream(path, FileMode.Create))
                {
                    await model.ImageFile.CopyToAsync(stream);
                }

                sach.AnhBia = fileName;
            }
            var ext = Path.GetExtension(model.ImageFile.FileName).ToLower();

            string[] allow =
            {
                ".jpg",
                ".jpeg",
                ".png",
                ".webp"
            };

            if (!allow.Contains(ext))
            {
                ModelState.AddModelError("", "Chỉ được upload file ảnh.");

                ViewBag.TacGia = new SelectList(_context.TacGia, "MaTacGia", "TenTacGia", model.MaTacGia);
                ViewBag.TheLoai = new SelectList(_context.TheLoais, "MaTheLoai", "TenTheLoai", model.MaTheLoai);
                ViewBag.NXB = new SelectList(_context.NhaXuatBans, "MaNxb", "TenNxb", model.MaNxb);

                return View(model);
            }

            sach.TenSach = model.TenSach;
            sach.MaTacGia = model.MaTacGia;
            sach.MaTheLoai = model.MaTheLoai;
            sach.MaNxb = model.MaNxb;
            sach.GiaNhap = model.GiaNhap;
            sach.GiaBan = model.GiaBan;
            sach.SoLuongTon = model.SoLuongTon;
            sach.NamXuatBan = model.NamXuatBan;
            sach.MoTa = model.MoTa;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Cập nhật thành công.";

            return RedirectToAction(nameof(Index));
        }
        public IActionResult Details(int id)
        {
            var sach = _context.Saches
                .Include(x => x.MaTacGiaNavigation)
                .Include(x => x.MaTheLoaiNavigation)
                .Include(x => x.MaNxbNavigation)
                .FirstOrDefault(x => x.MaSach == id);

            if (sach == null)
                return NotFound();

            return View(sach);
        }
        public IActionResult Delete(int id)
        {
            var sach = _context.Saches
                .Include(x => x.MaTacGiaNavigation)
                .Include(x => x.MaTheLoaiNavigation)
                .Include(x => x.MaNxbNavigation)
                .FirstOrDefault(x => x.MaSach == id);

            if (sach == null)
                return NotFound();

            return View(sach);
        }
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var sach = await _context.Saches.FindAsync(id);

            if (sach == null)
                return NotFound();

            if (!string.IsNullOrEmpty(sach.AnhBia)
                && sach.AnhBia != "no-image.png")
            {
                string path = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "wwwroot/images/books",
                    sach.AnhBia);

                if (System.IO.File.Exists(path))
                    System.IO.File.Delete(path);
            }

            _context.Saches.Remove(sach);

            await _context.SaveChangesAsync();

            TempData["Success"] = "Đã xóa sách.";

            return RedirectToAction(nameof(Index));
        }
    }
}