using System;

namespace QuanLyQuanCafe.DTO
{
    /// <summary>
    /// Data Transfer Object cho bảng BillInfo
    /// Đại diện cho chi tiết hóa đơn (món trong hóa đơn)
    /// </summary>
    public class BillInfoDTO
    {
        #region Properties

        public int ID { get; set; }
        public int BillID { get; set; }
        public int FoodID { get; set; }
        public int Count { get; set; }

        // Extended properties (để hiển thị)
        public string FoodName { get; set; }
        public double Price { get; set; }

        #endregion

        #region Constructors

        public BillInfoDTO() { }

        public BillInfoDTO(int id, int billId, int foodId, int count)
        {
            ID = id;
            BillID = billId;
            FoodID = foodId;
            Count = count;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Tính tổng tiền của dòng này
        /// </summary>
        public double TotalPrice => Price * Count;

        /// <summary>
        /// Format tổng tiền
        /// </summary>
        public string TotalPriceFormatted => string.Format("{0:N0} VNĐ", TotalPrice);

        public override string ToString()
        {
            return $"{FoodName} x {Count} = {TotalPriceFormatted}";
        }

        #endregion
    }
}
