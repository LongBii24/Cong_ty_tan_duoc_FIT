-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Host: 127.0.0.1
-- Generation Time: Apr 16, 2025 at 06:14 AM
-- Server version: 10.4.32-MariaDB
-- PHP Version: 8.2.12

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Database: `congtythuoc`
--

-- --------------------------------------------------------

--
-- Table structure for table `bacsi`
--

CREATE TABLE `bacsi` (
  `maBacSi` int(11) NOT NULL,
  `tenBacSi` varchar(40) DEFAULT NULL,
  `gioiTinh` varchar(3) DEFAULT NULL,
  `ngaySinh` date DEFAULT NULL,
  `diaChi` varchar(40) DEFAULT NULL,
  `soDienThoai` varchar(10) DEFAULT NULL,
  `email` varchar(40) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `bacsi`
--

INSERT INTO `bacsi` (`maBacSi`, `tenBacSi`, `gioiTinh`, `ngaySinh`, `diaChi`, `soDienThoai`, `email`) VALUES
(1, 'Nguyen Thi Hong', 'Nu', '1980-01-01', 'Ha Noi', '0123456789', 'nguyenthihong@gmail.com'),
(2, 'Tran Van Nam', 'Nam', '1985-02-15', 'TP. Ho Chi Minh', '0987654321', 'tranvannam@gmail.com'),
(3, 'Pham Thi Lan', 'Nu', '1990-03-10', 'Da Nang', '0123456789', 'phamthilan@gmail.com'),
(4, 'Hoang Van Minh', 'Nam', '1982-05-20', 'Can Tho', '0987654321', 'hoangvanminh@gmail.com'),
(5, 'Dinh Thi Mai', 'Nu', '1987-07-08', 'Hai Phong', '0123456789', 'dinhthimai@gmail.com'),
(6, 'Le Van Tuan', 'Nam', '1995-09-12', 'Bac Ninh', '0987654321', 'levantuan@gmail.com'),
(7, 'Vu Thi Huong', 'Nu', '1984-11-30', 'Moc Chau', '0123456789', 'vuthihuong@gmail.com'),
(8, 'Nguyen Van Huy', 'Nam', '1993-04-25', 'Vung Tau', '0987654321', 'nguyenvanhuy@gmail.com'),
(9, 'Tran Thi My', 'Nu', '1998-12-05', 'Nha Trang', '0123456789', 'tranthimy@gmail.com'),
(10, 'Hoang Van Khanh', 'Nam', '1989-06-18', 'Quang Ninh', '0987654321', 'hoangvankhanh@gmail.com');

-- --------------------------------------------------------

--
-- Table structure for table `chitiethoadon`
--

CREATE TABLE `chitiethoadon` (
  `maChiTiet` int(11) NOT NULL,
  `maHoaDon` int(11) DEFAULT NULL,
  `maThuoc` int(11) DEFAULT NULL,
  `soLuong` int(11) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- --------------------------------------------------------

--
-- Table structure for table `congtythuoc`
--

CREATE TABLE `congtythuoc` (
  `maCongTy` int(11) NOT NULL,
  `tenCongTy` varchar(40) DEFAULT NULL,
  `xuatSu` varchar(40) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `congtythuoc`
--

INSERT INTO `congtythuoc` (`maCongTy`, `tenCongTy`, `xuatSu`) VALUES
(1, 'Cong ty Duoc Pham Huu Ich', 'Ha Noi'),
(2, 'Cong ty Duoc Pham Tien Bo', 'TP Ho Chi Minh'),
(3, 'Cong ty Duoc Pham Van Minh', 'Can Tho'),
(4, 'Cong ty Duoc Pham Hoang Gia', 'Da Nang'),
(5, 'Cong ty Duoc Pham Thanh Tung', 'Thai Binh'),
(6, 'Cong ty Duoc Pham Le Anh', 'Thanh Hoa'),
(7, 'Cong ty Duoc Pham Vu Ha', 'Dien Bien'),
(8, 'Cong ty Duoc Pham Nguyen Hung', 'An Giang'),
(9, 'Cong ty Duoc Pham Tran Linh', 'Hai Phong'),
(10, 'Cong ty Duoc Pham Pham Mai', 'Nam Dinh');

-- --------------------------------------------------------

--
-- Table structure for table `hoadon`
--

CREATE TABLE `hoadon` (
  `maHoaDon` int(11) NOT NULL,
  `maKhachHang` int(11) DEFAULT NULL,
  `maNhanVien` int(11) DEFAULT NULL,
  `maBacSi` int(11) DEFAULT NULL,
  `ngayNhap` date DEFAULT NULL,
  `ghiChu` varchar(255) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- --------------------------------------------------------

--
-- Table structure for table `khachhang`
--

CREATE TABLE `khachhang` (
  `maKhachHang` int(11) NOT NULL,
  `tenKhachHang` varchar(40) DEFAULT NULL,
  `gioiTinh` varchar(3) DEFAULT NULL,
  `ngaySinh` date DEFAULT NULL,
  `diaChi` varchar(40) DEFAULT NULL,
  `soDienThoai` varchar(10) DEFAULT NULL,
  `email` varchar(40) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `khachhang`
--

INSERT INTO `khachhang` (`maKhachHang`, `tenKhachHang`, `gioiTinh`, `ngaySinh`, `diaChi`, `soDienThoai`, `email`) VALUES
(1, 'Nguyen Thi An', 'Nu', '1980-01-01', 'Ha Noi', '0123456789', 'nguyenthian@gmail.com'),
(2, 'Tran Van Binh', 'Nam', '1985-02-15', 'TP. Ho Chi Minh', '0987654321', 'tranvanbinh@gmail.com'),
(3, 'Pham Thi Cuc', 'Nu', '1990-03-10', 'Da Nang', '0123456789', 'phamthicuc@gmail.com'),
(4, 'Hoang Van Dung', 'Nam', '1982-05-20', 'Can Tho', '0987654321', 'hoangvandung@gmail.com'),
(5, 'Dinh Thi Eo', 'Nu', '1987-07-08', 'Hai Phong', '0123456789', 'dinhthieo@gmail.com'),
(6, 'Le Van Fung', 'Nam', '1995-09-12', 'Bac Ninh', '0987654321', 'levanfung@gmail.com'),
(7, 'Vu Thi Gai', 'Nu', '1984-11-30', 'Moc Chau', '0123456789', 'vuthigai@gmail.com'),
(8, 'Nguyen Van Hoa', 'Nam', '1993-04-25', 'Vung Tau', '0987654321', 'nguyenvanhoa@gmail.com'),
(9, 'Tran Thi Tam', 'Nu', '1998-12-05', 'Nha Trang', '0123456789', 'tranthiia@gmail.com'),
(10, 'Hoang Van Khoi', 'Nam', '1989-06-18', 'Quang Ninh', '0987654321', 'hoangvankhoi@gmail.com');

-- --------------------------------------------------------

--
-- Table structure for table `nhanvien`
--

CREATE TABLE `nhanvien` (
  `maNhanVien` int(11) NOT NULL,
  `tenNhanVien` varchar(40) DEFAULT NULL,
  `gioiTinh` varchar(3) DEFAULT NULL,
  `ngaySinh` date DEFAULT NULL,
  `diaChi` varchar(40) DEFAULT NULL,
  `soDienThoai` varchar(10) DEFAULT NULL,
  `email` varchar(40) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `nhanvien`
--

INSERT INTO `nhanvien` (`maNhanVien`, `tenNhanVien`, `gioiTinh`, `ngaySinh`, `diaChi`, `soDienThoai`, `email`) VALUES
(1, 'Nguyen Van Anh', 'Nam', '1980-01-01', 'Ha Noi', '0123456789', 'nguyenvananh@gmail.com'),
(2, 'Pham Van Cuong', 'Nam', '1990-03-10', 'Da Nang', '0123456789', 'phamvancuong@gmail.com'),
(3, 'Le Thi Hong', 'Nu', '1995-09-12', 'Bac Ninh', '0987654321', 'lethifong@gmail.com'),
(4, 'Vu Van Giai', 'Nam', '1984-11-30', 'Moc Chau', '0123456789', 'vuvangiai@gmail.com'),
(5, 'Nguyen Thi Hoa', 'Nu', '1993-04-25', 'Vung Tau', '0987654321', 'nguyenthihoa@gmail.com');

-- --------------------------------------------------------

--
-- Table structure for table `thuoc`
--

CREATE TABLE `thuoc` (
  `maThuoc` int(11) NOT NULL,
  `tenThuoc` varchar(40) DEFAULT NULL,
  `gia` int(11) DEFAULT NULL,
  `ngaySanXuat` date DEFAULT NULL,
  `hanSuDung` date DEFAULT NULL,
  `maCongTy` int(11) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `thuoc`
--

INSERT INTO `thuoc` (`maThuoc`, `tenThuoc`, `gia`, `ngaySanXuat`, `hanSuDung`, `maCongTy`) VALUES
(1, 'Paracetamol', 15000, '2024-03-15', '2024-09-15', 1),
(2, 'Amoxicillin', 25000, '2024-03-15', '2024-09-15', 1),
(3, 'Ibuprofen', 18000, '2024-03-15', '2024-09-15', 1),
(4, 'Aspirin', 12000, '2024-03-15', '2024-09-15', 1),
(5, 'Loperamide', 30000, '2024-03-15', '2024-09-15', 1),
(6, 'Cetirizine', 30000, '2024-02-01', '2025-01-01', 2),
(7, 'Omeprazole', 28000, '2024-02-01', '2025-01-01', 2),
(8, 'Paracetamol 500mg', 12000, '2024-02-01', '2025-01-01', 2),
(9, 'Dexamethasone', 15000, '2024-02-01', '2025-01-01', 2),
(10, 'Chlorpheniramine', 20000, '2024-02-01', '2025-01-01', 2),
(11, 'Azithromycin', 40000, '2024-03-08', '2025-03-08', 3),
(12, 'Ranitidine', 25000, '2024-03-08', '2025-03-08', 3),
(13, 'Metformin', 32000, '2024-03-08', '2025-03-08', 3),
(14, 'Simvastatin', 34000, '2024-03-08', '2025-03-08', 3),
(15, 'Escitalopram', 15000, '2024-03-08', '2025-03-08', 3),
(16, 'Losartan', 23000, '2024-03-02', '2025-03-02', 4),
(17, 'Folic acid', 25000, '2024-03-02', '2025-03-02', 4),
(18, 'Vitamin C', 31000, '2024-03-30', '2025-03-23', 5),
(19, 'Diphenhydramine', 21000, '2024-03-30', '2025-03-23', 6),
(20, 'Meloxicam', 23000, '2024-03-30', '2025-03-23', 6),
(21, 'Vitamin D', 15000, '2024-03-06', '2025-03-06', 7),
(22, 'Ceftriaxone', 25000, '2024-03-06', '2025-03-06', 7),
(23, 'Levocetirizine', 25000, '2024-03-06', '2025-03-06', 8),
(24, 'Metoprolol', 22000, '2024-03-06', '2025-03-06', 8),
(25, 'Prednisone', 30000, '2024-03-06', '2025-03-06', 8),
(26, 'Montelukast', 30000, '2024-03-16', '2026-04-09', 9),
(27, 'Acyclovir', 30000, '2024-03-16', '2026-04-09', 9),
(28, 'Amlodipine', 31000, '2024-03-16', '2026-04-09', 9),
(29, 'Propranolol', 23000, '2024-03-16', '2026-04-09', 9),
(30, 'Fluoxetine', 21000, '2024-03-16', '2026-04-09', 9);

--
-- Indexes for dumped tables
--

--
-- Indexes for table `bacsi`
--
ALTER TABLE `bacsi`
  ADD PRIMARY KEY (`maBacSi`);

--
-- Indexes for table `chitiethoadon`
--
ALTER TABLE `chitiethoadon`
  ADD PRIMARY KEY (`maChiTiet`),
  ADD KEY `maHoaDon` (`maHoaDon`),
  ADD KEY `maThuoc` (`maThuoc`);

--
-- Indexes for table `congtythuoc`
--
ALTER TABLE `congtythuoc`
  ADD PRIMARY KEY (`maCongTy`);

--
-- Indexes for table `hoadon`
--
ALTER TABLE `hoadon`
  ADD PRIMARY KEY (`maHoaDon`),
  ADD KEY `maKhachHang` (`maKhachHang`),
  ADD KEY `maNhanVien` (`maNhanVien`),
  ADD KEY `maBacSi` (`maBacSi`);

--
-- Indexes for table `khachhang`
--
ALTER TABLE `khachhang`
  ADD PRIMARY KEY (`maKhachHang`);

--
-- Indexes for table `nhanvien`
--
ALTER TABLE `nhanvien`
  ADD PRIMARY KEY (`maNhanVien`);

--
-- Indexes for table `thuoc`
--
ALTER TABLE `thuoc`
  ADD PRIMARY KEY (`maThuoc`),
  ADD KEY `maCongTy` (`maCongTy`);

--
-- AUTO_INCREMENT for dumped tables
--

--
-- AUTO_INCREMENT for table `bacsi`
--
ALTER TABLE `bacsi`
  MODIFY `maBacSi` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=11;

--
-- AUTO_INCREMENT for table `chitiethoadon`
--
ALTER TABLE `chitiethoadon`
  MODIFY `maChiTiet` int(11) NOT NULL AUTO_INCREMENT;

--
-- AUTO_INCREMENT for table `congtythuoc`
--
ALTER TABLE `congtythuoc`
  MODIFY `maCongTy` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=11;

--
-- AUTO_INCREMENT for table `hoadon`
--
ALTER TABLE `hoadon`
  MODIFY `maHoaDon` int(11) NOT NULL AUTO_INCREMENT;

--
-- AUTO_INCREMENT for table `khachhang`
--
ALTER TABLE `khachhang`
  MODIFY `maKhachHang` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=11;

--
-- AUTO_INCREMENT for table `nhanvien`
--
ALTER TABLE `nhanvien`
  MODIFY `maNhanVien` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=6;

--
-- AUTO_INCREMENT for table `thuoc`
--
ALTER TABLE `thuoc`
  MODIFY `maThuoc` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=31;

--
-- Constraints for dumped tables
--

--
-- Constraints for table `chitiethoadon`
--
ALTER TABLE `chitiethoadon`
  ADD CONSTRAINT `chitiethoadon_ibfk_1` FOREIGN KEY (`maHoaDon`) REFERENCES `hoadon` (`maHoaDon`),
  ADD CONSTRAINT `chitiethoadon_ibfk_2` FOREIGN KEY (`maThuoc`) REFERENCES `thuoc` (`maThuoc`);

--
-- Constraints for table `hoadon`
--
ALTER TABLE `hoadon`
  ADD CONSTRAINT `hoadon_ibfk_1` FOREIGN KEY (`maKhachHang`) REFERENCES `khachhang` (`maKhachHang`),
  ADD CONSTRAINT `hoadon_ibfk_2` FOREIGN KEY (`maNhanVien`) REFERENCES `nhanvien` (`maNhanVien`),
  ADD CONSTRAINT `hoadon_ibfk_3` FOREIGN KEY (`maBacSi`) REFERENCES `bacsi` (`maBacSi`);

--
-- Constraints for table `thuoc`
--
ALTER TABLE `thuoc`
  ADD CONSTRAINT `thuoc_ibfk_1` FOREIGN KEY (`maCongTy`) REFERENCES `congtythuoc` (`maCongTy`);
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;


--sửa đổi mới//thêm quản lý

CREATE TABLE `quanly` (
  `maQuanLy` int(11) NOT NULL,
  `tenQuanLy` varchar(40) DEFAULT NULL,
  `gioiTinh` varchar(3) DEFAULT NULL,
  `ngaySinh` date DEFAULT NULL,
  `diaChi` varchar(40) DEFAULT NULL,
  `soDienThoai` varchar(10) DEFAULT NULL,
  `email` varchar(40) DEFAULT NULL,
  `taiKhoan` varchar(40) DEFAULT NULL,
  `matKhau` varchar(255) DEFAULT NULL, -- Mật khẩu sẽ được mã hóa
  `role` int(11) NOT NULL DEFAULT 1, -- Mặc định là 1 cho quản lý
  PRIMARY KEY (`maQuanLy`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

ALTER TABLE `bacsi`
ADD COLUMN `taiKhoan` varchar(40) DEFAULT NULL,
ADD COLUMN `matKhau` varchar(255) DEFAULT NULL, -- Mật khẩu sẽ được mã hóa
ADD COLUMN `role` int(11) NOT NULL DEFAULT 2; -- Mặc định là 2 cho bác sĩ

ALTER TABLE `nhanvien`
ADD COLUMN `taiKhoan` varchar(40) DEFAULT NULL,
ADD COLUMN `matKhau` varchar(255) DEFAULT NULL, -- Mật khẩu sẽ được mã hóa
ADD COLUMN `role` int(11) NOT NULL DEFAULT 3; -- Mặc định là 3 cho nhân viên