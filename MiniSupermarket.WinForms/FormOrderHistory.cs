using System.Net.Http.Json;

namespace MiniSupermarket.WinForms
{
    public record OrderRow(int OrderId, DateTime OrderDate, string Cashier, string Customer, decimal TotalAmount);
    public record OrderDetailRow(int ProductId, string ProductName, int Quantity, decimal UnitPrice, decimal TotalPrice);

    public class FormOrderHistory : Form
    {
        private readonly DataGridView dgvOrders = CreateGrid();
        private readonly DataGridView dgvDetails = CreateGrid();
        private readonly Label lblDetail = new() { Dock = DockStyle.Top, Height = 34, TextAlign = ContentAlignment.MiddleLeft, Font = new Font("Segoe UI Semibold", 11F), Text = "Chi tiết đơn hàng" };

        public FormOrderHistory()
        {
            Font = new Font("Segoe UI", 10F);
            BackColor = Color.FromArgb(244, 246, 248);

            var split = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Horizontal };
            split.Panel1.Controls.Add(dgvOrders);
            split.Panel2.Controls.Add(dgvDetails);
            split.Panel2.Controls.Add(lblDetail);

            var btnReload = new Button { Text = "Tải lại", Size = new Size(110, 34), FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(96, 108, 122), ForeColor = Color.White };
            btnReload.FlatAppearance.BorderSize = 0;
            var toolbar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 48, Padding = new Padding(8, 4, 0, 0) };
            toolbar.Controls.Add(btnReload);

            var header = new Label { Text = "Đơn hàng - Siêu thị mini", Dock = DockStyle.Top, Height = 64, Padding = new Padding(16, 0, 0, 0), TextAlign = ContentAlignment.MiddleLeft, Font = new Font("Segoe UI Semibold", 16F), BackColor = Color.FromArgb(22, 101, 82), ForeColor = Color.White };

            // Control thêm sau sẽ được xếp lên trên
            Controls.Add(split);
            Controls.Add(toolbar);
            Controls.Add(header);

            dgvOrders.DataBindingComplete += (s, e) => SetColumns(dgvOrders,
                ("OrderId", "Mã đơn"), ("OrderDate", "Ngày bán"), ("Cashier", "Thu ngân"), ("Customer", "Khách hàng"), ("TotalAmount", "Tổng tiền"));
            dgvDetails.DataBindingComplete += (s, e) => SetColumns(dgvDetails,
                ("ProductId", "Mã SP"), ("ProductName", "Tên sản phẩm"), ("Quantity", "SL"), ("UnitPrice", "Đơn giá"), ("TotalPrice", "Thành tiền"));

            dgvOrders.SelectionChanged += async (s, e) => await LoadDetails();
            btnReload.Click += async (s, e) => await LoadOrders();
            Load += async (s, e) => await LoadOrders();
        }

        private static DataGridView CreateGrid()
        {
            var grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                MultiSelect = false,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                EnableHeadersVisualStyles = false,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                ColumnHeadersHeight = 38
            };
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(220, 237, 231);
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(220, 237, 231);
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(187, 222, 209);
            grid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(33, 43, 54);
            grid.RowTemplate.Height = 32;
            return grid;
        }

        private static void SetColumns(DataGridView grid, params (string Name, string Text)[] columns)
        {
            foreach (var (name, text) in columns)
            {
                if (grid.Columns[name] is not { } column) continue;
                column.HeaderText = text;
                if (name is "TotalAmount" or "UnitPrice" or "TotalPrice") column.DefaultCellStyle.Format = "N0";
                if (name == "OrderDate") column.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            }
        }

        private async Task LoadOrders()
        {
            try { dgvOrders.DataSource = await ApiClientService.Client.GetFromJsonAsync<List<OrderRow>>("orders"); }
            catch (Exception ex) { MessageBox.Show("Lỗi tải đơn hàng: " + ex.Message); }
        }

        private async Task LoadDetails()
        {
            if (dgvOrders.CurrentRow?.DataBoundItem is not OrderRow order) return;
            try
            {
                var details = await ApiClientService.Client.GetFromJsonAsync<List<OrderDetailRow>>($"orders/{order.OrderId}/details");
                // Bỏ kết quả cũ nếu người dùng đã chọn đơn khác
                if (dgvOrders.CurrentRow?.DataBoundItem is not OrderRow current || current.OrderId != order.OrderId) return;
                dgvDetails.DataSource = details;
                lblDetail.Text = $"Chi tiết đơn hàng #{order.OrderId}";
            }
            catch (Exception ex) { MessageBox.Show("Lỗi tải chi tiết: " + ex.Message); }
        }
    }
}