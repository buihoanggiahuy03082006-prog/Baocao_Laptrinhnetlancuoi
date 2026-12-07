using System.Data;
using QuanLyCuaHang.DAL;
using QuanLyCuaHang.Utils;

namespace QuanLyCuaHang.Forms
{
    public partial class FrmLichSuHoaDon : Form
    {
        private readonly HoaDonDAL hoaDonDAL = new HoaDonDAL();

        public FrmLichSuHoaDon()
        {
            InitializeComponent();
        }

        private void FrmLichSuHoaDon_Load(object sender, EventArgs e)
        {
            dtpNgayLap.Value = DateTime.Today;
            TaiHoaDon(null, null);
        }

        private void TaiHoaDon(int? maHD, DateTime? ngay)
        {
            try
            {
                DataTable dt = hoaDonDAL.TimKiem(maHD, ngay);
                dgvHoaDon.DataSource = dt;
                GridHelper.DatTieuDe(dgvHoaDon, "MaHD", "Mã HĐ", "NgayLap", "Ngày lập",
                    "TenKH", "Khách hàng", "SoDienThoai", "SĐT", "NhanVien", "Nhân viên lập",
                    "SoThietBi", "Số thiết bị", "TongTien", "Tổng tiền");
                GridHelper.DinhDangTien(dgvHoaDon, "TongTien");
                GridHelper.DinhDangNgay(dgvHoaDon, "dd/MM/yyyy HH:mm", "NgayLap");

                if (dt.Rows.Count == 0)
                {
                    XoaChiTiet();
                    lblThongTinHD.Text = "Không tìm thấy hóa đơn phù hợp.";
                }
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
        }

        private void XoaChiTiet()
        {
            dgvChiTiet.DataSource = null;
            lblThongTinHD.Text = "Chọn một hóa đơn để xem chi tiết.";
            lblTongTien.Text = "Tổng tiền: 0 đ";
        }

        private void chkTheoNgay_CheckedChanged(object sender, EventArgs e)
        {
            dtpNgayLap.Enabled = chkTheoNgay.Checked;
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            int? maHD = null;
            string ma = txtMaHD.Text.Trim();
            if (ma != "")
            {
                int giaTri;
                if (!int.TryParse(ma, out giaTri) || giaTri <= 0)
                {
                    ThongBao.CanhBao("Mã hóa đơn phải là số nguyên dương.");
                    txtMaHD.Focus();
                    return;
                }
                maHD = giaTri;
            }
            DateTime? ngay = chkTheoNgay.Checked ? dtpNgayLap.Value.Date : (DateTime?)null;

            if (maHD == null && ngay == null)
            {
                ThongBao.CanhBao("Nhập mã hóa đơn hoặc tích chọn ngày lập để tìm kiếm.");
                return;
            }
            TaiHoaDon(maHD, ngay);
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtMaHD.Clear();
            chkTheoNgay.Checked = false;
            dtpNgayLap.Value = DateTime.Today;
            TaiHoaDon(null, null);
        }

        /// <summary>Chọn hóa đơn -> hiển thị khách hàng, chi tiết thiết bị và tổng tiền.</summary>
        private void dgvHoaDon_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvHoaDon.CurrentRow == null) return;
            try
            {
                DataGridViewRow r = dgvHoaDon.CurrentRow;
                int maHD = Convert.ToInt32(r.Cells["MaHD"].Value);

                lblThongTinHD.Text = "Hóa đơn số " + maHD +
                    "   |   Ngày lập: " + Convert.ToDateTime(r.Cells["NgayLap"].Value).ToString("dd/MM/yyyy HH:mm") +
                    "   |   Khách hàng: " + r.Cells["TenKH"].Value +
                    " - SĐT: " + r.Cells["SoDienThoai"].Value +
                    "   |   Nhân viên: " + r.Cells["NhanVien"].Value;
                lblTongTien.Text = "Tổng tiền: " + GridHelper.Tien(Convert.ToDecimal(r.Cells["TongTien"].Value));

                dgvChiTiet.DataSource = hoaDonDAL.LayChiTiet(maHD);
                GridHelper.AnCot(dgvChiTiet, "MaCTHD");
                GridHelper.DatTieuDe(dgvChiTiet, "TenSP", "Tên sản phẩm", "Serial", "Serial/IMEI",
                    "SoLuong", "SL", "DonGia", "Đơn giá", "ThanhTien", "Thành tiền",
                    "BaoHanhThang", "Bảo hành (tháng)");
                GridHelper.DinhDangTien(dgvChiTiet, "DonGia", "ThanhTien");
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
        }
    }
}
