using System.Data;
using QuanLyCuaHang.DAL;
using QuanLyCuaHang.Models;
using QuanLyCuaHang.Utils;

namespace QuanLyCuaHang.Forms
{
    public partial class FrmNhapKho : Form
    {
        private readonly SanPhamDAL sanPhamDAL = new SanPhamDAL();
        private readonly PhieuNhapDAL phieuNhapDAL = new PhieuNhapDAL();

        // Bảng tạm chứa các dòng của phiếu nhập đang lập (chưa lưu vào CSDL)
        private DataTable dtChiTiet;

        public FrmNhapKho()
        {
            InitializeComponent();
        }

        private void FrmNhapKho_Load(object sender, EventArgs e)
        {
            lblNguoiNhap.Text = "Người nhập: " + Session.HoTen;

            dtChiTiet = new DataTable();
            dtChiTiet.Columns.Add("MaSP", typeof(int));
            dtChiTiet.Columns.Add("TenSP", typeof(string));
            dtChiTiet.Columns.Add("SoLuong", typeof(int));
            dtChiTiet.Columns.Add("GiaNhap", typeof(decimal));
            dtChiTiet.Columns.Add("ThanhTien", typeof(decimal));
            dgvChiTiet.DataSource = dtChiTiet;
            GridHelper.DatTieuDe(dgvChiTiet, "MaSP", "Mã SP", "TenSP", "Tên sản phẩm",
                "SoLuong", "Số lượng", "GiaNhap", "Giá nhập", "ThanhTien", "Thành tiền");
            GridHelper.DinhDangTien(dgvChiTiet, "GiaNhap", "ThanhTien");
            dgvChiTiet.Columns["TenSP"].FillWeight = 200;

            TaiSanPham();
            TaiDanhSachPhieuNhap();
        }

        private void TaiSanPham()
        {
            try
            {
                cboSanPham.DataSource = sanPhamDAL.LayDanhSachChoComboBox();
                cboSanPham.DisplayMember = "HienThi";
                cboSanPham.ValueMember = "MaSP";
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
        }

        private void TaiDanhSachPhieuNhap()
        {
            try
            {
                dgvPhieuNhap.DataSource = phieuNhapDAL.LayDanhSach();
                GridHelper.DatTieuDe(dgvPhieuNhap, "MaPN", "Mã phiếu", "NgayNhap", "Ngày nhập",
                    "NhaCungCap", "Nhà cung cấp", "NguoiNhap", "Người nhập",
                    "TongSoLuong", "Tổng số lượng", "TongTien", "Tổng tiền");
                GridHelper.DinhDangTien(dgvPhieuNhap, "TongTien");
                GridHelper.DinhDangNgay(dgvPhieuNhap, "dd/MM/yyyy HH:mm", "NgayNhap");
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
        }

        private void CapNhatTongTien()
        {
            decimal tong = 0;
            foreach (DataRow r in dtChiTiet.Rows) tong += (decimal)r["ThanhTien"];
            lblTongTien.Text = "Tổng tiền: " + GridHelper.Tien(tong);
        }

        /// <summary>Chọn sản phẩm thì gợi ý giá nhập hiện tại của sản phẩm đó.</summary>
        private void cboSanPham_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataRowView sp = cboSanPham.SelectedItem as DataRowView;
            if (sp == null) return;
            decimal gia = Convert.ToDecimal(sp["GiaNhap"]);
            numGiaNhap.Value = Math.Min(gia, numGiaNhap.Maximum);
        }

        private void btnThemDong_Click(object sender, EventArgs e)
        {
            DataRowView sp = cboSanPham.SelectedItem as DataRowView;
            if (sp == null)
            {
                ThongBao.CanhBao("Vui lòng chọn sản phẩm.");
                return;
            }
            int soLuong = (int)numSoLuong.Value;
            decimal giaNhap = numGiaNhap.Value;
            if (soLuong <= 0)
            {
                ThongBao.CanhBao("Số lượng nhập phải lớn hơn 0.");
                return;
            }
            if (giaNhap <= 0)
            {
                ThongBao.CanhBao("Giá nhập phải lớn hơn 0.");
                return;
            }

            int maSP = Convert.ToInt32(sp["MaSP"]);

            // Nếu sản phẩm đã có trong phiếu thì cộng dồn số lượng và cập nhật giá
            foreach (DataRow r in dtChiTiet.Rows)
            {
                if ((int)r["MaSP"] == maSP)
                {
                    r["SoLuong"] = (int)r["SoLuong"] + soLuong;
                    r["GiaNhap"] = giaNhap;
                    r["ThanhTien"] = (int)r["SoLuong"] * giaNhap;
                    CapNhatTongTien();
                    return;
                }
            }

            dtChiTiet.Rows.Add(maSP, sp["TenSP"].ToString(), soLuong, giaNhap, soLuong * giaNhap);
            CapNhatTongTien();
            numSoLuong.Value = 1;
        }

        private void btnXoaDong_Click(object sender, EventArgs e)
        {
            if (dgvChiTiet.CurrentRow == null)
            {
                ThongBao.CanhBao("Vui lòng chọn dòng cần xóa.");
                return;
            }
            dgvChiTiet.Rows.Remove(dgvChiTiet.CurrentRow);
            CapNhatTongTien();
        }

        private void btnLuuPhieu_Click(object sender, EventArgs e)
        {
            string nhaCungCap = txtNhaCungCap.Text.Trim();
            if (nhaCungCap == "")
            {
                ThongBao.CanhBao("Vui lòng nhập tên nhà cung cấp.");
                txtNhaCungCap.Focus();
                return;
            }
            if (dtChiTiet.Rows.Count == 0)
            {
                ThongBao.CanhBao("Phiếu nhập chưa có sản phẩm nào.");
                return;
            }
            if (!ThongBao.XacNhan("Xác nhận lưu phiếu nhập?")) return;

            List<ChiTietNhap> ds = new List<ChiTietNhap>();
            foreach (DataRow r in dtChiTiet.Rows)
            {
                ds.Add(new ChiTietNhap
                {
                    MaSP = (int)r["MaSP"],
                    SoLuong = (int)r["SoLuong"],
                    GiaNhap = (decimal)r["GiaNhap"]
                });
            }

            try
            {
                int maPN = phieuNhapDAL.LuuPhieuNhap(nhaCungCap, Session.MaTK, ds);
                ThongBao.ThanhCong("Lưu phiếu nhập thành công. Mã phiếu: " + maPN + "\nTồn kho đã được cập nhật.");
                LamMoiPhieu();
                TaiSanPham();
                TaiDanhSachPhieuNhap();
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
        }

        private void LamMoiPhieu()
        {
            txtNhaCungCap.Clear();
            dtChiTiet.Rows.Clear();
            numSoLuong.Value = 1;
            CapNhatTongTien();
            txtNhaCungCap.Focus();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoiPhieu();
            TaiSanPham();
            TaiDanhSachPhieuNhap();
        }
    }
}
