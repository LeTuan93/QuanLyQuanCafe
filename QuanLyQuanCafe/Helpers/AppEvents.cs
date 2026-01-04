using System;

namespace QuanLyQuanCafe.Helpers
{
    /// <summary>
    /// Quản lý Events toàn cục để đồng bộ dữ liệu giữa các Form
    /// Sử dụng Observer Pattern
    /// </summary>
    public static class AppEvents
    {
        #region Table Events

        /// <summary>
        /// Event khi danh sách bàn thay đổi (thêm, xóa, sửa)
        /// </summary>
        public static event EventHandler TableListChanged;

        /// <summary>
        /// Event khi trạng thái bàn thay đổi
        /// </summary>
        public static event EventHandler<int> TableStatusChanged;

        public static void OnTableListChanged()
        {
            TableListChanged?.Invoke(null, EventArgs.Empty);
        }

        public static void OnTableStatusChanged(int tableId)
        {
            TableStatusChanged?.Invoke(null, tableId);
        }

        #endregion

        #region Food Events

        /// <summary>
        /// Event khi danh sách món thay đổi
        /// </summary>
        public static event EventHandler FoodListChanged;

        /// <summary>
        /// Event khi danh mục thay đổi
        /// </summary>
        public static event EventHandler CategoryListChanged;

        public static void OnFoodListChanged()
        {
            FoodListChanged?.Invoke(null, EventArgs.Empty);
        }

        public static void OnCategoryListChanged()
        {
            CategoryListChanged?.Invoke(null, EventArgs.Empty);
        }

        #endregion

        #region Bill Events

        /// <summary>
        /// Event khi hóa đơn thay đổi (thêm món, thanh toán...)
        /// </summary>
        public static event EventHandler<int> BillChanged;

        /// <summary>
        /// Event khi thanh toán thành công
        /// </summary>
        public static event EventHandler<int> CheckoutCompleted;

        public static void OnBillChanged(int tableId)
        {
            BillChanged?.Invoke(null, tableId);
        }

        public static void OnCheckoutCompleted(int tableId)
        {
            CheckoutCompleted?.Invoke(null, tableId);
        }

        #endregion

        #region Account Events

        /// <summary>
        /// Event khi danh sách tài khoản thay đổi
        /// </summary>
        public static event EventHandler AccountListChanged;

        /// <summary>
        /// Event khi thông tin tài khoản hiện tại thay đổi
        /// </summary>
        public static event EventHandler CurrentAccountChanged;

        public static void OnAccountListChanged()
        {
            AccountListChanged?.Invoke(null, EventArgs.Empty);
        }

        public static void OnCurrentAccountChanged()
        {
            CurrentAccountChanged?.Invoke(null, EventArgs.Empty);
        }

        /// <summary>
        /// Event khi thông tin tài khoản được cập nhật
        /// </summary>
        public static event EventHandler AccountUpdated;

        public static void OnAccountUpdated()
        {
            AccountUpdated?.Invoke(null, EventArgs.Empty);
        }

        #endregion
    }
}
