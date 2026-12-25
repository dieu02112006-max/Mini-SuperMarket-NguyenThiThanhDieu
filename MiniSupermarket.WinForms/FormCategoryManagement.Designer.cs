namespace MiniSupermarket.WinForms
{
    partial class FormCategoryManagement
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
            lblId = new Label();
            lblName = new Label();
            lblDescription = new Label();
            lblKeyword = new Label();
            txtId = new TextBox();
            txtCategoryName = new TextBox();
            txtDescription = new TextBox();
            txtKeyword = new TextBox();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnLoad = new Button();
            btnSearch = new Button();
            dgvCategories = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvCategories).BeginInit();
            SuspendLayout();

            // Nhãn
            lblId.AutoSize = true;
            lblId.Location = new Point(20, 93);
            lblId.Text = "Mã";

            lblName.AutoSize = true;
            lblName.Location = new Point(20, 133);
            lblName.Text = "Tên nhóm";

            lblDescription.AutoSize = true;
            lblDescription.Location = new Point(20, 173);
            lblDescription.Text = "Mô tả";

            lblKeyword.AutoSize = true;
            lblKeyword.Location = new Point(20, 263);
            lblKeyword.Text = "Từ khóa";

            // Ô nhập
            txtId.Location = new Point(120, 90);
            txtId.Size = new Size(100, 27);
            txtId.ReadOnly = true;
            txtId.TabStop = false;

            txtCategoryName.Location = new Point(120, 130);
            txtCategoryName.Size = new Size(620, 27);
            txtCategoryName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtCategoryName.TabIndex = 0;

            txtDescription.Location = new Point(120, 170);
            txtDescription.Size = new Size(620, 27);
            txtDescription.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtDescription.TabIndex = 1;

            // Nút thao tác
            btnAdd.Location = new Point(120, 210);
            btnAdd.Size = new Size(100, 34);
            btnAdd.TabIndex = 2;
            btnAdd.Text = "Thêm";
            btnAdd.Click += btnAdd_Click;

            btnUpdate.Location = new Point(230, 210);
            btnUpdate.Size = new Size(100, 34);
            btnUpdate.TabIndex = 3;
            btnUpdate.Text = "Sửa";
            btnUpdate.Click += btnUpdate_Click;

            btnDelete.Location = new Point(340, 210);
            btnDelete.Size = new Size(100, 34);
            btnDelete.TabIndex = 4;
            btnDelete.Text = "Xóa";
            btnDelete.Click += btnDelete_Click;

            btnLoad.Location = new Point(450, 210);
            btnLoad.Size = new Size(100, 34);
            btnLoad.TabIndex = 5;
            btnLoad.Text = "Tải lại";
            btnLoad.Click += btnLoad_Click;

            // Tìm kiếm
            txtKeyword.Location = new Point(120, 260);
            txtKeyword.Size = new Size(320, 27);
            txtKeyword.TabIndex = 6;

            btnSearch.Location = new Point(450, 257);
            btnSearch.Size = new Size(100, 34);
            btnSearch.TabIndex = 7;
            btnSearch.Text = "Tìm";
            btnSearch.Click += btnSearch_Click;

            // Bảng dữ liệu
            dgvCategories.Location = new Point(20, 305);
            dgvCategories.Size = new Size(720, 245);
            dgvCategories.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvCategories.ReadOnly = true;
            dgvCategories.AllowUserToAddRows = false;
            dgvCategories.MultiSelect = false;
            dgvCategories.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCategories.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCategories.RowHeadersVisible = false;
            dgvCategories.TabIndex = 8;
            dgvCategories.CellClick += dgvCategories_CellClick;

            // Giao diện
            Font = new Font("Segoe UI", 10F);
            BackColor = Color.FromArgb(244, 246, 248);
            ForeColor = Color.FromArgb(33, 43, 54);

            pnlHeader = new Panel { Dock = DockStyle.Top, Height = 64, BackColor = Color.FromArgb(22, 101, 82) };
            pnlHeader.Controls.Add(new Label
            {
                Text = "Quản lý nhóm hàng - Siêu thị mini",
                Font = new Font("Segoe UI Semibold", 16F),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(16, 16)
            });
            Controls.Add(pnlHeader);

            StyleButton(btnAdd, Color.FromArgb(22, 131, 90));
            StyleButton(btnUpdate, Color.FromArgb(37, 99, 176));
            StyleButton(btnDelete, Color.FromArgb(192, 57, 43));
            StyleButton(btnLoad, Color.FromArgb(96, 108, 122));
            StyleButton(btnSearch, Color.FromArgb(22, 101, 82));

            foreach (var box in new[] { txtId, txtCategoryName, txtDescription, txtKeyword })
            {
                box.BorderStyle = BorderStyle.FixedSingle;
            }
            txtKeyword.PlaceholderText = "Nhập tên nhóm hàng...";

            dgvCategories.BackgroundColor = Color.White;
            dgvCategories.BorderStyle = BorderStyle.None;
            dgvCategories.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvCategories.GridColor = Color.FromArgb(225, 229, 234);
            dgvCategories.EnableHeadersVisualStyles = false;
            dgvCategories.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvCategories.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvCategories.ColumnHeadersHeight = 38;
            dgvCategories.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(220, 237, 231);
            dgvCategories.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(220, 237, 231);
            dgvCategories.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 10F);
            dgvCategories.RowTemplate.Height = 32;
            dgvCategories.DefaultCellStyle.SelectionBackColor = Color.FromArgb(187, 222, 209);
            dgvCategories.DefaultCellStyle.SelectionForeColor = Color.FromArgb(33, 43, 54);
            dgvCategories.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(249, 251, 250);
            dgvCategories.DataBindingComplete += (s, e) =>
            {
                if (dgvCategories.Columns["CategoryId"] is { } id) { id.HeaderText = "Mã"; id.FillWeight = 15; }
                if (dgvCategories.Columns["CategoryName"] is { } name) { name.HeaderText = "Tên nhóm"; name.FillWeight = 35; }
                if (dgvCategories.Columns["Description"] is { } desc) { desc.HeaderText = "Mô tả"; desc.FillWeight = 50; }
            };

            // Form
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(760, 580);
            MinimumSize = new Size(700, 540);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý nhóm hàng";
            Controls.AddRange(new Control[]
            {
                lblId, txtId, lblName, txtCategoryName, lblDescription, txtDescription,
                btnAdd, btnUpdate, btnDelete, btnLoad,
                lblKeyword, txtKeyword, btnSearch, dgvCategories
            });
            Load += FormCategoryManagement_Load;

            ((System.ComponentModel.ISupportInitialize)dgvCategories).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private static void StyleButton(Button button, Color color)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.BackColor = color;
            button.ForeColor = Color.White;
            button.Cursor = Cursors.Hand;
        }

        private Panel pnlHeader;
        private Label lblId;
        private Label lblName;
        private Label lblDescription;
        private Label lblKeyword;
        private TextBox txtId;
        private TextBox txtCategoryName;
        private TextBox txtDescription;
        private TextBox txtKeyword;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnLoad;
        private Button btnSearch;
        private DataGridView dgvCategories;
    }
}