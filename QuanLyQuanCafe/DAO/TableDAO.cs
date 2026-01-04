using System;
using System.Collections.Generic;
using System.Data;
using QuanLyQuanCafe.DTO;

namespace QuanLyQuanCafe.DAO
{
    /// <summary>
    /// Data Access Object cho bảng TableFood
    /// Thực hiện các thao tác CRUD với bảng trong database
    /// </summary>
    public class TableDAO
    {
        #region Singleton Implementation

        private static readonly TableDAO _instance = new TableDAO();
        public static TableDAO Instance => _instance;
        private TableDAO() { }

        #endregion

        #region Methods

        /// <summary>
        /// Lấy danh sách tất cả bàn
        /// </summary>
        public List<TableDTO> GetAll()
        {
            List<TableDTO> list = new List<TableDTO>();

            string query = "SELECT * FROM TableFood";
            DataTable data = DataProvider.Instance.ExecuteQuery(query);

            foreach (DataRow row in data.Rows)
            {
                TableDTO table = new TableDTO
                {
                    ID = Convert.ToInt32(row["id"]),
                    Name = row["name"].ToString(),
                    Status = row["status"].ToString()
                };
                list.Add(table);
            }

            return list;
        }

        /// <summary>
        /// Lấy bàn theo ID
        /// </summary>
        public TableDTO GetById(int id)
        {
            string query = "SELECT * FROM TableFood WHERE id = @id";
            DataTable data = DataProvider.Instance.ExecuteQuery(query, new object[] { id });

            if (data.Rows.Count > 0)
            {
                DataRow row = data.Rows[0];
                return new TableDTO
                {
                    ID = Convert.ToInt32(row["id"]),
                    Name = row["name"].ToString(),
                    Status = row["status"].ToString()
                };
            }

            return null;
        }

        /// <summary>
        /// Thêm bàn mới
        /// </summary>
        public bool Insert(string name)
        {
            string query = "INSERT INTO TableFood (name) VALUES ( @name )";
            int result = DataProvider.Instance.ExecuteNonQuery(query, new object[] { name });
            return result > 0;
        }

        /// <summary>
        /// Cập nhật tên bàn
        /// </summary>
        public bool Update(int id, string name)
        {
            string query = "UPDATE TableFood SET name = @name WHERE id = @id";
            int result = DataProvider.Instance.ExecuteNonQuery(query, new object[] { name, id });
            return result > 0;
        }

        /// <summary>
        /// Cập nhật trạng thái bàn
        /// </summary>
        public bool UpdateStatus(int id, string status)
        {
            string query = "UPDATE TableFood SET status = @status WHERE id = @id";
            int result = DataProvider.Instance.ExecuteNonQuery(query, new object[] { status, id });
            return result > 0;
        }

        /// <summary>
        /// Xóa bàn
        /// </summary>
        public bool Delete(int id)
        {
            string query = "DELETE FROM TableFood WHERE id = @id";
            int result = DataProvider.Instance.ExecuteNonQuery(query, new object[] { id });
            return result > 0;
        }

        /// <summary>
        /// Đếm số bàn
        /// </summary>
        public int Count()
        {
            string query = "SELECT COUNT(*) FROM TableFood";
            object result = DataProvider.Instance.ExecuteScalar(query);
            return Convert.ToInt32(result);
        }

        #endregion
    }
}
