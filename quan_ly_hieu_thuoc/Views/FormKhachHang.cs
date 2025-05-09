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

namespace quan_ly_hieu_thuoc.View
{
    public partial class FormKhachHang : Form
    {
        public FormKhachHang()
        {
            InitializeComponent();
            view();
        }
        private void view()
        {
            List<KhachHang> khachHangList = KhachHangDAO.List();

            // Đặt DataSource của DataGridView là danh sách khách hàng
            dataGridViewKH.DataSource = khachHangList;

            // Đặt tên cột và hiển thị tên cột tương ứng với các thuộc tính của đối tượng Khách hàng
            dataGridViewKH.Columns["maKhachHang"].HeaderText = "Mã số";
            dataGridViewKH.Columns["tenKhachHang"].HeaderText = "Họ tên";
            dataGridViewKH.Columns["gioiTinh"].HeaderText = "Giới tính";
            dataGridViewKH.Columns["ngaySinh"].HeaderText = "Ngày sinh";
            dataGridViewKH.Columns["diaChi"].HeaderText = "Địa chỉ";
            dataGridViewKH.Columns["soDienThoai"].HeaderText = "Số điện thoại";
            dataGridViewKH.Columns["email"].HeaderText = "Email";

            // Ẩn cột ngaySinhDate
            dataGridViewKH.Columns["ngaySinhDate"].Visible = false;

            // Chỉ cho xem
            foreach (DataGridViewColumn column in dataGridViewKH.Columns)
            {
                column.ReadOnly = true;
            }

            // Set size
            dataGridViewKH.Columns["tenKhachHang"].Width = 200;
            dataGridViewKH.Columns["email"].Width = 270;
            dataGridViewKH.Columns["soDienThoai"].Width = 150;

            // ẩn cột bên trái trong cùng
            dataGridViewKH.RowHeadersVisible = false;

        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            KhachHang khachHang = new KhachHang()
            {
                tenKhachHang = txtTenKhachHang.Text,
                gioiTinh = chkNam.Checked ? "Nam" : "Nu",
                ngaySinh = dtpKH.Value.ToString(),
                diaChi = txtDiaChi.Text,
                soDienThoai = txtSdt.Text,
                email = txtEmail.Text,
            };
            int rowsAffected = KhachHangDAO.Create(khachHang);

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

        private void btnLoadData_Click(object sender, EventArgs e)
        {
            view();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaKH.Text))
            {
                MessageBox.Show("Vui lòng nhập ID khách hàng để cập nhật.");
                return; // Thoát khỏi phương thức nếu không có ID
            }

            int id;
            if (int.TryParse(txtMaKH.Text, out id))
            {

                // Tìm kiếm bác sĩ dựa trên ID
                KhachHang khachHang = KhachHangDAO.Find(id);

                // Kiểm tra xem thông tin bác sĩ đã được tìm thấy hay chưa
                if (khachHang != null)
                {
                    // Cập nhật thông tin bác sĩ từ các TextBox
                    khachHang.tenKhachHang = txtTenKhachHang.Text;
                    khachHang.gioiTinh = chkNam.Checked ? "Nam" : "Nữ";
                    khachHang.ngaySinh = dtpKH.Value.ToString("yyyy-MM-dd");
                    khachHang.diaChi = txtDiaChi.Text;
                    khachHang.soDienThoai = txtSdt.Text;
                    khachHang.email = txtEmail.Text;

                    // Gọi hàm Update để cập nhật thông tin bác sĩ trong CSDL
                    int rowsAffected = KhachHangDAO.Update(khachHang);

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Cập nhật thông tin Khách hàng thành công.");
                    }
                    else
                    {
                        MessageBox.Show("Cập nhật thông tin khách hàng thất bại.");
                    }
                }
                else
                {
                    MessageBox.Show("Không tìm thấy khách hàng có ID tương ứng.");
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaKH.Text))
            {
                MessageBox.Show("Vui lòng nhập ID khách hàng để xóa.");
                return; // Thoát khỏi phương thức nếu không có ID
            }

            // Lấy ID từ TextBox hoặc từ nguồn khác
            int id;
            if (int.TryParse(txtMaKH.Text, out id))
            {

                // Xác nhận xóa bác sĩ
                DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa khách hàng này?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    // Gọi hàm Delete để xóa bác sĩ từ CSDL
                    int rowsAffected = KhachHangDAO.Delete(id);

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
                MessageBox.Show("Không tìm thấy khách hàng có ID tương ứng.");
            }
        }

        private void dataGridViewKH_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            DataGridView dataGridView = (DataGridView)sender;
            var currentRow = dataGridView.CurrentRow.Index;

            txtMaKH.Text = dataGridView.Rows[currentRow].Cells[0].Value.ToString();
            txtTenKhachHang.Text = dataGridView.Rows[currentRow].Cells[1].Value.ToString();
            string gioiTinh = dataGridView.Rows[currentRow].Cells[2].Value.ToString();
            if (gioiTinh == "Nam")
            {
                chkNam.Checked = true;
                chkNu.Checked = false;
            }
            else
            {
                chkNam.Checked = false;
                chkNu.Checked = true;
            }
            DateTime ngaySinh;
            if (DateTime.TryParse(dataGridView.Rows[currentRow].Cells[3].Value.ToString(), out ngaySinh))
            {
                dtpKH.Value = ngaySinh;
            }
            txtDiaChi.Text = dataGridView.Rows[currentRow].Cells[5].Value.ToString();
            txtSdt.Text = dataGridView.Rows[currentRow].Cells[6].Value.ToString();
            txtEmail.Text = dataGridView.Rows[currentRow].Cells[7].Value.ToString();

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            // Xóa nội dung trong các TextBox
            txtMaKH.Clear();
            txtTenKhachHang.Clear();
            txtDiaChi.Clear();
            txtSdt.Clear();
            txtEmail.Clear();

            // Xóa trạng thái của RadioButton
            chkNam.Checked = false;
            chkNu.Checked = false;

            // Set Datetime về ngày hiện tại
            dtpKH.Value = DateTime.Now;
        }

        private void txtLoadData_TextChanged(object sender, EventArgs e)
        {
            string keyword = txtLoadData.Text;

            // Gọi hàm SearchByName để tìm kiếm theo từ khóa
            List<KhachHang> searchResults = KhachHangDAO.SearchByName(keyword);

            // Hiển thị kết quả tìm kiếm, ví dụ: đưa vào DataGridView
            dataGridViewKH.DataSource = searchResults;
        }

        
    }
}
