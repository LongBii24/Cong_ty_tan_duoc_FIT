using quan_ly_hieu_thuoc.Model;
using quanLyHieuThuoc.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TrackBar;

namespace quan_ly_hieu_thuoc.Views
{
    public partial class FormKhoHang : Form
    {
        private bool isChangingDate = false;
        public FormKhoHang()
        {
            InitializeComponent();
            view();
            cbbTenThuoc.DropDownStyle = ComboBoxStyle.DropDownList;
            cbbNhanVien.DropDownStyle = ComboBoxStyle.DropDownList;
            cbbDuocSi.DropDownStyle = ComboBoxStyle.DropDownList;

            //dtpNgayNhap.Value = DateTime.Now; // Ngày nhập
            //dtpNgayXuatKho.Value = DateTime.Now; // Ngày xuất


            var listTenThuoc = ThuocDAO.List();
            var listNhanVien = NhanVienDAO.List();
            var listDuocSi = BacSiDAO.List();

            listNhanVien.Insert(0, new NhanVien { tenNhanVien = "Chọn nhân viên", maNhanVien = 0 });
            listDuocSi.Insert(0, new BacSi { tenBacSi = "Chọn bác sĩ", maBacSi = 0 });

            cbbTenThuoc.DataSource = listTenThuoc;
            cbbTenThuoc.DisplayMember = "tenThuoc";
            cbbTenThuoc.ValueMember = "maThuoc";

            cbbNhanVien.DataSource = listNhanVien;
            cbbNhanVien.DisplayMember = "tenNhanVien";
            cbbNhanVien.ValueMember = "maNhanVien";

            cbbDuocSi.DataSource = listDuocSi;
            cbbDuocSi.DisplayMember = "tenBacSi";
            cbbDuocSi.ValueMember = "maBacSi";

            cbbNhanVien.SelectedIndexChanged += CbbNhanVien_SelectedIndexChanged;
            cbbDuocSi.SelectedIndexChanged += CbbDuocSi_SelectedIndexChanged;

            dtpNgayNhap.ValueChanged += DtpNgayNhap_ValueChanged;
            dtpNgayXuatKho.ValueChanged += DtpNgayXuatKho_ValueChanged;
        }

        private void CbbNhanVien_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Khi chọn nhân viên, đặt bác sĩ thành null
            if (cbbNhanVien.SelectedValue != null && (int)cbbNhanVien.SelectedValue > 0)
            {
                cbbDuocSi.SelectedIndex = -1; // Chọn mục đầu tiên (null)
            }
        }

        private void CbbDuocSi_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Khi chọn bác sĩ, đặt nhân viên thành null
            if (cbbDuocSi.SelectedValue != null && (int)cbbDuocSi.SelectedValue > 0)
            {
                cbbNhanVien.SelectedIndex = -1; // Chọn mục đầu tiên (null)
            }
        }

        private void DtpNgayNhap_ValueChanged(object sender, EventArgs e)
        {
            if (!isChangingDate) // Kiểm tra nếu không phải đang thay đổi giá trị
            {
                isChangingDate = true; // Đặt cờ để tránh gọi lại sự kiện
                dtpNgayXuatKho.Value = DateTimePicker.MinimumDateTime; 
                isChangingDate = false; // Đặt lại cờ
            }
        }

        private void DtpNgayXuatKho_ValueChanged(object sender, EventArgs e)
        {
            if (!isChangingDate) // Kiểm tra nếu không phải đang thay đổi giá trị
            {
                isChangingDate = true; // Đặt cờ để tránh gọi lại sự kiện
                dtpNgayNhap.Value = DateTimePicker.MinimumDateTime; 
                isChangingDate = false; // Đặt lại cờ
            }
        }

        private void view()
        {
            List<KhoHang> khoHangList = KhoHangDAO.List();

            foreach (var kho in khoHangList)
            {
                kho.Thuoc = ThuocDAO.Find(kho.maThuoc);
                kho.NhanVien = NhanVienDAO.Find(kho.maNhanVien);
                kho.BacSi = BacSiDAO.Find(kho.maBacSi);
            }

            dataGridViewKhoHang.DataSource = khoHangList;

            // Đặt tên cột và hiển thị tên cột tương ứng với các thuộc tính của đối tượng KhoHang
            dataGridViewKhoHang.Columns["maLoThuoc"].HeaderText = "Mã số";
            dataGridViewKhoHang.Columns["Thuoc"].HeaderText = "Tên thuốc";
            dataGridViewKhoHang.Columns["ngaySanXuat"].HeaderText = "Ngày sản xuất";
            dataGridViewKhoHang.Columns["hanSuDung"].HeaderText = "Hạn sử dụng";
            dataGridViewKhoHang.Columns["ngayNhapKho"].HeaderText = "Ngày nhập kho";
            dataGridViewKhoHang.Columns["ngayXuatKho"].HeaderText = "Ngày xuất kho";
            dataGridViewKhoHang.Columns["soLuong"].HeaderText = "Số lượng thay đổi";
            dataGridViewKhoHang.Columns["soLuongTong"].HeaderText = "Số lượng tổng";
            dataGridViewKhoHang.Columns["NhanVien"].HeaderText = "Tên nhân viên";
            dataGridViewKhoHang.Columns["BacSi"].HeaderText = "Tên bác sĩ";

            dataGridViewKhoHang.Columns["maNhanVien"].Visible = false;
            dataGridViewKhoHang.Columns["maBacSi"].Visible = false;
            dataGridViewKhoHang.Columns["nguoiThucHien"].Visible = false;
            dataGridViewKhoHang.Columns["maThuoc"].Visible = false;

            // Đặt thứ tự xuất hiện cho các cột
            dataGridViewKhoHang.Columns["maLoThuoc"].DisplayIndex = 0;
            dataGridViewKhoHang.Columns["Thuoc"].DisplayIndex = 1;
            dataGridViewKhoHang.Columns["ngaySanXuat"].DisplayIndex = 2;
            dataGridViewKhoHang.Columns["hanSuDung"].DisplayIndex = 3;
            dataGridViewKhoHang.Columns["ngayNhapKho"].DisplayIndex = 4;
            dataGridViewKhoHang.Columns["ngayXuatKho"].DisplayIndex = 5;
            dataGridViewKhoHang.Columns["soLuong"].DisplayIndex = 6;
            dataGridViewKhoHang.Columns["soLuongTong"].DisplayIndex = 7;
            dataGridViewKhoHang.Columns["NhanVien"].DisplayIndex = 8;
            dataGridViewKhoHang.Columns["BacSi"].DisplayIndex = 9;

            // Đặt các cột là chỉ đọc
            foreach (DataGridViewColumn column in dataGridViewKhoHang.Columns)
            {
                column.ReadOnly = true;
            }

            dataGridViewKhoHang.RowHeadersVisible = false;

            // Đặt định dạng cho các cột ngày
            dataGridViewKhoHang.Columns["ngaySanXuat"].DefaultCellStyle.Format = "dd/MM/yyyy";
            dataGridViewKhoHang.Columns["hanSuDung"].DefaultCellStyle.Format = "dd/MM/yyyy";
            dataGridViewKhoHang.Columns["ngayNhapKho"].DefaultCellStyle.Format = "dd/MM/yyyy";
            dataGridViewKhoHang.Columns["ngayXuatKho"].DefaultCellStyle.Format = "dd/MM/yyyy";
        }

        private int selectedMaLoThuoc;
        private void dataGridViewKhoHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            DataGridView dataGridView = (DataGridView)sender;
            var currentRow = dataGridView.CurrentRow.Index;
            var maLoThuoc = int.Parse(dataGridView.Rows[currentRow].Cells[0].Value.ToString());
            selectedMaLoThuoc = maLoThuoc;
            txtMaLo.Text = maLoThuoc.ToString();
            KhoHang KH = KhoHangDAO.Find(maLoThuoc);
            txtMaLo.Text = dataGridView.Rows[currentRow].Cells["maLoThuoc"].Value.ToString();

            DateTime ngaySanXuat;
            if (dataGridView.Rows[currentRow].Cells[1].Value != null &&
    !       string.IsNullOrEmpty(dataGridView.Rows[currentRow].Cells[1].Value.ToString()))
            {
                DateTime.TryParse(dataGridView.Rows[currentRow].Cells[1].Value.ToString(), out ngaySanXuat);
            }

            DateTime hanSuDung;
            if (DateTime.TryParse(dataGridView.Rows[currentRow].Cells[2].Value.ToString(), out hanSuDung))
            {
                dtpHanSuDung.Value = hanSuDung;
            }

            DateTime ngayNhapKho;
            if (DateTime.TryParse(dataGridView.Rows[currentRow].Cells[3].Value.ToString(), out ngayNhapKho))
            {
                dtpNgayNhap.Value = ngayNhapKho;
            }

            DateTime ngayXuatKho;
            if (DateTime.TryParse(dataGridView.Rows[currentRow].Cells[4].Value.ToString(), out ngayXuatKho))
            {
                dtpNgayXuatKho.Value = ngayXuatKho;
            }

            txtSoLuong.Text = dataGridView.Rows[currentRow].Cells[5].Value.ToString();
            var nhanvien = NhanVienDAO.Find(KH.maNhanVien);
            var bacsi = BacSiDAO.Find(KH.maBacSi);
            cbbNhanVien.SelectedValue = nhanvien.maNhanVien;
            cbbDuocSi.SelectedValue = bacsi.maBacSi;
        }
        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dataGridViewKhoHang_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void FormKhoHang_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            view();
        }

        private void dtpHanSuDung_ValueChanged(object sender, EventArgs e)
        {

        }

        private void btnCreate_Click_1(object sender, EventArgs e)
        {
            DateTime? ngayNhap = dtpNgayNhap.Value == DateTimePicker.MinimumDateTime ? (DateTime?)null : dtpNgayNhap.Value;
            DateTime? ngayXuat = dtpNgayXuatKho.Value == DateTimePicker.MinimumDateTime ? (DateTime?)null : dtpNgayXuatKho.Value;
            // Kiểm tra xem có khách hàng nào được chọn không
            if (cbbTenThuoc.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn thuốc.");
                return;
            }
            // Kiểm tra xem có nhân viên nào được chọn không

            // Kiểm tra xem có dược sĩ nào được chọn không
            
            if (cbbNhanVien.SelectedValue == null && cbbDuocSi.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn ít nhất một nhân viên hoặc bác sĩ.");
                return;
            }

            int maThuoc = (int)cbbTenThuoc.SelectedValue;
            int maNhanVien = cbbNhanVien.SelectedValue != null ? (int)cbbNhanVien.SelectedValue : -1; // Hoặc -1 nếu không tồn tại
            int maBacSi = cbbDuocSi.SelectedValue != null ? (int)cbbDuocSi.SelectedValue : -1; // Hoặc -1 nếu không tồn tại

            int soLuong;
            if (!int.TryParse(txtSoLuong.Text, out soLuong))
            {
                MessageBox.Show("Số lượng không hợp lệ.");
                return; // Thoát khỏi phương thức nếu số lượng không hợp lệ
            }

            KhoHang khoHang = new KhoHang()
            {
                maThuoc = maThuoc,
                maNhanVien = maNhanVien,
                maBacSi = maBacSi,
                soLuong = soLuong,
                ngaySanXuat = dtpNgaySanXuat.Value, // Lưu trữ trực tiếp dưới dạng DateTime
                hanSuDung = dtpHanSuDung.Value, // Lưu trữ trực tiếp dưới dạng DateTime
                ngayNhapKho = dtpNgayNhap.Value, // Lưu trữ trực tiếp dưới dạng DateTime
                ngayXuatKho = dtpNgayXuatKho.Value // Lưu trữ trực tiếp dưới dạng DateTime
                //ngayNhapKho = dtpNgayNhap.Value.ToString(),
                //ngayXuatKho = dtpNgayXuatKho.Value.ToString(),


            };

            int rowsAffected = KhoHangDAO.Create(khoHang);



            if (rowsAffected > 0)
            {
                // Hiển thị thông báo hoặc xử lý khi thêm mới thành công
                MessageBox.Show("Thêm mới thành công");
            }
            else
            {
                // Hiển thị thông báo hoặc xử lý khi thêm mới không thành công
                MessageBox.Show("Thêm mới không thành công");
            }
        }

        private void btnUpdate_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaLo.Text))
            {
                MessageBox.Show("Vui lòng nhập ID lô thuốc để cập nhật.");
                return; // Thoát khỏi phương thức nếu không có ID
            }

            // Lấy ID từ TextBox hoặc từ nguồn khác
            int id;
            if (int.TryParse(txtMaLo.Text, out id))
            {

                // Tìm kiếm bác sĩ dựa trên ID
                KhoHang kho = KhoHangDAO.Find(id);

                // Kiểm tra xem thông tin bác sĩ đã được tìm thấy hay chưa

                int soLuong;
                if (!int.TryParse(txtSoLuong.Text, out soLuong))
                {
                    MessageBox.Show("Số lượng không hợp lệ.");
                    return; // Thoát khỏi phương thức nếu số lượng không hợp lệ
                }

                if (kho != null)
                {

                    int maThuoc = (int)cbbTenThuoc.SelectedValue;
                    int maNhanVien = (int)cbbNhanVien.SelectedValue;
                    int maDuocSi = (int)cbbDuocSi.SelectedValue;
                    kho.maThuoc = maThuoc;
                    kho.maNhanVien = maNhanVien;
                    kho.maBacSi = maDuocSi;
                    

                    kho.soLuong = soLuong;
                    kho.ngaySanXuat = dtpNgaySanXuat.Value;
                    kho.hanSuDung = dtpHanSuDung.Value;
                    kho.ngayNhapKho = dtpNgayNhap.Value;
                    kho.ngayXuatKho = dtpNgayXuatKho.Value;



                    // Gọi hàm Update để cập nhật thông tin bác sĩ trong CSDL
                    int rowsAffected = KhoHangDAO.Update(kho);

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Cập nhật thông tin lô thuốc thành công.");
                    }
                    else
                    {
                        MessageBox.Show("Cập nhật thông tin lô thuốc thất bại.");
                    }
                }
                else
                {
                    MessageBox.Show("Không tìm thấy lô thuốc có ID tương ứng.");
                }
            }
            else
            {
                MessageBox.Show("ID không hợp lệ.");
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaLo.Text))
            {
                MessageBox.Show("Vui lòng nhập ID lô thuốc để xóa.");
                return; // Thoát khỏi phương thức nếu không có ID
            }
            // Lấy ID từ TextBox hoặc từ nguồn khác
            int id;
            if (int.TryParse(txtMaLo.Text, out id))
            {

                // Xác 
                DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa không?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    // Gọi hàm Delete để xóa bác sĩ từ CSDL
                    int rowsAffected = KhoHangDAO.Delete(id);

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Xóa thông tin thành công.");
                        // Thực hiện các thao tác khác sau khi xóa thành công                   
                    }
                    else
                    {
                        MessageBox.Show("Xóa thông tin thất bại.");
                    }
                }
            }
            else
            {
                MessageBox.Show("ID không hợp lệ.");
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            cbbTenThuoc.SelectedIndex = -1;
            cbbNhanVien.SelectedIndex = -1;
            cbbDuocSi.SelectedIndex = -1;
            dtpNgaySanXuat.Value = DateTime.Now;
            dtpHanSuDung.Value = DateTime.Now;
            dtpNgayNhap.Value = DateTime.Now;
            dtpNgayXuatKho.Value = DateTime.Now;
            txtSoLuong.Clear();
        }
    }
}
