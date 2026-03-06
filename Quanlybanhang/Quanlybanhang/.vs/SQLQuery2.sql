create database quanlybanhang
on
(
name='quanlybanhang',
filename='d:\sql\quanlybanhang.mdf',
size=100MB,
maxsize=200MB,
fileGrowth=5MB
)
log on
(
name='quanlybanhang_log',
filename='d:\sql\quanlybanhang.ldf',
size=20MB,
maxsize=40MB,
fileGrowth=2MB
)
go
USE quanlybanhang
go
create table sanpham
(
Masp char(4) not null primary key,
Tensp Nvarchar(50) not null,
Donvitinh Nvarchar(5),
Dongia int,
Hinh varchar(255)
)
create table thanhvien
(
Username varchar(50) not null primary key,
MatKhau varchar(50) not null,
HoTen Nvarchar(100)
)
create table nhanvien
(
Manv char(7) not null primary key,
Ho Nvarchar(50) not null,
Ten Nvarchar(20) not null,
Gioitinh varchar(2),
Ngaynv date constraint ngaynv check(ngaynv>='1980-1-1'),
Diachi Nvarchar(255),
Dienthoai varchar(10),
Hinh varchar(255),
constraint DT_duynhat unique(Dienthoai)
)
create table thanhpho
(
Thanhpho char(5) not null primary key,
Tenthanhpho Nvarchar(100) not null
)
create table khachhang
(
Makh char(8) not null primary key,
Tencty Nvarchar(50) not null,
Diachi Nvarchar(255),
Thanhpho char(5),
Dienthoai varchar(10),
constraint khachhang_thanhpho foreign key(Thanhpho) references
thanhpho(thanhpho)
)
create table hoadon
(
Mahd varchar(5) not null primary key,
Makh char(8) not null,
Manv char(7) not null,
Ngaylaphd date,
Ngaynhanhang date,
constraint hoadon_nhanvien foreign key(Manv) references nhanvien(Manv),
constraint hoadon_khachhang foreign key(Makh) references khachhang(Makh)
)
create table chitiethoadon
(
Mahd varchar(5) not null,
Masp char(4) not null,
soluong int,
constraint CThoadon_hoadon foreign key(Mahd) references hoadon(Mahd),
constraint CThoadon_sanpham foreign key(Masp) references sanpham(Masp)
)
-- Chèn dữ liệu vào bảng Thành viên --
INSERT INTO thanhvien VALUES ('admin', '123456', N'Trần Văn Nhật')
INSERT INTO thanhvien VALUES ('user1', '123456', N'Nguyễn Anh Dũng')
-- Chèn dữ liệu vào bảng Thành phố --
insert into thanhpho values ('hanoi',N'Hà Nội'),('haiph',N'Hải Phòng')
insert into thanhpho values('tphue',N'Huế')
insert into thanhpho values('nhatr',N'Nha Trang')
insert into thanhpho values('tphcm',N'Thành phố Hồ Chí Minh')
insert into thanhpho values('danan',N'Đà Nẵng')
insert into thanhpho values('catho',N'Cần Thơ')
-- Chèn dữ liệu vào bảng khách hàng --
insert into khachhang values('AGROMAS',N'Cơ điện nông nghiệp Q.3',N'311 Hai Bà Trưng,
P8 Q3','tphcm','088970364')
insert into khachhang values('ALSIMES',N'Giầy An Lạc',N'761 Trần Hưng Đạo
P1','tphcm','0548456005')
insert into khachhang values('ASC',N'Du lịch An Phú',N'233 Nguyễn Trãi
P2','tphcm','0544728140')
insert into khachhang values('ASECO',N'Giầy may 3-2',N'811 Trần Hưng Đạo, Q. Hoàn
Kiếm','hanoi','0489513010')
insert into khachhang values('ATC',N'Sản xuất hàng mỹ thuật',N'7 Trang Tử,
P14','tphue','0588512230')
insert into khachhang values('BUMEM',N'Xây dựng Bình Minh',N'155 Tô Hiến Thành, P. Bà
Triệu','hanoi','0718547186')
insert into khachhang values('CEMACO',N'Hoá chất vật liệu điện',N'282 Trần Hưng Đạo,
P11','tphcm','0718450057')
insert into khachhang values('CINOTECH',N'Điện toán Sài Gòn',N'43 Yết kiêu,
P9','tphcm','0718931752')
-- Chèn dữ liệu vào bảng nhân viên --
INSERT INTO nhanvien VALUES ('NV00001', N'Nguyễn', N'An', 'Na', '1990-05-10', N'Hà Nội', '0901234567', NULL)
INSERT INTO nhanvien VALUES ('NV00002', N'Trần', N'Bình', 'Nu', '1985-03-12', N'TP.HCM', '0912345678', NULL)
INSERT INTO nhanvien VALUES ('NV00003', N'Lê', N'Chi', 'Nu', '1992-07-10', N'Đà Nẵng', '0923456789', NULL)
INSERT INTO nhanvien VALUES ('NV00004', N'Phạm', N'Dũng', 'Na', '1988-11-09', N'Huế', '0934567890', NULL)
INSERT INTO nhanvien VALUES ('NV00005', N'Hoàng', N'Em', 'Na', '1995-01-08', N'Cần Thơ', '0945678901', NULL)
-- Chèn dữ liệu vào bảng sản phẩm --
INSERT INTO sanpham VALUES ('SP01', N'Gạo ST25', N'Kg', 35000, NULL)
INSERT INTO sanpham VALUES ('SP02', N'Đường cát', N'Kg', 22000, NULL)
INSERT INTO sanpham VALUES ('SP03', N'Dầu ăn', N'Lít', 45000, NULL)
INSERT INTO sanpham VALUES ('SP04', N'Nước mắm', N'Chai', 30000, NULL)
INSERT INTO sanpham VALUES ('SP05', N'Bột ngọt', N'Gói', 18000, NULL)
-- Chèn dữ liệu vào bảng hóa đơn --
INSERT INTO hoadon VALUES ('HD001', 'AGROMAS', 'NV00001', '2024-01-15', '2024-01-20')
INSERT INTO hoadon VALUES ('HD002', 'ALSIMES', 'NV00002', '2024-02-10', '2024-02-15')
INSERT INTO hoadon VALUES ('HD003', 'ASC',     'NV00003', '2024-03-05', '2024-03-10')
-- Chèn dữ liệu vào bảng chi tiết hóa đơn --
INSERT INTO chitiethoadon VALUES ('HD001', 'SP01', 10)
INSERT INTO chitiethoadon VALUES ('HD001', 'SP02', 5)
INSERT INTO chitiethoadon VALUES ('HD002', 'SP03', 3)
INSERT INTO chitiethoadon VALUES ('HD003', 'SP04', 8)
INSERT INTO chitiethoadon VALUES ('HD003', 'SP05', 2)
SELECT * FROM thanhvien