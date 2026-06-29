CREATE DATABASE QLSach;
GO

USE QLSach;
GO

CREATE TABLE TaiKhoan
(
    MaTK INT IDENTITY(1,1) PRIMARY KEY,
    TenDangNhap NVARCHAR(50) NOT NULL UNIQUE,
    MatKhau NVARCHAR(255) NOT NULL,
    VaiTro NVARCHAR(20) NOT NULL, -- Admin, User
    TrangThai BIT DEFAULT 1
);

CREATE TABLE KhachHang
(
    MaKH INT IDENTITY(1,1) PRIMARY KEY,
    HoTen NVARCHAR(100) NOT NULL,
    GioiTinh NVARCHAR(10),
    NgaySinh DATE,
    SDT VARCHAR(15),
    Email VARCHAR(100),
    DiaChi NVARCHAR(255),

    MaTK INT UNIQUE,

    CONSTRAINT FK_KhachHang_TaiKhoan
    FOREIGN KEY(MaTK)
    REFERENCES TaiKhoan(MaTK)
);

CREATE TABLE TacGia
(
    MaTacGia INT IDENTITY(1,1) PRIMARY KEY,
    TenTacGia NVARCHAR(100) NOT NULL,
    QuocTich NVARCHAR(50),
    MoTa NVARCHAR(MAX)
);

CREATE TABLE TheLoai
(
    MaTheLoai INT IDENTITY(1,1) PRIMARY KEY,
    TenTheLoai NVARCHAR(100) NOT NULL
);

CREATE TABLE NhaXuatBan
(
    MaNXB INT IDENTITY(1,1) PRIMARY KEY,
    TenNXB NVARCHAR(150) NOT NULL,
    DiaChi NVARCHAR(255),
    SDT VARCHAR(15)
);

CREATE TABLE Sach
(
    MaSach INT IDENTITY(1,1) PRIMARY KEY,
    TenSach NVARCHAR(200) NOT NULL,

    MaTacGia INT NOT NULL,
    MaTheLoai INT NOT NULL,
    MaNXB INT NOT NULL,

    GiaNhap DECIMAL(18,2),
    GiaBan DECIMAL(18,2),

    SoLuongTon INT DEFAULT 0,

    NamXuatBan INT,

    MoTa NVARCHAR(MAX),

    AnhBia NVARCHAR(255),

    NgayThem DATETIME DEFAULT GETDATE(),

    CONSTRAINT FK_Sach_TacGia
    FOREIGN KEY(MaTacGia)
    REFERENCES TacGia(MaTacGia),

    CONSTRAINT FK_Sach_TheLoai
    FOREIGN KEY(MaTheLoai)
    REFERENCES TheLoai(MaTheLoai),

    CONSTRAINT FK_Sach_NXB
    FOREIGN KEY(MaNXB)
    REFERENCES NhaXuatBan(MaNXB)
);

CREATE TABLE DonHang
(
    MaDonHang INT IDENTITY(1,1) PRIMARY KEY,

    MaKH INT NOT NULL,

    NgayDat DATETIME DEFAULT GETDATE(),

    TongTien DECIMAL(18,2),

    TrangThai NVARCHAR(50)
    DEFAULT N'Chờ xác nhận',

    DiaChiNhan NVARCHAR(255),

    GhiChu NVARCHAR(255),

    CONSTRAINT FK_DonHang_KhachHang
    FOREIGN KEY(MaKH)
    REFERENCES KhachHang(MaKH)
);

CREATE TABLE ChiTietDonHang
(
    MaDonHang INT,
    MaSach INT,

    SoLuong INT NOT NULL,

    DonGia DECIMAL(18,2),

    ThanhTien AS (SoLuong * DonGia),

    PRIMARY KEY(MaDonHang, MaSach),

    CONSTRAINT FK_CTDH_DonHang
    FOREIGN KEY(MaDonHang)
    REFERENCES DonHang(MaDonHang),

    CONSTRAINT FK_CTDH_Sach
    FOREIGN KEY(MaSach)
    REFERENCES Sach(MaSach)
);

CREATE TABLE ThanhToan
(
    MaThanhToan INT IDENTITY(1,1) PRIMARY KEY,

    MaDonHang INT NOT NULL,

    PhuongThucThanhToan NVARCHAR(50),

    SoTien DECIMAL(18,2),

    NgayThanhToan DATETIME DEFAULT GETDATE(),

    TrangThai NVARCHAR(50),

    CONSTRAINT FK_ThanhToan_DonHang
    FOREIGN KEY(MaDonHang)
    REFERENCES DonHang(MaDonHang)
);

CREATE TABLE DanhGia
(
    MaDanhGia INT IDENTITY(1,1) PRIMARY KEY,

    MaKH INT NOT NULL,

    MaSach INT NOT NULL,

    SoSao INT CHECK(SoSao BETWEEN 1 AND 5),

    NoiDung NVARCHAR(MAX),

    NgayDanhGia DATETIME DEFAULT GETDATE(),

    CONSTRAINT FK_DanhGia_KhachHang
    FOREIGN KEY(MaKH)
    REFERENCES KhachHang(MaKH),

    CONSTRAINT FK_DanhGia_Sach
    FOREIGN KEY(MaSach)
    REFERENCES Sach(MaSach)
);

ALTER TABLE TaiKhoan
ALTER COLUMN MatKhau VARCHAR(64);

UPDATE TaiKhoan
SET MatKhau = CONVERT(VARCHAR(64),
                      HASHBYTES('SHA2_256', MatKhau),
                      2);

INSERT INTO TaiKhoan(TenDangNhap, MatKhau, VaiTro, TrangThai)
VALUES
('admin','123456',N'Admin',1),
('nguyenvana','123456',N'User',1),
('tranthib','123456',N'User',1),
('lehoangc','123456',N'User',1),
('phamthid','123456',N'User',1),
('vuminhe','123456',N'User',1),
('ngocanhf','123456',N'User',1),
('hoanglongg','123456',N'User',1),
('thuthuh','123456',N'User',1),
('quanghuyi','123456',N'User',1);

INSERT INTO KhachHang
(HoTen,GioiTinh,NgaySinh,SDT,Email,DiaChi,MaTK)
VALUES
(N'Nguyễn Văn An',N'Nam','2002-03-12','0987654321','an@gmail.com',N'Hà Nội',2),
(N'Trần Thị Bình',N'Nữ','2001-08-20','0987654322','binh@gmail.com',N'Hải Phòng',3),
(N'Lê Hoàng Cường',N'Nam','2000-05-15','0987654323','cuong@gmail.com',N'Đà Nẵng',4),
(N'Phạm Thị Dung',N'Nữ','2003-09-11','0987654324','dung@gmail.com',N'Hà Nội',5),
(N'Vũ Minh Đức',N'Nam','2001-01-18','0987654325','duc@gmail.com',N'TP Hồ Chí Minh',6),
(N'Ngọc Anh',N'Nữ','2002-12-25','0987654326','ngocanh@gmail.com',N'Nam Định',7),
(N'Hoàng Long',N'Nam','2000-07-10','0987654327','long@gmail.com',N'Hà Nam',8),
(N'Thu Thuỷ',N'Nữ','2004-02-28','0987654328','thuy@gmail.com',N'Hưng Yên',9),
(N'Quang Huy',N'Nam','2002-11-30','0987654329','huy@gmail.com',N'Nghệ An',10);

INSERT INTO TacGia(TenTacGia,QuocTich)
VALUES
(N'Nguyễn Nhật Ánh',N'Việt Nam'),
(N'Robert C. Martin',N'Mỹ'),
(N'Martin Fowler',N'Mỹ'),
(N'J.K. Rowling',N'Anh'),
(N'Dale Carnegie',N'Mỹ'),
(N'Tô Hoài',N'Việt Nam'),
(N'Nguyễn Du',N'Việt Nam'),
(N'Paulo Coelho',N'Brazil'),
(N'George Orwell',N'Anh'),
(N'James Clear',N'Mỹ');

INSERT INTO TheLoai(TenTheLoai)
VALUES
(N'Công nghệ thông tin'),
(N'Văn học Việt Nam'),
(N'Tiểu thuyết'),
(N'Kỹ năng sống'),
(N'Kinh doanh'),
(N'Tâm lý'),
(N'Thiếu nhi'),
(N'Ngoại ngữ'),
(N'Khoa học'),
(N'Lịch sử');

INSERT INTO NhaXuatBan(TenNXB,DiaChi,SDT)
VALUES
(N'NXB Trẻ',N'TP Hồ Chí Minh','028111111'),
(N'NXB Kim Đồng',N'Hà Nội','024111111'),
(N'NXB Giáo Dục',N'Hà Nội','024222222'),
(N'NXB Lao Động',N'Hà Nội','024333333'),
(N'NXB Tổng Hợp',N'TP Hồ Chí Minh','028444444'),
(N'NXB Văn Học',N'Hà Nội','024555555'),
(N'NXB Thanh Niên',N'Hà Nội','024666666'),
(N'NXB Thế Giới',N'Hà Nội','024777777'),
(N'NXB Dân Trí',N'Hà Nội','024888888'),
(N'NXB Khoa Học Kỹ Thuật',N'Hà Nội','024999999');

INSERT INTO Sach
(
TenSach,MaTacGia,MaTheLoai,MaNXB,
GiaNhap,GiaBan,SoLuongTon,
NamXuatBan,MoTa,AnhBia
)
VALUES
(N'Mắt Biếc',1,2,1,50000,85000,100,2019,N'Tiểu thuyết nổi tiếng của Nguyễn Nhật Ánh','matbiec.jpg'),

(N'Clean Code',2,1,10,200000,320000,50,2020,N'Sách lập trình chuyên nghiệp','cleancode.jpg'),

(N'Refactoring',3,1,10,250000,380000,30,2021,N'Cải tiến mã nguồn','refactoring.jpg'),

(N'Harry Potter và Hòn Đá Phù Thủy',4,3,8,150000,250000,80,2022,N'Tiểu thuyết giả tưởng','hp1.jpg'),

(N'Đắc Nhân Tâm',5,4,4,70000,120000,120,2020,N'Kỹ năng giao tiếp nổi tiếng','dacnhantam.jpg'),

(N'Dế Mèn Phiêu Lưu Ký',6,7,2,45000,75000,90,2018,N'Tác phẩm thiếu nhi kinh điển','demen.jpg'),

(N'Truyện Kiều',7,2,6,40000,65000,150,2017,N'Tác phẩm văn học cổ điển','truyenkieu.jpg'),

(N'Nhà Giả Kim',8,3,5,65000,110000,95,2021,N'Tiểu thuyết truyền cảm hứng','nhagiakim.jpg'),

(N'1984',9,3,8,85000,145000,70,2020,N'Tác phẩm kinh điển về xã hội','1984.jpg'),

(N'Atomic Habits',10,4,7,180000,290000,60,2023,N'Thay đổi thói quen hiệu quả','atomichabits.jpg');

INSERT INTO DonHang
(
MaKH,NgayDat,TongTien,TrangThai,
DiaChiNhan,GhiChu
)
VALUES
(1,'2026-06-01',205000,N'Đã giao',N'Hà Nội',N''),
(2,'2026-06-02',320000,N'Đã giao',N'Hải Phòng',N''),
(3,'2026-06-03',250000,N'Đang giao',N'Đà Nẵng',N''),
(4,'2026-06-05',120000,N'Đã giao',N'Hà Nội',N''),
(5,'2026-06-06',220000,N'Chờ xác nhận',N'TP Hồ Chí Minh',N''),
(6,'2026-06-07',110000,N'Đã giao',N'Nam Định',N''),
(7,'2026-06-08',435000,N'Đang xử lý',N'Hà Nam',N''),
(8,'2026-06-09',290000,N'Đã giao',N'Hưng Yên',N''),
(9,'2026-06-10',145000,N'Đã giao',N'Nghệ An',N''),
(1,'2026-06-12',395000,N'Đã giao',N'Hà Nội',N'Mua thêm');

INSERT INTO ChiTietDonHang
(MaDonHang,MaSach,SoLuong,DonGia)
VALUES
(1,1,1,85000),
(1,6,1,75000),
(1,7,1,65000),

(2,2,1,320000),

(3,4,1,250000),

(4,5,1,120000),

(5,8,2,110000),

(6,8,1,110000),

(7,2,1,320000),
(7,1,1,85000),

(8,10,1,290000),

(9,9,1,145000),

(10,3,1,380000),
(10,7,1,65000);

INSERT INTO ThanhToan
(
MaDonHang,
PhuongThucThanhToan,
SoTien,
NgayThanhToan,
TrangThai
)
VALUES
(1,N'Momo',205000,'2026-06-01',N'Thành công'),
(2,N'Visa',320000,'2026-06-02',N'Thành công'),
(3,N'QRCode',250000,'2026-06-03',N'Thành công'),
(4,N'Chuyển khoản',120000,'2026-06-05',N'Thành công'),
(5,N'COD',220000,'2026-06-06',N'Chờ thanh toán'),
(6,N'Momo',110000,'2026-06-07',N'Thành công'),
(7,N'Visa',435000,'2026-06-08',N'Thành công'),
(8,N'QRCode',290000,'2026-06-09',N'Thành công'),
(9,N'COD',145000,'2026-06-10',N'Thành công'),
(10,N'MasterCard',445000,'2026-06-12',N'Thành công');

INSERT INTO DanhGia
(
MaKH,MaSach,SoSao,NoiDung
)
VALUES
(1,1,5,N'Rất hay và cảm động'),
(2,2,5,N'Sách lập trình cực kỳ hữu ích'),
(3,4,5,N'Nội dung hấp dẫn'),
(4,5,4,N'Đọc rất thực tế'),
(5,8,5,N'Truyền cảm hứng mạnh mẽ'),
(6,6,5,N'Phù hợp thiếu nhi'),
(7,9,4,N'Nội dung sâu sắc'),
(8,10,5,N'Thay đổi tư duy tích cực'),
(9,7,4,N'Giá trị văn học cao'),
(1,3,5,N'Sách rất đáng đọc');

SELECT * FROM TaiKhoan;

SELECT * FROM Sach;
UPDATE TaiKhoan
SET MatKhau = CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', MatKhau), 2)

SELECT MatKhau
FROM TaiKhoan
WHERE TenDangNhap = 'admin';

SELECT
    CONVERT(VARCHAR(64),
        HASHBYTES('SHA2_256','123456'),2) AS Hash1;

        UPDATE TaiKhoan
SET MatKhau =
CONVERT(VARCHAR(64),
        HASHBYTES('SHA2_256','123456'),
        2);

        SELECT TenDangNhap, MatKhau
FROM TaiKhoan;