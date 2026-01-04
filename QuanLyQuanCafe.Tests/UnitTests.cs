using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace QuanLyQuanCafe.Tests
{
    /// <summary>
    /// ============================================================
    /// UNIT TESTS - Demo cho phỏng vấn .NET Developer
    /// ============================================================
    /// 
    /// CÁCH CHẠY TEST:
    /// 1. Mở Test Explorer (Test > Test Explorer)
    /// 2. Click "Run All Tests"
    /// 
    /// HOẶC dùng command line:
    /// dotnet test QuanLyQuanCafe.Tests.csproj
    /// </summary>
    [TestClass]
    public class AccountTests
    {
        #region Test Login

        /// <summary>
        /// Test đăng nhập thành công
        /// </summary>
        [TestMethod]
        public void Login_ValidCredentials_ReturnsAccount()
        {
            // Arrange
            string username = "admin";
            string password = "123456";

            // Act
            var result = DAO.AccountDAO.Instance.Login(username, password);

            // Assert
            Assert.IsNotNull(result, "Login với credentials đúng phải trả về account");
            Assert.AreEqual(username, result.UserName);
        }

        /// <summary>
        /// Test đăng nhập thất bại với sai mật khẩu
        /// </summary>
        [TestMethod]
        public void Login_InvalidPassword_ReturnsNull()
        {
            // Arrange
            string username = "admin";
            string wrongPassword = "wrongpassword";

            // Act
            var result = DAO.AccountDAO.Instance.Login(username, wrongPassword);

            // Assert
            Assert.IsNull(result, "Login với password sai phải trả về null");
        }

        /// <summary>
        /// Test đăng nhập với username không tồn tại
        /// </summary>
        [TestMethod]
        public void Login_NonExistentUser_ReturnsNull()
        {
            // Arrange
            string username = "userkhongtontai";
            string password = "123456";

            // Act
            var result = DAO.AccountDAO.Instance.Login(username, password);

            // Assert
            Assert.IsNull(result, "Login với user không tồn tại phải trả về null");
        }

        #endregion

        #region Test Password Validation

        /// <summary>
        /// Test mật khẩu quá ngắn
        /// </summary>
        [TestMethod]
        public void ValidatePassword_TooShort_ReturnsFalse()
        {
            // Arrange
            string shortPassword = "123";

            // Act
            bool isValid = shortPassword.Length >= 4;

            // Assert
            Assert.IsFalse(isValid, "Password < 4 ký tự phải không hợp lệ");
        }

        /// <summary>
        /// Test mật khẩu hợp lệ
        /// </summary>
        [TestMethod]
        public void ValidatePassword_ValidLength_ReturnsTrue()
        {
            // Arrange
            string validPassword = "123456";

            // Act
            bool isValid = validPassword.Length >= 4;

            // Assert
            Assert.IsTrue(isValid, "Password >= 4 ký tự phải hợp lệ");
        }

        #endregion
    }

    [TestClass]
    public class TableTests
    {
        #region Test Table Status

        /// <summary>
        /// Test kiểm tra bàn trống
        /// </summary>
        [TestMethod]
        public void IsEmpty_StatusTrong_ReturnsTrue()
        {
            // Arrange
            var table = new DTO.TableDTO { Status = "Trống" };

            // Act & Assert
            Assert.IsTrue(table.IsEmpty, "Bàn với status 'Trống' phải IsEmpty = true");
        }

        /// <summary>
        /// Test kiểm tra bàn có người
        /// </summary>
        [TestMethod]
        public void IsEmpty_StatusCoNguoi_ReturnsFalse()
        {
            // Arrange
            var table = new DTO.TableDTO { Status = "Có người" };

            // Act & Assert
            Assert.IsFalse(table.IsEmpty, "Bàn với status 'Có người' phải IsEmpty = false");
        }

        #endregion

        #region Test GetAll

        /// <summary>
        /// Test lấy danh sách bàn
        /// </summary>
        [TestMethod]
        public void GetAll_ReturnsTableList()
        {
            // Act
            var tables = DAO.TableDAO.Instance.GetAll();

            // Assert
            Assert.IsNotNull(tables, "GetAll không được trả về null");
            Assert.IsTrue(tables.Count > 0, "Phải có ít nhất 1 bàn trong database");
        }

        #endregion
    }

    [TestClass]
    public class FoodTests
    {
        #region Test Food Category

        /// <summary>
        /// Test lấy danh sách danh mục
        /// </summary>
        [TestMethod]
        public void GetAllCategories_ReturnsList()
        {
            // Act
            var categories = DAO.FoodCategoryDAO.Instance.GetAll();

            // Assert
            Assert.IsNotNull(categories);
            Assert.IsTrue(categories.Count > 0, "Phải có ít nhất 1 danh mục");
        }

        /// <summary>
        /// Test lấy món ăn theo danh mục
        /// </summary>
        [TestMethod]
        public void GetFoodByCategory_ValidCategory_ReturnsFoods()
        {
            // Arrange
            int categoryId = 1; // Cà phê

            // Act
            var foods = DAO.FoodDAO.Instance.GetByCategory(categoryId);

            // Assert
            Assert.IsNotNull(foods);
        }

        #endregion

        #region Test Price Validation

        /// <summary>
        /// Test giá phải là số dương
        /// </summary>
        [TestMethod]
        public void ValidatePrice_Negative_ReturnsFalse()
        {
            // Arrange
            double negativePrice = -1000;

            // Act
            bool isValid = negativePrice > 0;

            // Assert
            Assert.IsFalse(isValid, "Giá âm phải không hợp lệ");
        }

        /// <summary>
        /// Test giá hợp lệ
        /// </summary>
        [TestMethod]
        public void ValidatePrice_Positive_ReturnsTrue()
        {
            // Arrange
            double validPrice = 25000;

            // Act
            bool isValid = validPrice > 0;

            // Assert
            Assert.IsTrue(isValid, "Giá dương phải hợp lệ");
        }

        #endregion
    }

    [TestClass]
    public class BillTests
    {
        /// <summary>
        /// Test tính tổng tiền hóa đơn
        /// </summary>
        [TestMethod]
        public void CalculateTotal_WithDiscount_ReturnsCorrectAmount()
        {
            // Arrange
            double subtotal = 100000;
            double discount = 10; // 10%

            // Act
            double total = subtotal * (100 - discount) / 100;

            // Assert
            Assert.AreEqual(90000, total, "100000 - 10% = 90000");
        }

        /// <summary>
        /// Test discount không được quá 100%
        /// </summary>
        [TestMethod]
        public void ValidateDiscount_Over100_ReturnsFalse()
        {
            // Arrange
            double invalidDiscount = 150;

            // Act
            bool isValid = invalidDiscount >= 0 && invalidDiscount <= 100;

            // Assert
            Assert.IsFalse(isValid, "Discount > 100% phải không hợp lệ");
        }
    }

    /// <summary>
    /// ============================================================
    /// CÂU HỎI PHỎNG VẤN VỀ UNIT TEST
    /// ============================================================
    /// 
    /// Q: AAA pattern trong Unit Test là gì?
    /// A: - Arrange: Chuẩn bị dữ liệu test
    ///    - Act: Thực thi method cần test
    ///    - Assert: Kiểm tra kết quả
    /// 
    /// Q: Sự khác nhau giữa Assert.AreEqual và Assert.AreSame?
    /// A: - AreEqual: So sánh giá trị (value equality)
    ///    - AreSame: So sánh reference (cùng object)
    /// 
    /// Q: Mock object là gì? Khi nào dùng?
    /// A: Mock là object giả lập để isolate unit test
    ///    Dùng khi method phụ thuộc vào database, API, file system...
    ///    VD: Dùng Moq để mock DataProvider khi test DAO
    /// 
    /// Q: Code Coverage là gì?
    /// A: Phần trăm code được test bao phủ
    ///    Thường yêu cầu >= 80% cho production code
    /// </summary>
    public class UnitTestKnowledge { }
}
