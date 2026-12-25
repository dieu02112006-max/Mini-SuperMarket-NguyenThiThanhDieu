using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace MiniSupermarket.WinForms
{
    public class CustomerDto
    {
        public int CustomerId { get; set; }
        public string CustomerName { get; set; } = "";
        public string PhoneNumber { get; set; } = "";
        public string? Address { get; set; }
        public int RewardPoints { get; set; }
        public string MembershipRank { get; set; } = "Chuẩn";
    }

    public partial class FormCustomerManagement : Form
    {
        // Đổi port cho đúng với API của bạn (xem trên thanh địa chỉ Swagger)
        private const string Url = "https://localhost:7220/api/customers";
        private readonly HttpClient http = new();

        public FormCustomerManagement()
        {
            InitializeComponent();
            cboMembershipRank.SelectedIndex = 0;
        }

        private async void FormCustomerManagement_Load(object? sender, EventArgs e)
        {
            // Sửa "SessionManager.Token" cho đúng tên trong project của bạn
            http.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);
            await Run(LoadData);
        }

        private void dgvCustomers_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvCustomers.Rows[e.RowIndex].DataBoundItem is not CustomerDto c) return;
            txtCustomerId.Text = c.CustomerId.ToString();
            txtCustomerName.Text = c.CustomerName;
            txtPhoneNumber.Text = c.PhoneNumber;
            txtAddress.Text = c.Address;
            txtRewardPoints.Text = c.RewardPoints.ToString();
            cboMembershipRank.SelectedItem = c.MembershipRank;
        }

        private async void btnLoad_Click(object? sender, EventArgs e)
        {
            ClearInputs();
            await Run(LoadData);
        }

        private async void btnAdd_Click(object? sender, EventArgs e) => await Run(AddCustomer);
        private async void btnUpdate_Click(object? sender, EventArgs e) => await Run(UpdateCustomer);
        private async void btnDelete_Click(object? sender, EventArgs e) => await Run(DeleteCustomer);
        private async void btnSearch_Click(object? sender, EventArgs e) => await Run(Search);

        private static async Task Run(Func<Task> action)
        {
            try { await action(); }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }

        private async Task LoadData()
            => dgvCustomers.DataSource = await http.GetFromJsonAsync<List<CustomerDto>>(Url);

        private CustomerDto? ReadInputs()
        {
            if (string.IsNullOrWhiteSpace(txtCustomerName.Text) || string.IsNullOrWhiteSpace(txtPhoneNumber.Text))
            {
                MessageBox.Show("Nhập đủ tên và số điện thoại!");
                return null;
            }
            if (!int.TryParse(txtRewardPoints.Text, out int points) || points < 0)
            {
                MessageBox.Show("Điểm tích lũy phải là số nguyên không âm!");
                return null;
            }
            int.TryParse(txtCustomerId.Text, out int id);
            return new CustomerDto
            {
                CustomerId = id,
                CustomerName = txtCustomerName.Text.Trim(),
                PhoneNumber = txtPhoneNumber.Text.Trim(),
                Address = txtAddress.Text.Trim(),
                RewardPoints = points,
                MembershipRank = cboMembershipRank.Text
            };
        }

        private async Task AddCustomer()
        {
            var c = ReadInputs();
            if (c == null) return;
            c.CustomerId = 0;
            (await http.PostAsJsonAsync(Url, c)).EnsureSuccessStatusCode();
            ClearInputs();
            await LoadData();
        }

        private async Task UpdateCustomer()
        {
            var c = ReadInputs();
            if (c == null) return;
            if (c.CustomerId == 0) { MessageBox.Show("Chọn khách hàng cần sửa!"); return; }
            (await http.PutAsJsonAsync($"{Url}/{c.CustomerId}", c)).EnsureSuccessStatusCode();
            await LoadData();
        }

        private async Task DeleteCustomer()
        {
            if (!int.TryParse(txtCustomerId.Text, out int id)) { MessageBox.Show("Chọn khách hàng cần xóa!"); return; }
            if (MessageBox.Show("Xóa khách hàng này?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            (await http.DeleteAsync($"{Url}/{id}")).EnsureSuccessStatusCode();
            ClearInputs();
            await LoadData();
        }

        private async Task Search()
        {
            var keyword = txtKeyword.Text.Trim();
            if (keyword == "") { await LoadData(); return; }
            dgvCustomers.DataSource = await http.GetFromJsonAsync<List<CustomerDto>>(
                $"{Url}/search?keyword={Uri.EscapeDataString(keyword)}");
        }

        private void ClearInputs()
        {
            foreach (var box in new[] { txtCustomerId, txtCustomerName, txtPhoneNumber, txtAddress }) box.Clear();
            txtRewardPoints.Text = "0";
            cboMembershipRank.SelectedIndex = 0;
        }
    }
}