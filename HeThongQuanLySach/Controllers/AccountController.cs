using HeThongQuanLySach.Data;
using HeThongQuanLySach.Models;
using HeThongQuanLySach.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace HeThongQuanLySach.Controllers
{
    public class AccountController : Controller
    {
        private readonly QlsachContext _context;
        private string HashPassword(string password)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));

                StringBuilder builder = new StringBuilder();

                foreach (byte b in bytes)
                {
                    builder.Append(b.ToString("X2"));
                }

                return builder.ToString();
            }
        }

        public AccountController(QlsachContext context)
        {
            _context = context;
        }

        public IActionResult Login()
        {
            return View();
        }

        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Register(RegisterVM model)
        {
            if (!ModelState.IsValid)
                return View(model);

            if (_context.TaiKhoans.Any(x => x.TenDangNhap == model.TenDangNhap))
            {
                ModelState.AddModelError("TenDangNhap", "Tên đăng nhập đã tồn tại.");
                return View(model);
            }

            if (_context.KhachHangs.Any(x => x.Email == model.Email))
            {
                ModelState.AddModelError("Email", "Email đã được sử dụng.");
                return View(model);
            }

            TaiKhoan tk = new TaiKhoan
            {
                TenDangNhap = model.TenDangNhap,
                MatKhau = HashPassword(model.MatKhau),
                VaiTro = "User",
                TrangThai = true
            };

            _context.TaiKhoans.Add(tk);
            _context.SaveChanges();

            KhachHang kh = new KhachHang
            {
                HoTen = model.HoTen,
                Email = model.Email,
                Sdt = model.SDT,
                DiaChi = model.DiaChi,
                MaTk = tk.MaTk
            };

            _context.KhachHangs.Add(kh);
            _context.SaveChanges();

            TempData["Success"] = "Đăng ký thành công! Vui lòng đăng nhập.";

            return RedirectToAction("Login");
        }
        [HttpPost]
        public IActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);
            string passwordHash = HashPassword(model.Password);

            Console.WriteLine("Hash C#: " + passwordHash);

            Console.WriteLine(passwordHash);

            var user = _context.TaiKhoans
                .Include(x => x.KhachHang)
                .FirstOrDefault(x =>
                    x.TenDangNhap == model.UserName &&
                    x.TrangThai == true);

            if (user == null)
            {
                ViewBag.Error = "Không tìm thấy tài khoản.";
                return View(model);
            }

            if (user.MatKhau != passwordHash)
            {
                ViewBag.Error = "Sai mật khẩu.";
                return View(model);
            }

            if (user.TrangThai != true)
            {
                ViewBag.Error = "Tài khoản đang bị khóa.";
                return View(model);
            }
            HttpContext.Session.SetInt32("MaTK", user.MaTk);

            HttpContext.Session.SetString("TenDangNhap", user.TenDangNhap);

            HttpContext.Session.SetString("VaiTro", user.VaiTro);

            if (user.KhachHang != null)
            {
                HttpContext.Session.SetString("HoTen", user.KhachHang.HoTen);

                HttpContext.Session.SetString("Email",
                    user.KhachHang.Email ?? "");

                HttpContext.Session.SetString("SDT",
                    user.KhachHang.Sdt ?? "");

                HttpContext.Session.SetString("DiaChi",
                    user.KhachHang.DiaChi ?? "");
            }

            if (user.VaiTro == "Admin")
            {
                return RedirectToAction(
                    "Index",
                    "Dashboard",
                    new { area = "Admin" });
            }

            return RedirectToAction("Index", "Home");
        }
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();

            return RedirectToAction(nameof(Login));
        }
        public IActionResult Profile()
        {
            var maKH = HttpContext.Session.GetInt32("MaKH");

            if (maKH == null)
            {
                return RedirectToAction("Login");
            }

            var kh = _context.KhachHangs
                .FirstOrDefault(x => x.MaKh == maKH.Value);

            if (kh == null)
            {
                return NotFound();
            }

            return View(kh);
        }
        public IActionResult EditProfile()
        {
            var maKH = HttpContext.Session.GetInt32("MaKH");

            if (maKH == null)
            {
                return RedirectToAction("Login");
            }

            var kh = _context.KhachHangs
                .FirstOrDefault(x => x.MaKh == maKH.Value);

            if (kh == null)
            {
                return NotFound();
            }

            return View(kh);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditProfile(KhachHang model)
        {
            var maKH = HttpContext.Session.GetInt32("MaKH");

            if (maKH == null)
            {
                return RedirectToAction("Login");
            }

            var kh = _context.KhachHangs
                .FirstOrDefault(x => x.MaKh == maKH.Value);

            if (kh == null)
            {
                return NotFound();
            }

            kh.HoTen = model.HoTen;
            kh.GioiTinh = model.GioiTinh;
            kh.NgaySinh = model.NgaySinh;
            kh.Sdt = model.Sdt;
            kh.Email = model.Email;
            kh.DiaChi = model.DiaChi;

            _context.SaveChanges();

            TempData["Success"] = "Cập nhật thông tin thành công.";

            return RedirectToAction(nameof(Profile));
        }
        public IActionResult ChangePassword()
        {
            var maKH = HttpContext.Session.GetInt32("MaKH");

            if (maKH == null)
            {
                return RedirectToAction("Login");
            }

            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ChangePassword(ChangePasswordVM model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var maKH = HttpContext.Session.GetInt32("MaKH");

            if (maKH == null)
            {
                return RedirectToAction("Login");
            }

            var kh = _context.KhachHangs
                .FirstOrDefault(x => x.MaKh == maKH);

            if (kh == null)
            {
                return NotFound();
            }

            var tk = _context.TaiKhoans
                .FirstOrDefault(x => x.MaTk == kh.MaTk);

            if (tk == null)
            {
                return NotFound();
            }

            if (tk.MatKhau != model.OldPassword)
            {
                ModelState.AddModelError("", "Mật khẩu cũ không đúng.");

                return View(model);
            }

            tk.MatKhau = model.NewPassword;

            _context.SaveChanges();

            TempData["Success"] = "Đổi mật khẩu thành công.";

            return RedirectToAction(nameof(Profile));
        }
    }
}