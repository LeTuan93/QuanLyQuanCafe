using System;

namespace QuanLyQuanCafe.Documentation
{
    /// <summary>
    /// ============================================================
    /// TÀI LIỆU KIẾN THỨC PHỎNG VẤN WINFORMS
    /// Dành cho vị trí .NET Developer (C#) - Hệ thống kế toán Nhật Bản
    /// ============================================================
    /// </summary>
    public static class InterviewKnowledge
    {
        #region 1. FORM LIFECYCLE - Vòng đời Form

        /*
        ╔══════════════════════════════════════════════════════════════╗
        ║               FORM LIFECYCLE (Vòng đời Form)                 ║
        ╠══════════════════════════════════════════════════════════════╣
        ║                                                              ║
        ║  🟢 KHỞI TẠO FORM (Startup):                                 ║
        ║  ┌─────────────────────────────────────────────────────────┐ ║
        ║  │ 1. Constructor      - Khởi tạo object                   │ ║
        ║  │ 2. HandleCreated    - Window handle được tạo            │ ║
        ║  │ 3. BindingContextChanged - Context binding thay đổi     │ ║
        ║  │ 4. Load ⭐          - Load data, setup UI (1 lần)       │ ║
        ║  │ 5. VisibleChanged   - Visible = true                    │ ║
        ║  │ 6. Activated        - Form được focus                   │ ║
        ║  │ 7. Shown ⭐         - Form đã hiển thị hoàn toàn (1 lần)│ ║
        ║  └─────────────────────────────────────────────────────────┘ ║
        ║                                                              ║
        ║  🔴 ĐÓNG FORM (Closing):                                     ║
        ║  ┌─────────────────────────────────────────────────────────┐ ║
        ║  │ 1. FormClosing ⭐   - CÓ THỂ CANCEL (hỏi save)          │ ║
        ║  │ 2. FormClosed       - Form đã đóng, cleanup             │ ║
        ║  │ 3. Deactivate       - Mất focus                         │ ║
        ║  │ 4. VisibleChanged   - Visible = false                   │ ║
        ║  │ 5. HandleDestroyed  - Handle bị hủy                     │ ║
        ║  │ 6. Dispose          - Giải phóng resources              │ ║
        ║  └─────────────────────────────────────────────────────────┘ ║
        ║                                                              ║
        ║  ⭐ = Events quan trọng cần nhớ                              ║
        ╚══════════════════════════════════════════════════════════════╝

        CÂU HỎI PHỎNG VẤN:
        Q: Sự khác nhau giữa Load và Shown?
        A: - Load: Chạy TRƯỚC khi form hiển thị, dùng để load data
           - Shown: Chạy SAU khi form đã render xong, dùng để focus, animation
           - Cả 2 chỉ chạy 1 lần

        Q: Làm sao để confirm trước khi đóng form?
        A: Sử dụng FormClosing event với e.Cancel = true để hủy việc đóng
        */

        #endregion

        #region 2. CONTROL EVENTS ORDER - Thứ tự Events của Control

        /*
        ╔══════════════════════════════════════════════════════════════╗
        ║            CONTROL EVENTS ORDER (Thứ tự Events)              ║
        ╠══════════════════════════════════════════════════════════════╣
        ║                                                              ║
        ║  📥 FOCUS VÀO CONTROL:                                       ║
        ║  ┌─────────────────────────────────────────────────────────┐ ║
        ║  │ 1. Enter            - Control được chọn                 │ ║
        ║  │ 2. GotFocus         - Nhận focus                        │ ║
        ║  └─────────────────────────────────────────────────────────┘ ║
        ║                                                              ║
        ║  📤 RỜI KHỎI CONTROL:                                        ║
        ║  ┌─────────────────────────────────────────────────────────┐ ║
        ║  │ 1. Leave            - Rời khỏi control                  │ ║
        ║  │ 2. Validating       - Đang validate (có thể cancel)     │ ║
        ║  │ 3. Validated        - Đã validate xong                  │ ║
        ║  │ 4. LostFocus        - Mất focus                         │ ║
        ║  └─────────────────────────────────────────────────────────┘ ║
        ║                                                              ║
        ║  ⌨️ KEYBOARD EVENTS:                                         ║
        ║  ┌─────────────────────────────────────────────────────────┐ ║
        ║  │ 1. KeyDown          - Phím được nhấn xuống              │ ║
        ║  │ 2. KeyPress         - Ký tự được nhập (có thể cancel)   │ ║
        ║  │ 3. KeyUp            - Phím được nhả ra                  │ ║
        ║  └─────────────────────────────────────────────────────────┘ ║
        ║                                                              ║
        ║  🖱️ MOUSE EVENTS:                                            ║
        ║  ┌─────────────────────────────────────────────────────────┐ ║
        ║  │ MouseEnter → MouseMove → MouseDown → Click →            │ ║
        ║  │ MouseUp → MouseLeave                                    │ ║
        ║  │                                                         │ ║
        ║  │ Double Click: MouseDown → Click → MouseUp →             │ ║
        ║  │               MouseDown → DoubleClick → MouseUp         │ ║
        ║  └─────────────────────────────────────────────────────────┘ ║
        ╚══════════════════════════════════════════════════════════════╝

        CÂU HỎI PHỎNG VẤN:
        Q: Làm sao chặn user nhập ký tự không hợp lệ?
        A: Sử dụng KeyPress event, set e.Handled = true để chặn

        Q: Sự khác nhau giữa KeyDown và KeyPress?
        A: - KeyDown: Detect tất cả phím (kể cả Ctrl, Alt, F1...)
           - KeyPress: Chỉ detect phím có ký tự (a-z, 0-9, ...)
        */

        #endregion

        #region 3. USER CONTROL vs CUSTOM CONTROL

        /*
        ╔══════════════════════════════════════════════════════════════╗
        ║           USER CONTROL vs CUSTOM CONTROL                     ║
        ╠══════════════════════════════════════════════════════════════╣
        ║                                                              ║
        ║  📦 USER CONTROL:                                            ║
        ║  ┌─────────────────────────────────────────────────────────┐ ║
        ║  │ • Kế thừa từ: UserControl                               │ ║
        ║  │ • Cách tạo: Kéo thả controls có sẵn vào                 │ ║
        ║  │ • File: .cs + .Designer.cs + .resx                      │ ║
        ║  │ • Ưu điểm: Dễ tạo, nhanh, kết hợp nhiều controls       │ ║
        ║  │ • Nhược điểm: Khó tùy chỉnh giao diện sâu              │ ║
        ║  │ • Ví dụ: ucTableButton (kết hợp Label + Panel)         │ ║
        ║  └─────────────────────────────────────────────────────────┘ ║
        ║                                                              ║
        ║  🎨 CUSTOM CONTROL:                                          ║
        ║  ┌─────────────────────────────────────────────────────────┐ ║
        ║  │ • Kế thừa từ: Control hoặc control cụ thể (Button...)  │ ║
        ║  │ • Cách tạo: Override OnPaint, tự vẽ hoàn toàn          │ ║
        ║  │ • File: Chỉ .cs                                        │ ║
        ║  │ • Ưu điểm: Tùy chỉnh hoàn toàn, nhẹ hơn               │ ║
        ║  │ • Nhược điểm: Khó hơn, cần biết GDI+                   │ ║
        ║  │ • Ví dụ: CustomTextBox (TextBox với placeholder)       │ ║
        ║  └─────────────────────────────────────────────────────────┘ ║
        ║                                                              ║
        ║  🔑 KHI NÀO DÙNG GÌ:                                         ║
        ║  • User Control: Tổ hợp nhiều controls, logic phức tạp    ║
        ║  • Custom Control: Thay đổi giao diện, tự vẽ              ║
        ╚══════════════════════════════════════════════════════════════╝

        CÂU HỎI PHỎNG VẤN:
        Q: Sự khác nhau giữa User Control và Custom Control?
        A: User Control = Tổ hợp controls có sẵn
           Custom Control = Kế thừa và tự vẽ

        Q: Khi nào override OnPaint?
        A: Khi muốn tùy chỉnh giao diện control, vẽ bằng GDI+
        */

        #endregion

        #region 4. DESIGN PATTERNS TRONG DỰ ÁN

        /*
        ╔══════════════════════════════════════════════════════════════╗
        ║              DESIGN PATTERNS ĐƯỢC SỬ DỤNG                    ║
        ╠══════════════════════════════════════════════════════════════╣
        ║                                                              ║
        ║  1️⃣ SINGLETON PATTERN:                                       ║
        ║  ┌─────────────────────────────────────────────────────────┐ ║
        ║  │ • Mục đích: Đảm bảo chỉ có 1 instance duy nhất         │ ║
        ║  │ • Áp dụng: DataProvider, các DAO classes               │ ║
        ║  │ • Cách implement:                                       │ ║
        ║  │   private static readonly T _instance = new T();       │ ║
        ║  │   public static T Instance => _instance;               │ ║
        ║  │   private T() { } // Private constructor               │ ║
        ║  └─────────────────────────────────────────────────────────┘ ║
        ║                                                              ║
        ║  2️⃣ DAO PATTERN (Data Access Object):                        ║
        ║  ┌─────────────────────────────────────────────────────────┐ ║
        ║  │ • Mục đích: Tách biệt logic truy cập data với UI       │ ║
        ║  │ • Áp dụng: TableDAO, AccountDAO, FoodDAO...            │ ║
        ║  │ • Lợi ích: Dễ maintain, test, thay đổi database        │ ║
        ║  └─────────────────────────────────────────────────────────┘ ║
        ║                                                              ║
        ║  3️⃣ DTO PATTERN (Data Transfer Object):                      ║
        ║  ┌─────────────────────────────────────────────────────────┐ ║
        ║  │ • Mục đích: Đóng gói data để truyền giữa các layers    │ ║
        ║  │ • Áp dụng: TableDTO, AccountDTO, FoodDTO...            │ ║
        ║  │ • Đặc điểm: Chỉ có properties, không có logic          │ ║
        ║  └─────────────────────────────────────────────────────────┘ ║
        ║                                                              ║
        ║  4️⃣ 3-LAYER ARCHITECTURE:                                    ║
        ║  ┌─────────────────────────────────────────────────────────┐ ║
        ║  │        ┌─────────────┐                                  │ ║
        ║  │        │ Presentation│  ← Forms, User Controls         │ ║
        ║  │        │   Layer     │                                  │ ║
        ║  │        └──────┬──────┘                                  │ ║
        ║  │               │                                         │ ║
        ║  │        ┌──────▼──────┐                                  │ ║
        ║  │        │  Business   │  ← DAO (có thể thêm BUS layer)  │ ║
        ║  │        │   Layer     │                                  │ ║
        ║  │        └──────┬──────┘                                  │ ║
        ║  │               │                                         │ ║
        ║  │        ┌──────▼──────┐                                  │ ║
        ║  │        │    Data     │  ← DataProvider                  │ ║
        ║  │        │   Layer     │                                  │ ║
        ║  │        └─────────────┘                                  │ ║
        ║  └─────────────────────────────────────────────────────────┘ ║
        ╚══════════════════════════════════════════════════════════════╝
        */

        #endregion

        #region 5. ADO.NET - Kết nối Database

        /*
        ╔══════════════════════════════════════════════════════════════╗
        ║                    ADO.NET BASICS                            ║
        ╠══════════════════════════════════════════════════════════════╣
        ║                                                              ║
        ║  📌 CÁC CLASS CHÍNH:                                         ║
        ║  • SqlConnection - Kết nối đến SQL Server                   ║
        ║  • SqlCommand    - Thực thi câu lệnh SQL                    ║
        ║  • SqlDataReader - Đọc data theo từng dòng (forward-only)   ║
        ║  • SqlDataAdapter- Fill DataSet/DataTable                   ║
        ║  • DataTable     - Lưu trữ data trong bộ nhớ                ║
        ║                                                              ║
        ║  📌 CÁC METHOD:                                              ║
        ║  • ExecuteQuery     - SELECT, trả về DataTable              ║
        ║  • ExecuteNonQuery  - INSERT/UPDATE/DELETE, trả về int      ║
        ║  • ExecuteScalar    - Trả về giá trị đơn (COUNT, MAX...)    ║
        ║                                                              ║
        ║  📌 STORED PROCEDURE:                                        ║
        ║  • Dùng USP_GetListBillByDate để thống kê doanh thu.        ║
        ║  • Ưu điểm: Pre-compiled, bảo mật, giảm tải network.        ║
        ║                                                              ║
        ║  📌 BEST PRACTICES:                                          ║
        ║  • Luôn dùng using statement                                ║
        ║  • Dùng parameterized queries để tránh SQL Injection        ║
        ║  • Connection string trong App.config                       ║
        ╚══════════════════════════════════════════════════════════════╝
        
        // VÍ DỤ CODE:
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            conn.Open();
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                // ExecuteNonQuery, ExecuteReader, ExecuteScalar
            }
        }
        */

        #endregion

        #region 6. OWNER DRAW - Tự vẽ Control

        /*
        ╔══════════════════════════════════════════════════════════════╗
        ║                    OWNER DRAW                                ║
        ╠══════════════════════════════════════════════════════════════╣
        ║                                                              ║
        ║  📌 KHÁI NIỆM:                                               ║
        ║  Owner Draw = Tự vẽ giao diện control thay vì để Windows vẽ║
        ║                                                              ║
        ║  📌 CÁC BƯỚC:                                                ║
        ║  1. Set ControlStyles.UserPaint = true                      ║
        ║  2. Override OnPaint(PaintEventArgs e)                      ║
        ║  3. Sử dụng Graphics object để vẽ                          ║
        ║                                                              ║
        ║  📌 GDI+ OBJECTS:                                            ║
        ║  • Graphics      - Canvas để vẽ                             ║
        ║  • Pen           - Vẽ đường                                 ║
        ║  • Brush         - Tô màu                                   ║
        ║  • Font          - Định dạng chữ                            ║
        ║  • GraphicsPath  - Đường path phức tạp (rounded rect...)   ║
        ║                                                              ║
        ║  📌 VÍ DỤ:                                                   ║
        ║  protected override void OnPaint(PaintEventArgs e)          ║
        ║  {                                                           ║
        ║      Graphics g = e.Graphics;                                ║
        ║      g.SmoothingMode = SmoothingMode.AntiAlias;             ║
        ║      g.FillRectangle(Brushes.Blue, ClientRectangle);        ║
        ║      g.DrawString("Hello", Font, Brushes.White, 10, 10);    ║
        ║  }                                                           ║
        ╚══════════════════════════════════════════════════════════════╝
        */

        #endregion

        #region 7. CÂU HỎI PHỎNG VẤN THƯỜNG GẶP

        /*
        ╔══════════════════════════════════════════════════════════════╗
        ║           CÂU HỎI PHỎNG VẤN THƯỜNG GẶP                       ║
        ╠══════════════════════════════════════════════════════════════╣
        
        Q1: Thứ tự events khi mở form?
        A1: Constructor → Load → Shown
        
        Q2: Sự khác nhau Show() và ShowDialog()?
        A2: - Show(): Mở form không modal, có thể tương tác form khác
            - ShowDialog(): Mở form modal, phải đóng mới tương tác được
        
        Q3: Sự khác nhau Close() và Dispose()?
        A3: - Close(): Đóng form, trigger FormClosing/FormClosed
            - Dispose(): Giải phóng resources, không trigger events
        
        Q4: Làm sao truyền data giữa các form?
        A4: - Property: form2.Data = value
            - Constructor: new Form2(data)
            - Events: Form2.OnDataChanged += ...
        
        Q5: Double buffering là gì?
        A5: Kỹ thuật vẽ vào buffer trước khi hiển thị, giảm flickering
            SetStyle(ControlStyles.DoubleBuffer, true);
        
        Q6: Sự khác nhau DataGridView và ListView?
        A6: - DataGridView: Hiển thị data dạng bảng, hỗ trợ edit
            - ListView: Hiển thị list, nhiều view mode (List, Details...)
        
        Q7: Anchor vs Dock?
        A7: - Anchor: Giữ khoảng cách với cạnh cha
            - Dock: Dính vào cạnh cha, fill không gian
        
        ╚══════════════════════════════════════════════════════════════╝
        */

        #endregion
    }
}
