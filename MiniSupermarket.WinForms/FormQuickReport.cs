using System.Net.Http.Json;

namespace MiniSupermarket.WinForms
{
    public record DailyReport(int TotalOrders, decimal TotalRevenue, string BestSeller);

    public class FormQuickReport : Form
    {
        private readonly DateTimePicker dtpReportDate = new() { Format = DateTimePickerFormat.Short, Width = 160 };
        private readonly Button btnRunReport = new() { Text = "Xem báo cáo", AutoSize = true };
        private readonly Label lblTotalOrders = CreateValue();
        private readonly Label lblTotalRevenue = CreateValue();
        private readonly Label lblBestSeller = CreateValue();

        public FormQuickReport()
        {
            Font = new Font("Segoe UI", 10F);

            var top = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 60, Padding = new Padding(12) };
            top.Controls.Add(dtpReportDate);
            top.Controls.Add(btnRunReport);

            var cards = new TableLayoutPanel { Dock = DockStyle.Top, Height = 160, ColumnCount = 3, Padding = new Padding(8) };
            for (int i = 0; i < 3; i++) cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3F));
            cards.Controls.Add(CreateCard("Tổng số hóa đơn", lblTotalOrders, Color.FromArgb(37, 99, 176)), 0, 0);
            cards.Controls.Add(CreateCard("Tổng doanh thu", lblTotalRevenue, Color.FromArgb(22, 131, 90)), 1, 0);
            cards.Controls.Add(CreateCard("Bán chạy nhất", lblBestSeller, Color.FromArgb(217, 119, 6)), 2, 0);

            Controls.Add(cards);
            Controls.Add(top);

            btnRunReport.Click += async (s, e) => await LoadReport();
            ApplyStyle();
        }

        private void ApplyStyle()
        {
            BackColor = Color.FromArgb(244, 246, 248);
            // Thanh tiêu đề
            Controls.Add(new Label
            {
                Text = "Báo cáo doanh thu - Siêu thị mini",
                Dock = DockStyle.Top,
                Height = 64,
                Padding = new Padding(16, 0, 0, 0),
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI Semibold", 16F),
                BackColor = Color.FromArgb(22, 101, 82),
                ForeColor = Color.White
            });

            StyleButton(btnRunReport, Color.FromArgb(22, 101, 82));
        }

        private static void StyleButton(Button button, Color color)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.BackColor = color;
            button.ForeColor = Color.White;
            button.Cursor = Cursors.Hand;
        }

        private static Label CreateValue() => new()
        {
            Text = "-",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Segoe UI", 15F, FontStyle.Bold)
        };

        private static Panel CreateCard(string title, Label value, Color color)
        {
            var panel = new Panel { Dock = DockStyle.Fill, BackColor = color, ForeColor = Color.White, Margin = new Padding(8) };
            panel.Controls.Add(value);
            panel.Controls.Add(new Label { Text = title, Dock = DockStyle.Top, Height = 40, TextAlign = ContentAlignment.MiddleCenter });
            return panel;
        }

        private async Task LoadReport()
        {
            try
            {
                var r = await ApiClientService.Client.GetFromJsonAsync<DailyReport>(
                    $"reports/daily?date={dtpReportDate.Value:yyyy-MM-dd}");
                if (r == null) return;
                lblTotalOrders.Text = r.TotalOrders.ToString();
                lblTotalRevenue.Text = $"{r.TotalRevenue:N0} đ";
                lblBestSeller.Text = r.BestSeller;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải báo cáo: " + ex.Message);
            }
        }
    }
}