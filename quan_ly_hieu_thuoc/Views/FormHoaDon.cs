using quan_ly_hieu_thuoc.Model;
using quanLyHieuThuoc.Model;
using quanLyHieuThuoc.Views;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace quan_ly_hieu_thuoc.Views
{
    public partial class FormHoaDon : Form
    {
        public FormHoaDon()
        {
            InitializeComponent();
            comboBoxKhachHang.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxNhanVien.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxBacSi.DropDownStyle = ComboBoxStyle.DropDownList;


            var listKhachHang = KhachHangDAO.List();
            var listNhanVien = NhanVienDAO.List();
            var listBacSi = BacSiDAO.List();


            comboBoxKhachHang.DataSource = listKhachHang;
            comboBoxKhachHang.DisplayMember = "tenKhachHang";
            comboBoxKhachHang.ValueMember = "maKhachHang";

            comboBoxNhanVien.DataSource = listNhanVien;
            comboBoxNhanVien.DisplayMember = "tenNhanVien";
            comboBoxNhanVien.ValueMember = "maNhanVien";

            comboBoxBacSi.DataSource = listBacSi;
            comboBoxBacSi.DisplayMember = "tenBacSi";
            comboBoxBacSi.ValueMember = "maBacSi";
        }



        private void textMaBacSi_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            // Kiểm tra xem có khách hàng nào được chọn không
            if (comboBoxKhachHang.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn khách hàng.");
                return;
            }
            // Kiểm tra xem có nhân viên nào được chọn không
            if (comboBoxNhanVien.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn nhân viên.");
                return;
            }
           
            // Kiểm tra xem có dược sĩ nào được chọn không
            if (comboBoxBacSi.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn dược sĩ.");
                return;
            }

            int maNhanVien = (int)comboBoxNhanVien.SelectedValue;
            int maKhachHang = (int)comboBoxKhachHang.SelectedValue;
            int maBacSi = (int)comboBoxBacSi.SelectedValue;
            var ghiChu = textGhiChu.Text;
            HoaDon hoaDon = new HoaDon()
            {
                maNhanVien = maNhanVien,
                maKhachHang = maKhachHang,
                maBacSi = maBacSi,
                ghiChu = ghiChu,

                ngayXuatString = dateTimePickerNgayXuat.Value,
                // Các trường dữ liệu khác
            };

            int rowsAffected = HoaDonDAO.Create(hoaDon);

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

        private void btnLoad_Click(object sender, EventArgs e)
        {
            List<HoaDon> hoaDonList = HoaDonDAO.List();
            foreach (var hoadon in hoaDonList)
            {
                hoadon.KhachHang = KhachHangDAO.Find(hoadon.maKhachHang);
                hoadon.NhanVien = NhanVienDAO.Find(hoadon.maNhanVien);
                hoadon.BacSi = BacSiDAO.Find(hoadon.maBacSi);
            }

            // Đặt DataSource của DataGridView là danh sách BacSi
            dataGridViewHoaDon.DataSource = hoaDonList;

            // Đặt tên cột và hiển thị tên cột tương ứng với các thuộc tính của đối tượng BacSi
            dataGridViewHoaDon.Columns["maHoaDon"].HeaderText = "Mã số";
            dataGridViewHoaDon.Columns["KhachHang"].HeaderText = "Tên khách hàng";
            dataGridViewHoaDon.Columns["NhanVien"].HeaderText = "Tên nhân viên";
            dataGridViewHoaDon.Columns["BacSi"].HeaderText = "Tên bác sĩ";
            dataGridViewHoaDon.Columns["ngayXuat"].HeaderText = "Ngày xuất";
            dataGridViewHoaDon.Columns["ghiChu"].HeaderText = "Ghi chú";


            // Ẩn cột ngaySinhDate
            dataGridViewHoaDon.Columns["maKhachHang"].Visible = false;
            dataGridViewHoaDon.Columns["maNhanVien"].Visible = false;
            dataGridViewHoaDon.Columns["maBacSi"].Visible = false;
            dataGridViewHoaDon.Columns["ngayXuatString"].Visible = false;

            // Chỉ cho xem
            foreach (DataGridViewColumn column in dataGridViewHoaDon.Columns)
            {
                column.ReadOnly = true;
            }
            // ẩn cột bên trái trong cùng
            dataGridViewHoaDon.RowHeadersVisible = false;
        }

        private int selectedMaHoaDon;

        private void dataGridViewHoaDon_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            DataGridView dataGridView = (DataGridView)sender;
            var currentRow = dataGridView.CurrentRow.Index;

            // Lấy mã hóa đơn, từ mã hóa đơn => mã khách hàng
            var MaHoaDon = int.Parse(dataGridView.Rows[currentRow].Cells[0].Value.ToString());
            selectedMaHoaDon = MaHoaDon;
            textMaHoaDon.Text = MaHoaDon.ToString();
            HoaDon HD = HoaDonDAO.Find(MaHoaDon);
            var khachhang = KhachHangDAO.Find(HD.maKhachHang);
            var nhanvien = NhanVienDAO.Find(HD.maNhanVien);
            var bacsi = BacSiDAO.Find(HD.maBacSi);
            // Select khachhang trên combobox
            comboBoxKhachHang.SelectedValue = khachhang.maKhachHang;
            comboBoxNhanVien.SelectedValue = nhanvien.maNhanVien;
            comboBoxBacSi.SelectedValue = bacsi.maBacSi;

            DateTime ngayXuat;
            if (DateTime.TryParse(dataGridView.Rows[currentRow].Cells["ngayXuat"].Value.ToString(), out ngayXuat))
            {
                dateTimePickerNgayXuat.Value = ngayXuat;
            }

            textGhiChu.Text = dataGridView.Rows[currentRow].Cells["ghiChu"].Value.ToString();


        }

        private void dataGridViewHoaDon_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textMaHoaDon.Text))
            {
                MessageBox.Show("Vui lòng nhập ID hóa đơn để cập nhật.");
                return; // Thoát khỏi phương thức nếu không có ID
            }

            int id;
            if (int.TryParse(textMaHoaDon.Text, out id))
            {

                // Tìm kiếm bác sĩ dựa trên ID
                HoaDon hoaDon = HoaDonDAO.Find(id);

                // Kiểm tra xem thông tin bác sĩ đã được tìm thấy hay chưa
                if (hoaDon != null)
                {
                    // Cập nhật thông tin bác sĩ từ các TextBox

                    int maNhanVien = (int)comboBoxNhanVien.SelectedValue;
                    int maKhachHang = (int)comboBoxKhachHang.SelectedValue;
                    int maBacSi = (int)comboBoxBacSi.SelectedValue;
                    var ghiChu = textGhiChu.Text;

                    hoaDon.maKhachHang = maKhachHang;
                    hoaDon.maNhanVien = maNhanVien;
                    hoaDon.maBacSi = maBacSi;
                    hoaDon.ghiChu = ghiChu;
                    hoaDon.ngayXuat = dateTimePickerNgayXuat.Value.ToString("yyyy-MM-dd");

                    // Gọi hàm Update để cập nhật thông tin bác sĩ trong CSDL
                    int rowsAffected = HoaDonDAO.Update(hoaDon);

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Cập nhật thông tin hành công.");
                    }
                    else
                    {
                        MessageBox.Show("Cập nhật thông tin thất bại.");
                    }
                }
                else
                {
                    MessageBox.Show("Không tìm thấy ID tương ứng.");
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textMaHoaDon.Text))
            {
                MessageBox.Show("Vui lòng nhập ID hóa đơn để xóa.");
                return; // Thoát khỏi phương thức nếu không có ID
            }
            // Lấy ID từ TextBox hoặc từ nguồn khác
            int id;
            if (int.TryParse(textMaHoaDon.Text, out id))
            {

                // Xác 
                DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa không?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    // Gọi hàm Delete để xóa bác sĩ từ CSDL
                    int rowsAffected = HoaDonDAO.Delete(id);

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Xóa thông tin công.");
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
            textMaHoaDon.Clear();
            comboBoxBacSi.SelectedIndex = -1;
            comboBoxKhachHang.SelectedIndex = -1;
            comboBoxNhanVien.SelectedIndex = -1;
            dateTimePickerNgayXuat.Value = DateTime.Now;
            textGhiChu.Clear();
        }

        private void btnChiTiet_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textMaHoaDon.Text))
            {
                MessageBox.Show("Vui lòng nhập ID hóa đơn để lấy thông tin chi tiết.");
                return; // Thoát khỏi phương thức nếu không có ID
            }
            int maHoaDon;
            if (int.TryParse(textMaHoaDon.Text, out maHoaDon))
            {

                HoaDon item = HoaDonDAO.Find(maHoaDon);

                FormChiTietHoaDon formChiTietHoaDon = new FormChiTietHoaDon(item);
                this.Hide();
                formChiTietHoaDon.StartPosition = FormStartPosition.CenterScreen;
                formChiTietHoaDon.ShowDialog();
                this.Show();
            }
            else
            {
                MessageBox.Show("ID không hợp lệ.");
            }
        }

    }
}
