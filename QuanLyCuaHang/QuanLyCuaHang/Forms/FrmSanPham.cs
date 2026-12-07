using System.Data;
using QuanLyCuaHang.DAL;
using QuanLyCuaHang.Utils;

namespace QuanLyCuaHang.Forms
{
    public partial class FrmSanPham : Form
    {
        private readonly SanPhamDAL sanPhamDAL = new SanPhamDAL();
        private readonly LoaiHangDAL loaiHangDAL = new LoaiHangDAL();

        public FrmSanPham()
        {
            InitializeComponent();
        }

        private void FrmSanPham_Load(object sender, EventArgs e)
        {
            try
            {
                cboLoaiHang.DataSource = loaiHangDAL.LayDanhSach();
                cboLoaiHang.DisplayMember = "TenLoai";
                cboLoaiHang.ValueMember = "MaLoai";
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
            TaiDuLieu();
            XoaTrang();
        }

        private void TaiDuLieu(string tuKhoa = "")
        {
            try
            {
                dgvSanPham.DataSource = sanPhamDAL.LayDanhSach(tuKhoa);
                GridHelper.AnCot(dgvSanPham, "MaLoai");
                GridHelper.DatTieuDe(dgvSanPham,
                    "MaSP", "Mã SP", "TenSP", "Tên sản phẩm", "TenLoai", "Loại hàng",
                    "GiaNhap", "Giá nhập", "GiaBan", "Giá bán",
                    "SoLuongTon", "Tồn kho", "BaoHanhThang", "Bảo hành (tháng)");
                GridHelper.DinhDangTien(dgvSanPham, "GiaNhap", "GiaBan");
                dgvSanPham.Columns["TenSP"].FillWeight = 200;
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
        }

        private void XoaTrang()
        {
            txtMaSP.Clear();
            txtTenSP.Clear();
            if (cboLoaiHang.Items.Count > 0) cboLoaiHang.SelectedIndex = 0;
            numGiaNhap.Value = 0;
            numGiaBan.Value = 0;
            numSoLuongTon.Value = 0;
            numBaoHanh.Value = 12;
            dgvSanPham.ClearSelection();
            txtTenSP.Focus();
        }

        private bool KiemTraHopLe()
        {
            if (txtTenSP.Text.Trim() == "")
            {
                ThongBao.CanhBao("Tên sản phẩm không được để trống.");
                txtTenSP.Focus();
                return false;
            }
            if (cboLoaiHang.SelectedValue == null)
            {
                ThongBao.CanhBao("Vui lòng chọn loại hàng (thêm loại hàng trước nếu danh sách trống).");
                return false;
            }
            if (numGiaBan.Value <= 0)
            {
                ThongBao.CanhBao("Giá bán phải lớn hơn 0.");
                numGiaBan.Focus();
                return false;
            }
            if (numGiaBan.Value < numGiaNhap.Value)
            {
                if (!ThongBao.XacNhan("Giá bán đang thấp hơn giá nhập. Bạn vẫn muốn lưu?")) return false;
            }
            return true;
        }

        private void dgvSanPham_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvSanPham.CurrentRow == null || !dgvSanPham.CurrentRow.Selected) return;
            DataGridViewRow r = dgvSanPham.CurrentRow;
            txtMaSP.Text = r.Cells["MaSP"].Value.ToString();
            txtTenSP.Text = r.Cells["TenSP"].Value.ToString();
            cboLoaiHang.SelectedValue = r.Cells["MaLoai"].Value;
            numGiaNhap.Value = Convert.ToDecimal(r.Cells["GiaNhap"].Value);
            numGiaBan.Value = Convert.ToDecimal(r.Cells["GiaBan"].Value);
            numSoLuongTon.Value = Convert.ToDecimal(r.Cells["SoLuongTon"].Value);
            numBaoHanh.Value = Convert.ToDecimal(r.Cells["BaoHanhThang"].Value);
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!KiemTraHopLe()) return;
            try
            {
                sanPhamDAL.Them(txtTenSP.Text.Trim(), Convert.ToInt32(cboLoaiHang.SelectedValue),
                    numGiaNhap.Value, numGiaBan.Value, (int)numBaoHanh.Value);
                ThongBao.ThanhCong("Thêm sản phẩm thành công.\nSố lượng tồn ban đầu = 0, hãy dùng chức năng Nhập kho để nhập hàng.");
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
            if (txtMaSP.Text == "")
            {
                ThongBao.CanhBao("Vui lòng chọn sản phẩm cần sửa.");
                return;
            }
            if (!KiemTraHopLe()) return;
            try
            {
                sanPhamDAL.Sua(int.Parse(txtMaSP.Text), txtTenSP.Text.Trim(),
                    Convert.ToInt32(cboLoaiHang.SelectedValue),
                    numGiaNhap.Value, numGiaBan.Value, (int)numBaoHanh.Value);
                ThongBao.ThanhCong("Cập nhật sản phẩm thành công.");
                TaiDuLieu(txtTimKiem.Text.Trim());
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (txtMaSP.Text == "")
            {
                ThongBao.CanhBao("Vui lòng chọn sản phẩm cần xóa.");
                return;
            }
            try
            {
                int maSP = int.Parse(txtMaSP.Text);
                if (sanPhamDAL.DaPhatSinhGiaoDich(maSP))
                {
                    ThongBao.CanhBao("Sản phẩm đã có trong phiếu nhập hoặc hóa đơn, không thể xóa.");
                    return;
                }
                if (!ThongBao.XacNhan("Bạn có chắc muốn xóa sản phẩm \"" + txtTenSP.Text + "\"?")) return;

                sanPhamDAL.Xoa(maSP);
                ThongBao.ThanhCong("Xóa sản phẩm thành công.");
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
