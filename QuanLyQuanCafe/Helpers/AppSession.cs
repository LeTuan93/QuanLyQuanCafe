using System;
using QuanLyQuanCafe.DTO;

namespace QuanLyQuanCafe.Helpers
{
    /// <summary>
    /// Quản lý Session/State toàn cục của ứng dụng
    /// </summary>
    public static class AppSession
    {
        #region Current User

        private static AccountDTO _currentAccount;

        /// <summary>
        /// Tài khoản đang đăng nhập
        /// </summary>
        public static AccountDTO CurrentAccount
        {
            get => _currentAccount;
            set
            {
                _currentAccount = value;
                AppEvents.OnCurrentAccountChanged();
            }
        }

        /// <summary>
        /// Kiểm tra đã đăng nhập chưa
        /// </summary>
        public static bool IsLoggedIn => _currentAccount != null;

        /// <summary>
        /// Kiểm tra có phải Admin không
        /// </summary>
        public static bool IsAdmin => _currentAccount != null && _currentAccount.IsAdmin;

        /// <summary>
        /// Đăng xuất
        /// </summary>
        public static void Logout()
        {
            _currentAccount = null;
            SelectedTableId = -1;
        }

        #endregion

        #region Selected Table

        /// <summary>
        /// ID bàn đang chọn
        /// </summary>
        public static int SelectedTableId { get; set; } = -1;

        /// <summary>
        /// Tên bàn đang chọn
        /// </summary>
        public static string SelectedTableName { get; set; } = "";

        #endregion
    }
}
