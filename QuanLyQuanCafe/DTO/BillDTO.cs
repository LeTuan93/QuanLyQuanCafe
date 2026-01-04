using System;

namespace QuanLyQuanCafe.DTO
{
    /// <summary>
    /// Data Transfer Object cho bảng Bill
    /// Đại diện cho hóa đơn
    /// </summary>
    public class BillDTO
    {
        #region Enums

        public enum BillStatus
        {
            Unpaid = 0,
            Paid = 1
        }

        #endregion

        #region Properties

        public int ID { get; set; }
        public DateTime DateCheckIn { get; set; }
        public DateTime? DateCheckOut { get; set; }
        public int TableID { get; set; }
        public int Status { get; set; }
        public double Discount { get; set; }

        #endregion

        #region Constructors

        public BillDTO() 
        {
            DateCheckIn = DateTime.Now;
        }

        public BillDTO(int id, DateTime dateCheckIn, DateTime? dateCheckOut, int tableId, int status)
        {
            ID = id;
            DateCheckIn = dateCheckIn;
            DateCheckOut = dateCheckOut;
            TableID = tableId;
            Status = status;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Kiểm tra hóa đơn đã thanh toán chưa
        /// </summary>
        public bool IsPaid => Status == (int)BillStatus.Paid;

        /// <summary>
        /// Lấy tên trạng thái
        /// </summary>
        public string StatusName => Status == (int)BillStatus.Paid ? "Đã thanh toán" : "Chưa thanh toán";

        public override string ToString()
        {
            return $"Hóa đơn #{ID} - {StatusName}";
        }

        #endregion
    }
}
