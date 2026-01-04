using System;

namespace QuanLyQuanCafe.DTO
{
    /// <summary>
    /// Data Transfer Object cho bảng TableFood
    /// Đại diện cho một bàn trong quán cafe
    /// </summary>
    public class TableDTO
    {
        #region Properties

        public int ID { get; set; }
        public string Name { get; set; }
        public string Status { get; set; }

        #endregion

        #region Constructors

        public TableDTO() { }

        public TableDTO(int id, string name, string status)
        {
            ID = id;
            Name = name;
            Status = status;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Kiểm tra bàn có đang trống không
        /// Hỗ trợ cả Unicode và ASCII
        /// </summary>
        public bool IsEmpty => Status == "Trống" || Status == "Trong";

        public override string ToString()
        {
            return $"{Name} - {Status}";
        }

        #endregion
    }
}
