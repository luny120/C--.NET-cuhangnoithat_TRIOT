using Microsoft.Data.SqlClient;

namespace TRIOT.DAL;

/// <summary>Tự tạo database, bảng và dữ liệu mẫu ở lần chạy đầu tiên.</summary>
public static class DbInitializer
{
    public static void Init()
    {
        using (var cn = new SqlConnection(DbHelper.ServerConn))
        {
            cn.Open();
            using var cmd = new SqlCommand($"IF DB_ID('{DbHelper.DbName}') IS NULL CREATE DATABASE [{DbHelper.DbName}]", cn);
            cmd.ExecuteNonQuery();
        }
        foreach (var sql in Script) DbHelper.Execute(sql);
    }

    static readonly string[] Script =
    {
        """
        IF OBJECT_ID('TaiKhoan','U') IS NULL CREATE TABLE TaiKhoan(
            TenDangNhap VARCHAR(50) PRIMARY KEY,
            MatKhau VARCHAR(64) NOT NULL,
            HoTen NVARCHAR(100) NOT NULL,
            VaiTro NVARCHAR(30) NOT NULL)
        """,
        "IF COL_LENGTH('TaiKhoan','Email') IS NULL ALTER TABLE TaiKhoan ADD Email VARCHAR(100) NULL",
        "IF COL_LENGTH('TaiKhoan','TrangThai') IS NULL ALTER TABLE TaiKhoan ADD TrangThai NVARCHAR(20) NOT NULL CONSTRAINT DF_TaiKhoan_TrangThai DEFAULT N'Đã duyệt'",
        "IF COL_LENGTH('TaiKhoan','NgayTao') IS NULL ALTER TABLE TaiKhoan ADD NgayTao DATETIME NOT NULL CONSTRAINT DF_TaiKhoan_NgayTao DEFAULT GETDATE()",
        """
        IF OBJECT_ID('NhanVien','U') IS NULL CREATE TABLE NhanVien(
            MaNV VARCHAR(10) PRIMARY KEY,
            HoTen NVARCHAR(100) NOT NULL,
            SDT VARCHAR(15) NOT NULL,
            ChucVu NVARCHAR(50) NOT NULL,
            Luong DECIMAL(18,0) NOT NULL DEFAULT 0)
        """,
        """
        IF OBJECT_ID('KhachHang','U') IS NULL CREATE TABLE KhachHang(
            MaKH VARCHAR(10) PRIMARY KEY,
            HoTen NVARCHAR(100) NOT NULL,
            SDT VARCHAR(15) NOT NULL,
            Email VARCHAR(100) NULL,
            HangThanhVien NVARCHAR(30) NOT NULL DEFAULT N'Thường')
        """,
        "IF COL_LENGTH('KhachHang','HoatDong') IS NULL ALTER TABLE KhachHang ADD HoatDong BIT NOT NULL CONSTRAINT DF_KhachHang_HoatDong DEFAULT 1",
        """
        IF OBJECT_ID('HangHoa','U') IS NULL CREATE TABLE HangHoa(
            MaHang VARCHAR(10) PRIMARY KEY,
            TenHang NVARCHAR(150) NOT NULL,
            DanhMuc NVARCHAR(50) NOT NULL,
            DonGia DECIMAL(18,0) NOT NULL,
            SoLuong INT NOT NULL DEFAULT 0,
            HinhAnh NVARCHAR(260) NULL)
        """,
        "IF COL_LENGTH('HangHoa','HoatDong') IS NULL ALTER TABLE HangHoa ADD HoatDong BIT NOT NULL CONSTRAINT DF_HangHoa_HoatDong DEFAULT 1",
        """
        IF OBJECT_ID('DonHang','U') IS NULL CREATE TABLE DonHang(
            MaDon VARCHAR(10) PRIMARY KEY,
            MaKH VARCHAR(10) NOT NULL REFERENCES KhachHang(MaKH),
            NgayLap DATETIME NOT NULL,
            TongTien DECIMAL(18,0) NOT NULL,
            TrangThai NVARCHAR(30) NOT NULL)
        """,
        """
        IF OBJECT_ID('ChiTietDonHang','U') IS NULL CREATE TABLE ChiTietDonHang(
            MaDon VARCHAR(10) NOT NULL REFERENCES DonHang(MaDon) ON DELETE CASCADE,
            MaHang VARCHAR(10) NOT NULL REFERENCES HangHoa(MaHang),
            SoLuong INT NOT NULL,
            DonGia DECIMAL(18,0) NOT NULL,
            PRIMARY KEY(MaDon, MaHang))
        """,
        """
        IF OBJECT_ID('LichSuKho','U') IS NULL CREATE TABLE LichSuKho(
            Id INT IDENTITY PRIMARY KEY,
            MaHang VARCHAR(10) NOT NULL,
            Loai NVARCHAR(10) NOT NULL,
            SoLuong INT NOT NULL,
            Ngay DATETIME NOT NULL DEFAULT GETDATE())
        """,
        // ---------- Dữ liệu mẫu ----------
        """
        IF NOT EXISTS (SELECT 1 FROM TaiKhoan)
        INSERT INTO TaiKhoan(TenDangNhap,MatKhau,HoTen,VaiTro) VALUES
        ('admin',    CONVERT(VARCHAR(64),HASHBYTES('SHA2_256','admin123'),2), N'Quản trị hệ thống', N'Quản trị viên'),
        ('nhanvien', CONVERT(VARCHAR(64),HASHBYTES('SHA2_256','123456'),2),   N'Nguyễn Văn A',      N'Nhân viên')
        """,
        """
        IF NOT EXISTS (SELECT 1 FROM NhanVien)
        INSERT INTO NhanVien VALUES
        ('NV001',N'Nguyễn Văn A','0987654321',N'Quản lý',15000000),
        ('NV002',N'Trần Thị B','0971234567',N'Nhân viên',8000000),
        ('NV003',N'Lê Văn C','0969876543',N'Nhân viên',8000000),
        ('NV004',N'Phạm Thị D','0912345678',N'Nhân viên',7500000)
        """,
        """
        IF NOT EXISTS (SELECT 1 FROM KhachHang)
        INSERT INTO KhachHang(MaKH,HoTen,SDT,Email,HangThanhVien) VALUES
        ('KH001',N'Nguyễn Văn H','0981111222','nguyenvanh@gmail.com',N'Vàng'),
        ('KH002',N'Trần Thị M','0972222333','tranthim@gmail.com',N'Bạc'),
        ('KH003',N'Lê Văn N','0963333444','levann@gmail.com',N'Thường'),
        ('KH004',N'Phạm Thị O','0914444555','phamtho@gmail.com',N'Vàng')
        """,
        """
        IF NOT EXISTS (SELECT 1 FROM HangHoa)
        INSERT INTO HangHoa(MaHang,TenHang,DanhMuc,DonGia,SoLuong,HinhAnh) VALUES
        ('HH001',N'Sofa văng 3 chỗ',N'Sofa',12000000,10,NULL),
        ('HH002',N'Bàn trà gỗ',N'Bàn',3500000,25,NULL),
        ('HH003',N'Ghế ăn cao cấp',N'Ghế',1800000,3,NULL),
        ('HH004',N'Tủ quần áo',N'Tủ',7000000,15,NULL)
        """,
        """
        IF NOT EXISTS (SELECT 1 FROM DonHang)
        BEGIN
            INSERT INTO DonHang VALUES
            ('DH00001','KH001',DATEADD(MONTH,-5,GETDATE()),12000000,N'Đã giao'),
            ('DH00002','KH002',DATEADD(MONTH,-4,GETDATE()),7000000,N'Đã giao'),
            ('DH00003','KH003',DATEADD(MONTH,-3,GETDATE()),7000000,N'Đã giao'),
            ('DH00004','KH001',DATEADD(MONTH,-2,GETDATE()),5400000,N'Đã giao'),
            ('DH00005','KH004',DATEADD(MONTH,-1,GETDATE()),15500000,N'Đã giao'),
            ('DH00006','KH002',DATEADD(DAY,-1,GETDATE()),7000000,N'Đang xử lý'),
            ('DH00007','KH003',GETDATE(),1800000,N'Chờ xử lý');
            INSERT INTO ChiTietDonHang VALUES
            ('DH00001','HH001',1,12000000),('DH00002','HH002',2,3500000),('DH00003','HH004',1,7000000),
            ('DH00004','HH003',3,1800000),('DH00005','HH001',1,12000000),('DH00005','HH002',1,3500000),
            ('DH00006','HH004',1,7000000),('DH00007','HH003',1,1800000);
        END
        """
    };
}
