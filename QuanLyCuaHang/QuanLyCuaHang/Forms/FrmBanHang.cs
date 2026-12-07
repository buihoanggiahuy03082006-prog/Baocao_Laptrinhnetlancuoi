using System.Data;
using QuanLyCuaHang.DAL;
using QuanLyCuaHang.Models;
using QuanLyCuaHang.Utils;

namespace QuanLyCuaHang.Forms
{
    public partial class FrmBanHang : Form
    {
        private readonly KhachHangDAL khachHangDAL = new KhachHangDAL();
        private readonly SanPhamDAL sanPhamDAL = new SanPhamDAL();
        private readonly HoaDonDAL hoaDonDAL = new HoaDonDAL();

        // Bảng tạm chứa các thiết bị trong hóa đơn đang lập. Mỗi dòng = 1 thiết bị = 1 Serial/IMEI.
        private DataTable dtGioHang;

        public FrmBanHang()
        {
            InitializeComponent();
        }

        private void FrmBanHang_Load(object sender, EventArgs e)
        {
            dtGioHang = new DataTable();
            dtGioHang.Columns.Add("MaSP", typeof(int));
            dtGioHang.Columns.Add("TenSP", typeof(string));
            dtGioHang.Columns.Add("Serial", typeof(string));
            dtGioHang.Columns.Add("SoLuong", typeof(int));
            dtGioHang.Columns.Add("DonGia", typeof(decimal));
            dtGioHang.Columns.Add("ThanhTien", typeof(decimal));
            dgvGioHang.DataSource = dtGioHang;
            GridHelper.DatTieuDe(dgvGioHang, "MaSP", "Mã SP", "TenSP", "Tên sản phẩm",
                "Serial", "Serial/IMEI", "SoLuong", "SL", "DonGia", "Đơn giá", "ThanhTien", "Thành tiền");
            GridHelper.DinhDangTien(dgvGioHang, "DonGia", "ThanhTien");
            dgvGioHang.Columns["TenSP"].FillWeight = 200;
            dgvGioHang.Columns["Serial"].FillWeight = 150;
            dgvGioHang.Columns["SoLuong"].FillWeight = 40;

            TaiKhachHang();
            TaiSanPham();
        }

        private void TaiKhachHang()
        {
            try
            {
                cboKhachHang.DataSource = khachHangDAL.LayDanhSachChoComboBox();
                cboKhachHang.DisplayMember = "HienThi";
                cboKhachHang.ValueMember = "MaKH";
                HienThongTinKhachHang();
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
        }

        private void TaiSanPham()
        {
            try
            {
                cboSanPham.DataSource = sanPhamDAL.LayDanhSachChoComboBox();
                cboSanPham.DisplayMember = "HienThi";
                cboSanPham.ValueMember = "MaSP";
                HienThongTinSanPham();
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
        }

        private void HienThongTinKhachHang()
        {
            DataRowView kh = cboKhachHang.SelectedItem as DataRowView;
            if (kh == null)
            {
                lblThongTinKH.Text = "SĐT: -    Địa chỉ: -";
                return;
            }
            lblThongTinKH.Text = "SĐT: " + kh["SoDienThoai"] + "    Địa chỉ: " + kh["DiaChi"];
        }

        private void HienThongTinSanPham()
        {
            DataRowView sp = cboSanPham.SelectedItem as DataRowView;
            if (sp == null)
            {
                lblThongTinSP.Text = "Tồn kho: -    Giá bán: -";
                return;
            }
            lblThongTinSP.Text = "Tồn kho: " + sp["SoLuongTon"] +
                                 "    Giá bán: " + GridHelper.Tien(Convert.ToDecimal(sp["GiaBan"]));
        }

        private void cboKhachHang_SelectedIndexChanged(object sender, EventArgs e)
        {
            HienThongTinKhachHang();
        }

        private void cboSanPham_SelectedIndexChanged(object sender, EventArgs e)
        {
            HienThongTinSanPham();
        }

        private void CapNhatTongTien()
        {
            decimal tong = 0;
            foreach (DataRow r in dtGioHang.Rows) tong += (decimal)r["ThanhTien"];
            lblTongTien.Text = "TỔNG TIỀN: " + GridHelper.Tien(tong) + "   (" + dtGioHang.Rows.Count + " thiết bị)";
        }

        /// <summary>Số thiết bị của 1 sản phẩm đang có trong hóa đơn tạm.</summary>
        private int DemTrongGio(int maSP)
        {
            int dem = 0;
            foreach (DataRow r in dtGioHang.Rows)
                if ((int)r["MaSP"] == maSP) dem++;
            return dem;
        }

        private bool SerialDaCoTrongGio(string serial)
        {
            foreach (DataRow r in dtGioHang.Rows)
                if (string.Equals(r["Serial"].ToString(), serial, StringComparison.OrdinalIgnoreCase))
                    return true;
            return false;
        }

        private void btnThemVaoHD_Click(object sender, EventArgs e)
        {
            DataRowView sp = cboSanPham.SelectedItem as DataRowView;
            if (sp == null)
            {
                ThongBao.CanhBao("Vui lòng chọn sản phẩm.");
                return;
            }

            string serial = txtSerial.Text.Trim();
            if (serial == "")
            {
                ThongBao.CanhBao("Vui lòng nhập mã Serial/IMEI của thiết bị.");
                txtSerial.Focus();
                return;
            }

            try
            {
                int maSP = Convert.ToInt32(sp["MaSP"]);

                // 1. Kiểm tra trùng Serial trong hóa đơn đang lập
                if (SerialDaCoTrongGio(serial))
                {
                    ThongBao.CanhBao("Serial/IMEI này đã có trong hóa đơn đang lập.");
                    txtSerial.SelectAll();
                    txtSerial.Focus();
                    return;
                }

                // 2. Kiểm tra Serial đã bán trước đó (đã có trong CSDL)
                if (hoaDonDAL.SerialDaBan(serial))
                {
                    ThongBao.CanhBao("Serial/IMEI \"" + serial + "\" đã được bán trước đó, không thể bán lại.");
                    txtSerial.SelectAll();
                    txtSerial.Focus();
                    return;
                }

                // 3. Kiểm tra tồn kho (lấy số tồn mới nhất từ CSDL)
                int ton = sanPhamDAL.LaySoLuongTon(maSP);
                if (DemTrongGio(maSP) + 1 > ton)
                {
                    ThongBao.CanhBao("Không đủ hàng. Sản phẩm \"" + sp["TenSP"] + "\" chỉ còn " + ton + " thiết bị trong kho.");
                    return;
                }

                decimal donGia = Convert.ToDecimal(sp["GiaBan"]);
                dtGioHang.Rows.Add(maSP, sp["TenSP"].ToString(), serial, 1, donGia, donGia * 1);
                CapNhatTongTien();

                txtSerial.Clear();
                txtSerial.Focus();
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
        }

        private void btnXoaDong_Click(object sender, EventArgs e)
        {
            if (dgvGioHang.CurrentRow == null)
            {
                ThongBao.CanhBao("Vui lòng chọn thiết bị cần xóa khỏi hóa đơn.");
                return;
            }
            dgvGioHang.Rows.Remove(dgvGioHang.CurrentRow);
            CapNhatTongTien();
        }

        private void btnLuuHoaDon_Click(object sender, EventArgs e)
        {
            if (cboKhachHang.SelectedValue == null)
            {
                ThongBao.CanhBao("Vui lòng chọn khách hàng.");
                return;
            }
            if (dtGioHang.Rows.Count == 0)
            {
                ThongBao.CanhBao("Hóa đơn chưa có thiết bị nào.");
                return;
            }

            decimal tong = 0;
            List<ChiTietBan> ds = new List<ChiTietBan>();
            foreach (DataRow r in dtGioHang.Rows)
            {
                ds.Add(new ChiTietBan
                {
                    MaSP = (int)r["MaSP"],
                    Serial = r["Serial"].ToString(),
                    DonGia = (decimal)r["DonGia"]
                });
                tong += (decimal)r["ThanhTien"];
            }

            if (!ThongBao.XacNhan("Lưu hóa đơn gồm " + ds.Count + " thiết bị, tổng tiền " + GridHelper.Tien(tong) + "?"))
                return;

            try
            {
                int maKH = Convert.ToInt32(cboKhachHang.SelectedValue);
                int maHD = hoaDonDAL.LuuHoaDon(maKH, Session.MaTK, ds);
                ThongBao.ThanhCong("Lưu hóa đơn thành công!\nMã hóa đơn: " + maHD +
                                   "\nTổng tiền: " + GridHelper.Tien(tong));
                LamMoi();
            }
            catch (Exception ex)
            {
                // Transaction đã Rollback, dữ liệu không bị thay đổi
                ThongBao.Loi(ex);
            }
        }

        private void LamMoi()
        {
            dtGioHang.Rows.Clear();
            txtSerial.Clear();
            CapNhatTongTien();
            TaiSanPham(); // tải lại để cập nhật số lượng tồn
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            if (dtGioHang.Rows.Count > 0 && !ThongBao.XacNhan("Hủy hóa đơn đang lập?")) return;
            LamMoi();
        }

        /// <summary>Mở form Khách hàng để thêm khách mới, sau đó tải lại danh sách.</summary>
        private void btnKhachMoi_Click(object sender, EventArgs e)
        {
            using (FrmKhachHang frm = new FrmKhachHang())
            {
                frm.ShowDialog(this);
            }
            object maCu = cboKhachHang.SelectedValue;
            TaiKhachHang();
            if (maCu != null) cboKhachHang.SelectedValue = maCu;
        }
    }
}
