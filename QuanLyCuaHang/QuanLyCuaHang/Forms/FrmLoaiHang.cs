using QuanLyCuaHang.DAL;
using QuanLyCuaHang.Utils;

namespace QuanLyCuaHang.Forms
{
    public partial class FrmLoaiHang : Form
    {
        private readonly LoaiHangDAL loaiHangDAL = new LoaiHangDAL();

        public FrmLoaiHang()
        {
            InitializeComponent();
            txtTimKiem.PlaceholderText = "Nhập tên loại cần tìm";
        }

        private void FrmLoaiHang_Load(object sender, EventArgs e)
        {
            TaiDuLieu();
        }

        private void TaiDuLieu(string tuKhoa = "")
        {
            try
            {
                dgvLoaiHang.DataSource = loaiHangDAL.LayDanhSach(tuKhoa);
                GridHelper.DatTieuDe(dgvLoaiHang, "MaLoai", "Mã loại", "TenLoai", "Tên loại hàng");
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
        }

        private void XoaTrang()
        {
            txtMaLoai.Clear();
            txtTenLoai.Clear();
            dgvLoaiHang.ClearSelection();
            txtTenLoai.Focus();
        }

        /// <summary>Kiểm tra dữ liệu nhập. maLoai = 0 khi thêm mới.</summary>
        private bool KiemTraHopLe(int maLoai)
        {
            string ten = txtTenLoai.Text.Trim();
            if (ten == "")
            {
                ThongBao.CanhBao("Tên loại hàng không được để trống.");
                txtTenLoai.Focus();
                return false;
            }
            if (loaiHangDAL.TrungTen(ten, maLoai))
            {
                ThongBao.CanhBao("Tên loại hàng đã tồn tại.");
                txtTenLoai.Focus();
                return false;
            }
            return true;
        }

        private void dgvLoaiHang_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvLoaiHang.CurrentRow == null || !dgvLoaiHang.CurrentRow.Selected) return;
            txtMaLoai.Text = dgvLoaiHang.CurrentRow.Cells["MaLoai"].Value.ToString();
            txtTenLoai.Text = dgvLoaiHang.CurrentRow.Cells["TenLoai"].Value.ToString();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                if (!KiemTraHopLe(0)) return;
                loaiHangDAL.Them(txtTenLoai.Text.Trim());
                ThongBao.ThanhCong("Thêm loại hàng thành công.");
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
            if (txtMaLoai.Text == "")
            {
                ThongBao.CanhBao("Vui lòng chọn loại hàng cần sửa.");
                return;
            }
            try
            {
                int maLoai = int.Parse(txtMaLoai.Text);
                if (!KiemTraHopLe(maLoai)) return;
                loaiHangDAL.Sua(maLoai, txtTenLoai.Text.Trim());
                ThongBao.ThanhCong("Cập nhật loại hàng thành công.");
                TaiDuLieu();
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (txtMaLoai.Text == "")
            {
                ThongBao.CanhBao("Vui lòng chọn loại hàng cần xóa.");
                return;
            }
            try
            {
                int maLoai = int.Parse(txtMaLoai.Text);
                if (loaiHangDAL.DangDuocSuDung(maLoai))
                {
                    ThongBao.CanhBao("Loại hàng đang có sản phẩm, không thể xóa.");
                    return;
                }
                if (!ThongBao.XacNhan("Bạn có chắc muốn xóa loại hàng \"" + txtTenLoai.Text + "\"?")) return;

                loaiHangDAL.Xoa(maLoai);
                ThongBao.ThanhCong("Xóa loại hàng thành công.");
                TaiDuLieu();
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
