using System;
using System.Collections.Generic;
using System.Data;
using QuanLyQuanCafe.DTO;

namespace QuanLyQuanCafe.DAO
{
    /// <summary>
    /// Data Access Object cho bảng Food
    /// </summary>
    public class FoodDAO
    {
        #region Singleton Implementation

        private static readonly FoodDAO _instance = new FoodDAO();
        public static FoodDAO Instance => _instance;
        private FoodDAO() { }

        #endregion

        #region Methods

        /// <summary>
        /// Lấy danh sách tất cả món
        /// </summary>
        public List<FoodDTO> GetAll()
        {
            List<FoodDTO> list = new List<FoodDTO>();

            string query = "SELECT * FROM Food";
            DataTable data = DataProvider.Instance.ExecuteQuery(query);

            foreach (DataRow row in data.Rows)
            {
                FoodDTO food = new FoodDTO
                {
                    ID = Convert.ToInt32(row["id"]),
                    Name = row["name"].ToString(),
                    CategoryID = Convert.ToInt32(row["idCategory"]),
                    Price = Convert.ToDouble(row["price"])
                };
                list.Add(food);
            }

            return list;
        }

        /// <summary>
        /// Lấy danh sách món theo danh mục
        /// </summary>
        public List<FoodDTO> GetByCategory(int categoryId)
        {
            List<FoodDTO> list = new List<FoodDTO>();

            string query = "SELECT * FROM Food WHERE idCategory = @categoryId";
            DataTable data = DataProvider.Instance.ExecuteQuery(query, new object[] { categoryId });

            foreach (DataRow row in data.Rows)
            {
                FoodDTO food = new FoodDTO
                {
                    ID = Convert.ToInt32(row["id"]),
                    Name = row["name"].ToString(),
                    CategoryID = Convert.ToInt32(row["idCategory"]),
                    Price = Convert.ToDouble(row["price"])
                };
                list.Add(food);
            }

            return list;
        }

        /// <summary>
        /// Lấy món theo ID
        /// </summary>
        public FoodDTO GetById(int id)
        {
            string query = "SELECT * FROM Food WHERE id = @id";
            DataTable data = DataProvider.Instance.ExecuteQuery(query, new object[] { id });

            if (data.Rows.Count > 0)
            {
                DataRow row = data.Rows[0];
                return new FoodDTO
                {
                    ID = Convert.ToInt32(row["id"]),
                    Name = row["name"].ToString(),
                    CategoryID = Convert.ToInt32(row["idCategory"]),
                    Price = Convert.ToDouble(row["price"])
                };
            }

            return null;
        }

        /// <summary>
        /// Tìm kiếm món theo tên
        /// </summary>
        public List<FoodDTO> Search(string name)
        {
            List<FoodDTO> list = new List<FoodDTO>();

            string query = "SELECT * FROM Food WHERE name LIKE @name";
            DataTable data = DataProvider.Instance.ExecuteQuery(query, new object[] { "%" + name + "%" });

            foreach (DataRow row in data.Rows)
            {
                FoodDTO food = new FoodDTO
                {
                    ID = Convert.ToInt32(row["id"]),
                    Name = row["name"].ToString(),
                    CategoryID = Convert.ToInt32(row["idCategory"]),
                    Price = Convert.ToDouble(row["price"])
                };
                list.Add(food);
            }

            return list;
        }

        /// <summary>
        /// Thêm món mới
        /// </summary>
        public bool Insert(string name, int categoryId, double price)
        {
            string query = "INSERT INTO Food (name, idCategory, price) VALUES ( @name , @categoryId , @price )";
            int result = DataProvider.Instance.ExecuteNonQuery(query, new object[] { name, categoryId, price });
            return result > 0;
        }

        /// <summary>
        /// Cập nhật món
        /// </summary>
        public bool Update(int id, string name, int categoryId, double price)
        {
            string query = "UPDATE Food SET name = @name , idCategory = @categoryId , price = @price WHERE id = @id";
            int result = DataProvider.Instance.ExecuteNonQuery(query, new object[] { name, categoryId, price, id });
            return result > 0;
        }

        /// <summary>
        /// Xóa món
        /// </summary>
        public bool Delete(int id)
        {
            string query = "DELETE FROM Food WHERE id = @id";
            int result = DataProvider.Instance.ExecuteNonQuery(query, new object[] { id });
            return result > 0;
        }

        #endregion
    }
}
