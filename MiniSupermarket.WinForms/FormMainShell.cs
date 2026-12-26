namespace MiniSupermarket.WinForms
{
    public class FormMainShell : Form
    {
        private static readonly Color Dark = Color.FromArgb(24, 30, 48);
        private static readonly Color Active = Color.FromArgb(41, 100, 180);

        private readonly FlowLayoutPanel menu = new() { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false };
        private readonly Panel panelMainContent = new() { Dock = DockStyle.Fill, BackColor = Color.FromArgb(244, 245, 247) };
        private readonly Label lblTitle = new() { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Font = new Font("Segoe UI", 14F, FontStyle.Bold) };
        private Form? activeForm;

        public FormMainShell()
        {
            Text = "Hệ thống Quản lý Bán lẻ & Tồn kho Siêu thị Mini";
            ClientSize = new Size(1280, 720);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 10F);

            // Gắn token cho mọi form con dùng ApiClientService
            ApiClientService.Client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);

            var sidebar = new Panel { Dock = DockStyle.Left, Width = 230, BackColor = Dark };
            var logo = new Label { Text = "🛒 MiniMart POS", Dock = DockStyle.Top, Height = 60, ForeColor = Color.White, TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 14F, FontStyle.Bold) };
            var btnLogout = CreateButton("🚪 Đăng xuất");
            btnLogout.Dock = DockStyle.Bottom;
            btnLogout.Click += (s, e) => Logout();
            sidebar.Controls.Add(menu);
            sidebar.Controls.Add(logo);
            sidebar.Controls.Add(btnLogout);

            var header = new Panel { Dock = DockStyle.Top, Height = 60, BackColor = Color.White, Padding = new Padding(12, 0, 12, 0) };
            var lblUserInfo = new Label { Dock = DockStyle.Right, Width = 380, TextAlign = ContentAlignment.MiddleRight, Text = $"Nhân viên: {SessionManager.CurrentUsername} | Vai trò: {SessionManager.CurrentRole}" };
            header.Controls.Add(lblTitle);
            header.Controls.Add(lblUserInfo);

            Controls.Add(panelMainContent);
            Controls.Add(header);
            Controls.Add(sidebar);

            AddMenu("🛒 Bán hàng (POS)", "QUẦY BÁN HÀNG (POS)", () => new FormPOS(), "Admin", "Cashier");
            AddMenu("🧾 Đơn hàng", "DANH SÁCH ĐƠN HÀNG", () => new FormOrderHistory(), "Admin", "Cashier");
            AddMenu("📁 Quản lý Danh mục", "QUẢN LÝ NHÓM HÀNG", () => new FormCategoryManagement(), "Admin", "Warehouse");
            AddMenu("📦 Quản lý Sản phẩm", "QUẢN LÝ SẢN PHẨM", () => new FormProductManagement(), "Admin", "Warehouse");
            AddMenu("👥 Quản lý Khách hàng", "QUẢN LÝ KHÁCH HÀNG", () => new FormCustomerManagement(), "Admin", "Cashier");
            AddMenu("📊 Báo cáo Doanh thu", "BÁO CÁO DOANH THU", () => new FormQuickReport(), "Admin");
            AddMenu("🛡 Quản trị Tài khoản", "QUẢN TRỊ TÀI KHOẢN", () => new FormUserManagement(), "Admin");

            Load += (s, e) => OpenDefault();
        }

        private static Button CreateButton(string text)
        {
            var button = new Button { Text = text, Width = 230, Height = 45, Margin = Padding.Empty, FlatStyle = FlatStyle.Flat, ForeColor = Color.White, BackColor = Dark, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(12, 0, 0, 0) };
            button.FlatAppearance.BorderSize = 0;
            return button;
        }

        private static bool HasRole(string[] roles)
            => roles.Contains(SessionManager.CurrentRole, StringComparer.OrdinalIgnoreCase);

        private void AddMenu(string text, string title, Func<Form> create, params string[] roles)
        {
            if (!HasRole(roles)) return; // lớp 1: không tạo nút cho vai trò không có quyền

            var button = CreateButton(text);
            button.Tag = title;
            button.Click += (s, e) =>
            {
                if (!HasRole(roles)) // lớp 2: kiểm tra lại khi bấm
                {
                    MessageBox.Show("Bạn không có quyền truy cập chức năng này!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return;
                }
                OpenChild(create(), title, button);
            };
            menu.Controls.Add(button);
        }

        private void OpenDefault()
        {
            // Admin mở Danh mục, Cashier mở POS, Warehouse mở Sản phẩm
            string key = SessionManager.CurrentRole.ToUpper() switch
            {
                "ADMIN" => "QUẢN LÝ NHÓM HÀNG",
                "CASHIER" => "QUẦY BÁN HÀNG (POS)",
                "WAREHOUSE" => "QUẢN LÝ SẢN PHẨM",
                _ => ""
            };
            menu.Controls.OfType<Button>().FirstOrDefault(b => (string?)b.Tag == key)?.PerformClick();
        }

        private void OpenChild(Form child, string title, Button sender)
        {
            activeForm?.Close();
            activeForm = child;
            foreach (var b in menu.Controls.OfType<Button>()) b.BackColor = Dark;
            sender.BackColor = Active;
            lblTitle.Text = title;

            child.TopLevel = false;
            child.FormBorderStyle = FormBorderStyle.None;
            child.MinimumSize = Size.Empty;
            child.Dock = DockStyle.Fill;
            panelMainContent.Controls.Clear();
            panelMainContent.Controls.Add(child);
            child.Show();
        }

        private void Logout()
        {
            if (MessageBox.Show("Đăng xuất phiên làm việc?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            SessionManager.JwtToken = string.Empty;
            SessionManager.CurrentUsername = string.Empty;
            SessionManager.CurrentRole = string.Empty;
            DialogResult = DialogResult.Retry; // Program.cs sẽ mở lại FormLogin
            Close();
        }
    }
}