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
using QuanLyQuanCafe.Helpers;

namespace QuanLyQuanCafe
{
    public partial class fAdmin : Form
    {
        #region Fields

        private TabControl tabControl;
        private DataGridView dgvFood;
        private DataGridView dgvCategory;
        private DataGridView dgvTable;
        private DataGridView dgvAccount;
        private DataGridView dgvRevenue;

        // Food controls
        private TextBox txtFoodName;
        private NumericUpDown nmFoodPrice;
        private ComboBox cbFoodCategory;

        // Category controls
        private TextBox txtCategoryName;

        // Table controls
        private TextBox txtTableName;

        // Account controls
        private TextBox txtAccUsername;
        private TextBox txtAccDisplayName;
        private TextBox txtAccPassword;
        private CheckBox chkAccAdmin;

        // Revenue controls
        private DateTimePicker dtpFromDate;
        private DateTimePicker dtpToDate;

        #endregion

        #region Constructor

        public fAdmin()
        {
            InitializeComponent();
            InitializeAdminUI();
            ApplyTheme();
            RegisterLifecycleEvents();
        }

        #endregion

        #region Form Lifecycle Events

        /// <summary>
        /// Đăng ký các Form Lifecycle Events
        /// </summary>
        private void RegisterLifecycleEvents()
        {
            this.Load += FAdmin_Load;
            this.Shown += FAdmin_Shown;
            this.FormClosing += FAdmin_FormClosing;
        }

        /// <summary>
        /// LOAD EVENT: Load dữ liệu ban đầu
        /// </summary>
        private void FAdmin_Load(object sender, EventArgs e)
        {
            LoadFood();
            LoadCategory();
            LoadTable();
            LoadAccount();
            LoadCategoryComboBox();
        }

        /// <summary>
        /// SHOWN EVENT: Sau khi form hiển thị
        /// - Focus vào tab đầu tiên
        /// </summary>
        private void FAdmin_Shown(object sender, EventArgs e)
        {
            tabControl.SelectedIndex = 0;
            txtFoodName?.Focus();
        }

        /// <summary>
        /// FORMCLOSING EVENT: Trước khi đóng
        /// - Thông báo refresh data
        /// </summary>
        private void FAdmin_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Trigger events để các form khác đồng bộ
            AppEvents.OnFoodListChanged();
            AppEvents.OnCategoryListChanged();
            AppEvents.OnTableListChanged();
        }

        #endregion

        #region Initialize UI

        private void InitializeAdminUI()
        {
            this.Size = new Size(1000, 700);
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Trang Quan Tri";
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            // Tab Control
            tabControl = new TabControl
            {
                Dock = DockStyle.Fill,
                Font = AppTheme.DefaultFont
            };

            // Create tabs
            TabPage tabFood = CreateFoodTab();
            TabPage tabCategory = CreateCategoryTab();
            TabPage tabTable = CreateTableTab();
            TabPage tabAccount = CreateAccountTab();
            TabPage tabRevenue = CreateRevenueTab();

            tabControl.TabPages.AddRange(new TabPage[] { tabFood, tabCategory, tabTable, tabAccount, tabRevenue });
            tabControl.SelectedIndexChanged += TabControl_SelectedIndexChanged;

            this.Controls.Clear();
            this.Controls.Add(tabControl);
        }

        #region Food Tab

        private TabPage CreateFoodTab()
        {
            TabPage tab = new TabPage("Thuc don");

            // Input panel
            Panel inputPanel = new Panel { Dock = DockStyle.Top, Height = 120, Padding = new Padding(10) };

            Label lblName = new Label { Text = "Tên món:", Location = new Point(10, 20), AutoSize = true };
            txtFoodName = new TextBox { Location = new Point(80, 17), Width = 200 };

            Label lblPrice = new Label { Text = "Giá:", Location = new Point(300, 20), AutoSize = true };
            nmFoodPrice = new NumericUpDown { Location = new Point(340, 17), Width = 120, Maximum = 10000000 };

            Label lblCategory = new Label { Text = "Danh mục:", Location = new Point(480, 20), AutoSize = true };
            cbFoodCategory = new ComboBox { Location = new Point(560, 17), Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };

            Button btnAdd = CreateButton("Them", 730, 15, AppTheme.SuccessColor);
            btnAdd.Click += BtnAddFood_Click;

            Button btnUpdate = CreateButton("Sua", 830, 15, AppTheme.WarningColor);
            btnUpdate.Click += BtnUpdateFood_Click;

            Button btnDelete = CreateButton("Xoa", 730, 55, AppTheme.ErrorColor);
            btnDelete.Click += BtnDeleteFood_Click;

            Button btnRefresh = CreateButton("Lam moi", 830, 55, AppTheme.SecondaryColor);
            btnRefresh.Click += (s, e) => { ClearFoodInputs(); LoadFood(); };

            inputPanel.Controls.AddRange(new Control[] {
                lblName, txtFoodName, lblPrice, nmFoodPrice, lblCategory, cbFoodCategory,
                btnAdd, btnUpdate, btnDelete, btnRefresh
            });

            // DataGridView
            dgvFood = CreateDataGridView();
            dgvFood.CellClick += DgvFood_CellClick;

            tab.Controls.Add(dgvFood);
            tab.Controls.Add(inputPanel);

            return tab;
        }

        #endregion

        #region Category Tab

        private TabPage CreateCategoryTab()
        {
            TabPage tab = new TabPage("Danh muc");

            Panel inputPanel = new Panel { Dock = DockStyle.Top, Height = 80, Padding = new Padding(10) };

            Label lblName = new Label { Text = "Tên danh mục:", Location = new Point(10, 25), AutoSize = true };
            txtCategoryName = new TextBox { Location = new Point(100, 22), Width = 200 };

            Button btnAdd = CreateButton("Them", 320, 20, AppTheme.SuccessColor);
            btnAdd.Click += BtnAddCategory_Click;

            Button btnUpdate = CreateButton("Sua", 420, 20, AppTheme.WarningColor);
            btnUpdate.Click += BtnUpdateCategory_Click;

            Button btnDelete = CreateButton("Xoa", 520, 20, AppTheme.ErrorColor);
            btnDelete.Click += BtnDeleteCategory_Click;

            inputPanel.Controls.AddRange(new Control[] { lblName, txtCategoryName, btnAdd, btnUpdate, btnDelete });

            dgvCategory = CreateDataGridView();
            dgvCategory.CellClick += DgvCategory_CellClick;

            tab.Controls.Add(dgvCategory);
            tab.Controls.Add(inputPanel);

            return tab;
        }

        #endregion

        #region Table Tab

        private TabPage CreateTableTab()
        {
            TabPage tab = new TabPage("Ban");

            Panel inputPanel = new Panel { Dock = DockStyle.Top, Height = 80, Padding = new Padding(10) };

            Label lblName = new Label { Text = "Tên bàn:", Location = new Point(10, 25), AutoSize = true };
            txtTableName = new TextBox { Location = new Point(80, 22), Width = 200 };

            Button btnAdd = CreateButton("Them", 300, 20, AppTheme.SuccessColor);
            btnAdd.Click += BtnAddTable_Click;

            Button btnUpdate = CreateButton("Sua", 400, 20, AppTheme.WarningColor);
            btnUpdate.Click += BtnUpdateTable_Click;

            Button btnDelete = CreateButton("Xoa", 500, 20, AppTheme.ErrorColor);
            btnDelete.Click += BtnDeleteTable_Click;

            inputPanel.Controls.AddRange(new Control[] { lblName, txtTableName, btnAdd, btnUpdate, btnDelete });

            dgvTable = CreateDataGridView();
            dgvTable.CellClick += DgvTable_CellClick;

            tab.Controls.Add(dgvTable);
            tab.Controls.Add(inputPanel);

            return tab;
        }

        #endregion

        #region Account Tab

        private TabPage CreateAccountTab()
        {
            TabPage tab = new TabPage("Tai khoan");

            Panel inputPanel = new Panel { Dock = DockStyle.Top, Height = 120, Padding = new Padding(10) };

            Label lblUsername = new Label { Text = "Tên đăng nhập:", Location = new Point(10, 20), AutoSize = true };
            txtAccUsername = new TextBox { Location = new Point(110, 17), Width = 150 };

            Label lblDisplayName = new Label { Text = "Tên hiển thị:", Location = new Point(280, 20), AutoSize = true };
            txtAccDisplayName = new TextBox { Location = new Point(370, 17), Width = 150 };

            Label lblPassword = new Label { Text = "Mật khẩu:", Location = new Point(10, 55), AutoSize = true };
            txtAccPassword = new TextBox { Location = new Point(110, 52), Width = 150, UseSystemPasswordChar = true };

            chkAccAdmin = new CheckBox { Text = "Quyền Admin", Location = new Point(280, 55), AutoSize = true };

            Button btnAdd = CreateButton("Them", 540, 15, AppTheme.SuccessColor);
            btnAdd.Click += BtnAddAccount_Click;

            Button btnUpdate = CreateButton("Sua", 640, 15, AppTheme.WarningColor);
            btnUpdate.Click += BtnUpdateAccount_Click;

            Button btnDelete = CreateButton("Xoa", 540, 55, AppTheme.ErrorColor);
            btnDelete.Click += BtnDeleteAccount_Click;

            Button btnResetPw = CreateButton("Reset MK", 640, 55, AppTheme.SecondaryColor);
            btnResetPw.Click += BtnResetPassword_Click;

            inputPanel.Controls.AddRange(new Control[] {
                lblUsername, txtAccUsername, lblDisplayName, txtAccDisplayName,
                lblPassword, txtAccPassword, chkAccAdmin,
                btnAdd, btnUpdate, btnDelete, btnResetPw
            });

            dgvAccount = CreateDataGridView();
            dgvAccount.CellClick += DgvAccount_CellClick;

            tab.Controls.Add(dgvAccount);
            tab.Controls.Add(inputPanel);

            return tab;
        }

        #endregion

        #region Revenue Tab

        private TabPage CreateRevenueTab()
        {
            TabPage tab = new TabPage("Doanh thu");

            Panel inputPanel = new Panel { Dock = DockStyle.Top, Height = 100, Padding = new Padding(10) };

            Label lblFrom = new Label { Text = "Từ ngày:", Location = new Point(10, 25), AutoSize = true };
            dtpFromDate = new DateTimePicker { Location = new Point(80, 22), Width = 150, Format = DateTimePickerFormat.Short };
            dtpFromDate.Value = DateTime.Today.AddMonths(-1);

            Label lblTo = new Label { Text = "Đến ngày:", Location = new Point(250, 25), AutoSize = true };
            dtpToDate = new DateTimePicker { Location = new Point(320, 22), Width = 150, Format = DateTimePickerFormat.Short };

            Button btnView = CreateButton("Xem bao cao", 500, 20, AppTheme.PrimaryColor);
            btnView.Width = 130;
            btnView.Click += BtnViewRevenue_Click;

            Label lblTotal = new Label { Name = "lblTotalRevenue", Text = "Tổng doanh thu: 0 VNĐ", Location = new Point(10, 60), AutoSize = true, Font = AppTheme.SubHeaderFont, ForeColor = AppTheme.PrimaryColor };

            inputPanel.Controls.AddRange(new Control[] { lblFrom, dtpFromDate, lblTo, dtpToDate, btnView, lblTotal });

            dgvRevenue = CreateDataGridView();

            tab.Controls.Add(dgvRevenue);
            tab.Controls.Add(inputPanel);

            return tab;
        }

        #endregion

        #region Helper Methods

        private Button CreateButton(string text, int x, int y, Color backColor)
        {
            Button btn = new Button
            {
                Text = text,
                Location = new Point(x, y),
                AutoSize = true,
                MinimumSize = new Size(90, 32),
                Padding = new Padding(10, 5, 10, 5),
                BackColor = backColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = AppTheme.DefaultFont,
                Cursor = Cursors.Hand,
                TextAlign = ContentAlignment.MiddleCenter
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private DataGridView CreateDataGridView()
        {
            DataGridView dgv = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                Font = AppTheme.DefaultFont
            };
            dgv.DefaultCellStyle.SelectionBackColor = AppTheme.PrimaryColor;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = AppTheme.PrimaryColor;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font(AppTheme.DefaultFont, FontStyle.Bold);
            dgv.EnableHeadersVisualStyles = false;
            return dgv;
        }

        #endregion

        #endregion

        #region Theme

        private void ApplyTheme()
        {
            AppTheme.ApplyThemeToForm(this);
        }

        #endregion

        #region Tab Events

        private void TabControl_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (tabControl.SelectedIndex)
            {
                case 0: LoadFood(); LoadCategoryComboBox(); break;
                case 1: LoadCategory(); break;
                case 2: LoadTable(); break;
                case 3: LoadAccount(); break;
                case 4: break;
            }
        }

        #endregion

        #region Food CRUD

        private void LoadFood()
        {
            string query = @"SELECT f.id AS 'ID', f.name AS N'Tên món', f.price AS N'Giá', c.name AS N'Danh mục'
                            FROM Food f JOIN FoodCategory c ON f.idCategory = c.id";
            dgvFood.DataSource = DataProvider.Instance.ExecuteQuery(query);
            
            // Format cột Giá với định dạng tiền tệ
            if (dgvFood.Columns.Contains("Giá"))
            {
                dgvFood.Columns["Giá"].DefaultCellStyle.Format = "N0";
                dgvFood.Columns["Giá"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
        }

        private void LoadCategoryComboBox()
        {
            cbFoodCategory.DataSource = FoodCategoryDAO.Instance.GetAll();
            cbFoodCategory.DisplayMember = "Name";
            cbFoodCategory.ValueMember = "ID";
        }

        private void ClearFoodInputs()
        {
            txtFoodName.Clear();
            nmFoodPrice.Value = 0;
            if (cbFoodCategory.Items.Count > 0) cbFoodCategory.SelectedIndex = 0;
        }

        private void DgvFood_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvFood.Rows[e.RowIndex];
                txtFoodName.Text = row.Cells["Tên món"].Value.ToString();
                nmFoodPrice.Value = Convert.ToDecimal(row.Cells["Giá"].Value);
                string categoryName = row.Cells["Danh mục"].Value.ToString();
                for (int i = 0; i < cbFoodCategory.Items.Count; i++)
                {
                    if (((FoodCategoryDTO)cbFoodCategory.Items[i]).Name == categoryName)
                    {
                        cbFoodCategory.SelectedIndex = i;
                        break;
                    }
                }
            }
        }

        private void BtnAddFood_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFoodName.Text))
            {
                AppTheme.ShowError("Vui lòng nhập tên món!", "Lỗi");
                return;
            }

            string name = txtFoodName.Text.Trim();
            double price = (double)nmFoodPrice.Value;
            int categoryId = (int)cbFoodCategory.SelectedValue;

            if (FoodDAO.Instance.Insert(name, categoryId, price))
            {
                AppTheme.ShowSuccess("Thêm món thành công!", "Thành công");
                LoadFood();
                ClearFoodInputs();
                AppEvents.OnFoodListChanged();
            }
            else
            {
                AppTheme.ShowError("Thêm món thất bại!", "Lỗi");
            }
        }

        private void BtnUpdateFood_Click(object sender, EventArgs e)
        {
            if (dgvFood.SelectedRows.Count == 0)
            {
                AppTheme.ShowError("Vui lòng chọn món cần sửa!", "Lỗi");
                return;
            }

            int id = Convert.ToInt32(dgvFood.SelectedRows[0].Cells["ID"].Value);
            string name = txtFoodName.Text.Trim();
            double price = (double)nmFoodPrice.Value;
            int categoryId = (int)cbFoodCategory.SelectedValue;

            if (FoodDAO.Instance.Update(id, name, categoryId, price))
            {
                AppTheme.ShowSuccess("Cập nhật món thành công!", "Thành công");
                LoadFood();
                AppEvents.OnFoodListChanged();
            }
            else
            {
                AppTheme.ShowError("Cập nhật món thất bại!", "Lỗi");
            }
        }

        private void BtnDeleteFood_Click(object sender, EventArgs e)
        {
            if (dgvFood.SelectedRows.Count == 0)
            {
                AppTheme.ShowError("Vui lòng chọn món cần xóa!", "Lỗi");
                return;
            }

            if (AppTheme.ShowConfirm("Bạn có chắc muốn xóa món này?", "Xác nhận"))
            {
                int id = Convert.ToInt32(dgvFood.SelectedRows[0].Cells["ID"].Value);
                if (FoodDAO.Instance.Delete(id))
                {
                    AppTheme.ShowSuccess("Xóa món thành công!", "Thành công");
                    LoadFood();
                    ClearFoodInputs();
                    AppEvents.OnFoodListChanged();
                }
                else
                {
                    AppTheme.ShowError("Xóa món thất bại!", "Lỗi");
                }
            }
        }

        #endregion

        #region Category CRUD

        private void LoadCategory()
        {
            string query = "SELECT id AS 'ID', name AS N'Tên danh mục' FROM FoodCategory";
            dgvCategory.DataSource = DataProvider.Instance.ExecuteQuery(query);
        }

        private void DgvCategory_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtCategoryName.Text = dgvCategory.Rows[e.RowIndex].Cells["Tên danh mục"].Value.ToString();
            }
        }

        private void BtnAddCategory_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCategoryName.Text))
            {
                AppTheme.ShowError("Vui lòng nhập tên danh mục!", "Lỗi");
                return;
            }

            if (FoodCategoryDAO.Instance.Insert(txtCategoryName.Text.Trim()))
            {
                AppTheme.ShowSuccess("Thêm danh mục thành công!", "Thành công");
                LoadCategory();
                LoadCategoryComboBox();
                txtCategoryName.Clear();
                AppEvents.OnCategoryListChanged();
            }
            else
            {
                AppTheme.ShowError("Thêm danh mục thất bại!", "Lỗi");
            }
        }

        private void BtnUpdateCategory_Click(object sender, EventArgs e)
        {
            if (dgvCategory.SelectedRows.Count == 0)
            {
                AppTheme.ShowError("Vui lòng chọn danh mục cần sửa!", "Lỗi");
                return;
            }

            int id = Convert.ToInt32(dgvCategory.SelectedRows[0].Cells["ID"].Value);
            if (FoodCategoryDAO.Instance.Update(id, txtCategoryName.Text.Trim()))
            {
                AppTheme.ShowSuccess("Cập nhật danh mục thành công!", "Thành công");
                LoadCategory();
                LoadCategoryComboBox();
                AppEvents.OnCategoryListChanged();
            }
            else
            {
                AppTheme.ShowError("Cập nhật danh mục thất bại!", "Lỗi");
            }
        }

        private void BtnDeleteCategory_Click(object sender, EventArgs e)
        {
            if (dgvCategory.SelectedRows.Count == 0)
            {
                AppTheme.ShowError("Vui lòng chọn danh mục cần xóa!", "Lỗi");
                return;
            }

            if (AppTheme.ShowConfirm("Xóa danh mục sẽ xóa tất cả món trong danh mục. Tiếp tục?", "Xác nhận"))
            {
                int id = Convert.ToInt32(dgvCategory.SelectedRows[0].Cells["ID"].Value);
                if (FoodCategoryDAO.Instance.Delete(id))
                {
                    AppTheme.ShowSuccess("Xóa danh mục thành công!", "Thành công");
                    LoadCategory();
                    LoadCategoryComboBox();
                    txtCategoryName.Clear();
                    AppEvents.OnCategoryListChanged();
                }
                else
                {
                    AppTheme.ShowError("Xóa danh mục thất bại!", "Lỗi");
                }
            }
        }

        #endregion

        #region Table CRUD

        private void LoadTable()
        {
            string query = "SELECT id AS 'ID', name AS N'Tên bàn', status AS N'Trạng thái' FROM TableFood";
            dgvTable.DataSource = DataProvider.Instance.ExecuteQuery(query);
            
            // Make Trạng thái column ReadOnly
            if (dgvTable.Columns.Contains("Trạng thái"))
            {
                dgvTable.Columns["Trạng thái"].ReadOnly = true;
            }
        }

        private void DgvTable_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtTableName.Text = dgvTable.Rows[e.RowIndex].Cells["Tên bàn"].Value.ToString();
            }
        }

        private void BtnAddTable_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTableName.Text))
            {
                AppTheme.ShowError("Vui lòng nhập tên bàn!", "Lỗi");
                return;
            }

            if (TableDAO.Instance.Insert(txtTableName.Text.Trim()))
            {
                AppTheme.ShowSuccess("Thêm bàn thành công!", "Thành công");
                LoadTable();
                txtTableName.Clear();
                AppEvents.OnTableListChanged();
            }
            else
            {
                AppTheme.ShowError("Thêm bàn thất bại!", "Lỗi");
            }
        }

        private void BtnUpdateTable_Click(object sender, EventArgs e)
        {
            if (dgvTable.SelectedRows.Count == 0)
            {
                AppTheme.ShowError("Vui lòng chọn bàn cần sửa!", "Lỗi");
                return;
            }

            int id = Convert.ToInt32(dgvTable.SelectedRows[0].Cells["ID"].Value);
            if (TableDAO.Instance.Update(id, txtTableName.Text.Trim()))
            {
                AppTheme.ShowSuccess("Cập nhật bàn thành công!", "Thành công");
                LoadTable();
                AppEvents.OnTableListChanged();
            }
            else
            {
                AppTheme.ShowError("Cập nhật bàn thất bại!", "Lỗi");
            }
        }

        private void BtnDeleteTable_Click(object sender, EventArgs e)
        {
            if (dgvTable.SelectedRows.Count == 0)
            {
                AppTheme.ShowError("Vui lòng chọn bàn cần xóa!", "Lỗi");
                return;
            }

            if (AppTheme.ShowConfirm("Bạn có chắc muốn xóa bàn này?", "Xác nhận"))
            {
                int id = Convert.ToInt32(dgvTable.SelectedRows[0].Cells["ID"].Value);
                if (TableDAO.Instance.Delete(id))
                {
                    AppTheme.ShowSuccess("Xóa bàn thành công!", "Thành công");
                    LoadTable();
                    txtTableName.Clear();
                    AppEvents.OnTableListChanged();
                }
                else
                {
                    AppTheme.ShowError("Xóa bàn thất bại!", "Lỗi");
                }
            }
        }

        #endregion

        #region Account CRUD

        private void LoadAccount()
        {
            string query = "SELECT username AS N'Tên đăng nhập', displayName AS N'Tên hiển thị', type AS N'Quyền' FROM Account";
            dgvAccount.DataSource = DataProvider.Instance.ExecuteQuery(query);
        }

        private void DgvAccount_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvAccount.Rows[e.RowIndex];
                txtAccUsername.Text = row.Cells["Tên đăng nhập"].Value.ToString();
                txtAccDisplayName.Text = row.Cells["Tên hiển thị"].Value.ToString();
                chkAccAdmin.Checked = Convert.ToInt32(row.Cells["Quyền"].Value) == 1;
            }
        }

        private void BtnAddAccount_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAccUsername.Text) || string.IsNullOrWhiteSpace(txtAccPassword.Text))
            {
                AppTheme.ShowError("Vui lòng nhập đầy đủ thông tin!", "Lỗi");
                return;
            }

            string username = txtAccUsername.Text.Trim();
            string displayName = string.IsNullOrEmpty(txtAccDisplayName.Text) ? username : txtAccDisplayName.Text.Trim();
            string password = txtAccPassword.Text;
            int type = chkAccAdmin.Checked ? 1 : 0;

            if (AccountDAO.Instance.Insert(username, displayName, password, type))
            {
                AppTheme.ShowSuccess("Thêm tài khoản thành công!", "Thành công");
                LoadAccount();
                ClearAccountInputs();
            }
            else
            {
                AppTheme.ShowError("Thêm tài khoản thất bại! (Tên đăng nhập đã tồn tại)", "Lỗi");
            }
        }

        private void BtnUpdateAccount_Click(object sender, EventArgs e)
        {
            if (dgvAccount.SelectedRows.Count == 0)
            {
                AppTheme.ShowError("Vui lòng chọn tài khoản cần sửa!", "Lỗi");
                return;
            }

            string username = dgvAccount.SelectedRows[0].Cells["Tên đăng nhập"].Value.ToString();
            string displayName = txtAccDisplayName.Text.Trim();
            int type = chkAccAdmin.Checked ? 1 : 0;

            if (AccountDAO.Instance.Update(username, displayName, type))
            {
                AppTheme.ShowSuccess("Cập nhật tài khoản thành công!", "Thành công");
                LoadAccount();
            }
            else
            {
                AppTheme.ShowError("Cập nhật tài khoản thất bại!", "Lỗi");
            }
        }

        private void BtnDeleteAccount_Click(object sender, EventArgs e)
        {
            if (dgvAccount.SelectedRows.Count == 0)
            {
                AppTheme.ShowError("Vui lòng chọn tài khoản cần xóa!", "Lỗi");
                return;
            }

            string username = dgvAccount.SelectedRows[0].Cells["Tên đăng nhập"].Value.ToString();

            if (username == "admin")
            {
                AppTheme.ShowError("Không thể xóa tài khoản admin!", "Lỗi");
                return;
            }

            if (AppTheme.ShowConfirm("Bạn có chắc muốn xóa tài khoản này?", "Xác nhận"))
            {
                if (AccountDAO.Instance.Delete(username))
                {
                    AppTheme.ShowSuccess("Xóa tài khoản thành công!", "Thành công");
                    LoadAccount();
                    ClearAccountInputs();
                }
                else
                {
                    AppTheme.ShowError("Xóa tài khoản thất bại!", "Lỗi");
                }
            }
        }

        private void BtnResetPassword_Click(object sender, EventArgs e)
        {
            if (dgvAccount.SelectedRows.Count == 0)
            {
                AppTheme.ShowError("Vui lòng chọn tài khoản!", "Lỗi");
                return;
            }

            string username = dgvAccount.SelectedRows[0].Cells["Tên đăng nhập"].Value.ToString();

            if (AppTheme.ShowConfirm($"Reset mật khẩu tài khoản {username} về '123456'?", "Xác nhận"))
            {
                if (AccountDAO.Instance.UpdatePassword(username, "123456"))
                {
                    AppTheme.ShowSuccess("Reset mật khẩu thành công!", "Thành công");
                }
                else
                {
                    AppTheme.ShowError("Reset mật khẩu thất bại!", "Lỗi");
                }
            }
        }

        private void ClearAccountInputs()
        {
            txtAccUsername.Clear();
            txtAccDisplayName.Clear();
            txtAccPassword.Clear();
            chkAccAdmin.Checked = false;
        }

        #endregion

        #region Revenue

        private void BtnViewRevenue_Click(object sender, EventArgs e)
        {
            DateTime fromDate = dtpFromDate.Value.Date;
            DateTime toDate = dtpToDate.Value.Date;

            // Sử dụng Stored Procedure thay vì Raw SQL
            string query = "EXEC USP_GetListBillByDate @FromDate , @ToDate";

            DataTable dt = DataProvider.Instance.ExecuteQuery(query, new object[] { fromDate, toDate });
            dgvRevenue.DataSource = dt;

            // Calculate total
            double total = 0;
            foreach (DataRow row in dt.Rows)
            {
                if (row["Tổng tiền"] != DBNull.Value)
                {
                    double amount = Convert.ToDouble(row["Tổng tiền"]);
                    double discount = row["Giảm giá (%)"] != DBNull.Value ? Convert.ToDouble(row["Giảm giá (%)"]) : 0;
                    total += amount * (100 - discount) / 100;
                }
            }

            // Update label
            var lblTotal = tabControl.TabPages[4].Controls[1].Controls["lblTotalRevenue"] as Label;
            if (lblTotal != null)
            {
                lblTotal.Text = $"Tổng doanh thu: {AppTheme.FormatCurrency(total)}";
            }
        }

        #endregion

        #region Legacy Event Handlers (keep for designer)

        private void button1_Click(object sender, EventArgs e) { }
        private void lblUserName_Click(object sender, EventArgs e) { }
        private void label6_Click(object sender, EventArgs e) { }
        private void label9_Click(object sender, EventArgs e) { }

        #endregion
    }
}
