using System;
using System.Collections.Generic;
using System.Data;
using QuanLyQuanCafe.DTO;

namespace QuanLyQuanCafe.DAO
{
    /// <summary>
    /// Data Access Object cho bảng FoodCategory
    /// </summary>
    public class FoodCategoryDAO
    {
        #region Singleton Implementation

        private static readonly FoodCategoryDAO _instance = new FoodCategoryDAO();
        public static FoodCategoryDAO Instance => _instance;
        private FoodCategoryDAO() { }

        #endregion

        #region Methods

        /// <summary>
        /// Lấy danh sách tất cả danh mục
        /// </summary>
        public List<FoodCategoryDTO> GetAll()
        {
            List<FoodCategoryDTO> list = new List<FoodCategoryDTO>();

            string query = "SELECT * FROM FoodCategory";
            DataTable data = DataProvider.Instance.ExecuteQuery(query);

            foreach (DataRow row in data.Rows)
            {
                FoodCategoryDTO category = new FoodCategoryDTO
                {
                    ID = Convert.ToInt32(row["id"]),
                    Name = row["name"].ToString()
                };
                list.Add(category);
            }

            return list;
        }

        /// <summary>
        /// Lấy danh mục theo ID
        /// </summary>
        public FoodCategoryDTO GetById(int id)
        {
            string query = "SELECT * FROM FoodCategory WHERE id = @id";
            DataTable data = DataProvider.Instance.ExecuteQuery(query, new object[] { id });

            if (data.Rows.Count > 0)
            {
                DataRow row = data.Rows[0];
                return new FoodCategoryDTO
                {
                    ID = Convert.ToInt32(row["id"]),
                    Name = row["name"].ToString()
                };
            }

            return null;
        }

        /// <summary>
        /// Thêm danh mục mới
        /// </summary>
        public bool Insert(string name)
        {
            string query = "INSERT INTO FoodCategory (name) VALUES ( @name )";
            int result = DataProvider.Instance.ExecuteNonQuery(query, new object[] { name });
            return result > 0;
        }

        /// <summary>
        /// Cập nhật danh mục
        /// </summary>
        public bool Update(int id, string name)
        {
            string query = "UPDATE FoodCategory SET name = @name WHERE id = @id";
            int result = DataProvider.Instance.ExecuteNonQuery(query, new object[] { name, id });
            return result > 0;
        }

        /// <summary>
        /// Xóa danh mục
        /// </summary>
        public bool Delete(int id)
        {
            string query = "DELETE FROM FoodCategory WHERE id = @id";
            int result = DataProvider.Instance.ExecuteNonQuery(query, new object[] { id });
            return result > 0;
        }

        #endregion
    }
}
