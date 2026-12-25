namespace MiniSupermarket.WinForms
{
    partial class FormCustomerManagement
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblHeader = new System.Windows.Forms.Label();
            lblCustomerId = new System.Windows.Forms.Label();
            txtCustomerId = new System.Windows.Forms.TextBox();
            lblCustomerName = new System.Windows.Forms.Label();
            txtCustomerName = new System.Windows.Forms.TextBox();
            lblPhoneNumber = new System.Windows.Forms.Label();
            txtPhoneNumber = new System.Windows.Forms.TextBox();
            lblAddress = new System.Windows.Forms.Label();
            txtAddress = new System.Windows.Forms.TextBox();
            lblRewardPoints = new System.Windows.Forms.Label();
            txtRewardPoints = new System.Windows.Forms.TextBox();
            lblMembershipRank = new System.Windows.Forms.Label();
            cboMembershipRank = new System.Windows.Forms.ComboBox();
            btnLoad = new System.Windows.Forms.Button();
            btnAdd = new System.Windows.Forms.Button();
            btnUpdate = new System.Windows.Forms.Button();
            btnDelete = new System.Windows.Forms.Button();
            txtKeyword = new System.Windows.Forms.TextBox();
            btnSearch = new System.Windows.Forms.Button();
            dgvCustomers = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).BeginInit();
            SuspendLayout();
            // lblCustomerId
            lblCustomerId.Name = "lblCustomerId";
            lblCustomerId.Location = new System.Drawing.Point(30, 94);
            lblCustomerId.Size = new System.Drawing.Size(85, 25);
            lblCustomerId.Text = "Mã KH";
            // txtCustomerId
            txtCustomerId.Name = "txtCustomerId";
            txtCustomerId.Location = new System.Drawing.Point(125, 90);
            txtCustomerId.Size = new System.Drawing.Size(320, 30);
            txtCustomerId.TabIndex = 0;
            txtCustomerId.ReadOnly = true;
            // lblCustomerName
            lblCustomerName.Name = "lblCustomerName";
            lblCustomerName.Location = new System.Drawing.Point(30, 136);
            lblCustomerName.Size = new System.Drawing.Size(85, 25);
            lblCustomerName.Text = "Tên KH";
            // txtCustomerName
            txtCustomerName.Name = "txtCustomerName";
            txtCustomerName.Location = new System.Drawing.Point(125, 132);
            txtCustomerName.Size = new System.Drawing.Size(320, 30);
            txtCustomerName.TabIndex = 1;
            txtCustomerName.MaxLength = 100;
            // lblPhoneNumber
            lblPhoneNumber.Name = "lblPhoneNumber";
            lblPhoneNumber.Location = new System.Drawing.Point(30, 178);
            lblPhoneNumber.Size = new System.Drawing.Size(85, 25);
            lblPhoneNumber.Text = "SĐT";
            // txtPhoneNumber
            txtPhoneNumber.Name = "txtPhoneNumber";
            txtPhoneNumber.Location = new System.Drawing.Point(125, 174);
            txtPhoneNumber.Size = new System.Drawing.Size(320, 30);
            txtPhoneNumber.TabIndex = 2;
            txtPhoneNumber.MaxLength = 15;
            // lblAddress
            lblAddress.Name = "lblAddress";
            lblAddress.Location = new System.Drawing.Point(485, 94);
            lblAddress.Size = new System.Drawing.Size(85, 25);
            lblAddress.Text = "Địa chỉ";
            // txtAddress
            txtAddress.Name = "txtAddress";
            txtAddress.Location = new System.Drawing.Point(580, 90);
            txtAddress.Size = new System.Drawing.Size(320, 30);
            txtAddress.TabIndex = 3;
            txtAddress.MaxLength = 200;
            // lblRewardPoints
            lblRewardPoints.Name = "lblRewardPoints";
            lblRewardPoints.Location = new System.Drawing.Point(485, 136);
            lblRewardPoints.Size = new System.Drawing.Size(85, 25);
            lblRewardPoints.Text = "Điểm";
            // txtRewardPoints
            txtRewardPoints.Name = "txtRewardPoints";
            txtRewardPoints.Location = new System.Drawing.Point(580, 132);
            txtRewardPoints.Size = new System.Drawing.Size(320, 30);
            txtRewardPoints.TabIndex = 4;
            txtRewardPoints.Text = "0";
            // lblMembershipRank
            lblMembershipRank.Name = "lblMembershipRank";
            lblMembershipRank.Location = new System.Drawing.Point(485, 178);
            lblMembershipRank.Size = new System.Drawing.Size(85, 25);
            lblMembershipRank.Text = "Hạng thẻ";
            // cboMembershipRank
            cboMembershipRank.Name = "cboMembershipRank";
            cboMembershipRank.Location = new System.Drawing.Point(580, 174);
            cboMembershipRank.Size = new System.Drawing.Size(320, 30);
            cboMembershipRank.TabIndex = 5;
            cboMembershipRank.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cboMembershipRank.Items.AddRange(new object[] { "Chuẩn", "Bạc", "Vàng" });
            // btnLoad
            btnLoad.Name = "btnLoad";
            btnLoad.Location = new System.Drawing.Point(30, 225);
            btnLoad.Size = new System.Drawing.Size(104, 38);
            btnLoad.TabIndex = 6;
            btnLoad.Text = "Tải lại";
            btnLoad.Click += btnLoad_Click;
            // btnAdd
            btnAdd.Name = "btnAdd";
            btnAdd.Location = new System.Drawing.Point(142, 225);
            btnAdd.Size = new System.Drawing.Size(104, 38);
            btnAdd.TabIndex = 7;
            btnAdd.Text = "Thêm mới";
            btnAdd.Click += btnAdd_Click;
            // btnUpdate
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Location = new System.Drawing.Point(254, 225);
            btnUpdate.Size = new System.Drawing.Size(104, 38);
            btnUpdate.TabIndex = 8;
            btnUpdate.Text = "Cập nhật";
            btnUpdate.Click += btnUpdate_Click;
            // btnDelete
            btnDelete.Name = "btnDelete";
            btnDelete.Location = new System.Drawing.Point(366, 225);
            btnDelete.Size = new System.Drawing.Size(104, 38);
            btnDelete.TabIndex = 9;
            btnDelete.Text = "Xóa";
            btnDelete.Click += btnDelete_Click;
            // txtKeyword
            txtKeyword.Name = "txtKeyword";
            txtKeyword.Location = new System.Drawing.Point(580, 229);
            txtKeyword.Size = new System.Drawing.Size(230, 30);
            txtKeyword.TabIndex = 10;
            txtKeyword.PlaceholderText = "Tên hoặc SĐT";
            // btnSearch
            btnSearch.Name = "btnSearch";
            btnSearch.Location = new System.Drawing.Point(820, 225);
            btnSearch.Size = new System.Drawing.Size(80, 38);
            btnSearch.TabIndex = 11;
            btnSearch.Text = "Tìm";
            btnSearch.Click += btnSearch_Click;
            // dgvCustomers
            dgvCustomers.Name = "dgvCustomers";
            dgvCustomers.Location = new System.Drawing.Point(30, 280);
            dgvCustomers.Size = new System.Drawing.Size(870, 320);
            dgvCustomers.TabIndex = 12;
            dgvCustomers.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            dgvCustomers.ReadOnly = true;
            dgvCustomers.AllowUserToAddRows = false;
            dgvCustomers.MultiSelect = false;
            dgvCustomers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvCustomers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvCustomers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCustomers.CellClick += dgvCustomers_CellClick;
            btnLoad.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnLoad.FlatAppearance.BorderSize = 0;
            btnLoad.BackColor = System.Drawing.Color.FromArgb(100, 116, 139);
            btnLoad.ForeColor = System.Drawing.Color.White;
            btnLoad.Cursor = System.Windows.Forms.Cursors.Hand;
            btnLoad.UseVisualStyleBackColor = false;
            btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.BackColor = System.Drawing.Color.FromArgb(22, 131, 90);
            btnAdd.ForeColor = System.Drawing.Color.White;
            btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
            btnAdd.UseVisualStyleBackColor = false;
            btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnUpdate.FlatAppearance.BorderSize = 0;
            btnUpdate.BackColor = System.Drawing.Color.FromArgb(37, 99, 176);
            btnUpdate.ForeColor = System.Drawing.Color.White;
            btnUpdate.Cursor = System.Windows.Forms.Cursors.Hand;
            btnUpdate.UseVisualStyleBackColor = false;
            btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.BackColor = System.Drawing.Color.FromArgb(192, 57, 43);
            btnDelete.ForeColor = System.Drawing.Color.White;
            btnDelete.Cursor = System.Windows.Forms.Cursors.Hand;
            btnDelete.UseVisualStyleBackColor = false;
            btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.BackColor = System.Drawing.Color.FromArgb(22, 101, 82);
            btnSearch.ForeColor = System.Drawing.Color.White;
            btnSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            btnSearch.UseVisualStyleBackColor = false;
            dgvCustomers.BackgroundColor = System.Drawing.Color.White;
            dgvCustomers.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dgvCustomers.GridColor = System.Drawing.Color.FromArgb(226, 232, 240);
            dgvCustomers.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dgvCustomers.RowHeadersVisible = false;
            dgvCustomers.AllowUserToResizeRows = false;
            dgvCustomers.EnableHeadersVisualStyles = false;
            dgvCustomers.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dgvCustomers.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(22, 101, 82);
            dgvCustomers.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            dgvCustomers.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(22, 101, 82);
            dgvCustomers.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(209, 236, 224);
            dgvCustomers.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.Black;
            dgvCustomers.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            dgvCustomers.RowTemplate.Height = 34;
            lblHeader.Dock = System.Windows.Forms.DockStyle.Top;
            lblHeader.Size = new System.Drawing.Size(930, 65);
            lblHeader.Name = "lblHeader";
            lblHeader.Text = "QUẢN LÝ KHÁCH HÀNG";
            lblHeader.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            lblHeader.Font = new System.Drawing.Font("Segoe UI Semibold", 16F);
            lblHeader.BackColor = System.Drawing.Color.FromArgb(22, 101, 82);
            lblHeader.ForeColor = System.Drawing.Color.White;
            Controls.Add(lblHeader);
            Font = new System.Drawing.Font("Segoe UI", 10F);
            BackColor = System.Drawing.Color.FromArgb(244, 246, 248);
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            MinimumSize = new System.Drawing.Size(950, 600);
            // FormCustomerManagement
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(930, 620);
            Controls.Add(lblCustomerId);
            Controls.Add(txtCustomerId);
            Controls.Add(lblCustomerName);
            Controls.Add(txtCustomerName);
            Controls.Add(lblPhoneNumber);
            Controls.Add(txtPhoneNumber);
            Controls.Add(lblAddress);
            Controls.Add(txtAddress);
            Controls.Add(lblRewardPoints);
            Controls.Add(txtRewardPoints);
            Controls.Add(lblMembershipRank);
            Controls.Add(cboMembershipRank);
            Controls.Add(btnLoad);
            Controls.Add(btnAdd);
            Controls.Add(btnUpdate);
            Controls.Add(btnDelete);
            Controls.Add(txtKeyword);
            Controls.Add(btnSearch);
            Controls.Add(dgvCustomers);
            Name = "FormCustomerManagement";
            Text = "Quản lý khách hàng";
            Load += FormCustomerManagement_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Label lblCustomerId;
        private System.Windows.Forms.TextBox txtCustomerId;
        private System.Windows.Forms.Label lblCustomerName;
        private System.Windows.Forms.TextBox txtCustomerName;
        private System.Windows.Forms.Label lblPhoneNumber;
        private System.Windows.Forms.TextBox txtPhoneNumber;
        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.Label lblRewardPoints;
        private System.Windows.Forms.TextBox txtRewardPoints;
        private System.Windows.Forms.Label lblMembershipRank;
        private System.Windows.Forms.ComboBox cboMembershipRank;
        private System.Windows.Forms.Button btnLoad;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.TextBox txtKeyword;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.DataGridView dgvCustomers;
    }
}