using System.Data;
using QuanLyCuaHang.DAL;
using QuanLyCuaHang.Utils;

namespace QuanLyCuaHang.Forms
{
    public partial class FrmThongKe : Form
    {
        private const int NGUONG_TON_THAP = 5;

        private readonly HoaDonDAL hoaDonDAL = new HoaDonDAL();
        private readonly SanPhamDAL sanPhamDAL = new SanPhamDAL();

        public FrmThongKe()
        {
            InitializeComponent();
        }

        private void FrmThongKe_Load(object sender, EventArgs e)
        {
            // Mặc định: từ ngày đầu tháng đến hôm nay
            dtpTuNgay.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            dtpDenNgay.Value = DateTime.Today;
            ThongKeDoanhThu();
            TaiTonKhoThap();
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            if (dtpTuNgay.Value.Date > dtpDenNgay.Value.Date)
            {
                ThongBao.CanhBao("Ngày bắt đầu không được lớn hơn ngày kết thúc.");
                return;
            }
            ThongKeDoanhThu();
            TaiTonKhoThap();
        }

        private void ThongKeDoanhThu()
        {
            try
            {
                DataTable dt = hoaDonDAL.LayTheoKhoangNgay(dtpTuNgay.Value, dtpDenNgay.Value);
                dgvHoaDon.DataSource = dt;
                GridHelper.DatTieuDe(dgvHoaDon, "MaHD", "Mã HĐ", "NgayLap", "Ngày lập",
                    "TenKH", "Khách hàng", "SoDienThoai", "SĐT", "NhanVien", "Nhân viên lập",
                    "SoThietBi", "Số thiết bị", "TongTien", "Tổng tiền");
                GridHelper.DinhDangTien(dgvHoaDon, "TongTien");
                GridHelper.DinhDangNgay(dgvHoaDon, "dd/MM/yyyy HH:mm", "NgayLap");

                decimal tongDoanhThu = 0;
                foreach (DataRow r in dt.Rows) tongDoanhThu += Convert.ToDecimal(r["TongTien"]);

                lblSoHoaDon.Text = "Số hóa đơn: " + dt.Rows.Count;
                lblTongDoanhThu.Text = "Tổng doanh thu: " + GridHelper.Tien(tongDoanhThu);
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
        }

        private void TaiTonKhoThap()
        {
            try
            {
                dgvTonThap.DataSource = sanPhamDAL.LaySanPhamTonThap(NGUONG_TON_THAP);
                GridHelper.AnCot(dgvTonThap, "MaLoai", "GiaNhap", "BaoHanhThang");
                GridHelper.DatTieuDe(dgvTonThap, "MaSP", "Mã SP", "TenSP", "Tên sản phẩm",
                    "TenLoai", "Loại hàng", "GiaBan", "Giá bán", "SoLuongTon", "Số lượng tồn");
                GridHelper.DinhDangTien(dgvTonThap, "GiaBan");
                dgvTonThap.Columns["TenSP"].FillWeight = 200;
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
        }
    }
}
