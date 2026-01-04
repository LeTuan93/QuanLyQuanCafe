using System;
using System.Collections.Generic;
using System.Data;
using QuanLyQuanCafe.DTO;

namespace QuanLyQuanCafe.DAO
{
    /// <summary>
    /// Data Access Object cho bảng Bill
    /// </summary>
    public class BillDAO
    {
        #region Singleton Implementation

        private static readonly BillDAO _instance = new BillDAO();
        public static BillDAO Instance => _instance;
        private BillDAO() { }

        #endregion

        #region Methods

        /// <summary>
        /// Lấy hóa đơn chưa thanh toán theo bàn
        /// </summary>
        public BillDTO GetUnpaidBillByTableId(int tableId)
        {
            string query = "SELECT * FROM Bill WHERE idTable = @tableId AND status = 0";
            DataTable data = DataProvider.Instance.ExecuteQuery(query, new object[] { tableId });

            if (data.Rows.Count > 0)
            {
                DataRow row = data.Rows[0];
                return new BillDTO
                {
                    ID = Convert.ToInt32(row["id"]),
                    DateCheckIn = Convert.ToDateTime(row["DateCheckIn"]),
                    DateCheckOut = row["DateCheckOut"] != DBNull.Value ? Convert.ToDateTime(row["DateCheckOut"]) : (DateTime?)null,
                    TableID = Convert.ToInt32(row["idTable"]),
                    Status = Convert.ToInt32(row["status"])
                };
            }

            return null;
        }

        /// <summary>
        /// Tạo hóa đơn mới cho bàn
        /// </summary>
        public int InsertAndGetId(int tableId)
        {
            string query = "INSERT INTO Bill (idTable) VALUES ( @tableId ); SELECT SCOPE_IDENTITY();";
            object result = DataProvider.Instance.ExecuteScalar(query, new object[] { tableId });
            return result != null ? Convert.ToInt32(result) : -1;
        }

        /// <summary>
        /// Thanh toán hóa đơn
        /// </summary>
        public bool CheckOut(int billId, double discount = 0)
        {
            string query = "UPDATE Bill SET DateCheckOut = GETDATE(), status = 1, discount = @discount WHERE id = @billId";
            int result = DataProvider.Instance.ExecuteNonQuery(query, new object[] { discount, billId });
            return result > 0;
        }

        /// <summary>
        /// Lấy danh sách hóa đơn theo khoảng thời gian
        /// </summary>
        public List<BillDTO> GetByDateRange(DateTime fromDate, DateTime toDate)
        {
            List<BillDTO> list = new List<BillDTO>();

            string query = "SELECT * FROM Bill WHERE DateCheckIn >= @fromDate AND DateCheckIn <= @toDate";
            DataTable data = DataProvider.Instance.ExecuteQuery(query, new object[] { fromDate, toDate });

            foreach (DataRow row in data.Rows)
            {
                BillDTO bill = new BillDTO
                {
                    ID = Convert.ToInt32(row["id"]),
                    DateCheckIn = Convert.ToDateTime(row["DateCheckIn"]),
                    DateCheckOut = row["DateCheckOut"] != DBNull.Value ? Convert.ToDateTime(row["DateCheckOut"]) : (DateTime?)null,
                    TableID = Convert.ToInt32(row["idTable"]),
                    Status = Convert.ToInt32(row["status"])
                };
                list.Add(bill);
            }

            return list;
        }

        /// <summary>
        /// Tính doanh thu theo khoảng thời gian
        /// </summary>
        public double GetRevenue(DateTime fromDate, DateTime toDate)
        {
            string query = @"SELECT SUM(f.price * bi.count) as Revenue
                            FROM Bill b
                            JOIN BillInfo bi ON b.id = bi.idBill
                            JOIN Food f ON bi.idFood = f.id
                            WHERE b.status = 1 AND b.DateCheckOut >= @fromDate AND b.DateCheckOut <= @toDate";
            
            object result = DataProvider.Instance.ExecuteScalar(query, new object[] { fromDate, toDate });
            return result != DBNull.Value && result != null ? Convert.ToDouble(result) : 0;
        }

        #endregion
    }
}
