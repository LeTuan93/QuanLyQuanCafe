using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Text.RegularExpressions;

namespace QuanLyQuanCafe.DAO
{
    /// <summary>
    /// DataProvider - Singleton Pattern
    /// Quản lý kết nối và thực thi truy vấn đến SQL Server
    /// 
    /// SINGLETON PATTERN:
    /// - Đảm bảo chỉ có một instance duy nhất trong toàn bộ ứng dụng
    /// - Cung cấp global access point thông qua property Instance
    /// - Thread-safe với cách implement sử dụng static readonly
    /// </summary>
    public class DataProvider
    {
        #region Singleton Implementation

        // Cách 1: Eager initialization (Thread-safe)
        private static readonly DataProvider _instance = new DataProvider();

        /// <summary>
        /// Trả về instance duy nhất của DataProvider
        /// </summary>
        public static DataProvider Instance => _instance;

        // Private constructor - ngăn tạo instance từ bên ngoài
        private DataProvider() { }

        #endregion

        #region Connection String

        // Đọc connection string từ App.config
        private string connectionString = ConfigurationManager.ConnectionStrings["QuanLyQuanCafe"]?.ConnectionString
            ?? @"Server=(localdb)\MSSQLLocalDB;Database=QuanLyQuanCafe;User Id=sa;Password=123456;TrustServerCertificate=True";

        /// <summary>
        /// Cho phép thay đổi connection string khi runtime
        /// </summary>
        public void SetConnectionString(string connStr)
        {
            connectionString = connStr;
        }

        #endregion

        #region Execute Methods

        /// <summary>
        /// Thực thi query SELECT và trả về DataTable
        /// </summary>
        /// <param name="query">Câu SQL query hoặc tên Stored Procedure</param>
        /// <param name="parameters">Danh sách parameters (nếu có)</param>
        /// <returns>DataTable chứa kết quả</returns>
        public DataTable ExecuteQuery(string query, object[] parameters = null)
        {
            DataTable data = new DataTable();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    // Thêm parameters nếu có
                    if (parameters != null)
                    {
                        // Sử dụng Regex để tìm tất cả @parameterName trong query
                        var matches = Regex.Matches(query, @"@\w+");
                        int i = 0;
                        foreach (Match match in matches)
                        {
                            if (i < parameters.Length)
                            {
                                // Chỉ add nếu chưa tồn tại (tránh duplicate khi cùng param xuất hiện nhiều lần)
                                if (!command.Parameters.Contains(match.Value))
                                {
                                    command.Parameters.AddWithValue(match.Value, parameters[i] ?? DBNull.Value);
                                    i++;
                                }
                            }
                        }
                    }

                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        adapter.Fill(data);
                    }
                }
            }

            return data;
        }

        /// <summary>
        /// Thực thi query INSERT, UPDATE, DELETE
        /// </summary>
        /// <param name="query">Câu SQL query hoặc tên Stored Procedure</param>
        /// <param name="parameters">Danh sách parameters (nếu có)</param>
        /// <returns>Số dòng bị ảnh hưởng</returns>
        public int ExecuteNonQuery(string query, object[] parameters = null)
        {
            int data = 0;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    if (parameters != null)
                    {
                        // Sử dụng Regex để tìm tất cả @parameterName trong query
                        var matches = Regex.Matches(query, @"@\w+");
                        int i = 0;
                        foreach (Match match in matches)
                        {
                            if (i < parameters.Length)
                            {
                                if (!command.Parameters.Contains(match.Value))
                                {
                                    command.Parameters.AddWithValue(match.Value, parameters[i] ?? DBNull.Value);
                                    i++;
                                }
                            }
                        }
                    }

                    data = command.ExecuteNonQuery();
                }
            }

            return data;
        }

        /// <summary>
        /// Thực thi query và trả về giá trị đơn (ví dụ: COUNT, MAX, ...)
        /// </summary>
        /// <param name="query">Câu SQL query</param>
        /// <param name="parameters">Danh sách parameters (nếu có)</param>
        /// <returns>Giá trị đầu tiên của kết quả</returns>
        public object ExecuteScalar(string query, object[] parameters = null)
        {
            object data = null;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    if (parameters != null)
                    {
                        // Sử dụng Regex để tìm tất cả @parameterName trong query
                        var matches = Regex.Matches(query, @"@\w+");
                        int i = 0;
                        foreach (Match match in matches)
                        {
                            if (i < parameters.Length)
                            {
                                if (!command.Parameters.Contains(match.Value))
                                {
                                    command.Parameters.AddWithValue(match.Value, parameters[i] ?? DBNull.Value);
                                    i++;
                                }
                            }
                        }
                    }

                    data = command.ExecuteScalar();
                }
            }

            return data;
        }

        /// <summary>
        /// Thực thi Stored Procedure và trả về DataTable
        /// </summary>
        /// <param name="spName">Tên Stored Procedure</param>
        /// <param name="parameters">Danh sách SqlParameter</param>
        /// <returns>DataTable chứa kết quả</returns>
        public DataTable ExecuteStoredProcedure(string spName, SqlParameter[] parameters = null)
        {
            DataTable data = new DataTable();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(spName, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    if (parameters != null)
                    {
                        command.Parameters.AddRange(parameters);
                    }

                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        adapter.Fill(data);
                    }
                }
            }

            return data;
        }

        #endregion

        #region Helper Methods

        /// <summary>
        /// Kiểm tra kết nối đến database
        /// </summary>
        /// <returns>True nếu kết nối thành công</returns>
        public bool TestConnection()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Tạo SqlParameter để sử dụng với Stored Procedure
        /// </summary>
        public SqlParameter CreateParameter(string name, object value)
        {
            return new SqlParameter(name, value ?? DBNull.Value);
        }

        #endregion
    }
}
