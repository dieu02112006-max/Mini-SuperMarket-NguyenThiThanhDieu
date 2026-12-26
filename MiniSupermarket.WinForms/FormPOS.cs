using System.Net.Http.Json;

namespace MiniSupermarket.WinForms
{
    public class CartItemDto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = "";
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public decimal TotalPrice => UnitPrice * Quantity;
    }

    public class ProductDto
    {
        public int ProductId { get; set; }
        public string Barcode { get; set; } = "";
        public string ProductName { get; set; } = "";
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public int CategoryId { get; set; }
    }

    public class FormPOS : Form
    {
        private readonly List<CartItemDto> cart = new();
        private readonly TextBox txtBarcode = new() { Dock = DockStyle.Top, PlaceholderText = "Gõ tên để lọc, hoặc nhập mã vạch rồi Enter" };
        private readonly DataGridView dgvCart = new() { Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor = Color.White };
        private readonly DataGridView dgvProducts = new() { Dock = DockStyle.Top, Height = 250, ReadOnly = true, AllowUserToAddRows = false, MultiSelect = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor = Color.White };
        private List<ProductDto> products = new();
        private readonly TextBox txtCustomerPhone = new() { Width = 260, PlaceholderText = "SĐT khách hàng (nếu có)" };
        private readonly Label lblTotalAmount = new() { AutoSize = true, Text = "0 đ", ForeColor = Color.Firebrick, Font = new Font("Segoe UI", 22F, FontStyle.Bold) };
        private readonly TextBox txtCashReceived = new() { Width = 260, PlaceholderText = "Tiền khách đưa" };
        private readonly Label lblChange = new() { AutoSize = true, Text = "0 đ" };

        public FormPOS()
        {
            Font = new Font("Segoe UI", 11F);

            var right = new FlowLayoutPanel { Dock = DockStyle.Right, Width = 300, FlowDirection = FlowDirection.TopDown, WrapContents = false, Padding = new Padding(14) };
            var btnCheckout = new Button { Text = "THANH TOÁN (F9)", Width = 260, Height = 50, BackColor = Color.DarkGreen, ForeColor = Color.White };
            var btnClearCart = new Button { Text = "HỦY GIỎ HÀNG", Width = 260, Height = 40, BackColor = Color.Firebrick, ForeColor = Color.White };
            right.Controls.AddRange(new Control[] { txtCustomerPhone, lblTotalAmount, txtCashReceived, lblChange, btnCheckout, btnClearCart });

            Controls.Add(dgvCart);
            Controls.Add(new Label { Text = "Giỏ hàng", Dock = DockStyle.Top, Height = 34, TextAlign = ContentAlignment.BottomLeft, Font = new Font("Segoe UI Semibold", 11F) });
            Controls.Add(dgvProducts);
            Controls.Add(txtBarcode);
            Controls.Add(right);

            txtBarcode.KeyDown += async (s, e) =>
            {
                if (e.KeyCode != Keys.Enter || string.IsNullOrWhiteSpace(txtBarcode.Text)) return;
                e.SuppressKeyPress = true;
                string code = txtBarcode.Text.Trim();
                txtBarcode.Clear();
                await AddToCart(code);
            };
            txtCashReceived.TextChanged += (s, e) => CalculateChange();
            btnCheckout.Click += async (s, e) => await Checkout();
            btnClearCart.Click += (s, e) => { cart.Clear(); RefreshCart(); };
            ApplyStyle();
            StyleProductGrid();
            RefreshCart(); // hiện sẵn tiêu đề cột của giỏ hàng

            txtBarcode.TextChanged += (s, e) => ShowProducts();
            dgvProducts.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex >= 0 && dgvProducts.Rows[e.RowIndex].DataBoundItem is ProductDto p) AddItem(p);
            };
            Load += async (s, e) => await LoadProducts();
        }

        private void ApplyStyle()
        {
            BackColor = Color.FromArgb(244, 246, 248);
            // Thanh tiêu đề
            Controls.Add(new Label
            {
                Text = "Bán hàng (POS) - Siêu thị mini",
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
            dgvCart.BackgroundColor = Color.White;
            dgvCart.BorderStyle = BorderStyle.None;
            dgvCart.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvCart.GridColor = Color.FromArgb(225, 229, 234);
            dgvCart.RowHeadersVisible = false;
            dgvCart.EnableHeadersVisualStyles = false;
            dgvCart.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvCart.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvCart.ColumnHeadersHeight = 38;
            dgvCart.ColumnHeadersDefaultCellStyle.BackColor = headerColor;
            dgvCart.ColumnHeadersDefaultCellStyle.SelectionBackColor = headerColor;
            dgvCart.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 10F);
            dgvCart.RowTemplate.Height = 32;
            dgvCart.DefaultCellStyle.SelectionBackColor = Color.FromArgb(187, 222, 209);
            dgvCart.DefaultCellStyle.SelectionForeColor = Color.FromArgb(33, 43, 54);
            dgvCart.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(249, 251, 250);
            dgvCart.DataBindingComplete += (s, e) =>
            {
                if (dgvCart.Columns["ProductId"] is { } c0) c0.HeaderText = "Mã SP";
                if (dgvCart.Columns["ProductName"] is { } c1) c1.HeaderText = "Tên sản phẩm";
                if (dgvCart.Columns["UnitPrice"] is { } c2) c2.HeaderText = "Đơn giá";
                if (dgvCart.Columns["Quantity"] is { } c3) c3.HeaderText = "SL";
                if (dgvCart.Columns["TotalPrice"] is { } c4) c4.HeaderText = "Thành tiền";
            };

            // Cột bên phải và các nút
            foreach (var panel in Controls.OfType<FlowLayoutPanel>())
            {
                panel.BackColor = Color.White;
                foreach (var button in panel.Controls.OfType<Button>())
                    StyleButton(button, button.Text.StartsWith("HỦY") ? Color.FromArgb(192, 57, 43) : Color.FromArgb(22, 131, 90));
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

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.F9) { _ = Checkout(); return true; }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private async Task AddToCart(string barcode)
        {
            try
            {
                var response = await ApiClientService.Client.GetAsync($"products/barcode/{Uri.EscapeDataString(barcode)}");
                if (!response.IsSuccessStatusCode) { MessageBox.Show("Không tìm thấy sản phẩm!"); return; }
                var p = (await response.Content.ReadFromJsonAsync<ProductDto>())!;

                AddItem(p);
            }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }

        private void AddItem(ProductDto p)
        {
            var item = cart.FirstOrDefault(c => c.ProductId == p.ProductId);
            if ((item?.Quantity ?? 0) >= p.StockQuantity) { MessageBox.Show("Sản phẩm không đủ tồn kho!"); return; }

            if (item != null) item.Quantity++;
            else cart.Add(new CartItemDto { ProductId = p.ProductId, ProductName = p.ProductName, UnitPrice = p.Price, Quantity = 1 });
            RefreshCart();
        }

        private async Task LoadProducts()
        {
            try
            {
                products = await ApiClientService.Client.GetFromJsonAsync<List<ProductDto>>("products") ?? new();
                ShowProducts();
            }
            catch (Exception ex) { MessageBox.Show("Lỗi tải sản phẩm: " + ex.Message); }
        }

        private void ShowProducts()
        {
            var key = txtBarcode.Text.Trim();
            dgvProducts.DataSource = products
                .Where(p => p.ProductName.Contains(key, StringComparison.OrdinalIgnoreCase) || p.Barcode.Contains(key))
                .ToList();
        }

        // Định dạng bảng sản phẩm giống bảng giỏ hàng
        private void StyleProductGrid()
        {
            dgvProducts.BorderStyle = BorderStyle.None;
            dgvProducts.RowHeadersVisible = false;
            dgvProducts.EnableHeadersVisualStyles = false;
            dgvProducts.ColumnHeadersDefaultCellStyle = dgvCart.ColumnHeadersDefaultCellStyle.Clone();
            dgvProducts.DefaultCellStyle = dgvCart.DefaultCellStyle.Clone();
            dgvProducts.ColumnHeadersHeight = 38;
            dgvProducts.RowTemplate.Height = 30;
            dgvProducts.DataBindingComplete += (s, e) =>
            {
                var headers = new[] { ("Barcode", "Mã vạch"), ("ProductName", "Tên sản phẩm"), ("Price", "Đơn giá"), ("StockQuantity", "Tồn kho") };
                foreach (var (name, text) in headers)
                    if (dgvProducts.Columns[name] is { } column) column.HeaderText = text;
                foreach (var hidden in new[] { "ProductId", "CategoryId" })
                    if (dgvProducts.Columns[hidden] is { } column) column.Visible = false;
            };
        }

        private void RefreshCart()
        {
            dgvCart.DataSource = null;
            dgvCart.DataSource = cart;
            lblTotalAmount.Text = $"{cart.Sum(x => x.TotalPrice):N0} đ";
            CalculateChange();
        }

        private void CalculateChange()
        {
            if (!decimal.TryParse(txtCashReceived.Text, out var cash)) { lblChange.Text = "0 đ"; return; }
            var change = cash - cart.Sum(x => x.TotalPrice);
            lblChange.Text = change >= 0 ? $"Tiền thừa: {change:N0} đ" : "Chưa đủ tiền!";
        }

        private async Task Checkout()
        {
            if (cart.Count == 0) { MessageBox.Show("Giỏ hàng đang trống!"); return; }
            try
            {
                var response = await ApiClientService.Client.PostAsJsonAsync("orders/checkout", new
                {
                    CashierUsername = SessionManager.CurrentUsername,
                    CustomerPhone = txtCustomerPhone.Text.Trim(),
                    Items = cart.Select(i => new { i.ProductId, i.Quantity }).ToList()
                });
                if (!response.IsSuccessStatusCode) { MessageBox.Show("Thanh toán thất bại!"); return; }

                MessageBox.Show("Thanh toán thành công!");
                cart.Clear();
                txtCashReceived.Clear();
                txtCustomerPhone.Clear();
                RefreshCart();
                await LoadProducts(); // cập nhật lại tồn kho
            }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }
    }
}