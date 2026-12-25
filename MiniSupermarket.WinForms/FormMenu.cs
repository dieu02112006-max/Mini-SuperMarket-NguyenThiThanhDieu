namespace MiniSupermarket.WinForms
{
    // Form tạo hoàn toàn bằng code, không cần file Designer
    public class FormMenu : Form
    {
        public FormMenu()
        {
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(400, 250);
            Font = new Font("Segoe UI", 10F);
            BackColor = Color.FromArgb(244, 246, 248);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Menu chính";

            var header = new Label
            {
                Text = $"Xin chào, {SessionManager.CurrentRole}",
                Dock = DockStyle.Top,
                Height = 70,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI Semibold", 16F),
                BackColor = Color.FromArgb(22, 101, 82),
                ForeColor = Color.White
            };

            var btnCategory = CreateButton("Quản lý nhóm hàng", 95, Color.FromArgb(22, 131, 90));
            btnCategory.Click += (s, e) => OpenChild(new FormCategoryManagement());

            var btnCustomer = CreateButton("Quản lý khách hàng", 165, Color.FromArgb(37, 99, 176));
            btnCustomer.Click += (s, e) => OpenChild(new FormCustomerManagement());

            Controls.AddRange(new Control[] { header, btnCategory, btnCustomer });
        }

        private static Button CreateButton(string text, int top, Color color)
        {
            var button = new Button
            {
                Text = text,
                Location = new Point(50, top),
                Size = new Size(300, 50),
                FlatStyle = FlatStyle.Flat,
                BackColor = color,
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            button.FlatAppearance.BorderSize = 0;
            return button;
        }

        // Ẩn menu khi mở form con, đóng form con thì quay lại menu
        private void OpenChild(Form child)
        {
            Hide();
            using (child)
            {
                child.ShowDialog();
            }
            Show();
        }
    }
}