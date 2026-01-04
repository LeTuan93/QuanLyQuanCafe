using System;

namespace QuanLyQuanCafe.DTO
{
    /// <summary>
    /// Data Transfer Object cho bảng Account
    /// Đại diện cho tài khoản người dùng
    /// </summary>
    public class AccountDTO
    {
        #region Enums

        public enum AccountType
        {
            Staff = 0,
            Admin = 1
        }

        #endregion

        #region Properties

        public string UserName { get; set; }
        public string DisplayName { get; set; }
        public string Password { get; set; }
        public int Type { get; set; }

        #endregion

        #region Constructors

        public AccountDTO() { }

        public AccountDTO(string userName, string displayName, string password, int type)
        {
            UserName = userName;
            DisplayName = displayName;
            Password = password;
            Type = type;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Kiểm tra tài khoản có phải Admin không
        /// </summary>
        public bool IsAdmin => Type == (int)AccountType.Admin;

        /// <summary>
        /// Lấy tên loại tài khoản
        /// </summary>
        public string TypeName => Type == (int)AccountType.Admin ? "Quản trị viên" : "Nhân viên";

        public override string ToString()
        {
            return $"{DisplayName} ({TypeName})";
        }

        #endregion
    }
}
