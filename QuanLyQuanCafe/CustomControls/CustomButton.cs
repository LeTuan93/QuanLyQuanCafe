using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace QuanLyQuanCafe.CustomControls
{
    /// <summary>
    /// CUSTOM CONTROL - CustomButton
    /// 
    /// Button với gradient background, rounded corners, và animation effects
    /// Demo các kỹ thuật Owner Draw trong WinForms
    /// </summary>
    public class CustomButton : Button
    {
        #region Fields

        private Color _gradientColor1 = Color.FromArgb(33, 150, 243);
        private Color _gradientColor2 = Color.FromArgb(21, 101, 192);
        private Color _hoverColor1 = Color.FromArgb(66, 165, 245);
        private Color _hoverColor2 = Color.FromArgb(33, 150, 243);
        private Color _pressedColor1 = Color.FromArgb(21, 101, 192);
        private Color _pressedColor2 = Color.FromArgb(13, 71, 161);
        private int _borderRadius = 20;
        private bool _isHovered = false;
        private bool _isPressed = false;

        #endregion

        #region Properties

        [Category("Gradient")]
        [Description("Màu gradient thứ nhất")]
        public Color GradientColor1
        {
            get => _gradientColor1;
            set { _gradientColor1 = value; Invalidate(); }
        }

        [Category("Gradient")]
        [Description("Màu gradient thứ hai")]
        public Color GradientColor2
        {
            get => _gradientColor2;
            set { _gradientColor2 = value; Invalidate(); }
        }

        [Category("Gradient")]
        [Description("Màu hover thứ nhất")]
        public Color HoverColor1
        {
            get => _hoverColor1;
            set { _hoverColor1 = value; Invalidate(); }
        }

        [Category("Gradient")]
        [Description("Màu hover thứ hai")]
        public Color HoverColor2
        {
            get => _hoverColor2;
            set { _hoverColor2 = value; Invalidate(); }
        }

        [Category("Appearance")]
        [Description("Bán kính bo góc")]
        [DefaultValue(20)]
        public int BorderRadius
        {
            get => _borderRadius;
            set { _borderRadius = value; Invalidate(); }
        }

        #endregion

        #region Constructor

        public CustomButton()
        {
            // Thiết lập để tự vẽ
            SetStyle(ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.UserPaint |
                     ControlStyles.DoubleBuffer |
                     ControlStyles.ResizeRedraw, true);

            this.FlatStyle = FlatStyle.Flat;
            this.FlatAppearance.BorderSize = 0;
            this.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.ForeColor = Color.White;
            this.Size = new Size(150, 40);
            this.Cursor = Cursors.Hand;
        }

        #endregion

        #region Override Methods

        protected override void OnPaint(PaintEventArgs pevent)
        {
            Graphics g = pevent.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle rect = new Rectangle(0, 0, Width - 1, Height - 1);

            // Xác định màu gradient dựa trên trạng thái
            Color color1, color2;
            if (_isPressed)
            {
                color1 = _pressedColor1;
                color2 = _pressedColor2;
            }
            else if (_isHovered)
            {
                color1 = _hoverColor1;
                color2 = _hoverColor2;
            }
            else
            {
                color1 = _gradientColor1;
                color2 = _gradientColor2;
            }

            // Vẽ background gradient
            using (GraphicsPath path = CreateRoundedRectangle(rect, _borderRadius))
            {
                using (LinearGradientBrush brush = new LinearGradientBrush(
                    rect, color1, color2, LinearGradientMode.Vertical))
                {
                    g.FillPath(brush, path);
                }

                // Vẽ border nhẹ
                using (Pen pen = new Pen(Color.FromArgb(50, Color.White), 1))
                {
                    g.DrawPath(pen, path);
                }
            }

            // Vẽ text
            TextRenderer.DrawText(g, Text, Font, rect, ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            _isHovered = true;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _isHovered = false;
            _isPressed = false;
            Invalidate();
        }

        protected override void OnMouseDown(MouseEventArgs mevent)
        {
            base.OnMouseDown(mevent);
            _isPressed = true;
            Invalidate();
        }

        protected override void OnMouseUp(MouseEventArgs mevent)
        {
            base.OnMouseUp(mevent);
            _isPressed = false;
            Invalidate();
        }

        #endregion

        #region Helper Methods

        private GraphicsPath CreateRoundedRectangle(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int diameter = radius * 2;

            path.AddArc(rect.X, rect.Y, diameter, diameter, 180, 90);
            path.AddArc(rect.Right - diameter, rect.Y, diameter, diameter, 270, 90);
            path.AddArc(rect.Right - diameter, rect.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(rect.X, rect.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();

            return path;
        }

        #endregion
    }
}
