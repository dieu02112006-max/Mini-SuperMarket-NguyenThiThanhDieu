namespace MiniSupermarket.WinForms
{
    partial class FormCustomerManagement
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
            txtCustomerId = new TextBox();
            txtCustomerName = new TextBox();
            txtPhoneNumber = new TextBox();
            txtAddress = new TextBox();
            txtRewardPoints = new TextBox();
            txtKeyword = new TextBox();
            cboMembershipRank = new ComboBox();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnLoad = new Button();
            btnSearch = new Button();
            dgvCustomers = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).BeginInit();
            SuspendLayout();

            // Form
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(900, 600);
            MinimumSize = new Size(916, 560);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý khách hàng";
            Font = new Font("Segoe UI", 10F);
            BackColor = Color.FromArgb(244, 246, 248);
            ForeColor = Color.FromArgb(33, 43, 54);

            // Thanh tiêu đề
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Height = 64;
            pnlHeader.BackColor = Color.FromArgb(22, 101, 82);
            pnlHeader.Controls.Add(new Label
            {
                Text = "Quản lý khách hàng thân thiết",
                Font = new Font("Segoe UI Semibold", 16F),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(16, 16)
            });
            Controls.Add(pnlHeader);

            // Cột trái
            AddLabel("Mã", 20, 93);
            SetInput(txtCustomerId, 130, 90, 290, 0);
            txtCustomerId.ReadOnly = true;
            txtCustomerId.TabStop = false;

            AddLabel("Họ tên", 20, 133);
            SetInput(txtCustomerName, 130, 130, 290, 1);

            AddLabel("Điện thoại", 20, 173);
            SetInput(txtPhoneNumber, 130, 170, 290, 2);

            // Cột phải
            AddLabel("Địa chỉ", 460, 93);
            SetInput(txtAddress, 580, 90, 300, 3);

            AddLabel("Điểm tích lũy", 460, 133);
            SetInput(txtRewardPoints, 580, 130, 300, 4);
            txtRewardPoints.Text = "0";

            AddLabel("Hạng thẻ", 460, 173);
            cboMembershipRank.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMembershipRank.Items.AddRange(new object[] { "Chuẩn", "Bạc", "Vàng", "Bạch Kim" });
            cboMembershipRank.SelectedIndex = 0;
            cboMembershipRank.Location = new Point(580, 170);
            cboMembershipRank.Size = new Size(300, 27);
            cboMembershipRank.TabIndex = 5;
            Controls.Add(cboMembershipRank);

            // Nút thao tác
            SetButton(btnAdd, "Thêm", 130, 215, 6, Color.FromArgb(22, 131, 90));
            btnAdd.Click += btnAdd_Click;
            SetButton(btnUpdate, "Sửa", 240, 215, 7, Color.FromArgb(37, 99, 176));
            btnUpdate.Click += btnUpdate_Click;
            SetButton(btnDelete, "Xóa", 350, 215, 8, Color.FromArgb(192, 57, 43));
            btnDelete.Click += btnDelete_Click;
            SetButton(btnLoad, "Tải lại", 460, 215, 9, Color.FromArgb(96, 108, 122));
            btnLoad.Click += btnLoad_Click;

            // Tìm kiếm
            AddLabel("Tìm kiếm", 20, 268);
            SetInput(txtKeyword, 130, 265, 420, 10);
            txtKeyword.PlaceholderText = "Nhập tên hoặc số điện thoại...";
            SetButton(btnSearch, "Tìm", 560, 262, 11, Color.FromArgb(22, 101, 82));
            btnSearch.Click += btnSearch_Click;

            // Bảng dữ liệu
            dgvCustomers.Location = new Point(20, 310);
            dgvCustomers.Size = new Size(860, 270);
            dgvCustomers.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvCustomers.ReadOnly = true;
            dgvCustomers.AllowUserToAddRows = false;
            dgvCustomers.MultiSelect = false;
            dgvCustomers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCustomers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCustomers.RowHeadersVisible = false;
            dgvCustomers.BackgroundColor = Color.White;
            dgvCustomers.BorderStyle = BorderStyle.None;
            dgvCustomers.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvCustomers.GridColor = Color.FromArgb(225, 229, 234);
            dgvCustomers.EnableHeadersVisualStyles = false;
            dgvCustomers.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvCustomers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvCustomers.ColumnHeadersHeight = 38;
            dgvCustomers.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(220, 237, 231);
            dgvCustomers.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(220, 237, 231);
            dgvCustomers.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 10F);
            dgvCustomers.RowTemplate.Height = 32;
            dgvCustomers.DefaultCellStyle.SelectionBackColor = Color.FromArgb(187, 222, 209);
            dgvCustomers.DefaultCellStyle.SelectionForeColor = Color.FromArgb(33, 43, 54);
            dgvCustomers.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(249, 251, 250);
            dgvCustomers.TabIndex = 12;
            dgvCustomers.CellClick += dgvCustomers_CellClick;
            dgvCustomers.DataBindingComplete += (s, e) =>
            {
                SetColumn("CustomerId", "Mã", 8);
                SetColumn("CustomerName", "Họ tên", 20);
                SetColumn("PhoneNumber", "Điện thoại", 16);
                SetColumn("Address", "Địa chỉ", 28);
                SetColumn("RewardPoints", "Điểm", 10);
                SetColumn("MembershipRank", "Hạng thẻ", 14);
            };
            Controls.Add(dgvCustomers);

            Load += FormCustomerManagement_Load;

            ((System.ComponentModel.ISupportInitialize)dgvCustomers).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private void AddLabel(string text, int x, int y)
        {
            Controls.Add(new Label { Text = text, AutoSize = true, Location = new Point(x, y) });
        }

        private void SetInput(TextBox box, int x, int y, int width, int tabIndex)
        {
            box.Location = new Point(x, y);
            box.Size = new Size(width, 27);
            box.BorderStyle = BorderStyle.FixedSingle;
            box.TabIndex = tabIndex;
            Controls.Add(box);
        }

        private void SetButton(Button button, string text, int x, int y, int tabIndex, Color color)
        {
            button.Text = text;
            button.Location = new Point(x, y);
            button.Size = new Size(100, 34);
            button.TabIndex = tabIndex;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.BackColor = color;
            button.ForeColor = Color.White;
            button.Cursor = Cursors.Hand;
            Controls.Add(button);
        }

        private void SetColumn(string column, string header, int weight)
        {
            if (dgvCustomers.Columns[column] is { } col)
            {
                col.HeaderText = header;
                col.FillWeight = weight;
            }
        }

        private Panel pnlHeader;
        private TextBox txtCustomerId;
        private TextBox txtCustomerName;
        private TextBox txtPhoneNumber;
        private TextBox txtAddress;
        private TextBox txtRewardPoints;
        private TextBox txtKeyword;
        private ComboBox cboMembershipRank;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnLoad;
        private Button btnSearch;
        private DataGridView dgvCustomers;
    }
}