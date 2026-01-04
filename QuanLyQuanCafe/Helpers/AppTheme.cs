using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace QuanLyQuanCafe.Helpers
{
    /// <summary>
    /// Quản lý Theme/Style thống nhất cho toàn ứng dụng
    /// </summary>
    public static class AppTheme
    {
        #region Colors - Màu sắc chính

        // Primary Colors
        public static Color PrimaryColor = Color.FromArgb(62, 120, 138);      // Teal đậm
        public static Color PrimaryDark = Color.FromArgb(45, 90, 105);        // Teal tối
        public static Color PrimaryLight = Color.FromArgb(90, 150, 170);      // Teal sáng

        // Secondary Colors
        public static Color SecondaryColor = Color.FromArgb(255, 152, 0);     // Orange
        public static Color AccentColor = Color.FromArgb(76, 175, 80);        // Green

        // Background Colors
        public static Color BackgroundLight = Color.FromArgb(245, 245, 245);  // Xám nhạt
        public static Color BackgroundDark = Color.FromArgb(38, 50, 56);      // Xám đậm
        public static Color CardBackground = Color.White;

        // Text Colors
        public static Color TextPrimary = Color.FromArgb(33, 33, 33);         // Đen mờ
        public static Color TextSecondary = Color.FromArgb(117, 117, 117);    // Xám
        public static Color TextLight = Color.White;

        // Status Colors
        public static Color SuccessColor = Color.FromArgb(76, 175, 80);       // Green
        public static Color WarningColor = Color.FromArgb(255, 193, 7);       // Yellow
        public static Color ErrorColor = Color.FromArgb(244, 67, 54);         // Red
        public static Color InfoColor = Color.FromArgb(33, 150, 243);         // Blue

        // Table Status Colors
        public static Color TableEmpty = Color.FromArgb(76, 175, 80);         // Green - Trống
        public static Color TableOccupied = Color.FromArgb(255, 152, 0);      // Orange - Có người

        #endregion

        #region Fonts - Font chữ

        public static Font FontTitle = new Font("Segoe UI", 18F, FontStyle.Bold);
        public static Font FontSubtitle = new Font("Segoe UI", 14F, FontStyle.Bold);
        public static Font FontNormal = new Font("Segoe UI", 10F, FontStyle.Regular);
        public static Font FontSmall = new Font("Segoe UI", 9F, FontStyle.Regular);
        public static Font FontButton = new Font("Segoe UI", 10F, FontStyle.Bold);
        public static Font FontMenuItem = new Font("Segoe UI", 10F, FontStyle.Regular);

        // Alias cho compatibility
        public static Font HeaderFont => FontTitle;
        public static Font SubHeaderFont => FontSubtitle;
        public static Font DefaultFont => FontNormal;

        // Thêm colors alias
        public static Color DisabledColor = Color.FromArgb(158, 158, 158);  // Grey

        #endregion

        #region Apply Theme Methods

        /// <summary>
        /// Áp dụng theme cho Form
        /// </summary>
        public static void ApplyThemeToForm(Form form)
        {
            form.BackColor = BackgroundLight;
            form.Font = FontNormal;
            form.ForeColor = TextPrimary;
        }

        /// <summary>
        /// Áp dụng style cho Button chính
        /// </summary>
        public static void ApplyPrimaryButton(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = PrimaryColor;
            btn.ForeColor = TextLight;
            btn.Font = FontButton;
            btn.Cursor = Cursors.Hand;

            // Hover effect
            btn.MouseEnter += (s, e) => btn.BackColor = PrimaryLight;
            btn.MouseLeave += (s, e) => btn.BackColor = PrimaryColor;
        }

        /// <summary>
        /// Áp dụng style cho Button phụ
        /// </summary>
        public static void ApplySecondaryButton(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = PrimaryColor;
            btn.BackColor = CardBackground;
            btn.ForeColor = PrimaryColor;
            btn.Font = FontButton;
            btn.Cursor = Cursors.Hand;

            btn.MouseEnter += (s, e) => { btn.BackColor = PrimaryColor; btn.ForeColor = TextLight; };
            btn.MouseLeave += (s, e) => { btn.BackColor = CardBackground; btn.ForeColor = PrimaryColor; };
        }

        /// <summary>
        /// Áp dụng style cho Button Success
        /// </summary>
        public static void ApplySuccessButton(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = SuccessColor;
            btn.ForeColor = TextLight;
            btn.Font = FontButton;
            btn.Cursor = Cursors.Hand;

            btn.MouseEnter += (s, e) => btn.BackColor = Color.FromArgb(100, 200, 100);
            btn.MouseLeave += (s, e) => btn.BackColor = SuccessColor;
        }

        /// <summary>
        /// Áp dụng style cho Button Danger
        /// </summary>
        public static void ApplyDangerButton(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = ErrorColor;
            btn.ForeColor = TextLight;
            btn.Font = FontButton;
            btn.Cursor = Cursors.Hand;

            btn.MouseEnter += (s, e) => btn.BackColor = Color.FromArgb(255, 100, 100);
            btn.MouseLeave += (s, e) => btn.BackColor = ErrorColor;
        }

        /// <summary>
        /// Áp dụng style cho TextBox
        /// </summary>
        public static void ApplyTextBox(TextBox txt)
        {
            txt.BorderStyle = BorderStyle.FixedSingle;
            txt.Font = FontNormal;
            txt.BackColor = CardBackground;
        }

        /// <summary>
        /// Áp dụng style cho ComboBox
        /// </summary>
        public static void ApplyComboBox(ComboBox cmb)
        {
            cmb.FlatStyle = FlatStyle.Flat;
            cmb.Font = FontNormal;
            cmb.BackColor = CardBackground;
        }

        /// <summary>
        /// Áp dụng style cho DataGridView
        /// </summary>
        public static void ApplyDataGridView(DataGridView dgv)
        {
            dgv.BorderStyle = BorderStyle.None;
            dgv.BackgroundColor = CardBackground;
            dgv.GridColor = Color.FromArgb(230, 230, 230);
            dgv.Font = FontNormal;

            // Header style
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = PrimaryColor;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = TextLight;
            dgv.ColumnHeadersDefaultCellStyle.Font = FontButton;
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.ColumnHeadersHeight = 40;

            // Row style
            dgv.DefaultCellStyle.SelectionBackColor = PrimaryLight;
            dgv.DefaultCellStyle.SelectionForeColor = TextLight;
            dgv.RowTemplate.Height = 35;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 250, 250);

            // Other settings
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        /// <summary>
        /// Áp dụng style cho ListView
        /// </summary>
        public static void ApplyListView(ListView lv)
        {
            lv.View = View.Details;
            lv.FullRowSelect = true;
            lv.GridLines = true;
            lv.Font = FontNormal;
            lv.BackColor = CardBackground;
        }

        /// <summary>
        /// Áp dụng style cho MenuStrip
        /// </summary>
        public static void ApplyMenuStrip(MenuStrip menu)
        {
            menu.BackColor = PrimaryDark;
            menu.ForeColor = TextLight;
            menu.Font = FontMenuItem;
            menu.Renderer = new CustomMenuRenderer();
        }

        /// <summary>
        /// Áp dụng style cho Panel header
        /// </summary>
        public static void ApplyHeaderPanel(Panel panel)
        {
            panel.BackColor = PrimaryColor;
        }

        /// <summary>
        /// Áp dụng style cho Panel card
        /// </summary>
        public static void ApplyCardPanel(Panel panel)
        {
            panel.BackColor = CardBackground;
            panel.Padding = new Padding(10);
        }

        /// <summary>
        /// Áp dụng style cho Label tiêu đề
        /// </summary>
        public static void ApplyTitleLabel(Label lbl)
        {
            lbl.Font = FontTitle;
            lbl.ForeColor = TextPrimary;
        }

        /// <summary>
        /// Áp dụng style cho Label phụ đề
        /// </summary>
        public static void ApplySubtitleLabel(Label lbl)
        {
            lbl.Font = FontSubtitle;
            lbl.ForeColor = TextSecondary;
        }

        #endregion

        #region Helper Methods

        /// <summary>
        /// Tạo rounded panel
        /// </summary>
        public static void MakeRoundedPanel(Panel panel, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            path.AddArc(0, 0, radius, radius, 180, 90);
            path.AddArc(panel.Width - radius, 0, radius, radius, 270, 90);
            path.AddArc(panel.Width - radius, panel.Height - radius, radius, radius, 0, 90);
            path.AddArc(0, panel.Height - radius, radius, radius, 90, 90);
            path.CloseAllFigures();
            panel.Region = new Region(path);
        }

        /// <summary>
        /// Format tiền VND
        /// </summary>
        public static string FormatCurrency(double amount)
        {
            return string.Format("{0:N0} VNĐ", amount);
        }

        /// <summary>
        /// Hiển thị thông báo thành công
        /// </summary>
        public static void ShowSuccess(string message, string title = "Thành công")
        {
            MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>
        /// Hiển thị thông báo lỗi
        /// </summary>
        public static void ShowError(string message, string title = "Lỗi")
        {
            MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        /// <summary>
        /// Hiển thị xác nhận
        /// </summary>
        public static bool ShowConfirm(string message, string title = "Xác nhận")
        {
            return MessageBox.Show(message, title, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }

        #endregion
    }

    /// <summary>
    /// Custom Menu Renderer cho theme đẹp hơn
    /// </summary>
    public class CustomMenuRenderer : ToolStripProfessionalRenderer
    {
        public CustomMenuRenderer() : base(new CustomMenuColors()) { }
    }

    public class CustomMenuColors : ProfessionalColorTable
    {
        public override Color MenuItemSelected => AppTheme.PrimaryLight;
        public override Color MenuItemSelectedGradientBegin => AppTheme.PrimaryLight;
        public override Color MenuItemSelectedGradientEnd => AppTheme.PrimaryLight;
        public override Color MenuItemBorder => AppTheme.PrimaryLight;
        public override Color MenuBorder => AppTheme.PrimaryDark;
        public override Color ToolStripDropDownBackground => AppTheme.PrimaryDark;
        public override Color ImageMarginGradientBegin => AppTheme.PrimaryDark;
        public override Color ImageMarginGradientMiddle => AppTheme.PrimaryDark;
        public override Color ImageMarginGradientEnd => AppTheme.PrimaryDark;
    }
}
