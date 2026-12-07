namespace QuanLyCuaHang.Forms
{
    partial class FrmBaoHanh
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblTuKhoa = new System.Windows.Forms.Label();
            this.txtTuKhoa = new System.Windows.Forms.TextBox();
            this.rdoSerial = new System.Windows.Forms.RadioButton();
            this.rdoSoDienThoai = new System.Windows.Forms.RadioButton();
            this.btnTraCuu = new System.Windows.Forms.Button();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.dgvKetQua = new System.Windows.Forms.DataGridView();
            this.lblKetQua = new System.Windows.Forms.Label();
            this.lblGhiChu = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKetQua)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTuKhoa
            // 
            this.lblTuKhoa.AutoSize = true;
            this.lblTuKhoa.Location = new System.Drawing.Point(12, 20);
            this.lblTuKhoa.Name = "lblTuKhoa";
            this.lblTuKhoa.TabIndex = 0;
            this.lblTuKhoa.Text = "Từ khóa:";
            // 
            // txtTuKhoa
            // 
            this.txtTuKhoa.Location = new System.Drawing.Point(75, 16);
            this.txtTuKhoa.MaxLength = 50;
            this.txtTuKhoa.Name = "txtTuKhoa";
            this.txtTuKhoa.Size = new System.Drawing.Size(240, 23);
            this.txtTuKhoa.TabIndex = 1;
            // 
            // rdoSerial
            // 
            this.rdoSerial.AutoSize = true;
            this.rdoSerial.Checked = true;
            this.rdoSerial.Location = new System.Drawing.Point(335, 18);
            this.rdoSerial.Name = "rdoSerial";
            this.rdoSerial.TabIndex = 2;
            this.rdoSerial.Text = "Theo Serial/IMEI";
            this.rdoSerial.UseVisualStyleBackColor = true;
            // 
            // rdoSoDienThoai
            // 
            this.rdoSoDienThoai.AutoSize = true;
            this.rdoSoDienThoai.Location = new System.Drawing.Point(470, 18);
            this.rdoSoDienThoai.Name = "rdoSoDienThoai";
            this.rdoSoDienThoai.TabIndex = 3;
            this.rdoSoDienThoai.Text = "Theo SĐT khách hàng";
            this.rdoSoDienThoai.UseVisualStyleBackColor = true;
            // 
            // btnTraCuu
            // 
            this.btnTraCuu.Location = new System.Drawing.Point(640, 11);
            this.btnTraCuu.Name = "btnTraCuu";
            this.btnTraCuu.Size = new System.Drawing.Size(100, 32);
            this.btnTraCuu.TabIndex = 4;
            this.btnTraCuu.Text = "Tra cứu";
            this.btnTraCuu.UseVisualStyleBackColor = true;
            this.btnTraCuu.Click += new System.EventHandler(this.btnTraCuu_Click);
            // 
            // btnLamMoi
            // 
            this.btnLamMoi.Location = new System.Drawing.Point(748, 11);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(95, 32);
            this.btnLamMoi.TabIndex = 5;
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.UseVisualStyleBackColor = true;
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            // 
            // dgvKetQua
            // 
            this.dgvKetQua.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvKetQua.AllowUserToAddRows = false;
            this.dgvKetQua.AllowUserToDeleteRows = false;
            this.dgvKetQua.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvKetQua.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvKetQua.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvKetQua.Location = new System.Drawing.Point(12, 55);
            this.dgvKetQua.MultiSelect = false;
            this.dgvKetQua.Name = "dgvKetQua";
            this.dgvKetQua.ReadOnly = true;
            this.dgvKetQua.RowHeadersWidth = 30;
            this.dgvKetQua.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvKetQua.Size = new System.Drawing.Size(976, 440);
            this.dgvKetQua.TabIndex = 6;
            this.dgvKetQua.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvKetQua_CellFormatting);
            // 
            // lblKetQua
            // 
            this.lblKetQua.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblKetQua.AutoSize = true;
            this.lblKetQua.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblKetQua.Location = new System.Drawing.Point(12, 507);
            this.lblKetQua.Name = "lblKetQua";
            this.lblKetQua.TabIndex = 7;
            this.lblKetQua.Text = "Nhập Serial/IMEI hoặc số điện thoại rồi bấm Tra cứu.";
            // 
            // lblGhiChu
            // 
            this.lblGhiChu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblGhiChu.AutoSize = true;
            this.lblGhiChu.ForeColor = System.Drawing.Color.DimGray;
            this.lblGhiChu.Location = new System.Drawing.Point(12, 530);
            this.lblGhiChu.Name = "lblGhiChu";
            this.lblGhiChu.TabIndex = 8;
            this.lblGhiChu.Text = "Ngày hết hạn = Ngày mua + Số tháng bảo hành";
            // 
            // FrmBaoHanh
            // 
            this.AcceptButton = this.btnTraCuu;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1000, 560);
            this.Controls.Add(this.lblGhiChu);
            this.Controls.Add(this.lblKetQua);
            this.Controls.Add(this.dgvKetQua);
            this.Controls.Add(this.btnLamMoi);
            this.Controls.Add(this.btnTraCuu);
            this.Controls.Add(this.rdoSoDienThoai);
            this.Controls.Add(this.rdoSerial);
            this.Controls.Add(this.txtTuKhoa);
            this.Controls.Add(this.lblTuKhoa);
            this.MinimumSize = new System.Drawing.Size(1016, 599);
            this.Name = "FrmBaoHanh";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Tra cứu bảo hành";
            this.Load += new System.EventHandler(this.FrmBaoHanh_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvKetQua)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTuKhoa;
        private System.Windows.Forms.TextBox txtTuKhoa;
        private System.Windows.Forms.RadioButton rdoSerial;
        private System.Windows.Forms.RadioButton rdoSoDienThoai;
        private System.Windows.Forms.Button btnTraCuu;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.DataGridView dgvKetQua;
        private System.Windows.Forms.Label lblKetQua;
        private System.Windows.Forms.Label lblGhiChu;
    }
}
