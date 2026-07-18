-- 1. TẠO CƠ SỞ DỮ LIỆU
CREATE DATABASE QuanLyChuoiBanLe;
GO
USE QuanLyChuoiBanLe;
GO

-- 2. CÁC BẢNG DANH MỤC TỪ ĐIỂN
CREATE TABLE KhachHang (
    MaKH INT IDENTITY(1,1) PRIMARY KEY,
    HoTen NVARCHAR(100) NOT NULL,
    SDT VARCHAR(15) UNIQUE NOT NULL,
    NgaySinh DATE,
    HangThe NVARCHAR(50) DEFAULT N'Thành viên',
    TongDiem INT DEFAULT 0
);

CREATE TABLE NhanVien (
    MaNV INT IDENTITY(1,1) PRIMARY KEY,
    HoTen NVARCHAR(100) NOT NULL,
    SDT VARCHAR(15) UNIQUE NOT NULL,
    NgaySinh DATE,
    ChucVu NVARCHAR(50) NOT NULL
);

CREATE TABLE ChiNhanh (
    MaCN INT IDENTITY(1,1) PRIMARY KEY,
    TenCH NVARCHAR(100) NOT NULL,
    DiaChi NVARCHAR(255),
    SDT VARCHAR(15),
    TrangThai NVARCHAR(50) DEFAULT N'Đang hoạt động'
);

CREATE TABLE SanPham (
    MaSP INT IDENTITY(1,1) PRIMARY KEY,
    TenSP NVARCHAR(150) NOT NULL,
    DVTinh NVARCHAR(20),
    GiaNhap DECIMAL(18,2),
    GiaBan DECIMAL(18,2),
    PhanLoai NVARCHAR(50),
    TrangThai NVARCHAR(50) DEFAULT N'Đang kinh doanh'
);

-- 3. CÁC BẢNG QUẢN LÝ KHO
CREATE TABLE TonKho (
    MaCN INT,
    MaSP INT,
    SoLuongTon INT DEFAULT 0,
    PRIMARY KEY (MaCN, MaSP),
    FOREIGN KEY (MaCN) REFERENCES ChiNhanh(MaCN),
    FOREIGN KEY (MaSP) REFERENCES SanPham(MaSP)
);

CREATE TABLE TheKho (
    MaThe INT IDENTITY(1,1) PRIMARY KEY,
    MaCN INT,
    MaSP INT,
    NgayLap DATETIME DEFAULT GETDATE(),
    SLNhap INT DEFAULT 0,
    SLXuat INT DEFAULT 0,
    SLTon INT DEFAULT 0,
    FOREIGN KEY (MaCN) REFERENCES ChiNhanh(MaCN),
    FOREIGN KEY (MaSP) REFERENCES SanPham(MaSP)
);

CREATE TABLE PhieuDeXuatNhap (
    MaPhieu INT IDENTITY(1,1) PRIMARY KEY,
    MaNV INT,
    MaCN INT,
    NgayLap DATETIME DEFAULT GETDATE(),
    LyDo NVARCHAR(255),
    TrangThai NVARCHAR(50) DEFAULT N'Chờ duyệt',
    FOREIGN KEY (MaNV) REFERENCES NhanVien(MaNV),
    FOREIGN KEY (MaCN) REFERENCES ChiNhanh(MaCN)
);

CREATE TABLE ChiTietDeXuat (
    MaPhieu INT,
    MaSP INT,
    SoLuong INT NOT NULL,
    PRIMARY KEY (MaPhieu, MaSP),
    FOREIGN KEY (MaPhieu) REFERENCES PhieuDeXuatNhap(MaPhieu),
    FOREIGN KEY (MaSP) REFERENCES SanPham(MaSP)
);

CREATE TABLE PhieuNhapKho (
    MaPN INT IDENTITY(1,1) PRIMARY KEY,
    MaPhieuDX INT, 
    MaNV INT,
    NhaCC NVARCHAR(150),
    NgayNhap DATETIME DEFAULT GETDATE(),
    TrangThai NVARCHAR(50) DEFAULT N'Hoàn tất',
    FOREIGN KEY (MaNV) REFERENCES NhanVien(MaNV),
    FOREIGN KEY (MaPhieuDX) REFERENCES PhieuDeXuatNhap(MaPhieu)
);

CREATE TABLE ChiTietPhieuNhap (
    MaPN INT,
    MaSP INT,
    SLThucNhap INT NOT NULL,
    DonGiaNhap DECIMAL(18,2),
    PRIMARY KEY (MaPN, MaSP),
    FOREIGN KEY (MaPN) REFERENCES PhieuNhapKho(MaPN),
    FOREIGN KEY (MaSP) REFERENCES SanPham(MaSP)
);

-- 4. CÁC BẢNG QUẢN LÝ BÁN HÀNG VÀ TÍCH ĐIỂM
CREATE TABLE HoaDon (
    MaHD INT IDENTITY(1,1) PRIMARY KEY,
    MaKH INT NULL, 
    MaNV INT NOT NULL,
    MaCN INT NOT NULL,
    NgayLap DATETIME DEFAULT GETDATE(),
    TongTien DECIMAL(18,2) DEFAULT 0,
    GiamGia DECIMAL(18,2) DEFAULT 0,
    Thue DECIMAL(18,2) DEFAULT 0,
    PhuongThucThanhToan NVARCHAR(50),
    FOREIGN KEY (MaKH) REFERENCES KhachHang(MaKH),
    FOREIGN KEY (MaNV) REFERENCES NhanVien(MaNV),
    FOREIGN KEY (MaCN) REFERENCES ChiNhanh(MaCN)
);

CREATE TABLE ChiTietHoaDon (
    MaHD INT,
    MaSP INT,
    SoLuongMua INT NOT NULL,
    DonGia DECIMAL(18,2) NOT NULL,
    PRIMARY KEY (MaHD, MaSP),
    FOREIGN KEY (MaHD) REFERENCES HoaDon(MaHD),
    FOREIGN KEY (MaSP) REFERENCES SanPham(MaSP)
);

CREATE TABLE LichSuTichDiem (
    MaLS INT IDENTITY(1,1) PRIMARY KEY,
    MaKH INT NOT NULL,
    MaHD INT NOT NULL,
    NgayGiaoDich DATETIME DEFAULT GETDATE(),
    DiemCong INT NOT NULL,
    TongDiemSauGiaoDich INT NOT NULL,
    FOREIGN KEY (MaKH) REFERENCES KhachHang(MaKH),
    FOREIGN KEY (MaHD) REFERENCES HoaDon(MaHD)
);
GO

--==BACKUP & RESTORE==--
--BACKUP--
-- B1: Tạo thư mục Backup trên máy tính (VD: E:\THPTTKHT\DoAn\SoDoDiagram_BackUp)
BACKUP DATABASE QuanLyChuoiBanLe
TO DISK = 'E:\THPTTKHT\DoAn\SoDoDiagram_BackUp\QuanLyChuoiBanLe_Full.bak' --Có thể thay E:\THPTTKHT\DoAn\SoDoDiagram_BackUp thành PATH của thư mục vừa tạo
WITH 
    FORMAT, -- Ghi đè file nếu đã tồn tại và tạo tập tin mới
    MEDIANAME = 'SQLServerBackups', -- Tên định danh cho phương tiện lưu trữ
    NAME = 'Full Backup of QuanLyChuoiBanLe', -- Tên của bản sao lưu bên trong file
    STATS = 10; -- Hiển thị tiến trình mỗi 10%
GO
--RESTORE--

--Lưu ý: Đảm bảo không có ai đang kết nối vào database để tránh lỗi "Database is in use"

-- Chuyển Database về chế độ đơn người dùng để ngắt các kết nối đang hiện hành
USE master;
GO
ALTER DATABASE QuanLyChuoiBanLe SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
GO

-- Thực hiện lệnh phục hồi dữ liệu
RESTORE DATABASE QuanLyChuoiBanLe
FROM DISK = 'E:\THPTTKHT\DoAn\SoDoDiagram_BackUp\QuanLyChuoiBanLe_Full.bak'--Có thể thay D:\Backup thành PATH của thư mục vừa tạo
WITH 
    REPLACE, -- Ghi đè lên database hiện tại (nếu có)
    RECOVERY, -- Cho phép sử dụng database ngay sau khi phục hồi xong
    STATS = 10;
GO

-- Chuyển Database về chế độ đa người dùng như bình thường
ALTER DATABASE QuanLyChuoiBanLe SET MULTI_USER;
GO