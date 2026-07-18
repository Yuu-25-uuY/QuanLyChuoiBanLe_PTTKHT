using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using UI_QLCuaHangBanLe.Models;

namespace UI_QLCuaHangBanLe.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Dashboard()
        {
            var dt = DBHelper.ExecuteQuery("SELECT * FROM SanPham");
            var products = DBHelper.ConvertDataTable<SanPham>(dt);
            return View(products);
        }
        public ActionResult AddProduct()
        {
            return View();
        }

        [HttpPost]
        public ActionResult AddProduct(SanPham model)
        {
            model.TrangThai = "Đang kinh doanh";
            string query = "INSERT INTO SanPham (TenSP, DVTinh, GiaNhap, GiaBan, PhanLoai, TrangThai) VALUES (@TenSP, @DVTinh, @GiaNhap, @GiaBan, @PhanLoai, @TrangThai)";
            System.Data.SqlClient.SqlParameter[] parameters = new System.Data.SqlClient.SqlParameter[]
            {
                new System.Data.SqlClient.SqlParameter("@TenSP", model.TenSP ?? (object)DBNull.Value),
                new System.Data.SqlClient.SqlParameter("@DVTinh", model.DVTinh ?? (object)DBNull.Value),
                new System.Data.SqlClient.SqlParameter("@GiaNhap", model.GiaNhap ?? (object)DBNull.Value),
                new System.Data.SqlClient.SqlParameter("@GiaBan", model.GiaBan ?? (object)DBNull.Value),
                new System.Data.SqlClient.SqlParameter("@PhanLoai", model.PhanLoai ?? (object)DBNull.Value),
                new System.Data.SqlClient.SqlParameter("@TrangThai", model.TrangThai)
            };
            DBHelper.ExecuteNonQuery(query, parameters);
            return RedirectToAction("Dashboard");
        }
        public ActionResult ProductDetail()
        {
            return View();
        }
        public ActionResult Notification()
        {
            return View();
        }
        public ActionResult Sync()
        {
            return View();
        }
        public ActionResult ChiNhanh()
        {
            var dt = DBHelper.ExecuteQuery("SELECT * FROM ChiNhanh");
            var branches = DBHelper.ConvertDataTable<ChiNhanh>(dt);
            return View(branches);
        }
        public ActionResult ThemChiNhanh()
        {
            return View();
        }

        [HttpPost]
        public ActionResult ThemChiNhanh(ChiNhanh model)
        {
            model.TrangThai = "Đang hoạt động";
            string query = "INSERT INTO ChiNhanh (TenCH, DiaChi, SDT, TrangThai) VALUES (@TenCH, @DiaChi, @SDT, @TrangThai)";
            System.Data.SqlClient.SqlParameter[] parameters = new System.Data.SqlClient.SqlParameter[]
            {
                new System.Data.SqlClient.SqlParameter("@TenCH", model.TenCH ?? (object)DBNull.Value),
                new System.Data.SqlClient.SqlParameter("@DiaChi", model.DiaChi ?? (object)DBNull.Value),
                new System.Data.SqlClient.SqlParameter("@SDT", model.SDT ?? (object)DBNull.Value),
                new System.Data.SqlClient.SqlParameter("@TrangThai", model.TrangThai)
            };
            DBHelper.ExecuteNonQuery(query, parameters);
            return RedirectToAction("ChiNhanh");
        }
        public ActionResult MoTaChiNhanh()
        {
            return View();
        }
        public ActionResult DongChiNhanh()
        {
            return View();
        }
        public ActionResult QLKho()
        {
            return View();
        }
        public ActionResult ThemPhieuDeXuat()
        {
            return View();
        }
        public ActionResult ThemPhieuNhapKho()
        {
            return View();
        }
        public ActionResult TheKhoDienTu()
        {
            return View();
        }
        public ActionResult KiemKeKho()
        {
            return View();
        }
        public ActionResult BanHang()
        {
            var dt = DBHelper.ExecuteQuery("SELECT * FROM SanPham WHERE TrangThai = N'Đang kinh doanh'");
            var products = DBHelper.ConvertDataTable<SanPham>(dt);
            return View(products);
        }
        public ActionResult ThanhToan()
        {
            return View();
        }

        [HttpPost]
        public ActionResult ThanhToan(HoaDon model)
        {
            // Simplified logic: Insert invoice header
            model.NgayLap = DateTime.Now;
            string query = "INSERT INTO HoaDon (MaNV, MaCN, NgayLap, TongTien, GiamGia, Thue, PhuongThucThanhToan) VALUES (@MaNV, @MaCN, @NgayLap, @TongTien, @GiamGia, @Thue, @PhuongThucThanhToan)";
            System.Data.SqlClient.SqlParameter[] parameters = new System.Data.SqlClient.SqlParameter[]
            {
                new System.Data.SqlClient.SqlParameter("@MaNV", 1), // default admin
                new System.Data.SqlClient.SqlParameter("@MaCN", 1), // default branch
                new System.Data.SqlClient.SqlParameter("@NgayLap", model.NgayLap),
                new System.Data.SqlClient.SqlParameter("@TongTien", model.TongTien),
                new System.Data.SqlClient.SqlParameter("@GiamGia", model.GiamGia),
                new System.Data.SqlClient.SqlParameter("@Thue", model.Thue),
                new System.Data.SqlClient.SqlParameter("@PhuongThucThanhToan", model.PhuongThucThanhToan ?? "Tiền mặt")
            };
            DBHelper.ExecuteNonQuery(query, parameters);
            return RedirectToAction("BanHang");
        }
        public ActionResult HoaDon()
        {
            return View();
        }
        public ActionResult DSThanhVien()
        {
            var dt = DBHelper.ExecuteQuery("SELECT * FROM KhachHang");
            var customers = DBHelper.ConvertDataTable<KhachHang>(dt);
            return View(customers);
        }
        public ActionResult LSTichDiem()
        {
            return View();
        }
        public ActionResult CapNhatTT()
        {
            return View();
        }
        public ActionResult DKThanhVien()
        {
            return View();
        }

        [HttpPost]
        public ActionResult DKThanhVien(KhachHang model)
        {
            model.TongDiem = 0;
            string query = "INSERT INTO KhachHang (HoTen, SDT, NgaySinh, HangThe, TongDiem) VALUES (@HoTen, @SDT, @NgaySinh, @HangThe, @TongDiem)";
            System.Data.SqlClient.SqlParameter[] parameters = new System.Data.SqlClient.SqlParameter[]
            {
                new System.Data.SqlClient.SqlParameter("@HoTen", model.HoTen ?? (object)DBNull.Value),
                new System.Data.SqlClient.SqlParameter("@SDT", model.SDT ?? (object)DBNull.Value),
                new System.Data.SqlClient.SqlParameter("@NgaySinh", model.NgaySinh ?? (object)DBNull.Value),
                new System.Data.SqlClient.SqlParameter("@HangThe", model.HangThe ?? "Silver"),
                new System.Data.SqlClient.SqlParameter("@TongDiem", model.TongDiem)
            };
            DBHelper.ExecuteNonQuery(query, parameters);
            return RedirectToAction("DSThanhVien");
        }
    }
}