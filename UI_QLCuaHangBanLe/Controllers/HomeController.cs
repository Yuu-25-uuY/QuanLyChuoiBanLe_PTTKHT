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
            model.NgayLap = DateTime.Now;
            // 1. Lưu Hóa Đơn và lấy mã vừa tạo
            string query = "INSERT INTO HoaDon (MaNV, MaCN, NgayLap, TongTien, GiamGia, Thue, PhuongThucThanhToan) VALUES (@MaNV, @MaCN, @NgayLap, @TongTien, @GiamGia, @Thue, @PhuongThucThanhToan); SELECT SCOPE_IDENTITY();";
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
            
            object result = DBHelper.ExecuteScalar(query, parameters);
            int maHD = result != null && result != DBNull.Value ? Convert.ToInt32(result) : 0;

            if (maHD > 0)
            {
                // 2. Lưu Chi Tiết Hóa Đơn (giả lập theo giỏ hàng)
                string queryCT = "INSERT INTO ChiTietHoaDon (MaHD, MaSP, SoLuongMua, DonGia) VALUES (@MaHD, @MaSP, @SoLuongMua, @DonGia)";
                
                // Item 1
                System.Data.SqlClient.SqlParameter[] parametersCT1 = new System.Data.SqlClient.SqlParameter[]
                {
                    new System.Data.SqlClient.SqlParameter("@MaHD", maHD),
                    new System.Data.SqlClient.SqlParameter("@MaSP", 1), // Mã SP giả lập
                    new System.Data.SqlClient.SqlParameter("@SoLuongMua", 2),
                    new System.Data.SqlClient.SqlParameter("@DonGia", 32000)
                };
                DBHelper.ExecuteNonQuery(queryCT, parametersCT1);

                // Item 2
                System.Data.SqlClient.SqlParameter[] parametersCT2 = new System.Data.SqlClient.SqlParameter[]
                {
                    new System.Data.SqlClient.SqlParameter("@MaHD", maHD),
                    new System.Data.SqlClient.SqlParameter("@MaSP", 2), // Mã SP giả lập
                    new System.Data.SqlClient.SqlParameter("@SoLuongMua", 1),
                    new System.Data.SqlClient.SqlParameter("@DonGia", 18500)
                };
                DBHelper.ExecuteNonQuery(queryCT, parametersCT2);
            }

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
        // View for updating product details (reuse CapNhatTT view)
        public ActionResult UpdateProduct(int id)
        {
            var dt = DBHelper.ExecuteQuery($"SELECT * FROM SanPham WHERE MaSP = {id}");
            var product = DBHelper.ConvertDataTable<SanPham>(dt).FirstOrDefault();
            return View("UpdateProduct", product);
        }

        [HttpPost]
        public ActionResult UpdateProduct(SanPham model)
        {
            string query = "UPDATE SanPham SET TenSP = @TenSP, DVTinh = @DVTinh, GiaNhap = @GiaNhap, GiaBan = @GiaBan, PhanLoai = @PhanLoai, TrangThai = @TrangThai WHERE MaSP = @MaSP";
            var parameters = new System.Data.SqlClient.SqlParameter[]
            {
                new System.Data.SqlClient.SqlParameter("@TenSP", model.TenSP ?? (object)DBNull.Value),
                new System.Data.SqlClient.SqlParameter("@DVTinh", model.DVTinh ?? (object)DBNull.Value),
                new System.Data.SqlClient.SqlParameter("@GiaNhap", model.GiaNhap ?? (object)DBNull.Value),
                new System.Data.SqlClient.SqlParameter("@GiaBan", model.GiaBan ?? (object)DBNull.Value),
                new System.Data.SqlClient.SqlParameter("@PhanLoai", model.PhanLoai ?? (object)DBNull.Value),
                new System.Data.SqlClient.SqlParameter("@TrangThai", model.TrangThai ?? (object)DBNull.Value),
                new System.Data.SqlClient.SqlParameter("@MaSP", model.MaSP)
            };
            DBHelper.ExecuteNonQuery(query, parameters);
            return RedirectToAction("Dashboard");
        }

        public ActionResult DeleteProduct(int id)
        {
            string query = $"DELETE FROM SanPham WHERE MaSP = {id}";
            DBHelper.ExecuteNonQuery(query);
            return RedirectToAction("Dashboard");
        }

        // Product detail view
        public ActionResult ProductDetail(int id)
        {
            var dt = DBHelper.ExecuteQuery($"SELECT * FROM SanPham WHERE MaSP = {id}");
            var product = DBHelper.ConvertDataTable<SanPham>(dt).FirstOrDefault();
            return View(product);
        }

        // Update branch information
        public ActionResult EditChiNhanh(int id)
        {
            var dt = DBHelper.ExecuteQuery($"SELECT * FROM ChiNhanh WHERE MaCN = {id}");
            var branch = DBHelper.ConvertDataTable<ChiNhanh>(dt).FirstOrDefault();
            return View("MoTaChiNhanh", branch);
        }

        [HttpPost]
        public ActionResult EditChiNhanh(ChiNhanh model)
        {
            string query = "UPDATE ChiNhanh SET TenCH = @TenCH, DiaChi = @DiaChi, SDT = @SDT, TrangThai = @TrangThai WHERE MaCN = @MaCN";
            var parameters = new System.Data.SqlClient.SqlParameter[]
            {
                new System.Data.SqlClient.SqlParameter("@TenCH", model.TenCH ?? (object)DBNull.Value),
                new System.Data.SqlClient.SqlParameter("@DiaChi", model.DiaChi ?? (object)DBNull.Value),
                new System.Data.SqlClient.SqlParameter("@SDT", model.SDT ?? (object)DBNull.Value),
                new System.Data.SqlClient.SqlParameter("@TrangThai", model.TrangThai ?? (object)DBNull.Value),
                new System.Data.SqlClient.SqlParameter("@MaCN", model.MaCN)
            };
            DBHelper.ExecuteNonQuery(query, parameters);
            return RedirectToAction("ChiNhanh");
        }

        public ActionResult CloseChiNhanh(int id)
        {
            string query = $"UPDATE ChiNhanh SET TrangThai = N'Đóng' WHERE MaCN = {id}";
            DBHelper.ExecuteNonQuery(query);
            return RedirectToAction("ChiNhanh");
        }

        // Update customer information
        public ActionResult EditCustomer(int id)
        {
            var dt = DBHelper.ExecuteQuery($"SELECT * FROM KhachHang WHERE MaKH = {id}");
            var customer = DBHelper.ConvertDataTable<KhachHang>(dt).FirstOrDefault();
            return View("CapNhatTT", customer);
        }

        [HttpPost]
        public ActionResult EditCustomer(KhachHang model)
        {
            string query = "UPDATE KhachHang SET HoTen = @HoTen, SDT = @SDT, NgaySinh = @NgaySinh, HangThe = @HangThe, TongDiem = @TongDiem WHERE MaKH = @MaKH";
            var parameters = new System.Data.SqlClient.SqlParameter[]
            {
                new System.Data.SqlClient.SqlParameter("@HoTen", model.HoTen ?? (object)DBNull.Value),
                new System.Data.SqlClient.SqlParameter("@SDT", model.SDT ?? (object)DBNull.Value),
                new System.Data.SqlClient.SqlParameter("@NgaySinh", model.NgaySinh ?? (object)DBNull.Value),
                new System.Data.SqlClient.SqlParameter("@HangThe", model.HangThe ?? (object)DBNull.Value),
                new System.Data.SqlClient.SqlParameter("@TongDiem", model.TongDiem),
                new System.Data.SqlClient.SqlParameter("@MaKH", model.MaKH)
            };
            DBHelper.ExecuteNonQuery(query, parameters);
            return RedirectToAction("DSThanhVien");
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