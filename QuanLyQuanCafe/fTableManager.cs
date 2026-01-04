using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using QuanLyQuanCafe.DAO;
using QuanLyQuanCafe.DTO;
using QuanLyQuanCafe.UserControls;
using QuanLyQuanCafe.Helpers;

namespace QuanLyQuanCafe
{
    public partial class fTableManager : Form
    {
        #region Fields

        private int _selectedTableId = -1;
        private string _selectedTableName = "";
        private double _totalPrice = 0;

        #endregion

        #region Constructor

        public fTableManager()
        {
            InitializeComponent();
            ApplyTheme();
            RegisterEvents();
        }

        #endregion

        #region Theme

        private void ApplyTheme()
        {
            // Form
            AppTheme.ApplyThemeToForm(this);
            this.Text = "Quan Ly Quan Cafe";

            // Menu
            AppTheme.ApplyMenuStrip(menuStrip1);

            // Panels
            panel1.BackColor = AppTheme.BackgroundLight;
            panel2.BackColor = AppTheme.CardBackground;
            panel3.BackColor = AppTheme.CardBackground;
            panel4.BackColor = AppTheme.CardBackground;
            panel5.BackColor = AppTheme.BackgroundLight;
            panel5.AutoScroll = true;

            // ComboBoxes
            AppTheme.ApplyComboBox(cbCategory);
            AppTheme.ApplyComboBox(cbFood);
            AppTheme.ApplyComboBox(cbSwitchTable);

            // Buttons
            AppTheme.ApplyPrimaryButton(btnAddFood);
            AppTheme.ApplySuccessButton(button2); // Thanh toán
            AppTheme.ApplySecondaryButton(btnSwitchTable);
            AppTheme.ApplySecondaryButton(btnDiscount);

            // ListView
            AppTheme.ApplyListView(listView1);
            SetupListViewColumns();

            // Labels
            UpdateTitle();
        }

        private void SetupListViewColumns()
        {
            listView1.Columns.Clear();
            listView1.Columns.Add("Tên món", 180);
            listView1.Columns.Add("Số lượng", 70);
            listView1.Columns.Add("Đơn giá", 100);
            listView1.Columns.Add("Thành tiền", 100);
        }

        private void UpdateTitle()
        {
            string userName = AppSession.CurrentAccount?.DisplayName ?? "Khách";
            string tableInfo = _selectedTableId > 0 ? $" - {_selectedTableName}" : "";
            this.Text = $"Quan Ly Quan Cafe - {userName}{tableInfo}";
        }

        #endregion

        #region Events Registration

        private void RegisterEvents()
        {
            // === FORM LIFECYCLE EVENTS ===
            this.Load += FTableManager_Load;           // Khi form load lần đầu
            this.Shown += FTableManager_Shown;         // Khi form hiển thị lần đầu
            this.Activated += FTableManager_Activated; // Khi form được focus
            this.FormClosing += FTableManager_FormClosing; // Trước khi đóng (có thể cancel)
            this.FormClosed += FTableManager_FormClosed;   // Sau khi đóng

            // Đăng ký app events để đồng bộ
            AppEvents.TableStatusChanged += OnTableStatusChanged;
            AppEvents.FoodListChanged += OnFoodListChanged;
            AppEvents.CategoryListChanged += OnCategoryListChanged;
            AppEvents.BillChanged += OnBillChanged;
        }

        private void FTableManager_FormClosed(object sender, FormClosedEventArgs e)
        {
            // === FormClosed: Hủy đăng ký events, cleanup resources ===
            AppEvents.TableStatusChanged -= OnTableStatusChanged;
            AppEvents.FoodListChanged -= OnFoodListChanged;
            AppEvents.CategoryListChanged -= OnCategoryListChanged;
            AppEvents.BillChanged -= OnBillChanged;
        }

        #endregion

        #region Form Lifecycle Events

        /// <summary>
        /// LOAD EVENT: Khởi tạo dữ liệu ban đầu
        /// - Load data từ database
        /// - Setup UI components
        /// </summary>
        private void FTableManager_Load(object sender, EventArgs e)
        {
            LoadTables();
            LoadCategories();
            UpdateAdminMenuVisibility();
            UpdateTitle();
        }

        /// <summary>
        /// SHOWN EVENT: Sau khi form hiển thị lần đầu
        /// - Focus vào control mặc định
        /// - Hiển thị welcome message nếu cần
        /// </summary>
        private void FTableManager_Shown(object sender, EventArgs e)
        {
            // Focus vào combobox category
            cbCategory.Focus();
        }

        /// <summary>
        /// ACTIVATED EVENT: Khi form được focus (từ form khác quay lại)
        /// - Refresh data để đồng bộ
        /// </summary>
        private void FTableManager_Activated(object sender, EventArgs e)
        {
            // Refresh data khi quay lại form (có thể đã thay đổi từ form khác)
            // Không gọi quá nhiều để tránh lag
        }

        /// <summary>
        /// FORMCLOSING EVENT: Trước khi đóng form
        /// - Kiểm tra có hóa đơn chưa thanh toán
        /// - Xác nhận thoát
        /// </summary>
        private void FTableManager_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Chỉ hỏi xác nhận khi user đóng form (không phải Application.Exit)
            if (e.CloseReason == CloseReason.UserClosing)
            {
                DialogResult result = MessageBox.Show(
                    "Bạn có chắc muốn thoát ứng dụng?",
                    "Xác nhận thoát",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.No)
                {
                    e.Cancel = true; // Hủy việc đóng form
                }
            }
        }

        #endregion

        #region Load Data Methods

        /// <summary>
        /// Load danh sách bàn từ database
        /// </summary>
        private void LoadTables()
        {
            panel5.Controls.Clear();

            List<TableDTO> tables = TableDAO.Instance.GetAll();

            int x = 10;
            int y = 10;
            int width = 100;
            int height = 100;
            int margin = 10;
            int columns = 5;
            int count = 0;

            foreach (TableDTO table in tables)
            {
                ucTableButton btn = new ucTableButton(table);
                btn.Size = new Size(width, height);
                btn.Location = new Point(x + (count % columns) * (width + margin),
                                        y + (count / columns) * (height + margin));
                btn.TableClick += UcTable_TableClick;

                panel5.Controls.Add(btn);
                count++;
            }
        }

        /// <summary>
        /// Load danh mục vào ComboBox
        /// </summary>
        private void LoadCategories()
        {
            List<FoodCategoryDTO> categories = FoodCategoryDAO.Instance.GetAll();

            cbCategory.DataSource = categories;
            cbCategory.DisplayMember = "Name";
            cbCategory.ValueMember = "ID";

            cbCategory.SelectedIndexChanged -= CbCategory_SelectedIndexChanged;
            cbCategory.SelectedIndexChanged += CbCategory_SelectedIndexChanged;

            if (categories.Count > 0)
            {
                LoadFoodsByCategory(categories[0].ID);
            }
        }

        /// <summary>
        /// Load món theo danh mục
        /// </summary>
        private void LoadFoodsByCategory(int categoryId)
        {
            List<FoodDTO> foods = FoodDAO.Instance.GetByCategory(categoryId);

            cbFood.DataSource = foods;
            cbFood.DisplayMember = "Name";
            cbFood.ValueMember = "ID";
        }

        /// <summary>
        /// Load danh sách bàn vào ComboBox chuyển bàn
        /// </summary>
        private void LoadSwitchTableComboBox()
        {
            List<TableDTO> tables = TableDAO.Instance.GetAll();
            // Lấy tất cả các bàn khác bàn hiện tại (bao gồm cả bàn có người để gộp)
            var otherTables = tables.Where(t => t.ID != _selectedTableId).ToList();

            cbSwitchTable.DataSource = otherTables;
            cbSwitchTable.DisplayMember = "Name";
            cbSwitchTable.ValueMember = "ID";
        }

        /// <summary>
        /// Load hóa đơn của bàn
        /// </summary>
        private void LoadBillByTable(int tableId)
        {
            DataTable data = BillInfoDAO.Instance.GetListBillInfoByTableId(tableId);

            listView1.Items.Clear();
            _totalPrice = 0;

            foreach (DataRow row in data.Rows)
            {
                ListViewItem item = new ListViewItem(row["Tên món"].ToString());
                item.SubItems.Add(row["Số lượng"].ToString());
                item.SubItems.Add(AppTheme.FormatCurrency(Convert.ToDouble(row["Đơn giá"])));
                item.SubItems.Add(AppTheme.FormatCurrency(Convert.ToDouble(row["Thành tiền"])));

                _totalPrice += Convert.ToDouble(row["Thành tiền"]);

                listView1.Items.Add(item);
            }

            // Cập nhật tổng tiền trên button thanh toán
            double discount = (double)nmDiscount.Value;
            double finalPrice = _totalPrice * (100 - discount) / 100;
            button2.Text = $"Thanh toán\n{AppTheme.FormatCurrency(finalPrice)}";
        }

        #endregion

        #region Table Events

        private void UcTable_TableClick(object sender, ucTableButton.TableClickEventArgs e)
        {
            _selectedTableId = e.Table.ID;
            _selectedTableName = e.Table.Name;
            AppSession.SelectedTableId = _selectedTableId;
            AppSession.SelectedTableName = _selectedTableName;

            UpdateTitle();
            LoadBillByTable(_selectedTableId);
            LoadSwitchTableComboBox();

            // Highlight bàn đã chọn
            foreach (Control ctrl in panel5.Controls)
            {
                if (ctrl is ucTableButton tableBtn)
                {
                    // Có thể thêm visual feedback cho bàn được chọn
                }
            }
        }

        #endregion

        #region Button Events

        /// <summary>
        /// Thêm món vào hóa đơn
        /// </summary>
        private void button1_Click(object sender, EventArgs e)
        {
            if (_selectedTableId <= 0)
            {
                AppTheme.ShowError("Vui lòng chọn bàn trước!", "Thông báo");
                return;
            }

            if (cbFood.SelectedValue == null)
            {
                AppTheme.ShowError("Vui lòng chọn món!", "Thông báo");
                return;
            }

            int foodId = (int)cbFood.SelectedValue;
            int count = (int)nmNumberOfFoodAdd.Value;

            if (count == 0)
            {
                AppTheme.ShowError("Số lượng phải khác 0!", "Thông báo");
                return;
            }

            // Lấy hoặc tạo hóa đơn cho bàn
            BillDTO bill = BillDAO.Instance.GetUnpaidBillByTableId(_selectedTableId);
            int billId;

            if (bill == null)
            {
                // Tạo hóa đơn mới
                billId = BillDAO.Instance.InsertAndGetId(_selectedTableId);
                // Cập nhật trạng thái bàn
                TableDAO.Instance.UpdateStatus(_selectedTableId, "Có người");
                AppEvents.OnTableStatusChanged(_selectedTableId);
            }
            else
            {
                billId = bill.ID;
            }

            // Thêm món vào hóa đơn
            BillInfoDAO.Instance.InsertOrUpdate(billId, foodId, count);

            // Refresh
            LoadBillByTable(_selectedTableId);
            LoadTables();

            AppTheme.ShowSuccess($"Đã thêm {count} {cbFood.Text} vào {_selectedTableName}!", "Thành công");
        }

        /// <summary>
        /// Thanh toán
        /// </summary>
        private void button2_Click(object sender, EventArgs e)
        {
            if (_selectedTableId <= 0)
            {
                AppTheme.ShowError("Vui lòng chọn bàn!", "Thông báo");
                return;
            }

            BillDTO bill = BillDAO.Instance.GetUnpaidBillByTableId(_selectedTableId);
            if (bill == null)
            {
                AppTheme.ShowError("Bàn này chưa có hóa đơn!", "Thông báo");
                return;
            }

            double discount = (double)nmDiscount.Value;
            double finalPrice = _totalPrice * (100 - discount) / 100;

            if (AppTheme.ShowConfirm($"Thanh toán {_selectedTableName}\n\nTổng tiền: {AppTheme.FormatCurrency(_totalPrice)}\nGiảm giá: {discount}%\nThành tiền: {AppTheme.FormatCurrency(finalPrice)}\n\nXác nhận thanh toán?", "Thanh toán"))
            {
                // Thanh toán với discount
                BillDAO.Instance.CheckOut(bill.ID, discount);

                // Cập nhật trạng thái bàn
                TableDAO.Instance.UpdateStatus(_selectedTableId, "Trống");

                // Refresh
                LoadBillByTable(_selectedTableId);
                LoadTables();
                nmDiscount.Value = 0;

                AppEvents.OnCheckoutCompleted(_selectedTableId);
                AppTheme.ShowSuccess($"Thanh toán thành công!\nTổng tiền: {AppTheme.FormatCurrency(finalPrice)}", "Hoàn tất");
            }
        }

        /// <summary>
        /// Chuyển bàn
        /// </summary>
        private void btnSwitchTable_Click(object sender, EventArgs e)
        {
            if (_selectedTableId <= 0)
            {
                AppTheme.ShowError("Vui lòng chọn bàn nguồn!", "Thông báo");
                return;
            }

            if (cbSwitchTable.SelectedValue == null)
            {
                AppTheme.ShowError("Vui lòng chọn bàn đích!", "Thông báo");
                return;
            }

            int targetTableId = (int)cbSwitchTable.SelectedValue;
            string targetTableName = cbSwitchTable.Text;

            BillDTO sourceBill = BillDAO.Instance.GetUnpaidBillByTableId(_selectedTableId);
            if (sourceBill == null)
            {
                AppTheme.ShowError("Bàn này chưa có hóa đơn!", "Thông báo");
                return;
            }

            // Kiểm tra bàn đích có hóa đơn chưa thanh toán không
            BillDTO targetBill = BillDAO.Instance.GetUnpaidBillByTableId(targetTableId);
            
            if (targetBill != null)
            {
                // Bàn đích đã có người - hỏi gộp bàn
                DialogResult result = MessageBox.Show(
                    $"⚠️ {targetTableName} đã có người!\n\n" +
                    $"Bạn có muốn GỘP BÀN không?\n\n" +
                    $"• Nhấn [Yes] để gộp hóa đơn của {_selectedTableName} vào {targetTableName}\n" +
                    $"• Nhấn [No] để hủy",
                    "Cảnh báo - Bàn đã có người",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    // Thực hiện gộp bàn
                    MergeTables(sourceBill.ID, targetBill.ID, targetTableId, targetTableName);
                }
            }
            else
            {
                // Bàn đích trống - chuyển bàn bình thường
                if (AppTheme.ShowConfirm($"Chuyển từ {_selectedTableName} sang {targetTableName}?", "Xác nhận chuyển bàn"))
                {
                    SwitchTable(sourceBill.ID, targetTableId, targetTableName);
                }
            }
        }

        /// <summary>
        /// Chuyển bàn đơn giản (bàn đích trống)
        /// </summary>
        private void SwitchTable(int billId, int targetTableId, string targetTableName)
        {
            // Cập nhật bàn trong hóa đơn
            string query = $"UPDATE Bill SET idTable = {targetTableId} WHERE id = {billId}";
            DataProvider.Instance.ExecuteNonQuery(query);

            // Cập nhật trạng thái bàn
            TableDAO.Instance.UpdateStatus(_selectedTableId, "Trống");
            TableDAO.Instance.UpdateStatus(targetTableId, "Có người");

            // Chọn bàn mới
            _selectedTableId = targetTableId;
            _selectedTableName = targetTableName;

            // Refresh
            LoadTables();
            LoadBillByTable(_selectedTableId);
            LoadSwitchTableComboBox();
            UpdateTitle();

            AppTheme.ShowSuccess("Chuyển bàn thành công!", "Thành công");
        }

        /// <summary>
        /// Gộp bàn - chuyển tất cả món từ hóa đơn nguồn sang hóa đơn đích
        /// </summary>
        private void MergeTables(int sourceBillId, int targetBillId, int targetTableId, string targetTableName)
        {
            // Lấy tất cả BillInfo của hóa đơn nguồn
            string queryGetItems = $"SELECT idFood, count FROM BillInfo WHERE idBill = {sourceBillId}";
            DataTable sourceItems = DataProvider.Instance.ExecuteQuery(queryGetItems);

            // Chuyển từng món sang hóa đơn đích
            foreach (DataRow row in sourceItems.Rows)
            {
                int foodId = Convert.ToInt32(row["idFood"]);
                int count = Convert.ToInt32(row["count"]);

                // Kiểm tra món đã có trong hóa đơn đích chưa
                string queryCheck = $"SELECT count FROM BillInfo WHERE idBill = {targetBillId} AND idFood = {foodId}";
                object existingCount = DataProvider.Instance.ExecuteScalar(queryCheck);

                if (existingCount != null && existingCount != DBNull.Value)
                {
                    // Món đã có - cộng thêm số lượng
                    int newCount = Convert.ToInt32(existingCount) + count;
                    string queryUpdate = $"UPDATE BillInfo SET count = {newCount} WHERE idBill = {targetBillId} AND idFood = {foodId}";
                    DataProvider.Instance.ExecuteNonQuery(queryUpdate);
                }
                else
                {
                    // Món chưa có - thêm mới
                    string queryInsert = $"INSERT INTO BillInfo (idBill, idFood, count) VALUES ({targetBillId}, {foodId}, {count})";
                    DataProvider.Instance.ExecuteNonQuery(queryInsert);
                }
            }

            // Xóa tất cả BillInfo của hóa đơn nguồn
            string queryDeleteItems = $"DELETE FROM BillInfo WHERE idBill = {sourceBillId}";
            DataProvider.Instance.ExecuteNonQuery(queryDeleteItems);

            // Xóa hóa đơn nguồn
            string queryDeleteBill = $"DELETE FROM Bill WHERE id = {sourceBillId}";
            DataProvider.Instance.ExecuteNonQuery(queryDeleteBill);

            // Cập nhật trạng thái bàn nguồn thành Trống
            TableDAO.Instance.UpdateStatus(_selectedTableId, "Trống");

            // Chọn bàn đích
            _selectedTableId = targetTableId;
            _selectedTableName = targetTableName;

            // Refresh
            LoadTables();
            LoadBillByTable(_selectedTableId);
            LoadSwitchTableComboBox();
            UpdateTitle();

            AppTheme.ShowSuccess($"Đã gộp bàn thành công!\nTất cả món đã được chuyển sang {targetTableName}", "Thành công");
        }

        /// <summary>
        /// Áp dụng giảm giá
        /// </summary>
        private void btnDiscount_Click(object sender, EventArgs e)
        {
            if (_selectedTableId <= 0)
            {
                AppTheme.ShowError("Vui lòng chọn bàn!", "Thông báo");
                return;
            }

            // Cập nhật lại hiển thị tổng tiền
            LoadBillByTable(_selectedTableId);
        }

        /// <summary>
        /// Khi thay đổi giảm giá
        /// </summary>
        private void nmDiscount_ValueChanged(object sender, EventArgs e)
        {
            if (_selectedTableId > 0)
            {
                double discount = (double)nmDiscount.Value;
                double finalPrice = _totalPrice * (100 - discount) / 100;
                button2.Text = $"Thanh toán\n{AppTheme.FormatCurrency(finalPrice)}";
            }
        }

        #endregion

        #region ComboBox Events

        private void CbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbCategory.SelectedValue != null && int.TryParse(cbCategory.SelectedValue.ToString(), out int categoryId))
            {
                LoadFoodsByCategory(categoryId);
            }
        }

        #endregion

        #region Menu Events

        private void UpdateAdminMenuVisibility()
        {
            adminToolStripMenuItem.Visible = AppSession.IsAdmin;
        }

        private void đăngXuấtToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (AppTheme.ShowConfirm("Bạn có muốn đăng xuất không?", "Xác nhận"))
            {
                this.Close();
            }
        }

        private void thôngTinCáNhânToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fAccountProfile f = new fAccountProfile();
            f.ShowDialog();
        }

        private void adminToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fAdmin f = new fAdmin();
            f.ShowDialog();
            // Refresh sau khi đóng admin
            LoadTables();
            LoadCategories();
        }

        #endregion

        #region App Events Handlers

        private void OnTableStatusChanged(object sender, int tableId)
        {
            LoadTables();
        }

        private void OnFoodListChanged(object sender, EventArgs e)
        {
            int currentCategoryId = cbCategory.SelectedValue != null ? (int)cbCategory.SelectedValue : -1;
            if (currentCategoryId > 0)
            {
                LoadFoodsByCategory(currentCategoryId);
            }
        }

        private void OnCategoryListChanged(object sender, EventArgs e)
        {
            LoadCategories();
        }

        private void OnBillChanged(object sender, int tableId)
        {
            if (tableId == _selectedTableId)
            {
                LoadBillByTable(_selectedTableId);
            }
        }

        #endregion
    }
}
