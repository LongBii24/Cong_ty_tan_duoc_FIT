using quan_ly_hieu_thuoc.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace quan_ly_hieu_thuoc.View
{
    public partial class FormNhanVien : Form
    {
        public FormNhanVien()
        {
            InitializeComponent();
            view();
        }
        private void view()
        {
            List<NhanVien> nhanVienList = NhanVienDAO.List();

            // Đặt DataSource của DataGridView là danh sách BacSi
            dataGridViewNhanVien.DataSource = nhanVienList;

            // Đặt tên cột và hiển thị tên cột tương ứng với các thuộc tính của đối tượng BacSi
            dataGridViewNhanVien.Columns["maNhanVien"].HeaderText = "Mã số";
            dataGridViewNhanVien.Columns["tenNhanVien"].HeaderText = "Họ tên";
            dataGridViewNhanVien.Columns["gioiTinh"].HeaderText = "Giới tính";
            dataGridViewNhanVien.Columns["ngaySinh"].HeaderText = "Ngày sinh";
            dataGridViewNhanVien.Columns["diaChi"].HeaderText = "Địa chỉ";
            dataGridViewNhanVien.Columns["soDienThoai"].HeaderText = "Số điện thoại";
            dataGridViewNhanVien.Columns["email"].HeaderText = "Email";

            // Ẩn cột ngaySinhDate
            dataGridViewNhanVien.Columns["ngaySinhDate"].Visible = false;

            // Chỉ cho xem
            foreach (DataGridViewColumn column in dataGridViewNhanVien.Columns)
            {
                column.ReadOnly = true;
            }

            // Set size
            dataGridViewNhanVien.Columns["tenNhanVien"].Width = 200;
            dataGridViewNhanVien.Columns["email"].Width = 270;
            dataGridViewNhanVien.Columns["soDienThoai"].Width = 150;

            // ẩn cột bên trái trong cùng
            dataGridViewNhanVien.RowHeadersVisible = false;
        }
        private void btnLoad_Click(object sender, EventArgs e)
        {
            view();
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            NhanVien nhanVien = new NhanVien()
            {
                tenNhanVien = textTenNhanVien.Text,
                gioiTinh = radioButtonNam.Checked ? "Nam" : "Nu",
                ngaySinh = dateTimePickerNgaySinh.Value.ToString(),
                diaChi = textDiaChi.Text,
                soDienThoai = textSoDienThoai.Text,
                email = textEmail.Text,
            };
            int rowsAffected = NhanVienDAO.Create(nhanVien);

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

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textMaNhanVien.Text))
            {
                MessageBox.Show("Vui lòng nhập ID nhân viên để cập nhật.");
                return; // Thoát khỏi phương thức nếu không có ID
            }
            int id;
            if (int.TryParse(textMaNhanVien.Text, out id))
            {


                // Tìm kiếm nhân viên dựa trên ID
                NhanVien nhanVien = NhanVienDAO.Find(id);

                // Kiểm tra xem thông tin bác sĩ đã được tìm thấy hay chưa
                if (nhanVien != null)
                {
                    // Cập nhật thông tin bác sĩ từ các TextBox
                    nhanVien.tenNhanVien = textTenNhanVien.Text;
                    nhanVien.gioiTinh = radioButtonNam.Checked ? "Nam" : "Nữ";
                    nhanVien.ngaySinh = dateTimePickerNgaySinh.Value.ToString("yyyy-MM-dd");
                    nhanVien.diaChi = textDiaChi.Text;
                    nhanVien.soDienThoai = textSoDienThoai.Text;
                    nhanVien.email = textEmail.Text;

                    // Gọi hàm Update để cập nhật thông tin bác sĩ trong CSDL
                    int rowsAffected = NhanVienDAO.Update(nhanVien);

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Cập nhật thông tin nhân viên thành công.");
                    }
                    else
                    {
                        MessageBox.Show("Cập nhật thông tin nhân viên thất bại.");
                    }
                }
                else
                {
                    MessageBox.Show("Không tìm thấy nhân viên có ID tương ứng.");
                }
            }
            else
            {
                MessageBox.Show("Không tìm thấy nhân viên có ID tương ứng.");
            }
        }

        private void dataGridViewNhanVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            DataGridView dataGridView = (DataGridView)sender;
            var currentRow = dataGridView.CurrentRow.Index;

            textMaNhanVien.Text = dataGridView.Rows[currentRow].Cells[0].Value.ToString();
            textTenNhanVien.Text = dataGridView.Rows[currentRow].Cells[1].Value.ToString();
            string gioiTinh = dataGridView.Rows[currentRow].Cells[2].Value.ToString();
            if (gioiTinh == "Nam")
            {
                radioButtonNam.Checked = true;
                radioButtonNu.Checked = false;
            }
            else
            {
                radioButtonNam.Checked = false;
                radioButtonNu.Checked = true;
            }
            DateTime ngaySinh;
            if (DateTime.TryParse(dataGridView.Rows[currentRow].Cells[3].Value.ToString(), out ngaySinh))
            {
                dateTimePickerNgaySinh.Value = ngaySinh;
            }
            textDiaChi.Text = dataGridView.Rows[currentRow].Cells[5].Value.ToString();
            textSoDienThoai.Text = dataGridView.Rows[currentRow].Cells[6].Value.ToString();
            textEmail.Text = dataGridView.Rows[currentRow].Cells[7].Value.ToString();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textMaNhanVien.Text))
            {
                MessageBox.Show("Vui lòng nhập ID nhân viên để cập nhật.");
                return; // Thoát khỏi phương thức nếu không có ID
            }
            int id;
            if (int.TryParse(textMaNhanVien.Text, out id))
            {

                // Xác nhận xóa nhân viên
                DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa nhân viên này?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    // Gọi hàm Delete để xóa bác sĩ từ CSDL
                    int rowsAffected = NhanVienDAO.Delete(id);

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
                MessageBox.Show("Không tìm thấy nhân viên có ID tương ứng.");
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            // Xóa nội dung trong các TextBox
            textMaNhanVien.Clear();
            textTenNhanVien.Clear();
            textDiaChi.Clear();
            textSoDienThoai.Clear();
            textEmail.Clear();

            // Xóa trạng thái của RadioButton
            radioButtonNam.Checked = false;
            radioButtonNu.Checked = false;

            // Set Datetime về ngày hiện tại
            dateTimePickerNgaySinh.Value = DateTime.Now;
        }

        private void textSearch_TextChanged(object sender, EventArgs e)
        {
            string keyword = textSearch.Text;

            // Gọi hàm SearchByName để tìm kiếm theo từ khóa
            List<NhanVien> searchResults = NhanVienDAO.SearchByName(keyword);

            // Hiển thị kết quả tìm kiếm, ví dụ: đưa vào DataGridView
            dataGridViewNhanVien.DataSource = searchResults;
        }
    }
}

