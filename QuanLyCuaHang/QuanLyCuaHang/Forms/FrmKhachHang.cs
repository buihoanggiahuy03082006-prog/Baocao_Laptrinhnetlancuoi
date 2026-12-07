using System.Text.RegularExpressions;
using QuanLyCuaHang.DAL;
using QuanLyCuaHang.Utils;

namespace QuanLyCuaHang.Forms
{
    public partial class FrmKhachHang : Form
    {
        private readonly KhachHangDAL khachHangDAL = new KhachHangDAL();

        public FrmKhachHang()
        {
            InitializeComponent();
        }

        private void FrmKhachHang_Load(object sender, EventArgs e)
        {
            TaiDuLieu();
            XoaTrang();
        }

        private void TaiDuLieu(string soDienThoai = "")
        {
            try
            {
                dgvKhachHang.DataSource = khachHangDAL.LayDanhSach(soDienThoai);
                GridHelper.DatTieuDe(dgvKhachHang,
                    "MaKH", "Mã KH", "TenKH", "Tên khách hàng",
                    "SoDienThoai", "Số điện thoại", "DiaChi", "Địa chỉ");
                dgvKhachHang.Columns["DiaChi"].FillWeight = 200;
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
        }

        private void XoaTrang()
        {
            txtMaKH.Clear();
            txtTenKH.Clear();
            txtSoDienThoai.Clear();
            txtDiaChi.Clear();
            dgvKhachHang.ClearSelection();
            txtTenKH.Focus();
        }

        /// <summary>Kiểm tra dữ liệu nhập. maKH = 0 khi thêm mới.</summary>
        private bool KiemTraHopLe(int maKH)
        {
            if (txtTenKH.Text.Trim() == "")
            {
                ThongBao.CanhBao("Tên khách hàng không được để trống.");
                txtTenKH.Focus();
                return false;
            }
            string sdt = txtSoDienThoai.Text.Trim();
            if (sdt == "")
            {
                ThongBao.CanhBao("Số điện thoại không được để trống.");
                txtSoDienThoai.Focus();
                return false;
            }
            // Số điện thoại: bắt đầu bằng 0, gồm 10 hoặc 11 chữ số
            if (!Regex.IsMatch(sdt, @"^0\d{9,10}$"))
            {
                ThongBao.CanhBao("Số điện thoại không hợp lệ (bắt đầu bằng 0, gồm 10-11 chữ số).");
                txtSoDienThoai.Focus();
                return false;
            }
            if (khachHangDAL.TrungSoDienThoai(sdt, maKH))
            {
                ThongBao.CanhBao("Số điện thoại đã được dùng cho khách hàng khác.");
                txtSoDienThoai.Focus();
                return false;
            }
            return true;
        }

        private string LayDiaChi()
        {
            string diaChi = txtDiaChi.Text.Trim();
            return diaChi == "" ? null : diaChi;
        }

        private void dgvKhachHang_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvKhachHang.CurrentRow == null || !dgvKhachHang.CurrentRow.Selected) return;
            DataGridViewRow r = dgvKhachHang.CurrentRow;
            txtMaKH.Text = r.Cells["MaKH"].Value.ToString();
            txtTenKH.Text = r.Cells["TenKH"].Value.ToString();
            txtSoDienThoai.Text = r.Cells["SoDienThoai"].Value.ToString();
            txtDiaChi.Text = r.Cells["DiaChi"].Value.ToString();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                if (!KiemTraHopLe(0)) return;
                khachHangDAL.Them(txtTenKH.Text.Trim(), txtSoDienThoai.Text.Trim(), LayDiaChi());
                ThongBao.ThanhCong("Thêm khách hàng thành công.");
                TaiDuLieu();
                XoaTrang();
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (txtMaKH.Text == "")
            {
                ThongBao.CanhBao("Vui lòng chọn khách hàng cần sửa.");
                return;
            }
            try
            {
                int maKH = int.Parse(txtMaKH.Text);
                if (!KiemTraHopLe(maKH)) return;
                khachHangDAL.Sua(maKH, txtTenKH.Text.Trim(), txtSoDienThoai.Text.Trim(), LayDiaChi());
                ThongBao.ThanhCong("Cập nhật khách hàng thành công.");
                TaiDuLieu(txtTimKiem.Text.Trim());
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (txtMaKH.Text == "")
            {
                ThongBao.CanhBao("Vui lòng chọn khách hàng cần xóa.");
                return;
            }
            try
            {
                int maKH = int.Parse(txtMaKH.Text);
                if (khachHangDAL.DaCoHoaDon(maKH))
                {
                    ThongBao.CanhBao("Khách hàng đã có hóa đơn mua hàng, không thể xóa.");
                    return;
                }
                if (!ThongBao.XacNhan("Bạn có chắc muốn xóa khách hàng \"" + txtTenKH.Text + "\"?")) return;

                khachHangDAL.Xoa(maKH);
                ThongBao.ThanhCong("Xóa khách hàng thành công.");
                TaiDuLieu(txtTimKiem.Text.Trim());
                XoaTrang();
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtTimKiem.Clear();
            TaiDuLieu();
            XoaTrang();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            TaiDuLieu(txtTimKiem.Text.Trim());
        }
    }
}
