namespace MiniSupermarket.WinForms
{
    partial class FormLogin
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlHeader = new Panel();
            lblTitle = new Label();
            lblUser = new Label();
            lblPass = new Label();
            txtUser = new TextBox();
            txtPass = new TextBox();
            btnLogin = new Button();
            SuspendLayout();

            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(400, 290);
            Font = new Font("Segoe UI", 10F);
            BackColor = Color.FromArgb(244, 246, 248);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Đăng nhập";

            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Height = 70;
            pnlHeader.BackColor = Color.FromArgb(22, 101, 82);

            lblTitle.Text = "Siêu thị mini";
            lblTitle.Dock = DockStyle.Fill;
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblTitle.Font = new Font("Segoe UI Semibold", 17F);
            lblTitle.ForeColor = Color.White;
            pnlHeader.Controls.Add(lblTitle);

            lblUser.AutoSize = true;
            lblUser.Location = new Point(50, 90);
            lblUser.Text = "Tài khoản";

            txtUser.Location = new Point(50, 115);
            txtUser.Size = new Size(300, 27);
            txtUser.TabIndex = 0;

            lblPass.AutoSize = true;
            lblPass.Location = new Point(50, 155);
            lblPass.Text = "Mật khẩu";

            txtPass.Location = new Point(50, 180);
            txtPass.Size = new Size(300, 27);
            txtPass.UseSystemPasswordChar = true;
            txtPass.TabIndex = 1;

            btnLogin.Location = new Point(50, 225);
            btnLogin.Size = new Size(300, 40);
            btnLogin.Text = "Đăng nhập hệ thống";
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.BackColor = Color.FromArgb(22, 131, 90);
            btnLogin.ForeColor = Color.White;
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.TabIndex = 2;
            btnLogin.Click += btnLogin_Click;

            AcceptButton = btnLogin;
            Controls.AddRange(new Control[] { pnlHeader, lblUser, txtUser, lblPass, txtPass, btnLogin });

            ResumeLayout(false);
            PerformLayout();
        }

        private Panel pnlHeader;
        private Label lblTitle;
        private Label lblUser;
        private Label lblPass;
        private TextBox txtUser;
        private TextBox txtPass;
        private Button btnLogin;
    }
}