using System.Net.Http.Json;

namespace MiniSupermarket.WinForms
{
    public record LoginResult(string Token, string Username, string Role);

    public class FormLogin : Form
    {
        private readonly TextBox txtUsername = new() { Location = new Point(40, 90), Width = 300, PlaceholderText = "Tên đăng nhập" };
        private readonly TextBox txtPassword = new() { Location = new Point(40, 140), Width = 300, PlaceholderText = "Mật khẩu", UseSystemPasswordChar = true };
        private readonly Button btnLogin = new() { Location = new Point(40, 195), Size = new Size(300, 40), Text = "Đăng nhập" };

        public FormLogin()
        {
            Text = "Đăng nhập";
            ClientSize = new Size(380, 270);
            Font = new Font("Segoe UI", 11F);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            var title = new Label { Text = "MINIMART POS", Dock = DockStyle.Top, Height = 65, TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 16F, FontStyle.Bold) };
            Controls.AddRange(new Control[] { title, txtUsername, txtPassword, btnLogin });

            AcceptButton = btnLogin; // nhấn Enter = đăng nhập
            btnLogin.Click += async (s, e) => await Login();
            ApplyStyle();
        }

        private void ApplyStyle()
        {
            BackColor = Color.FromArgb(244, 246, 248);
            var header = Controls.OfType<Label>().First(l => l.Dock == DockStyle.Top);
            header.Height = 64;
            header.BackColor = Color.FromArgb(22, 101, 82);
            header.ForeColor = Color.White;
            header.Font = new Font("Segoe UI Semibold", 16F);
            StyleButton(btnLogin, Color.FromArgb(22, 101, 82));
            txtUsername.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
        }

        private static void StyleButton(Button button, Color color)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.BackColor = color;
            button.ForeColor = Color.White;
            button.Cursor = Cursors.Hand;
        }

        private async Task Login()
        {
            btnLogin.Enabled = false;
            try
            {
                var response = await ApiClientService.Client.PostAsJsonAsync("accounts/login",
                    new { Username = txtUsername.Text.Trim(), Password = txtPassword.Text });

                if (!response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Sai tài khoản hoặc mật khẩu!");
                    return;
                }

                var result = (await response.Content.ReadFromJsonAsync<LoginResult>())!;
                SessionManager.JwtToken = result.Token;
                SessionManager.CurrentUsername = result.Username;
                SessionManager.CurrentRole = result.Role;

                DialogResult = DialogResult.OK; // đóng form, Program.cs mở FormMainShell
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không kết nối được API: " + ex.Message);
            }
            finally
            {
                btnLogin.Enabled = true;
            }
        }
    }
}