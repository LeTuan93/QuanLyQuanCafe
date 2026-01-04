using System;

namespace QuanLyQuanCafe.DTO
{
    /// <summary>
    /// Data Transfer Object cho bảng Food
    /// Đại diện cho món ăn/đồ uống
    /// </summary>
    public class FoodDTO
    {
        #region Properties

        public int ID { get; set; }
        public string Name { get; set; }
        public int CategoryID { get; set; }
        public double Price { get; set; }

        #endregion

        #region Constructors

        public FoodDTO() { }

        public FoodDTO(int id, string name, int categoryId, double price)
        {
            ID = id;
            Name = name;
            CategoryID = categoryId;
            Price = price;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Format giá tiền theo định dạng VND
        /// </summary>
        public string PriceFormatted => string.Format("{0:N0} VNĐ", Price);

        public override string ToString()
        {
            return $"{Name} - {PriceFormatted}";
        }

        #endregion
    }
}
