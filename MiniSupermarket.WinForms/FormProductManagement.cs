using System.Net.Http.Json;

namespace MiniSupermarket.WinForms
{
    public record CategoryItem(int CategoryId, string CategoryName);

    public class FormProductManagement : Form
    {
        private readonly DataGridView dgvProducts = new() { Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor = Color.White };
        private readonly TextBox txtId = new() { Width = 260, ReadOnly = true };
        private readonly TextBox txtBarcode = new() { Width = 260 };
        private readonly TextBox txtProductName = new() { Width = 260 };
        private readonly NumericUpDown nudPrice = new() { Width = 260, Maximum = 100000000, ThousandsSeparator = true };
        private readonly NumericUpDown nudStock = new() { Width = 260, Maximum = 100000 };
        private readonly ComboBox cboCategory = new() { Width = 260, DropDownStyle = ComboBoxStyle.DropDownList };

        public FormProductManagement()
        {
            Font = new Font("Segoe UI", 10F);
            var side = new FlowLayoutPanel { Dock = DockStyle.Right, Width = 300, FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoScroll = true, Padding = new Padding(12) };
            foreach (var (label, control) in new (string, Control)[] { ("Mã SP", txtId), ("Mã vạch", txtBarcode), ("Tên sản phẩm", txtProductName), ("Đơn giá", nudPrice), ("Tồn kho", nudStock), ("Nhóm hàng", cboCategory) })
            {
                side.Controls.Add(new Label { Text = label, AutoSize = true });
                side.Controls.Add(control);
            }
            side.Controls.Add(CreateButton("Tải lại", async () => { ClearInputs(); await LoadProducts(); }));
            side.Controls.Add(CreateButton("Thêm", () => Save(false)));
            side.Controls.Add(CreateButton("Cập nhật", () => Save(true)));
            side.Controls.Add(CreateButton("Xóa", Delete));

            Controls.Add(dgvProducts);
            Controls.Add(side);

            dgvProducts.CellClick += (s, e) =>
            {
                if (e.RowIndex < 0 || dgvProducts.Rows[e.RowIndex].DataBoundItem is not ProductDto p) return;
                txtId.Text = p.ProductId.ToString();
                txtBarcode.Text = p.Barcode;
                txtProductName.Text = p.ProductName;
                nudPrice.Value = p.Price;
                nudStock.Value = p.StockQuantity;
                cboCategory.SelectedValue = p.CategoryId;
            };

            Load += async (s, e) => await Run(async () =>
            {
                cboCategory.DisplayMember = "CategoryName";
                cboCategory.ValueMember = "CategoryId";
                cboCategory.DataSource = await ApiClientService.Client.GetFromJsonAsync<List<CategoryItem>>("categories");
                await LoadProducts();
            });
            ApplyStyle();
        }

        private void ApplyStyle()
        {
            BackColor = Color.FromArgb(244, 246, 248);
            // Thanh tiêu đề
            Controls.Add(new Label
            {
                Text = "Quản lý sản phẩm - Siêu thị mini",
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
            dgvProducts.BackgroundColor = Color.White;
            dgvProducts.BorderStyle = BorderStyle.None;
            dgvProducts.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvProducts.GridColor = Color.FromArgb(225, 229, 234);
            dgvProducts.RowHeadersVisible = false;
            dgvProducts.EnableHeadersVisualStyles = false;
            dgvProducts.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvProducts.ColumnHeadersHeight = 38;
            dgvProducts.ColumnHeadersDefaultCellStyle.BackColor = headerColor;
            dgvProducts.ColumnHeadersDefaultCellStyle.SelectionBackColor = headerColor;
            dgvProducts.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 10F);
            dgvProducts.RowTemplate.Height = 32;
            dgvProducts.DefaultCellStyle.SelectionBackColor = Color.FromArgb(187, 222, 209);
            dgvProducts.DefaultCellStyle.SelectionForeColor = Color.FromArgb(33, 43, 54);
            dgvProducts.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(249, 251, 250);
            dgvProducts.DataBindingComplete += (s, e) =>
            {
                if (dgvProducts.Columns["ProductId"] is { } c0) c0.HeaderText = "Mã SP";
                if (dgvProducts.Columns["Barcode"] is { } c1) c1.HeaderText = "Mã vạch";
                if (dgvProducts.Columns["ProductName"] is { } c2) c2.HeaderText = "Tên sản phẩm";
                if (dgvProducts.Columns["Price"] is { } c3) c3.HeaderText = "Đơn giá";
                if (dgvProducts.Columns["StockQuantity"] is { } c4) c4.HeaderText = "Tồn kho";
                if (dgvProducts.Columns["CategoryId"] is { } c5) c5.HeaderText = "Mã nhóm";
            };

            // Cột nhập liệu và các nút
            foreach (var panel in Controls.OfType<FlowLayoutPanel>())
            {
                panel.BackColor = Color.White;
                foreach (var button in panel.Controls.OfType<Button>())
                {
                    var color = button.Text switch
                    {
                        "Thêm" => Color.FromArgb(22, 131, 90),
                        "Cập nhật" => Color.FromArgb(37, 99, 176),
                        "Xóa" => Color.FromArgb(192, 57, 43),
                        _ => Color.FromArgb(96, 108, 122)
                    };
                    StyleButton(button, color);
                }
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

        private static Button CreateButton(string text, Func<Task> action)
        {
            var button = new Button { Text = text, Width = 260, Height = 36 };
            button.Click += async (s, e) => await Run(action);
            return button;
        }

        private static async Task Run(Func<Task> action)
        {
            try { await action(); }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }

        private async Task LoadProducts()
            => dgvProducts.DataSource = await ApiClientService.Client.GetFromJsonAsync<List<ProductDto>>("products");

        private async Task Save(bool update)
        {
            if (string.IsNullOrWhiteSpace(txtBarcode.Text) || string.IsNullOrWhiteSpace(txtProductName.Text) || cboCategory.SelectedValue is not int categoryId)
            { MessageBox.Show("Nhập đủ mã vạch, tên và nhóm hàng!"); return; }
            if (update && txtId.Text == "") { MessageBox.Show("Chọn sản phẩm cần sửa!"); return; }

            var data = new { Barcode = txtBarcode.Text.Trim(), ProductName = txtProductName.Text.Trim(), Price = nudPrice.Value, StockQuantity = (int)nudStock.Value, CategoryId = categoryId };
            var response = update
                ? await ApiClientService.Client.PutAsJsonAsync($"products/{txtId.Text}", data)
                : await ApiClientService.Client.PostAsJsonAsync("products", data);
            response.EnsureSuccessStatusCode();
            ClearInputs();
            await LoadProducts();
        }

        private async Task Delete()
        {
            if (txtId.Text == "" || MessageBox.Show("Xóa sản phẩm này?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            var response = await ApiClientService.Client.DeleteAsync($"products/{txtId.Text}");
            if (!response.IsSuccessStatusCode) { MessageBox.Show("Không xóa được (có thể sản phẩm đã có trong hóa đơn)."); return; }
            ClearInputs();
            await LoadProducts();
        }

        private void ClearInputs()
        {
            txtId.Clear(); txtBarcode.Clear(); txtProductName.Clear();
            nudPrice.Value = 0; nudStock.Value = 0;
        }
    }
}