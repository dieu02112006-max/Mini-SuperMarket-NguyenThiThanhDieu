using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace MiniSupermarket.WinForms
{
    public partial class FormCategoryManagement : Form
    {
        public FormCategoryManagement()
        {
            InitializeComponent();
        }

        // HttpClient có gắn Bearer Token
        private HttpClient GetAuthenticatedClient()
        {
            var client = new HttpClient { BaseAddress = new Uri("https://localhost:7220/api/") };
            if (!string.IsNullOrEmpty(SessionManager.JwtToken))
            {
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);
            }
            return client;
        }

        private async void FormCategoryManagement_Load(object sender, EventArgs e)
        {
            await LoadDataAsync();
        }

        private async Task LoadDataAsync(string endpoint = "categories")
        {
            try
            {
                using var client = GetAuthenticatedClient();
                dgvCategories.DataSource = await client.GetFromJsonAsync<List<CategoryDto>>(endpoint);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi quyền truy cập hoặc mất kết nối: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnLoad_Click(object sender, EventArgs e) => await LoadDataAsync();

        private async void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtKeyword.Text.Trim();
            await LoadDataAsync(keyword == ""
                ? "categories"
                : $"categories/search?keyword={Uri.EscapeDataString(keyword)}");
        }

        private void dgvCategories_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvCategories.Rows[e.RowIndex];
            txtId.Text = row.Cells["CategoryId"].Value?.ToString() ?? "";
            txtCategoryName.Text = row.Cells["CategoryName"].Value?.ToString() ?? "";
            txtDescription.Text = row.Cells["Description"].Value?.ToString() ?? "";
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            using var client = GetAuthenticatedClient();
            var response = await client.PostAsJsonAsync("categories", new
            {
                CategoryId = 0,
                CategoryName = txtCategoryName.Text.Trim(),
                Description = txtDescription.Text.Trim()
            });
            await ShowResultAsync(response, "Thêm");
        }

        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show("Vui lòng chọn nhóm hàng cần sửa!");
                return;
            }
            using var client = GetAuthenticatedClient();
            var response = await client.PutAsJsonAsync($"categories/{id}", new
            {
                CategoryId = id,
                CategoryName = txtCategoryName.Text.Trim(),
                Description = txtDescription.Text.Trim()
            });
            await ShowResultAsync(response, "Cập nhật");
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show("Vui lòng chọn nhóm hàng cần xóa!");
                return;
            }
            var confirm = MessageBox.Show($"Bạn có chắc muốn xóa nhóm hàng ID = {id}?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            using var client = GetAuthenticatedClient();
            var response = await client.DeleteAsync($"categories/{id}");
            await ShowResultAsync(response, "Xóa");
        }

        private async Task ShowResultAsync(HttpResponseMessage response, string action)
        {
            if (!response.IsSuccessStatusCode)
            {
                string detail = await response.Content.ReadAsStringAsync();
                MessageBox.Show($"{action} thất bại (mã {(int)response.StatusCode}). {detail}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            MessageBox.Show($"{action} thành công!", "Thông báo");
            await LoadDataAsync();
            ClearInputs();
        }

        private void ClearInputs()
        {
            txtId.Text = "";
            txtCategoryName.Text = "";
            txtDescription.Text = "";
        }
    }

    public class CategoryDto
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
}