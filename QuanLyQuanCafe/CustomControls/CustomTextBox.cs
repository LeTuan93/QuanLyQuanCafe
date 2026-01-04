using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace QuanLyQuanCafe.CustomControls
{
    /// <summary>
    /// CUSTOM CONTROL - CustomTextBox
    /// 
    /// Kế thừa từ TextBox và thêm các tính năng:
    /// - Placeholder text (watermark)
    /// - Border color tùy chỉnh
    /// - Focus/Unfocus effects
    /// - Validation với custom events
    /// 
    /// CUSTOM CONTROL khác USER CONTROL:
    /// - Custom Control: Mở rộng từ 1 control có sẵn, có thể thêm vào Toolbox
    /// - Thường override OnPaint để tự vẽ
    /// - Có thể được reuse như native control
    /// </summary>
    public class CustomTextBox : TextBox
    {
        #region Fields

        private string _placeholder = "";
        private Color _placeholderColor = Color.Gray;
        private Color _borderColor = Color.FromArgb(200, 200, 200);
        private Color _focusBorderColor = Color.FromArgb(33, 150, 243);
        private Color _errorBorderColor = Color.FromArgb(244, 67, 54);
        private bool _hasError = false;
        private int _borderRadius = 5;
        private int _borderThickness = 2;

        #endregion

        #region Properties

        /// <summary>
        /// Placeholder text hiển thị khi TextBox trống
        /// </summary>
        [Category("Appearance")]
        [Description("Text hiển thị khi TextBox trống")]
        [DefaultValue("")]
        public string Placeholder
        {
            get => _placeholder;
            set
            {
                _placeholder = value;
                Invalidate();
            }
        }

        /// <summary>
        /// Màu của Placeholder text
        /// </summary>
        [Category("Appearance")]
        [Description("Màu của Placeholder text")]
        public Color PlaceholderColor
        {
            get => _placeholderColor;
            set
            {
                _placeholderColor = value;
                Invalidate();
            }
        }

        /// <summary>
        /// Màu viền mặc định
        /// </summary>
        [Category("Appearance")]
        [Description("Màu viền khi không focus")]
        public Color BorderColor
        {
            get => _borderColor;
            set
            {
                _borderColor = value;
                Invalidate();
            }
        }

        /// <summary>
        /// Màu viền khi focus
        /// </summary>
        [Category("Appearance")]
        [Description("Màu viền khi focus")]
        public Color FocusBorderColor
        {
            get => _focusBorderColor;
            set
            {
                _focusBorderColor = value;
                Invalidate();
            }
        }

        /// <summary>
        /// Màu viền khi có lỗi
        /// </summary>
        [Category("Appearance")]
        [Description("Màu viền khi có lỗi validation")]
        public Color ErrorBorderColor
        {
            get => _errorBorderColor;
            set
            {
                _errorBorderColor = value;
                Invalidate();
            }
        }

        /// <summary>
        /// Trạng thái lỗi
        /// </summary>
        [Category("Behavior")]
        [Description("Đánh dấu TextBox có lỗi validation")]
        [DefaultValue(false)]
        public bool HasError
        {
            get => _hasError;
            set
            {
                _hasError = value;
                Invalidate();
            }
        }

        /// <summary>
        /// Bán kính bo góc
        /// </summary>
        [Category("Appearance")]
        [Description("Bán kính bo góc của viền")]
        [DefaultValue(5)]
        public int BorderRadius
        {
            get => _borderRadius;
            set
            {
                _borderRadius = value;
                Invalidate();
            }
        }

        #endregion

        #region Custom Events

        /// <summary>
        /// Event arguments cho Validation
        /// </summary>
        public class ValidationEventArgs : EventArgs
        {
            public string Text { get; }
            public bool IsValid { get; set; }
            public string ErrorMessage { get; set; }

            public ValidationEventArgs(string text)
            {
                Text = text;
                IsValid = true;
                ErrorMessage = "";
            }
        }

        /// <summary>
        /// Delegate cho Validating event
        /// </summary>
        public delegate void CustomValidatingEventHandler(object sender, ValidationEventArgs e);

        /// <summary>
        /// Event được raise khi cần validate
        /// </summary>
        [Category("Action")]
        [Description("Xảy ra khi cần validate nội dung")]
        public event CustomValidatingEventHandler CustomValidating;

        /// <summary>
        /// Raise validation event
        /// </summary>
        protected virtual void OnCustomValidating(ValidationEventArgs e)
        {
            CustomValidating?.Invoke(this, e);
        }

        #endregion

        #region Constructor

        public CustomTextBox()
        {
            // Thiết lập style
            this.BorderStyle = BorderStyle.None;
            this.Font = new Font("Segoe UI", 10F);
            this.Padding = new Padding(10, 7, 10, 7);

            // Cho phép vẽ background
            SetStyle(ControlStyles.UserPaint, false);
        }

        #endregion

        #region Override Methods

        /// <summary>
        /// Override WndProc để vẽ placeholder và border
        /// </summary>
        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);

            // WM_PAINT
            if (m.Msg == 0x000F)
            {
                using (Graphics g = Graphics.FromHwnd(this.Handle))
                {
                    // Vẽ placeholder nếu text trống
                    if (string.IsNullOrEmpty(Text) && !Focused && !string.IsNullOrEmpty(_placeholder))
                    {
                        TextRenderer.DrawText(g, _placeholder, Font,
                            new Rectangle(2, 1, Width - 4, Height - 2),
                            _placeholderColor, BackColor,
                            TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
                    }
                }
            }

            // WM_NCPAINT - vẽ border
            if (m.Msg == 0x0085 || m.Msg == 0x000F)
            {
                DrawBorder();
            }
        }

        /// <summary>
        /// Override OnEnter (GotFocus)
        /// </summary>
        protected override void OnEnter(EventArgs e)
        {
            base.OnEnter(e);
            Invalidate();
            DrawBorder();
        }

        /// <summary>
        /// Override OnLeave (LostFocus)
        /// </summary>
        protected override void OnLeave(EventArgs e)
        {
            base.OnLeave(e);

            // Trigger validation
            var args = new ValidationEventArgs(Text);
            OnCustomValidating(args);
            HasError = !args.IsValid;

            Invalidate();
            DrawBorder();
        }

        /// <summary>
        /// Override OnTextChanged
        /// </summary>
        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);

            // Clear error khi user bắt đầu nhập
            if (HasError && !string.IsNullOrEmpty(Text))
            {
                HasError = false;
            }

            Invalidate();
        }

        /// <summary>
        /// Override OnResize
        /// </summary>
        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            DrawBorder();
        }

        #endregion

        #region Helper Methods

        /// <summary>
        /// Vẽ border tùy chỉnh
        /// </summary>
        private void DrawBorder()
        {
            if (Parent == null) return;

            // Lấy Graphics từ Parent để vẽ border bên ngoài TextBox
            using (Graphics g = Parent.CreateGraphics())
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;

                // Xác định màu viền
                Color currentBorderColor;
                if (_hasError)
                    currentBorderColor = _errorBorderColor;
                else if (Focused)
                    currentBorderColor = _focusBorderColor;
                else
                    currentBorderColor = _borderColor;

                // Vẽ border
                Rectangle rect = new Rectangle(Location.X - _borderThickness,
                                               Location.Y - _borderThickness,
                                               Width + _borderThickness * 2,
                                               Height + _borderThickness * 2);

                using (Pen pen = new Pen(currentBorderColor, _borderThickness))
                {
                    if (_borderRadius > 0)
                    {
                        using (GraphicsPath path = CreateRoundedRectangle(rect, _borderRadius))
                        {
                            g.DrawPath(pen, path);
                        }
                    }
                    else
                    {
                        g.DrawRectangle(pen, rect);
                    }
                }
            }
        }

        /// <summary>
        /// Tạo rounded rectangle path
        /// </summary>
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

        /// <summary>
        /// Validate TextBox theo các rule phổ biến
        /// </summary>
        public bool ValidateRequired(string errorMessage = "Trường này là bắt buộc")
        {
            if (string.IsNullOrWhiteSpace(Text))
            {
                HasError = true;
                return false;
            }
            HasError = false;
            return true;
        }

        /// <summary>
        /// Validate Email
        /// </summary>
        public bool ValidateEmail(string errorMessage = "Email không hợp lệ")
        {
            if (string.IsNullOrWhiteSpace(Text))
            {
                HasError = true;
                return false;
            }

            try
            {
                var addr = new System.Net.Mail.MailAddress(Text);
                HasError = addr.Address != Text;
                return !HasError;
            }
            catch
            {
                HasError = true;
                return false;
            }
        }

        /// <summary>
        /// Validate độ dài tối thiểu
        /// </summary>
        public bool ValidateMinLength(int minLength)
        {
            HasError = Text.Length < minLength;
            return !HasError;
        }

        /// <summary>
        /// Clear error state
        /// </summary>
        public void ClearError()
        {
            HasError = false;
        }

        #endregion
    }
}
