using System.Data;
using QuanLyCuaHang.DAL;
using QuanLyCuaHang.Models;
using QuanLyCuaHang.Utils;

namespace QuanLyCuaHang.Forms
{
    public partial class FrmDangNhap : Form
    {
        private readonly TaiKhoanDAL taiKhoanDAL = new TaiKhoanDAL();

        public FrmDangNhap()
        {
            InitializeComponent();
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            string tenDangNhap = txtTaiKhoan.Text.Trim();
            string matKhau = txtMatKhau.Text;

            if (tenDangNhap == "")
            {
                ThongBao.CanhBao("Vui lòng nhập tài khoản.");
                txtTaiKhoan.Focus();
                return;
            }
            if (matKhau == "")
            {
                ThongBao.CanhBao("Vui lòng nhập mật khẩu.");
                txtMatKhau.Focus();
                return;
            }

            try
            {
                DataRow tk = taiKhoanDAL.DangNhap(tenDangNhap, matKhau);
                if (tk == null)
                {
                    ThongBao.CanhBao("Sai tài khoản hoặc mật khẩu.");
                    txtMatKhau.Clear();
                    txtMatKhau.Focus();
                    return;
                }

                // Lưu thông tin phiên đăng nhập
                Session.MaTK = Convert.ToInt32(tk["MaTK"]);
                Session.TenDangNhap = tk["TenDangNhap"].ToString();
                Session.HoTen = tk["HoTen"].ToString();
                Session.VaiTro = tk["VaiTro"].ToString();

                // Mở form chính, ẩn form đăng nhập
                this.Hide();
                FrmMain frmMain = new FrmMain();
                frmMain.ShowDialog();

                if (frmMain.DaDangXuat)
                {
                    // Đăng xuất: quay lại màn hình đăng nhập
                    Session.Clear();
                    txtMatKhau.Clear();
                    this.Show();
                    txtMatKhau.Focus();
                }
                else
                {
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
