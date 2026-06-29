using HeThongQuanLySach.Attributes;
using HeThongQuanLySach.Data;
using HeThongQuanLySach.Helpers;
using HeThongQuanLySach.Models;
using HeThongQuanLySach.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace HeThongQuanLySach.Controllers
{
    public class CartController : Controller
    {

        private readonly QlsachContext _context;

        public CartController(QlsachContext context)
        {
            _context = context;
        }

        List<CartItem> GioHang
        {
            get
            {
                var data = HttpContext.Session
                    .GetObject<List<CartItem>>("GioHang");

                if (data == null)
                {
                    data = new List<CartItem>();
                }

                return data;
            }
        }
        public IActionResult Index()
        {
            return View(GioHang);
        }

        public IActionResult Add(int id)
        {
            var gioHang = GioHang;

            var item = gioHang
                .FirstOrDefault(x => x.MaSach == id);

            if (item == null)
            {
                var sach = _context.Saches
                    .FirstOrDefault(x => x.MaSach == id);

                if (sach != null)
                {
                    gioHang.Add(new CartItem
                    {
                        MaSach = sach.MaSach,
                        TenSach = sach.TenSach,
                        GiaBan = sach.GiaBan ?? 0,
                        AnhBia = sach.AnhBia,
                        SoLuong = 1
                    });
                }
            }
            else
            {
                item.SoLuong++;
            }

            HttpContext.Session
                .SetObject("GioHang", gioHang);

            return RedirectToAction("Index");
        }
        public IActionResult Remove(int id)
        {
            var gioHang = GioHang;

            var item = gioHang
                .FirstOrDefault(x => x.MaSach == id);

            if (item != null)
            {
                gioHang.Remove(item);
            }

            HttpContext.Session
                .SetObject("GioHang", gioHang);

            return RedirectToAction("Index");
        }
        public IActionResult Increase(int id)
        {
            var gioHang = GioHang;

            var item = gioHang.FirstOrDefault(x => x.MaSach == id);

            if (item != null)
            {
                item.SoLuong++;
            }

            HttpContext.Session.SetObject("GioHang", gioHang);

            return RedirectToAction("Index");
        }

        public IActionResult Decrease(int id)
        {
            var gioHang = GioHang;

            var item = gioHang.FirstOrDefault(x => x.MaSach == id);

            if (item != null)
            {
                item.SoLuong--;

                if (item.SoLuong <= 0)
                {
                    gioHang.Remove(item);
                }
            }

            HttpContext.Session.SetObject("GioHang", gioHang);

            return RedirectToAction("Index");
        }
        public IActionResult Checkout()
        {
            var maKH = HttpContext.Session.GetInt32("MaKH");

            if (maKH == null)
            {
                return RedirectToAction("Login", "Account");
            }

            return View();
        }
        [HttpPost]
        public IActionResult PlaceOrder(string diaChi, string ghiChu)
        {
            var gioHang = GioHang;

            if (gioHang.Count == 0)
            {
                return RedirectToAction("Index");
            }

            var donHang = new DonHang();

            var maKH = HttpContext.Session.GetInt32("MaKH");

            if (maKH == null)
            {
                return RedirectToAction("Login", "Account");
            }

            donHang.MaKh = maKH.Value;

            donHang.NgayDat = DateTime.Now;

            donHang.TrangThai = "Chờ xác nhận";

            donHang.DiaChiNhan = diaChi;

            donHang.GhiChu = ghiChu;

            donHang.TongTien = gioHang.Sum(x => x.ThanhTien);

            _context.DonHangs.Add(donHang);

            _context.SaveChanges();
            foreach (var item in gioHang)
            {
                ChiTietDonHang ct = new ChiTietDonHang();

                ct.MaDonHang = donHang.MaDonHang;

                ct.MaSach = item.MaSach;

                ct.SoLuong = item.SoLuong;

                ct.DonGia = item.GiaBan;

                _context.ChiTietDonHangs.Add(ct);
            }

            _context.SaveChanges();

            HttpContext.Session.Remove("GioHang");

            return RedirectToAction("Success");
        }
        public IActionResult Success()
        {
            return View();
        }
        [AdminAuthorize]
        public IActionResult MyOrders()
        {
            var maKH = HttpContext.Session.GetInt32("MaKH");

            if (maKH == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var dsDonHang = _context.DonHangs
                .Where(x => x.MaKh == maKH)
                .OrderByDescending(x => x.NgayDat)
                .ToList();

            return View(dsDonHang);
        }

        public IActionResult OrderDetail(int id)
        {
            var maKH = HttpContext.Session.GetInt32("MaKH");

            if (maKH == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var donHang = _context.DonHangs
                .FirstOrDefault(x => x.MaDonHang == id && x.MaKh == maKH);

            if (donHang == null)
            {
                return NotFound();
            }

            var chiTiet = _context.ChiTietDonHangs
                .Where(x => x.MaDonHang == id)
                .Select(x => new OrderDetailVM
                {
                    TenSach = x.MaSachNavigation.TenSach,
                    AnhBia = x.MaSachNavigation.AnhBia,
                    SoLuong = x.SoLuong,
                    DonGia = x.DonGia ?? 0
                })
                .ToList();

            ViewBag.DonHang = donHang;

            return View(chiTiet);
        }
    }
}