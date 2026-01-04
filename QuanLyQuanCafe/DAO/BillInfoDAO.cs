using System;
using System.Collections.Generic;
using System.Data;
using QuanLyQuanCafe.DTO;

namespace QuanLyQuanCafe.DAO
{
    /// <summary>
    /// Data Access Object cho bảng BillInfo
    /// </summary>
    public class BillInfoDAO
    {
        #region Singleton Implementation

        private static readonly BillInfoDAO _instance = new BillInfoDAO();
        public static BillInfoDAO Instance => _instance;
        private BillInfoDAO() { }

        #endregion

        #region Methods

        /// <summary>
        /// Lấy danh sách chi tiết hóa đơn
        /// </summary>
        public List<BillInfoDTO> GetByBillId(int billId)
        {
            List<BillInfoDTO> list = new List<BillInfoDTO>();

            string query = @"SELECT bi.*, f.name as FoodName, f.price as Price 
                            FROM BillInfo bi 
                            JOIN Food f ON bi.idFood = f.id 
                            WHERE bi.idBill = @billId";
            DataTable data = DataProvider.Instance.ExecuteQuery(query, new object[] { billId });

            foreach (DataRow row in data.Rows)
            {
                BillInfoDTO info = new BillInfoDTO
                {
                    ID = Convert.ToInt32(row["id"]),
                    BillID = Convert.ToInt32(row["idBill"]),
                    FoodID = Convert.ToInt32(row["idFood"]),
                    Count = Convert.ToInt32(row["count"]),
                    FoodName = row["FoodName"].ToString(),
                    Price = Convert.ToDouble(row["Price"])
                };
                list.Add(info);
            }

            return list;
        }

        /// <summary>
        /// Lấy danh sách món theo bàn (hóa đơn chưa thanh toán)
        /// </summary>
        public DataTable GetListBillInfoByTableId(int tableId)
        {
            string query = @"SELECT f.name as [Tên món], bi.count as [Số lượng], 
                            f.price as [Đơn giá], (f.price * bi.count) as [Thành tiền]
                            FROM BillInfo bi
                            JOIN Bill b ON bi.idBill = b.id
                            JOIN Food f ON bi.idFood = f.id
                            WHERE b.idTable = @tableId AND b.status = 0";
            return DataProvider.Instance.ExecuteQuery(query, new object[] { tableId });
        }

        /// <summary>
        /// Thêm món vào hóa đơn
        /// </summary>
        public bool Insert(int billId, int foodId, int count)
        {
            string query = "INSERT INTO BillInfo (idBill, idFood, count) VALUES ( @billId , @foodId , @count )";
            int result = DataProvider.Instance.ExecuteNonQuery(query, new object[] { billId, foodId, count });
            return result > 0;
        }

        /// <summary>
        /// Cập nhật số lượng món trong hóa đơn
        /// </summary>
        public bool Update(int id, int count)
        {
            string query = "UPDATE BillInfo SET count = @count WHERE id = @id";
            int result = DataProvider.Instance.ExecuteNonQuery(query, new object[] { count, id });
            return result > 0;
        }

        /// <summary>
        /// Xóa món khỏi hóa đơn
        /// </summary>
        public bool Delete(int id)
        {
            string query = "DELETE FROM BillInfo WHERE id = @id";
            int result = DataProvider.Instance.ExecuteNonQuery(query, new object[] { id });
            return result > 0;
        }

        /// <summary>
        /// Kiểm tra món đã có trong hóa đơn chưa
        /// </summary>
        public BillInfoDTO GetExisting(int billId, int foodId)
        {
            string query = "SELECT * FROM BillInfo WHERE idBill = @billId AND idFood = @foodId";
            DataTable data = DataProvider.Instance.ExecuteQuery(query, new object[] { billId, foodId });

            if (data.Rows.Count > 0)
            {
                DataRow row = data.Rows[0];
                return new BillInfoDTO
                {
                    ID = Convert.ToInt32(row["id"]),
                    BillID = Convert.ToInt32(row["idBill"]),
                    FoodID = Convert.ToInt32(row["idFood"]),
                    Count = Convert.ToInt32(row["count"])
                };
            }

            return null;
        }

        /// <summary>
        /// Thêm hoặc cập nhật món trong hóa đơn
        /// </summary>
        public bool InsertOrUpdate(int billId, int foodId, int count)
        {
            var existing = GetExisting(billId, foodId);
            if (existing != null)
            {
                // Cập nhật số lượng
                return Update(existing.ID, existing.Count + count);
            }
            else
            {
                // Thêm mới
                return Insert(billId, foodId, count);
            }
        }

        #endregion
    }
}
