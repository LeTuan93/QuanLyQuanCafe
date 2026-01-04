using System;

namespace QuanLyQuanCafe.DTO
{
    /// <summary>
    /// Data Transfer Object cho bảng FoodCategory
    /// Đại diện cho danh mục món ăn/đồ uống
    /// </summary>
    public class FoodCategoryDTO
    {
        #region Properties

        public int ID { get; set; }
        public string Name { get; set; }

        #endregion

        #region Constructors

        public FoodCategoryDTO() { }

        public FoodCategoryDTO(int id, string name)
        {
            ID = id;
            Name = name;
        }

        #endregion

        #region Methods

        public override string ToString()
        {
            return Name;
        }

        #endregion
    }
}
