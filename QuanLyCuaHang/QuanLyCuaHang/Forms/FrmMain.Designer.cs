namespace QuanLyCuaHang.Forms
{
    partial class FrmMain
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
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.lblNguoiDung = new System.Windows.Forms.Label();
            this.grpQuanLy = new System.Windows.Forms.GroupBox();
            this.btnLoaiHang = new System.Windows.Forms.Button();
            this.btnSanPham = new System.Windows.Forms.Button();
            this.btnNhapKho = new System.Windows.Forms.Button();
            this.btnThongKe = new System.Windows.Forms.Button();
            this.grpBanHang = new System.Windows.Forms.GroupBox();
            this.btnBanHang = new System.Windows.Forms.Button();
            this.btnKhachHang = new System.Windows.Forms.Button();
            this.grpTraCuu = new System.Windows.Forms.GroupBox();
            this.btnLichSuHoaDon = new System.Windows.Forms.Button();
            this.btnBaoHanh = new System.Windows.Forms.Button();
            this.btnDangXuat = new System.Windows.Forms.Button();
            this.btnThoat = new System.Windows.Forms.Button();
            this.grpQuanLy.SuspendLayout();
            this.grpBanHang.SuspendLayout();
            this.grpTraCuu.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(0, 84, 147);
            this.lblTieuDe.Location = new System.Drawing.Point(150, 18);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "QUẢN LÝ CỬA HÀNG THIẾT BỊ CÔNG NGHỆ";
            // 
            // lblNguoiDung
            // 
            this.lblNguoiDung.AutoSize = true;
            this.lblNguoiDung.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblNguoiDung.Location = new System.Drawing.Point(22, 65);
            this.lblNguoiDung.Name = "lblNguoiDung";
            this.lblNguoiDung.TabIndex = 1;
            this.lblNguoiDung.Text = "Xin chào:";
            // 
            // grpQuanLy
            // 
            this.grpQuanLy.Controls.Add(this.btnLoaiHang);
            this.grpQuanLy.Controls.Add(this.btnSanPham);
            this.grpQuanLy.Controls.Add(this.btnNhapKho);
            this.grpQuanLy.Controls.Add(this.btnThongKe);
            this.grpQuanLy.Location = new System.Drawing.Point(20, 100);
            this.grpQuanLy.Name = "grpQuanLy";
            this.grpQuanLy.Size = new System.Drawing.Size(680, 105);
            this.grpQuanLy.TabIndex = 2;
            this.grpQuanLy.TabStop = false;
            this.grpQuanLy.Text = "Quản lý (chỉ Admin)";
            // 
            // btnLoaiHang
            // 
            this.btnLoaiHang.Location = new System.Drawing.Point(20, 35);
            this.btnLoaiHang.Name = "btnLoaiHang";
            this.btnLoaiHang.Size = new System.Drawing.Size(150, 50);
            this.btnLoaiHang.TabIndex = 0;
            this.btnLoaiHang.Text = "Loại hàng";
            this.btnLoaiHang.UseVisualStyleBackColor = true;
            this.btnLoaiHang.Click += new System.EventHandler(this.btnLoaiHang_Click);
            // 
            // btnSanPham
            // 
            this.btnSanPham.Location = new System.Drawing.Point(185, 35);
            this.btnSanPham.Name = "btnSanPham";
            this.btnSanPham.Size = new System.Drawing.Size(150, 50);
            this.btnSanPham.TabIndex = 1;
            this.btnSanPham.Text = "Sản phẩm";
            this.btnSanPham.UseVisualStyleBackColor = true;
            this.btnSanPham.Click += new System.EventHandler(this.btnSanPham_Click);
            // 
            // btnNhapKho
            // 
            this.btnNhapKho.Location = new System.Drawing.Point(350, 35);
            this.btnNhapKho.Name = "btnNhapKho";
            this.btnNhapKho.Size = new System.Drawing.Size(150, 50);
            this.btnNhapKho.TabIndex = 2;
            this.btnNhapKho.Text = "Nhập kho";
            this.btnNhapKho.UseVisualStyleBackColor = true;
            this.btnNhapKho.Click += new System.EventHandler(this.btnNhapKho_Click);
            // 
            // btnThongKe
            // 
            this.btnThongKe.Location = new System.Drawing.Point(515, 35);
            this.btnThongKe.Name = "btnThongKe";
            this.btnThongKe.Size = new System.Drawing.Size(150, 50);
            this.btnThongKe.TabIndex = 3;
            this.btnThongKe.Text = "Thống kê";
            this.btnThongKe.UseVisualStyleBackColor = true;
            this.btnThongKe.Click += new System.EventHandler(this.btnThongKe_Click);
            // 
            // grpBanHang
            // 
            this.grpBanHang.Controls.Add(this.btnBanHang);
            this.grpBanHang.Controls.Add(this.btnKhachHang);
            this.grpBanHang.Location = new System.Drawing.Point(20, 215);
            this.grpBanHang.Name = "grpBanHang";
            this.grpBanHang.Size = new System.Drawing.Size(680, 105);
            this.grpBanHang.TabIndex = 3;
            this.grpBanHang.TabStop = false;
            this.grpBanHang.Text = "Bán hàng";
            // 
            // btnBanHang
            // 
            this.btnBanHang.Location = new System.Drawing.Point(20, 35);
            this.btnBanHang.Name = "btnBanHang";
            this.btnBanHang.Size = new System.Drawing.Size(150, 50);
            this.btnBanHang.TabIndex = 0;
            this.btnBanHang.Text = "Bán hàng - Lập hóa đơn";
            this.btnBanHang.UseVisualStyleBackColor = true;
            this.btnBanHang.Click += new System.EventHandler(this.btnBanHang_Click);
            // 
            // btnKhachHang
            // 
            this.btnKhachHang.Location = new System.Drawing.Point(185, 35);
            this.btnKhachHang.Name = "btnKhachHang";
            this.btnKhachHang.Size = new System.Drawing.Size(150, 50);
            this.btnKhachHang.TabIndex = 1;
            this.btnKhachHang.Text = "Khách hàng";
            this.btnKhachHang.UseVisualStyleBackColor = true;
            this.btnKhachHang.Click += new System.EventHandler(this.btnKhachHang_Click);
            // 
            // grpTraCuu
            // 
            this.grpTraCuu.Controls.Add(this.btnLichSuHoaDon);
            this.grpTraCuu.Controls.Add(this.btnBaoHanh);
            this.grpTraCuu.Location = new System.Drawing.Point(20, 330);
            this.grpTraCuu.Name = "grpTraCuu";
            this.grpTraCuu.Size = new System.Drawing.Size(680, 105);
            this.grpTraCuu.TabIndex = 4;
            this.grpTraCuu.TabStop = false;
            this.grpTraCuu.Text = "Tra cứu";
            // 
            // btnLichSuHoaDon
            // 
            this.btnLichSuHoaDon.Location = new System.Drawing.Point(20, 35);
            this.btnLichSuHoaDon.Name = "btnLichSuHoaDon";
            this.btnLichSuHoaDon.Size = new System.Drawing.Size(150, 50);
            this.btnLichSuHoaDon.TabIndex = 0;
            this.btnLichSuHoaDon.Text = "Lịch sử hóa đơn";
            this.btnLichSuHoaDon.UseVisualStyleBackColor = true;
            this.btnLichSuHoaDon.Click += new System.EventHandler(this.btnLichSuHoaDon_Click);
            // 
            // btnBaoHanh
            // 
            this.btnBaoHanh.Location = new System.Drawing.Point(185, 35);
            this.btnBaoHanh.Name = "btnBaoHanh";
            this.btnBaoHanh.Size = new System.Drawing.Size(150, 50);
            this.btnBaoHanh.TabIndex = 1;
            this.btnBaoHanh.Text = "Tra cứu bảo hành";
            this.btnBaoHanh.UseVisualStyleBackColor = true;
            this.btnBaoHanh.Click += new System.EventHandler(this.btnBaoHanh_Click);
            // 
            // btnDangXuat
            // 
            this.btnDangXuat.Location = new System.Drawing.Point(480, 58);
            this.btnDangXuat.Name = "btnDangXuat";
            this.btnDangXuat.Size = new System.Drawing.Size(105, 32);
            this.btnDangXuat.TabIndex = 5;
            this.btnDangXuat.Text = "Đăng xuất";
            this.btnDangXuat.UseVisualStyleBackColor = true;
            this.btnDangXuat.Click += new System.EventHandler(this.btnDangXuat_Click);
            // 
            // btnThoat
            // 
            this.btnThoat.Location = new System.Drawing.Point(595, 58);
            this.btnThoat.Name = "btnThoat";
            this.btnThoat.Size = new System.Drawing.Size(105, 32);
            this.btnThoat.TabIndex = 6;
            this.btnThoat.Text = "Thoát";
            this.btnThoat.UseVisualStyleBackColor = true;
            this.btnThoat.Click += new System.EventHandler(this.btnThoat_Click);
            // 
            // FrmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(720, 470);
            this.Controls.Add(this.btnThoat);
            this.Controls.Add(this.btnDangXuat);
            this.Controls.Add(this.grpTraCuu);
            this.Controls.Add(this.grpBanHang);
            this.Controls.Add(this.grpQuanLy);
            this.Controls.Add(this.lblNguoiDung);
            this.Controls.Add(this.lblTieuDe);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản lý cửa hàng thiết bị công nghệ";
            this.Load += new System.EventHandler(this.FrmMain_Load);
            this.grpQuanLy.ResumeLayout(false);
            this.grpQuanLy.PerformLayout();
            this.grpBanHang.ResumeLayout(false);
            this.grpBanHang.PerformLayout();
            this.grpTraCuu.ResumeLayout(false);
            this.grpTraCuu.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblNguoiDung;
        private System.Windows.Forms.GroupBox grpQuanLy;
        private System.Windows.Forms.Button btnLoaiHang;
        private System.Windows.Forms.Button btnSanPham;
        private System.Windows.Forms.Button btnNhapKho;
        private System.Windows.Forms.Button btnThongKe;
        private System.Windows.Forms.GroupBox grpBanHang;
        private System.Windows.Forms.Button btnBanHang;
        private System.Windows.Forms.Button btnKhachHang;
        private System.Windows.Forms.GroupBox grpTraCuu;
        private System.Windows.Forms.Button btnLichSuHoaDon;
        private System.Windows.Forms.Button btnBaoHanh;
        private System.Windows.Forms.Button btnDangXuat;
        private System.Windows.Forms.Button btnThoat;
    }
}
