-- ============================================
-- QUẢN LÝ QUÁN CAFE - DATABASE SCRIPT
-- Bao gồm: Tạo DB, Tables và Seed Data
-- ============================================

-- Xóa database cũ nếu tồn tại (cẩn thận khi dùng)
IF EXISTS (SELECT name FROM sys.databases WHERE name = N'QuanLyQuanCafe')
BEGIN
    ALTER DATABASE QuanLyQuanCafe SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE QuanLyQuanCafe;
END
GO

CREATE DATABASE QuanLyQuanCafe
GO

USE QuanLyQuanCafe
GO

-- ============================================
-- TẠO CÁC BẢNG
-- ============================================

CREATE TABLE TableFood
(
	id INT IDENTITY PRIMARY KEY,
	name NVARCHAR(100) NOT NULL DEFAULT N'Bàn chưa có tên',
	status NVARCHAR(50) NOT NULL DEFAULT N'Trống' -- Trống || Có người
)
GO

CREATE TABLE Account
(
	UserName NVARCHAR(100) PRIMARY KEY,
	DisplayName NVARCHAR(100) NOT NULL DEFAULT N'Chưa đặt tên',
	Password NVARCHAR(100) NOT NULL DEFAULT N'0',
	Type INT NOT NULL DEFAULT 0 -- 1: admin , 0: staff
)
GO

CREATE TABLE FoodCategory
(
	id INT IDENTITY PRIMARY KEY,
	name NVARCHAR(100) NOT NULL DEFAULT N'Chưa đặt tên'
)
GO

CREATE TABLE Food
(
	id INT IDENTITY PRIMARY KEY,
	name NVARCHAR(100) NOT NULL DEFAULT N'Chưa đặt tên',
	idCategory INT NOT NULL,
	price FLOAT NOT NULL DEFAULT 0,

	FOREIGN KEY (idCategory) REFERENCES dbo.FoodCategory(id)
)
GO

CREATE TABLE Bill
(
	id INT IDENTITY PRIMARY KEY,
	DateCheckIn DATE NOT NULL DEFAULT GETDATE(),
	DateCheckOut DATE,
	idTable INT NOT NULL,
	status INT NOT NULL DEFAULT 0, -- 1: ĐÃ THANH TOÁN, 0: CHƯA THANH TOÁN
	discount INT NOT NULL DEFAULT 0,

	FOREIGN KEY (idTable) REFERENCES dbo.TableFood(id)
)
GO

CREATE TABLE BillInfo
(
	id INT IDENTITY PRIMARY KEY,
	idBill INT NOT NULL,
	idFood INT NOT NULL,
	count INT NOT NULL DEFAULT 0,

	FOREIGN KEY (idBill) REFERENCES dbo.Bill(id),
	FOREIGN KEY (idFood) REFERENCES dbo.Food(id)
)
GO

-- ============================================
-- SEED DATA - DỮ LIỆU MẪU
-- ============================================

-- 1. Thêm tài khoản
-- Password: 123456 (có thể hash sau)
INSERT INTO Account (UserName, DisplayName, Password, Type) VALUES
(N'admin', N'Quản trị viên', N'123456', 1),
(N'staff1', N'Nguyễn Văn A', N'123456', 0),
(N'staff2', N'Trần Thị B', N'123456', 0),
(N'staff3', N'Lê Văn C', N'123456', 0)
GO

-- 2. Thêm bàn (20 bàn)
INSERT INTO TableFood (name, status) VALUES
(N'Bàn 1', N'Trống'),
(N'Bàn 2', N'Trống'),
(N'Bàn 3', N'Trống'),
(N'Bàn 4', N'Trống'),
(N'Bàn 5', N'Trống'),
(N'Bàn 6', N'Trống'),
(N'Bàn 7', N'Trống'),
(N'Bàn 8', N'Trống'),
(N'Bàn 9', N'Trống'),
(N'Bàn 10', N'Trống'),
(N'Bàn 11', N'Trống'),
(N'Bàn 12', N'Trống'),
(N'Bàn 13', N'Trống'),
(N'Bàn 14', N'Trống'),
(N'Bàn 15', N'Trống'),
(N'Bàn VIP 1', N'Trống'),
(N'Bàn VIP 2', N'Trống'),
(N'Bàn VIP 3', N'Trống'),
(N'Bàn Ngoài 1', N'Trống'),
(N'Bàn Ngoài 2', N'Trống')
GO

-- 3. Thêm danh mục món
INSERT INTO FoodCategory (name) VALUES
(N'Cà phê'),
(N'Trà'),
(N'Sinh tố'),
(N'Nước ép'),
(N'Đá xay'),
(N'Bánh ngọt'),
(N'Snack')
GO

-- 4. Thêm món ăn/đồ uống
-- Cà phê (idCategory = 1)
INSERT INTO Food (name, idCategory, price) VALUES
(N'Cà phê đen', 1, 18000),
(N'Cà phê sữa', 1, 22000),
(N'Cà phê đen đá', 1, 20000),
(N'Cà phê sữa đá', 1, 25000),
(N'Bạc xỉu', 1, 25000),
(N'Cappuccino', 1, 35000),
(N'Latte', 1, 35000),
(N'Americano', 1, 30000),
(N'Espresso', 1, 28000),
(N'Mocha', 1, 38000)
GO

-- Trà (idCategory = 2)
INSERT INTO Food (name, idCategory, price) VALUES
(N'Trà đào', 2, 28000),
(N'Trà vải', 2, 28000),
(N'Trà sen', 2, 25000),
(N'Trà chanh', 2, 20000),
(N'Trà sữa trân châu', 2, 30000),
(N'Trà sữa matcha', 2, 32000),
(N'Trà ô long', 2, 25000),
(N'Hồng trà', 2, 22000)
GO

-- Sinh tố (idCategory = 3)
INSERT INTO Food (name, idCategory, price) VALUES
(N'Sinh tố bơ', 3, 32000),
(N'Sinh tố xoài', 3, 28000),
(N'Sinh tố dâu', 3, 30000),
(N'Sinh tố chuối', 3, 25000),
(N'Sinh tố việt quất', 3, 35000),
(N'Sinh tố dưa hấu', 3, 25000)
GO

-- Nước ép (idCategory = 4)
INSERT INTO Food (name, idCategory, price) VALUES
(N'Nước ép cam', 4, 28000),
(N'Nước ép táo', 4, 28000),
(N'Nước ép dưa hấu', 4, 22000),
(N'Nước ép cà rốt', 4, 25000),
(N'Nước ép ổi', 4, 25000),
(N'Nước ép thơm', 4, 25000)
GO

-- Đá xay (idCategory = 5)
INSERT INTO Food (name, idCategory, price) VALUES
(N'Đá xay cà phê', 5, 35000),
(N'Đá xay socola', 5, 35000),
(N'Đá xay matcha', 5, 38000),
(N'Đá xay cookies', 5, 38000),
(N'Đá xay dâu', 5, 35000)
GO

-- Bánh ngọt (idCategory = 6)
INSERT INTO Food (name, idCategory, price) VALUES
(N'Bánh tiramisu', 6, 45000),
(N'Bánh cheesecake', 6, 42000),
(N'Bánh mousse socola', 6, 40000),
(N'Bánh croissant', 6, 25000),
(N'Bánh mì bơ tỏi', 6, 20000),
(N'Bánh flan', 6, 18000)
GO

-- Snack (idCategory = 7)
INSERT INTO Food (name, idCategory, price) VALUES
(N'Khoai tây chiên', 7, 35000),
(N'Gà viên chiên', 7, 38000),
(N'Phô mai que', 7, 32000),
(N'Bánh mì sandwich', 7, 28000),
(N'Xúc xích nướng', 7, 25000)
GO

-- 5. Thêm một số hóa đơn mẫu (đã thanh toán - để test báo cáo)
INSERT INTO Bill (DateCheckIn, DateCheckOut, idTable, status) VALUES
('2026-01-01', '2026-01-01', 1, 1),
('2026-01-01', '2026-01-01', 2, 1),
('2026-01-02', '2026-01-02', 3, 1)
GO

-- 6. Thêm chi tiết hóa đơn mẫu
INSERT INTO BillInfo (idBill, idFood, count) VALUES
(1, 1, 2),  -- 2 cà phê đen
(1, 4, 1),  -- 1 cà phê sữa đá
(1, 11, 2), -- 2 trà đào
(2, 6, 2),  -- 2 Cappuccino
(2, 36, 1), -- 1 bánh tiramisu
(3, 19, 2), -- 2 sinh tố bơ
(3, 15, 1)  -- 1 trà sữa trân châu
GO

-- ============================================
-- STORED PROCEDURES (Tùy chọn)
-- ============================================

-- SP lấy doanh thu theo ngày
CREATE PROCEDURE USP_GetRevenueByDate
    @FromDate DATE,
    @ToDate DATE
AS
BEGIN
    SELECT 
        CAST(b.DateCheckOut AS DATE) as [Ngày],
        SUM(f.price * bi.count) as [Doanh thu]
    FROM Bill b
    JOIN BillInfo bi ON b.id = bi.idBill
    JOIN Food f ON bi.idFood = f.id
    WHERE b.status = 1 
        AND b.DateCheckOut >= @FromDate 
        AND b.DateCheckOut <= @ToDate
    GROUP BY CAST(b.DateCheckOut AS DATE)
    ORDER BY [Ngày]
END
GO

-- SP lấy danh sách hóa đơn chi tiết theo ngày
CREATE PROCEDURE USP_GetListBillByDate
    @FromDate DATE,
    @ToDate DATE
AS
BEGIN
    SELECT 
        b.id AS [Mã HĐ], 
        b.DateCheckIn AS [Ngày vào], 
        b.DateCheckOut AS [Ngày ra],
        t.name AS [Bàn], 
        b.discount AS [Giảm giá (%)],
        (SELECT SUM(bi.count * f.price) FROM BillInfo bi JOIN Food f ON bi.idFood = f.id WHERE bi.idBill = b.id) AS [Tổng tiền]
    FROM Bill b 
    JOIN TableFood t ON b.idTable = t.id
    WHERE b.status = 1 
        AND b.DateCheckIn >= @FromDate 
        AND b.DateCheckIn <= @ToDate
    ORDER BY b.DateCheckIn DESC
END
GO

-- SP lấy món bán chạy
CREATE PROCEDURE USP_GetTopSellingFood
    @Top INT = 10
AS
BEGIN
    SELECT TOP(@Top)
        f.name as [Tên món],
        fc.name as [Danh mục],
        SUM(bi.count) as [Số lượng bán],
        SUM(bi.count * f.price) as [Doanh thu]
    FROM BillInfo bi
    JOIN Food f ON bi.idFood = f.id
    JOIN FoodCategory fc ON f.idCategory = fc.id
    JOIN Bill b ON bi.idBill = b.id
    WHERE b.status = 1
    GROUP BY f.name, fc.name
    ORDER BY [Số lượng bán] DESC
END
GO

PRINT N'✅ Database QuanLyQuanCafe đã được tạo thành công!'
PRINT N'📋 Dữ liệu mẫu:'
PRINT N'   - 4 tài khoản (admin/123456, staff1/123456...)'
PRINT N'   - 20 bàn'
PRINT N'   - 7 danh mục'
PRINT N'   - 46 món'
PRINT N'   - 3 hóa đơn mẫu'
GO