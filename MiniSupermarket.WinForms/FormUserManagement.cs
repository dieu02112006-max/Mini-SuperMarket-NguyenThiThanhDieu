using System.Net.Http.Json;

namespace MiniSupermarket.WinForms
{
    public class UserDto
    {
        public int Id { get; set; }
        public string Username { get; set; } = "";
        public string FullName { get; set; } = "";
        public string Role { get; set; } = "";
        public bool IsActive { get; set; }
    }

    public class FormUserManagement : Form
    {
        private readonly DataGridView dgvUsers = new() { Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor = Color.White };
        private readonly TextBox txtUsername = new() { Width = 150, PlaceholderText = "Tên đăng nhập" };
        private readonly TextBox txtFullName = new() { Width = 180, PlaceholderText = "Họ tên" };
        private readonly TextBox txtPassword = new() { Width = 150, PlaceholderText = "Mật khẩu", UseSystemPasswordChar = true };
        private readonly ComboBox cboRole = new() { Width = 130, DropDownStyle = ComboBoxStyle.DropDownList };

        public FormUserManagement()
        {
            Font = new Font("Segoe UI", 10F);
            cboRole.Items.AddRange(new object[] { "Admin", "Cashier", "Warehouse" });
            cboRole.SelectedIndex = 1;

            var btnAddUser = new Button { Text = "Thêm tài khoản", AutoSize = true };
            var top = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(10) };
            top.Controls.AddRange(new Control[] { txtUsername, txtFullName, txtPassword, cboRole, btnAddUser });

            Controls.Add(dgvUsers);
            Controls.Add(top);

            btnAddUser.Click += async (s, e) => await AddUser();
            Load += async (s, e) => await LoadUsers();
            ApplyStyle();
        }

        private void ApplyStyle()
        {
            BackColor = Color.FromArgb(244, 246, 248);
            // Thanh tiêu đề
            Controls.Add(new Label
            {
                Text = "Quản trị tài khoản - Siêu thị mini",
                Dock = DockStyle.Top,
                Height = 64,
                Padding = new Padding(16, 0, 0, 0),
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI Semibold", 16F),
                BackColor = Color.FromArgb(22, 101, 82),
                ForeColor = Color.White
            });

            // Bảng dữ liệu
            var headerColor = Color.FromArgb(220, 237, 231);
            dgvUsers.BackgroundColor = Color.White;
            dgvUsers.BorderStyle = BorderStyle.None;
            dgvUsers.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvUsers.GridColor = Color.FromArgb(225, 229, 234);
            dgvUsers.RowHeadersVisible = false;
            dgvUsers.EnableHeadersVisualStyles = false;
            dgvUsers.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvUsers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvUsers.ColumnHeadersHeight = 38;
            dgvUsers.ColumnHeadersDefaultCellStyle.BackColor = headerColor;
            dgvUsers.ColumnHeadersDefaultCellStyle.SelectionBackColor = headerColor;
            dgvUsers.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 10F);
            dgvUsers.RowTemplate.Height = 32;
            dgvUsers.DefaultCellStyle.SelectionBackColor = Color.FromArgb(187, 222, 209);
            dgvUsers.DefaultCellStyle.SelectionForeColor = Color.FromArgb(33, 43, 54);
            dgvUsers.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(249, 251, 250);
            dgvUsers.DataBindingComplete += (s, e) =>
            {
                if (dgvUsers.Columns["Id"] is { } c0) c0.HeaderText = "Mã";
                if (dgvUsers.Columns["Username"] is { } c1) c1.HeaderText = "Tên đăng nhập";
                if (dgvUsers.Columns["FullName"] is { } c2) c2.HeaderText = "Họ tên";
                if (dgvUsers.Columns["Role"] is { } c3) c3.HeaderText = "Vai trò";
                if (dgvUsers.Columns["IsActive"] is { } c4) c4.HeaderText = "Hoạt động";
            };

            foreach (var panel in Controls.OfType<FlowLayoutPanel>())
            {
                panel.BackColor = Color.White;
                foreach (var button in panel.Controls.OfType<Button>()) StyleButton(button, Color.FromArgb(22, 131, 90));
            }
        }

        private static void StyleButton(Button button, Color color)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.BackColor = color;
            button.ForeColor = Color.White;
            button.Cursor = Cursors.Hand;
        }

        private async Task LoadUsers()
        {
            try { dgvUsers.DataSource = await ApiClientService.Client.GetFromJsonAsync<List<UserDto>>("users"); }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }

        private async Task AddUser()
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text) || string.IsNullOrWhiteSpace(txtFullName.Text))
            { MessageBox.Show("Nhập đủ tên đăng nhập, họ tên và mật khẩu!"); return; }
            try
            {
                var response = await ApiClientService.Client.PostAsJsonAsync("users", new
                {
                    Username = txtUsername.Text.Trim(),
                    Password = txtPassword.Text,
                    FullName = txtFullName.Text.Trim(),
                    Role = cboRole.Text
                });
                if (!response.IsSuccessStatusCode) { MessageBox.Show("Không tạo được (có thể trùng tên đăng nhập)."); return; }
                txtUsername.Clear(); txtFullName.Clear(); txtPassword.Clear();
                await LoadUsers();
            }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }
    }
}