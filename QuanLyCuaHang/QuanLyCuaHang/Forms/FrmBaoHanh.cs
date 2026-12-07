using System.Data;
using QuanLyCuaHang.DAL;
using QuanLyCuaHang.Utils;

namespace QuanLyCuaHang.Forms
{
    public partial class FrmBaoHanh : Form
    {
        private readonly HoaDonDAL hoaDonDAL = new HoaDonDAL();

        public FrmBaoHanh()
        {
            InitializeComponent();
        }

        private void FrmBaoHanh_Load(object sender, EventArgs e)
        {
            txtTuKhoa.Focus();
        }

        private void btnTraCuu_Click(object sender, EventArgs e)
        {
            string tuKhoa = txtTuKhoa.Text.Trim();
            if (tuKhoa == "")
            {
                ThongBao.CanhBao(rdoSerial.Checked
                    ? "Vui lòng nhập mã Serial/IMEI cần tra cứu."
                    : "Vui lòng nhập số điện thoại khách hàng cần tra cứu.");
                txtTuKhoa.Focus();
                return;
            }

            try
            {
                DataTable dt = hoaDonDAL.TraCuuBaoHanh(tuKhoa, rdoSerial.Checked);
                dgvKetQua.DataSource = dt;
                GridHelper.DatTieuDe(dgvKetQua, "Serial", "Serial/IMEI", "TenSP", "Thiết bị",
                    "TenKH", "Khách hàng", "SoDienThoai", "SĐT", "MaHD", "Mã HĐ",
                    "NgayMua", "Ngày mua", "BaoHanhThang", "BH (tháng)",
                    "NgayHetHan", "Ngày hết hạn", "TrangThai", "Trạng thái");
                GridHelper.DinhDangNgay(dgvKetQua, "dd/MM/yyyy", "NgayMua", "NgayHetHan");
                dgvKetQua.Columns["TenSP"].FillWeight = 160;

                if (dt.Rows.Count == 0)
                {
                    lblKetQua.Text = "Không tìm thấy thiết bị nào đã bán phù hợp với từ khóa.";
                    ThongBao.CanhBao("Không tìm thấy dữ liệu bảo hành.");
                }
                else
                {
                    int conHan = 0;
                    foreach (DataRow r in dt.Rows)
                        if (r["TrangThai"].ToString() == "Còn bảo hành") conHan++;
                    lblKetQua.Text = "Tìm thấy " + dt.Rows.Count + " thiết bị: " + conHan +
                                     " còn bảo hành, " + (dt.Rows.Count - conHan) + " hết hạn.";
                }
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtTuKhoa.Clear();
            rdoSerial.Checked = true;
            dgvKetQua.DataSource = null;
            lblKetQua.Text = "Nhập Serial/IMEI hoặc số điện thoại rồi bấm Tra cứu.";
            txtTuKhoa.Focus();
        }

        /// <summary>Tô màu cột trạng thái: xanh = còn bảo hành, đỏ = hết hạn.</summary>
        private void dgvKetQua_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || dgvKetQua.Columns[e.ColumnIndex].Name != "TrangThai" || e.Value == null) return;
            bool conHan = e.Value.ToString() == "Còn bảo hành";
            e.CellStyle.ForeColor = conHan ? Color.Green : Color.Red;
            e.CellStyle.Font = new Font(dgvKetQua.Font, FontStyle.Bold);
        }
    }
}
