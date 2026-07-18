using System;
using System.Collections.Generic;

namespace UI_QLCuaHangBanLe.Models
{
    public class KhachHang
    {
        public int MaKH { get; set; }
        public string HoTen { get; set; }
        public string SDT { get; set; }
        public DateTime? NgaySinh { get; set; }
        public string HangThe { get; set; }
        public int TongDiem { get; set; }
    }

    public class NhanVien
    {
        public int MaNV { get; set; }
        public string HoTen { get; set; }
        public string SDT { get; set; }
        public DateTime? NgaySinh { get; set; }
        public string ChucVu { get; set; }
    }

    public class ChiNhanh
    {
        public int MaCN { get; set; }
        public string TenCH { get; set; }
        public string DiaChi { get; set; }
        public string SDT { get; set; }
        public string TrangThai { get; set; }
    }

    public class SanPham
    {
        public int MaSP { get; set; }
        public string TenSP { get; set; }
        public string DVTinh { get; set; }
        public decimal? GiaNhap { get; set; }
        public decimal? GiaBan { get; set; }
        public string PhanLoai { get; set; }
        public string TrangThai { get; set; }
    }

    public class TonKho
    {
        public int MaCN { get; set; }
        public int MaSP { get; set; }
        public int SoLuongTon { get; set; }
    }

    public class TheKho
    {
        public int MaThe { get; set; }
        public int? MaCN { get; set; }
        public int? MaSP { get; set; }
        public DateTime? NgayLap { get; set; }
        public int SLNhap { get; set; }
        public int SLXuat { get; set; }
        public int SLTon { get; set; }
    }

    public class HoaDon
    {
        public int MaHD { get; set; }
        public int? MaKH { get; set; }
        public int MaNV { get; set; }
        public int MaCN { get; set; }
        public DateTime? NgayLap { get; set; }
        public decimal TongTien { get; set; }
        public decimal GiamGia { get; set; }
        public decimal Thue { get; set; }
        public string PhuongThucThanhToan { get; set; }
    }

    public class ChiTietHoaDon
    {
        public int MaHD { get; set; }
        public int MaSP { get; set; }
        public int SoLuongMua { get; set; }
        public decimal DonGia { get; set; }
    }
}
