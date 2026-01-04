using System;
using System.Collections.Generic;
using System.Data;
using QuanLyQuanCafe.DTO;

namespace QuanLyQuanCafe.DAO
{
    /// <summary>
    /// Data Access Object cho bảng Account
    /// Thực hiện các thao tác CRUD và xác thực
    /// </summary>
    public class AccountDAO
    {
        #region Singleton Implementation

        private static readonly AccountDAO _instance = new AccountDAO();
        public static AccountDAO Instance => _instance;
        private AccountDAO() { }

        #endregion

        #region Methods

        /// <summary>
        /// Đăng nhập - kiểm tra username và password
        /// </summary>
        /// <param name="userName">Tên đăng nhập</param>
        /// <param name="password">Mật khẩu</param>
        /// <returns>AccountDTO nếu đúng, null nếu sai</returns>
        public AccountDTO Login(string userName, string password)
        {
            string query = "SELECT * FROM Account WHERE UserName = @userName AND Password = @password";
            DataTable data = DataProvider.Instance.ExecuteQuery(query, new object[] { userName, password });

            if (data.Rows.Count > 0)
            {
                DataRow row = data.Rows[0];
                return new AccountDTO
                {
                    UserName = row["UserName"].ToString(),
                    DisplayName = row["DisplayName"].ToString(),
                    Password = row["Password"].ToString(),
                    Type = Convert.ToInt32(row["Type"])
                };
            }

            return null;
        }

        /// <summary>
        /// Lấy danh sách tất cả tài khoản
        /// </summary>
        public List<AccountDTO> GetAll()
        {
            List<AccountDTO> list = new List<AccountDTO>();

            string query = "SELECT * FROM Account";
            DataTable data = DataProvider.Instance.ExecuteQuery(query);

            foreach (DataRow row in data.Rows)
            {
                AccountDTO account = new AccountDTO
                {
                    UserName = row["UserName"].ToString(),
                    DisplayName = row["DisplayName"].ToString(),
                    Password = row["Password"].ToString(),
                    Type = Convert.ToInt32(row["Type"])
                };
                list.Add(account);
            }

            return list;
        }

        /// <summary>
        /// Lấy tài khoản theo UserName
        /// </summary>
        public AccountDTO GetByUserName(string userName)
        {
            string query = "SELECT * FROM Account WHERE UserName = @userName";
            DataTable data = DataProvider.Instance.ExecuteQuery(query, new object[] { userName });

            if (data.Rows.Count > 0)
            {
                DataRow row = data.Rows[0];
                return new AccountDTO
                {
                    UserName = row["UserName"].ToString(),
                    DisplayName = row["DisplayName"].ToString(),
                    Password = row["Password"].ToString(),
                    Type = Convert.ToInt32(row["Type"])
                };
            }

            return null;
        }

        /// <summary>
        /// Thêm tài khoản mới
        /// </summary>
        public bool Insert(string userName, string displayName, string password, int type)
        {
            string query = "INSERT INTO Account (UserName, DisplayName, Password, Type) VALUES ( @userName , @displayName , @password , @type )";
            int result = DataProvider.Instance.ExecuteNonQuery(query, new object[] { userName, displayName, password, type });
            return result > 0;
        }

        /// <summary>
        /// Cập nhật thông tin tài khoản
        /// </summary>
        public bool Update(string userName, string displayName, string password, int type)
        {
            string query = "UPDATE Account SET DisplayName = @displayName , Password = @password , Type = @type WHERE UserName = @userName";
            int result = DataProvider.Instance.ExecuteNonQuery(query, new object[] { displayName, password, type, userName });
            return result > 0;
        }

        /// <summary>
        /// Cập nhật thông tin tài khoản (không đổi mật khẩu)
        /// </summary>
        public bool Update(string userName, string displayName, int type)
        {
            string query = "UPDATE Account SET DisplayName = @displayName, Type = @type WHERE UserName = @userName";
            int result = DataProvider.Instance.ExecuteNonQuery(query, new object[] { displayName, type, userName });
            return result > 0;
        }

        /// <summary>
        /// Cập nhật mật khẩu
        /// </summary>
        public bool UpdatePassword(string userName, string newPassword)
        {
            string query = "UPDATE Account SET Password = @password WHERE UserName = @userName";
            int result = DataProvider.Instance.ExecuteNonQuery(query, new object[] { newPassword, userName });
            return result > 0;
        }

        /// <summary>
        /// Xóa tài khoản
        /// </summary>
        public bool Delete(string userName)
        {
            string query = "DELETE FROM Account WHERE UserName = @userName";
            int result = DataProvider.Instance.ExecuteNonQuery(query, new object[] { userName });
            return result > 0;
        }

        /// <summary>
        /// Kiểm tra tài khoản tồn tại
        /// </summary>
        public bool IsExist(string userName)
        {
            return GetByUserName(userName) != null;
        }

        #endregion
    }
}
