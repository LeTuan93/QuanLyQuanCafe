using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using QuanLyQuanCafe.DTO;

namespace QuanLyQuanCafe.UserControls
{
    /// <summary>
    /// USER CONTROL - ucTableButton
    /// 
    /// USER CONTROL vs CUSTOM CONTROL:
    /// - User Control: Kế thừa từ UserControl, tổ hợp nhiều controls có sẵn
    /// - Custom Control: Kế thừa từ Control hoặc control cụ thể, tự vẽ hoàn toàn
    /// 
    /// User Control này hiển thị một bàn trong quán cafe với:
    /// - Tên bàn
    /// - Trạng thái (Trống/Có người) với màu sắc khác nhau
    /// - Custom events khi click
    /// </summary>
    public partial class ucTableButton : UserControl
    {
        #region Fields

        private TableDTO _tableData;
        private bool _isHovered = false;
        private bool _isPressed = false;

        // Colors
        private Color _emptyColor = Color.FromArgb(76, 175, 80);      // Green
        private Color _occupiedColor = Color.FromArgb(255, 152, 0);   // Orange
        private Color _hoverColor = Color.FromArgb(33, 150, 243);     // Blue
        private Color _borderColor = Color.FromArgb(66, 66, 66);

        #endregion

        #region Properties

        /// <summary>
        /// Dữ liệu bàn
        /// </summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public TableDTO TableData
        {
            get => _tableData;
            set
            {
                _tableData = value;
                UpdateDisplay();
            }
        }

        /// <summary>
        /// Màu khi bàn trống
        /// </summary>
        [Category("Appearance")]
        [Description("Màu nền khi bàn trống")]
        public Color EmptyColor
        {
            get => _emptyColor;
            set { _emptyColor = value; Invalidate(); }
        }

        /// <summary>
        /// Màu khi bàn có người
        /// </summary>
        [Category("Appearance")]
        [Description("Màu nền khi bàn có người")]
        public Color OccupiedColor
        {
            get => _occupiedColor;
            set { _occupiedColor = value; Invalidate(); }
        }

        #endregion

        #region Custom Events

        /// <summary>
        /// Event arguments cho TableClick event
        /// </summary>
        public class TableClickEventArgs : EventArgs
        {
            public TableDTO Table { get; }
            public MouseButtons Button { get; }

            public TableClickEventArgs(TableDTO table, MouseButtons button)
            {
                Table = table;
                Button = button;
            }
        }

        /// <summary>
        /// Delegate cho TableClick event
        /// </summary>
        public delegate void TableClickEventHandler(object sender, TableClickEventArgs e);

        /// <summary>
        /// Event được raise khi click vào bàn
        /// </summary>
        [Category("Action")]
        [Description("Xảy ra khi click vào bàn")]
        public event TableClickEventHandler TableClick;

        /// <summary>
        /// Phương thức raise event (Virtual để có thể override)
        /// </summary>
        protected virtual void OnTableClick(TableClickEventArgs e)
        {
            TableClick?.Invoke(this, e);
        }

        #endregion

        #region Constructor

        public ucTableButton()
        {
            InitializeComponent();

            // Enable double buffering để giảm flickering
            this.SetStyle(ControlStyles.AllPaintingInWmPaint |
                         ControlStyles.UserPaint |
                         ControlStyles.DoubleBuffer |
                         ControlStyles.ResizeRedraw, true);

            this.Size = new Size(100, 100);
            this.Cursor = Cursors.Hand;
        }

        /// <summary>
        /// Constructor với dữ liệu bàn
        /// </summary>
        public ucTableButton(TableDTO table) : this()
        {
            TableData = table;
        }

        #endregion

        #region Override Methods

        /// <summary>
        /// Override OnPaint để tự vẽ control
        /// </summary>
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle rect = new Rectangle(2, 2, Width - 4, Height - 4);
            
            // Determine background color
            Color bgColor;
            if (_isPressed)
            {
                bgColor = ControlPaint.Dark(_hoverColor);
            }
            else if (_isHovered)
            {
                bgColor = _hoverColor;
            }
            else if (_tableData != null && !_tableData.IsEmpty)
            {
                bgColor = _occupiedColor;
            }
            else
            {
                bgColor = _emptyColor;
            }

            // Draw rounded rectangle background
            using (GraphicsPath path = CreateRoundedRectangle(rect, 15))
            {
                using (SolidBrush brush = new SolidBrush(bgColor))
                {
                    g.FillPath(brush, path);
                }

                using (Pen pen = new Pen(_borderColor, 2))
                {
                    g.DrawPath(pen, path);
                }
            }

            // Draw table name
            string tableName = _tableData?.Name ?? "Bàn";
            string status = _tableData?.Status ?? "Trống";

            using (Font nameFont = new Font("Segoe UI", 12, FontStyle.Bold))
            using (Font statusFont = new Font("Segoe UI", 9, FontStyle.Regular))
            using (SolidBrush textBrush = new SolidBrush(Color.White))
            {
                StringFormat sf = new StringFormat
                {
                    Alignment = StringAlignment.Center,
                    LineAlignment = StringAlignment.Center
                };

                // Draw name
                RectangleF nameRect = new RectangleF(0, Height / 2 - 20, Width, 25);
                g.DrawString(tableName, nameFont, textBrush, nameRect, sf);

                // Draw status
                RectangleF statusRect = new RectangleF(0, Height / 2 + 5, Width, 20);
                g.DrawString(status, statusFont, textBrush, statusRect, sf);
            }
        }

        /// <summary>
        /// Mouse enter - hover effect
        /// </summary>
        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            _isHovered = true;
            Invalidate();
        }

        /// <summary>
        /// Mouse leave - remove hover effect
        /// </summary>
        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _isHovered = false;
            _isPressed = false;
            Invalidate();
        }

        /// <summary>
        /// Mouse down - press effect
        /// </summary>
        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            _isPressed = true;
            Invalidate();
        }

        /// <summary>
        /// Mouse up - raise TableClick event
        /// </summary>
        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            _isPressed = false;
            Invalidate();

            // Raise custom event
            if (_tableData != null)
            {
                OnTableClick(new TableClickEventArgs(_tableData, e.Button));
            }
        }

        #endregion

        #region Helper Methods

        /// <summary>
        /// Tạo GraphicsPath cho rounded rectangle
        /// </summary>
        private GraphicsPath CreateRoundedRectangle(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();

            path.AddArc(rect.X, rect.Y, radius, radius, 180, 90);
            path.AddArc(rect.Right - radius, rect.Y, radius, radius, 270, 90);
            path.AddArc(rect.Right - radius, rect.Bottom - radius, radius, radius, 0, 90);
            path.AddArc(rect.X, rect.Bottom - radius, radius, radius, 90, 90);
            path.CloseFigure();

            return path;
        }

        /// <summary>
        /// Cập nhật hiển thị khi dữ liệu thay đổi
        /// </summary>
        private void UpdateDisplay()
        {
            Invalidate();
        }

        /// <summary>
        /// Cập nhật trạng thái bàn
        /// </summary>
        public void SetStatus(string status)
        {
            if (_tableData != null)
            {
                _tableData.Status = status;
                UpdateDisplay();
            }
        }

        #endregion
    }
}
