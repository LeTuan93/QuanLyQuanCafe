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
    public partial class fAccountProfile : Form
    {
        #region Fields

        private string _originalDisplayName;
        private bool _hasChanges = false;

        #endregion

        #region Constructor

        public fAccountProfile()
        {
            InitializeComponent();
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
            this.Load += FAccountProfile_Load;
            this.Shown += FAccountProfile_Shown;
            this.FormClosing += FAccountProfile_FormClosing;
            
            // Button events
            btnUpdate.Click += BtnUpdate_Click;
            btnExit.Click += BtnExit_Click;
            
            // Track changes
            textBox1.TextChanged += (s, e) => _hasChanges = true;
            textBox3.TextChanged += (s, e) => _hasChanges = true;
        }

        /// <summary>
        /// LOAD EVENT: Load thông tin tài khoản
        /// </summary>
        private void FAccountProfile_Load(object sender, EventArgs e)
        {
            LoadAccountInfo();
            _hasChanges = false;
        }

        /// <summary>
        /// SHOWN EVENT: Focus vào display name
        /// </summary>
        private void FAccountProfile_Shown(object sender, EventArgs e)
        {
            textBox1.Focus();
            textBox1.SelectAll();
        }

        /// <summary>
        /// FORMCLOSING EVENT: Kiểm tra có thay đổi chưa lưu
        /// </summary>
        private void FAccountProfile_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_hasChanges)
            {
                DialogResult result = MessageBox.Show(
                    "Bạn có thay đổi chưa lưu. Bạn có muốn thoát không?",
                    "Xác nhận",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.No)
                {
                    e.Cancel = true;
                }
            }
        }

        #endregion

        #region Theme

        private void ApplyTheme()
        {
            AppTheme.ApplyThemeToForm(this);
            this.Text = "Thong tin ca nhan";
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;

            // Buttons
            AppTheme.ApplyPrimaryButton(btnUpdate);
            AppTheme.ApplySecondaryButton(btnExit);

            // Labels update text
            label1.Text = "Tên hiển thị:";
            label2.Text = "Mật khẩu hiện tại:";
            label3.Text = "Mật khẩu mới:";
            label4.Text = "Nhập lại MK mới:";

            // Password fields
            textBox2.UseSystemPasswordChar = true;
            textBox3.UseSystemPasswordChar = true;
            textBox4.UseSystemPasswordChar = true;
        }

        #endregion

        #region Button Events

        private void RegisterEvents()
        {
            btnUpdate.Click += BtnUpdate_Click;
            btnExit.Click += BtnExit_Click;
        }

        #endregion

        #region Load Data

        private void fAccountProfile_Load(object sender, EventArgs e)
        {
            // Legacy handler - keep for designer
        }

        private void LoadAccountInfo()
        {
            if (AppSession.CurrentAccount != null)
            {
                txbUserName.Text = AppSession.CurrentAccount.UserName;
                textBox1.Text = AppSession.CurrentAccount.DisplayName;
                _originalDisplayName = textBox1.Text;
            }
            else
            {
                AppTheme.ShowError("Không tìm thấy thông tin tài khoản!", "Lỗi");
                this.Close();
            }
        }

        #endregion

        #region Button Click Events

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            string displayName = textBox1.Text.Trim();
            string currentPassword = textBox2.Text;
            string newPassword = textBox3.Text;
            string confirmPassword = textBox4.Text;

            // Validation cho tên hiển thị
            if (string.IsNullOrEmpty(displayName))
            {
                AppTheme.ShowError("Tên hiển thị không được để trống!", "Lỗi");
                textBox1.Focus();
                return;
            }

            // Nếu có nhập mật khẩu thì validate và đổi mật khẩu
            if (!string.IsNullOrEmpty(currentPassword) || !string.IsNullOrEmpty(newPassword) || !string.IsNullOrEmpty(confirmPassword))
            {
                // Kiểm tra nhập đủ
                if (string.IsNullOrEmpty(currentPassword))
                {
                    AppTheme.ShowError("Vui lòng nhập mật khẩu hiện tại!", "Lỗi");
                    textBox2.Focus();
                    return;
                }

                if (string.IsNullOrEmpty(newPassword))
                {
                    AppTheme.ShowError("Vui lòng nhập mật khẩu mới!", "Lỗi");
                    textBox3.Focus();
                    return;
                }

                if (newPassword.Length < 4)
                {
                    AppTheme.ShowError("Mật khẩu mới phải ít nhất 4 ký tự!", "Lỗi");
                    textBox3.Focus();
                    return;
                }

                if (newPassword != confirmPassword)
                {
                    AppTheme.ShowError("Mật khẩu mới không khớp!", "Lỗi");
                    textBox4.Focus();
                    return;
                }

                // Kiểm tra mật khẩu hiện tại
                AccountDTO account = AccountDAO.Instance.Login(AppSession.CurrentAccount.UserName, currentPassword);
                if (account == null)
                {
                    AppTheme.ShowError("Mật khẩu hiện tại không đúng!", "Lỗi");
                    textBox2.Focus();
                    return;
                }

                // Cập nhật mật khẩu mới
                bool pwSuccess = AccountDAO.Instance.UpdatePassword(AppSession.CurrentAccount.UserName, newPassword);
                if (!pwSuccess)
                {
                    AppTheme.ShowError("Đổi mật khẩu thất bại!", "Lỗi");
                    return;
                }

                // Xóa các trường mật khẩu
                textBox2.Clear();
                textBox3.Clear();
                textBox4.Clear();
            }

            // Cập nhật tên hiển thị
            string query = $"UPDATE Account SET displayName = N'{displayName}' WHERE username = '{AppSession.CurrentAccount.UserName}'";
            int result = DataProvider.Instance.ExecuteNonQuery(query);

            if (result > 0)
            {
                AppSession.CurrentAccount.DisplayName = displayName;
                _hasChanges = false; // Reset flag sau khi lưu thành công
                AppTheme.ShowSuccess("Cập nhật thông tin thành công!", "Thành công");
                AppEvents.OnAccountUpdated();
            }
            else
            {
                AppTheme.ShowError("Cập nhật thông tin thất bại!", "Lỗi");
            }
        }

        private void BtnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        #endregion

        #region Legacy Events (keep for designer)

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void label2_Click(object sender, EventArgs e)
        {
        }

        #endregion
    }
}
