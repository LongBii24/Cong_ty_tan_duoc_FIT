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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace quan_ly_hieu_thuoc.View
{
    public partial class FormCongTyThuoc : Form
    {
        public FormCongTyThuoc()
        {
            InitializeComponent();
            view();
        }

        private void view()
        {
            List<CongTyThuoc> congTyThuocList = CongTyThuocDAO.List();

            // Đặt DataSource của DataGridView là danh sách BacSi
            dataGridViewCongTyThuoc.DataSource = congTyThuocList;

            // Đặt tên cột và hiển thị tên cột tương ứng với các thuộc tính của đối tượng BacSi
            dataGridViewCongTyThuoc.Columns["maCongTy"].HeaderText = "Mã số";
            dataGridViewCongTyThuoc.Columns["tenCongTy"].HeaderText = "Tên công ty";
            dataGridViewCongTyThuoc.Columns["XuatSu"].HeaderText = "Xuất sứ";



            // Chỉ cho xem
            foreach (DataGridViewColumn column in dataGridViewCongTyThuoc.Columns)
            {
                column.ReadOnly = true;
            }

            dataGridViewCongTyThuoc.Columns["tenCongTy"].Width = 300;
            dataGridViewCongTyThuoc.Columns["xuatSu"].Width = 150;
            // ẩn cột bên trái trong cùng
            dataGridViewCongTyThuoc.RowHeadersVisible = false;
        }

        private void FormCongTyThuoc_Load(object sender, EventArgs e)
        {
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            view();
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            CongTyThuoc congTyThuoc = new CongTyThuoc()
            {
                tenCongTy = textTenCongTy.Text,
                xuatSu = textXuatSu.Text,
            };
            int rowsAffected = CongTyThuocDAO.Create(congTyThuoc);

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
            // Lấy ID từ TextBox hoặc từ nguồn khác
            int id = int.Parse(textMaCongTy.Text);

            // Tìm kiếm công ty dựa trên ID
            CongTyThuoc congTyThuoc = CongTyThuocDAO.Find(id);

            // Kiểm tra xem thông tin công ty đã được tìm thấy hay chưa
            if (congTyThuoc != null)
            {
                // Cập nhật thông tin bác sĩ từ các TextBox
                congTyThuoc.tenCongTy = textTenCongTy.Text;
                congTyThuoc.xuatSu = textXuatSu.Text;

                // Gọi hàm Update để cập nhật thông tin bác sĩ trong CSDL
                int rowsAffected = CongTyThuocDAO.Update(congTyThuoc);

                if (rowsAffected > 0)
                {
                    MessageBox.Show("Cập nhật thông tin thành công.");
                }
                else
                {
                    MessageBox.Show("Cập nhật thông tin thất bại.");
                }
            }
            else
            {
                MessageBox.Show("Không tìm thấy có ID tương ứng.");
            }
        }

        private void dataGridViewBacSi_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            DataGridView dataGridView = (DataGridView)sender;
            var currentRow = dataGridView.CurrentRow.Index;

            textMaCongTy.Text = dataGridView.Rows[currentRow].Cells[0].Value.ToString();
            textTenCongTy.Text = dataGridView.Rows[currentRow].Cells[1].Value.ToString();
            textXuatSu.Text = dataGridView.Rows[currentRow].Cells[2].Value.ToString();

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int id = int.Parse(textMaCongTy.Text);

            // Xác nhận xóa bác sĩ
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Gọi hàm Delete để xóa bác sĩ từ CSDL
                int rowsAffected = CongTyThuocDAO.Delete(id);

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

        private void btnClear_Click(object sender, EventArgs e)
        {
            textMaCongTy.Clear();
            textTenCongTy.Clear();
            textXuatSu.Clear();
        }

        private void textSearch_TextChanged(object sender, EventArgs e)
        {
            string keyword = textSearch.Text;

            // Gọi hàm SearchByName để tìm kiếm theo từ khóa
            List<CongTyThuoc> searchResults = CongTyThuocDAO.SearchByName(keyword);

            // Hiển thị kết quả tìm kiếm, ví dụ: đưa vào DataGridView
            dataGridViewCongTyThuoc.DataSource = searchResults;
        }
    }
}
