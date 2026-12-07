using QuanLyCuaHang.Models;
using QuanLyCuaHang.Utils;

namespace QuanLyCuaHang.Forms
{
    public partial class FrmMain : Form
    {
        /// <summary>true nếu người dùng bấm Đăng xuất (để form đăng nhập hiện lại).</summary>
        public bool DaDangXuat { get; private set; }

        public FrmMain()
        {
            InitializeComponent();
        }

        private void FrmMain_Load(object sender, EventArgs e)
        {
            string tenQuyen = Session.IsAdmin ? "Quản trị viên" : "Nhân viên";
            lblNguoiDung.Text = "Xin chào: " + Session.HoTen + "  (" + tenQuyen + ")";
            PhanQuyen();
        }

        /// <summary>
        /// Admin: dùng tất cả chức năng.
        /// Nhân viên: chỉ dùng Bán hàng, Khách hàng và Tra cứu.
        /// </summary>
        private void PhanQuyen()
        {
            bool laAdmin = Session.IsAdmin;
            btnLoaiHang.Enabled = laAdmin;
            btnSanPham.Enabled = laAdmin;
            btnNhapKho.Enabled = laAdmin;
            btnThongKe.Enabled = laAdmin;
        }

        /// <summary>Mở 1 form chức năng dạng hộp thoại. Kiểm tra quyền thêm 1 lần nữa cho chắc chắn.</summary>
        private void MoForm(Form form, bool chiDanhChoAdmin)
        {
            if (chiDanhChoAdmin && !Session.IsAdmin)
            {
                ThongBao.CanhBao("Bạn không có quyền sử dụng chức năng này.");
                form.Dispose();
                return;
            }
            using (form)
            {
                form.ShowDialog(this);
            }
        }

        private void btnLoaiHang_Click(object sender, EventArgs e)
        {
            MoForm(new FrmLoaiHang(), true);
        }

        private void btnSanPham_Click(object sender, EventArgs e)
        {
            MoForm(new FrmSanPham(), true);
        }

        private void btnNhapKho_Click(object sender, EventArgs e)
        {
            MoForm(new FrmNhapKho(), true);
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            MoForm(new FrmThongKe(), true);
        }

        private void btnBanHang_Click(object sender, EventArgs e)
        {
            MoForm(new FrmBanHang(), false);
        }

        private void btnKhachHang_Click(object sender, EventArgs e)
        {
            MoForm(new FrmKhachHang(), false);
        }

        private void btnLichSuHoaDon_Click(object sender, EventArgs e)
        {
            MoForm(new FrmLichSuHoaDon(), false);
        }

        private void btnBaoHanh_Click(object sender, EventArgs e)
        {
            MoForm(new FrmBaoHanh(), false);
        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            if (ThongBao.XacNhan("Bạn có muốn đăng xuất không?"))
            {
                DaDangXuat = true;
                this.Close();
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            if (ThongBao.XacNhan("Bạn có muốn thoát chương trình không?"))
            {
                DaDangXuat = false;
                this.Close();
            }
        }
    }
}
