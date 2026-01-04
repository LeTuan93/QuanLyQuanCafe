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
    public partial class fLogin : Form
    {
        public fLogin()
        {
            InitializeComponent();
            ApplyTheme();
            RegisterLifecycleEvents();
        }

        #region Form Lifecycle Events

        /// <summary>
        /// Đăng ký các Form Lifecycle Events
        /// </summary>
        private void RegisterLifecycleEvents()
        {
            this.Load += FLogin_Load;
            this.Shown += FLogin_Shown;
            this.FormClosing += fLogin_FormClosing;

            // ============================================================
            // DEMO: THỨ TỰ EVENT CỦA CONTROL
            // ============================================================
            // Khi focus vào TextBox: Enter → GotFocus
            // Khi rời khỏi TextBox: Leave → Validating → Validated → LostFocus
            // Khi nhập: KeyDown → KeyPress → KeyUp → TextChanged
            
            // Đăng ký Validating event cho username
            txbUserName.Validating += TxbUserName_Validating;
            txbUserName.Validated += TxbUserName_Validated;

            // Đăng ký Validating event cho password
            txbPassword.Validating += TxbPassword_Validating;

            // Đăng ký KeyPress để chặn ký tự đặc biệt trong username
            txbUserName.KeyPress += TxbUserName_KeyPress;
        }

        #region Control Events Demo - Validation

        /// <summary>
        /// VALIDATING EVENT: Kiểm tra username khi rời khỏi TextBox
        /// Thứ tự: Leave → Validating (có thể cancel) → Validated → LostFocus
        /// </summary>
        private void TxbUserName_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            string username = txbUserName.Text.Trim();

            // Validate username không được trống
            if (string.IsNullOrEmpty(username))
            {
                // Có thể set e.Cancel = true để giữ focus
                // e.Cancel = true;
                txbUserName.BackColor = Color.FromArgb(255, 235, 238); // Light red
            }
            else if (username.Length < 3)
            {
                txbUserName.BackColor = Color.FromArgb(255, 243, 224); // Light orange
            }
            else
            {
                txbUserName.BackColor = Color.White;
            }
        }

        /// <summary>
        /// VALIDATED EVENT: Sau khi validate xong
        /// </summary>
        private void TxbUserName_Validated(object sender, EventArgs e)
        {
            // Có thể thực hiện các action sau khi validate thành công
        }

        /// <summary>
        /// VALIDATING EVENT cho password
        /// </summary>
        private void TxbPassword_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            string password = txbPassword.Text;

            if (string.IsNullOrEmpty(password))
            {
                txbPassword.BackColor = Color.FromArgb(255, 235, 238);
            }
            else if (password.Length < 4)
            {
                txbPassword.BackColor = Color.FromArgb(255, 243, 224);
            }
            else
            {
                txbPassword.BackColor = Color.White;
            }
        }

        /// <summary>
        /// KEYPRESS EVENT: Chặn ký tự không hợp lệ trong username
        /// Thứ tự: KeyDown → KeyPress (có thể cancel) → KeyUp
        /// </summary>
        private void TxbUserName_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Chỉ cho phép: a-z, A-Z, 0-9, và backspace
            if (!char.IsLetterOrDigit(e.KeyChar) && e.KeyChar != '\b')
            {
                e.Handled = true; // Chặn ký tự này
            }
        }

        #endregion

        /// <summary>
        /// LOAD EVENT: Khởi tạo form
        /// </summary>
        private void FLogin_Load(object sender, EventArgs e)
        {
            // Đặt giá trị mặc định cho test
            txbUserName.Text = "admin";
            txbPassword.Text = "123456";
        }

        /// <summary>
        /// SHOWN EVENT: Sau khi form hiển thị
        /// - Focus vào username textbox
        /// </summary>
        private void FLogin_Shown(object sender, EventArgs e)
        {
            txbUserName.Focus();
            txbUserName.SelectAll();
        }

        #endregion

        #region Theme

        private void ApplyTheme()
        {
            // Form
            this.BackColor = AppTheme.BackgroundLight;
            this.Text = "Quan Ly Quan Cafe - Dang Nhap";
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Panels
            panel2.BackColor = AppTheme.BackgroundLight;
            panel4.BackColor = AppTheme.BackgroundLight;

            // Labels
            lblUserName.Font = AppTheme.FontNormal;
            lblUserName.ForeColor = AppTheme.TextPrimary;
            lblPassword.Font = AppTheme.FontNormal;
            lblPassword.ForeColor = AppTheme.TextPrimary;

            // TextBoxes
            AppTheme.ApplyTextBox(txbUserName);
            AppTheme.ApplyTextBox(txbPassword);
            txbUserName.Font = new Font("Segoe UI", 11F);
            txbPassword.Font = new Font("Segoe UI", 11F);

            // Buttons
            AppTheme.ApplyPrimaryButton(btnLogin);
            AppTheme.ApplySecondaryButton(btnExit);
        }

        #endregion

        #region Events

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }

        private void label2_Click(object sender, EventArgs e)
        {
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string userName = txbUserName.Text.Trim();
            string password = txbPassword.Text;

            // Validation
            if (string.IsNullOrEmpty(userName))
            {
                AppTheme.ShowError("Vui lòng nhập tên đăng nhập!", "Lỗi đăng nhập");
                txbUserName.Focus();
                return;
            }

            if (string.IsNullOrEmpty(password))
            {
                AppTheme.ShowError("Vui lòng nhập mật khẩu!", "Lỗi đăng nhập");
                txbPassword.Focus();
                return;
            }

            // Login với database
            AccountDTO account = AccountDAO.Instance.Login(userName, password);

            if (account != null)
            {
                // Lưu session
                AppSession.CurrentAccount = account;

                // Mở form chính
                fTableManager fTableManager = new fTableManager();
                this.Hide();
                fTableManager.ShowDialog();
                
                // Khi đóng form chính, logout và hiện lại form login
                AppSession.Logout();
                txbPassword.Text = "";
                this.Show();
            }
            else
            {
                AppTheme.ShowError("Tên đăng nhập hoặc mật khẩu không đúng!", "Lỗi đăng nhập");
                txbPassword.Text = "";
                txbPassword.Focus();
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void fLogin_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                if (!AppTheme.ShowConfirm("Bạn có muốn thoát chương trình không?", "Xác nhận thoát"))
                {
                    e.Cancel = true;
                }
            }
        }

        #endregion
    }
}
