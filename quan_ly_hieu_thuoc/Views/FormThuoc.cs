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
    public partial class FormThuoc : Form
    {
        public FormThuoc()
        {
            InitializeComponent();
            comboBoxCongTy.DropDownStyle = ComboBoxStyle.DropDownList;
            var listCongTyThuoc = CongTyThuocDAO.List();
            comboBoxCongTy.DataSource = listCongTyThuoc;
            comboBoxCongTy.DisplayMember = "tenCongTy";
            comboBoxCongTy.ValueMember = "maCongTy";
            view();
        }
        private void view()
        {
            List<Thuoc> thongTinThuocList = ThuocDAO.List();
            foreach (var thuoc in thongTinThuocList)
            {
                thuoc.CongTyThuoc = CongTyThuocDAO.Find(thuoc.maCongTy);
            }
            // Đặt DataSource của DataGridView là danh sách Thong tin thuoc
            dataGridViewThongTinThuoc.DataSource = thongTinThuocList;

            // Đặt tên cột và hiển thị tên cột tương ứng với các thuộc tính của đối tượng thong tin thuoc
            dataGridViewThongTinThuoc.Columns["maThuoc"].HeaderText = "Mã Thuốc";
            dataGridViewThongTinThuoc.Columns["tenThuoc"].HeaderText = "Tên Thuốc";
            dataGridViewThongTinThuoc.Columns["gia"].HeaderText = "Giá";
            //dataGridViewThongTinThuoc.Columns["ngaySanXuat"].HeaderText = "Ngày Sản Xuất";
            //dataGridViewThongTinThuoc.Columns["hanSuDung"].HeaderText = "Hạn Sử Dụng";
            dataGridViewThongTinThuoc.Columns["CongTyThuoc"].HeaderText = "Tên Công Ty";

            // Ẩn cột ngaySanXuatDate và hanSuDungDate
            dataGridViewThongTinThuoc.Columns["ngaySanXuatDate"].Visible = false;
            dataGridViewThongTinThuoc.Columns["maCongTy"].Visible = false;
            dataGridViewThongTinThuoc.Columns["hanSuDungDate"].Visible = false;
            dataGridViewThongTinThuoc.Columns["hanSuDung"].Visible = false;
            dataGridViewThongTinThuoc.Columns["ngaySanXuat"].Visible = false;


            dataGridViewThongTinThuoc.Columns["tenThuoc"].Width = 200;
            //dataGridViewThongTinThuoc.Columns["hanSuDung"].Width = 200;
            //dataGridViewThongTinThuoc.Columns["ngaySanXuat"].Width = 200;
            dataGridViewThongTinThuoc.Columns["CongTyThuoc"].Width = 350;

            // Chỉ cho xem
            foreach (DataGridViewColumn column in dataGridViewThongTinThuoc.Columns)
            {
                column.ReadOnly = true;
            }

            // ẩn cột bên trái trong cùng
            dataGridViewThongTinThuoc.RowHeadersVisible = false;
        }
        private void btnLoad_Click(object sender, EventArgs e)
        {
            view();
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            int maCongTy = (int)comboBoxCongTy.SelectedValue;

            var tenThuoc = textTenThuoc.Text;
            var gia = int.Parse(textGia.Text);
            Thuoc thuoc = new Thuoc()
            {
                tenThuoc = tenThuoc,
                gia = gia,
                //ngaySanXuatDate = dateTimePickerNgaySanXuat.Value,
                //hanSuDungDate = dateTimePickerHanSuDung.Value,
                maCongTy = maCongTy,


                // Các trường dữ liệu khác
            };

            int rowsAffected = ThuocDAO.Create(thuoc);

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
            int id = int.Parse(textMaThuoc.Text);

            // Tìm kiếm bác sĩ dựa trên ID
            Thuoc thongTinThuoc = ThuocDAO.Find(id);

            // Kiểm tra xem thông tin thuốc  đã được tìm thấy hay chưa
            if (thongTinThuoc != null)
            {
                // Cập nhật thông tin thuốc từ các TextBox
                thongTinThuoc.tenThuoc = textTenThuoc.Text;
                //thongTinThuoc.ngaySanXuat = dateTimePickerNgaySanXuat.Value.ToString("yyyy-MM-dd");
                //thongTinThuoc.hanSuDung = dateTimePickerHanSuDung.Value.ToString("yyyy-MM-dd");
                thongTinThuoc.gia = int.Parse(textGia.Text);

                // Gọi hàm Update để cập nhật thông tin bác sĩ trong CSDL
                int rowsAffected = ThuocDAO.Update(thongTinThuoc);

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
                MessageBox.Show("Không tìm thấy ID tương ứng.");
            }
        }

        private void dataGridViewThongTinThuoc_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            DataGridView dataGridView = (DataGridView)sender;
            var currentRow = dataGridView.CurrentRow.Index;

            var maThuoc = int.Parse(dataGridView.Rows[currentRow].Cells[0].Value.ToString());
            textMaThuoc.Text = maThuoc.ToString();
            Thuoc thuoc = ThuocDAO.Find(maThuoc);
            var congTyThuoc = CongTyThuocDAO.Find(thuoc.maCongTy);
            comboBoxCongTy.SelectedValue = congTyThuoc.maCongTy;


            textMaThuoc.Text = dataGridView.Rows[currentRow].Cells["maThuoc"].Value.ToString();
            textTenThuoc.Text = dataGridView.Rows[currentRow].Cells["tenThuoc"].Value.ToString();


            //DateTime ngaySanXuat;
            //if (DateTime.TryParse(dataGridView.Rows[currentRow].Cells["ngaySanXuat"].Value.ToString(), out ngaySanXuat))
            //{
            //    dateTimePickerNgaySanXuat.Value = ngaySanXuat;
            //}
            //DateTime hanSuDung;
            //if (DateTime.TryParse(dataGridView.Rows[currentRow].Cells["hanSuDung"].Value.ToString(), out hanSuDung))
            //{
            //    dateTimePickerHanSuDung.Value = hanSuDung;
            //}
            textGia.Text = dataGridView.Rows[currentRow].Cells["gia"].Value.ToString();



        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            // Lấy ID từ TextBox hoặc từ nguồn khác
            int id = int.Parse(textMaThuoc.Text);

            // Xác nhận xóa bác sĩ
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Gọi hàm Delete để xóa thuốc từ CSDL
                int rowsAffected = ThuocDAO.Delete(id);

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
            // Xóa nội dung trong các TextBox
            textMaThuoc.Clear();
            textTenThuoc.Clear();
            textGia.Clear();
            comboBoxCongTy.SelectedIndex = -1;
            // Set Datetime về ngày hiện tại
            //dateTimePickerNgaySanXuat.Value = DateTime.Now;
            //dateTimePickerHanSuDung.Value = DateTime.Now;
        }

        private void textSearch_TextChanged(object sender, EventArgs e)
        {
            string keyword = textSearch.Text;

            // Gọi hàm SearchByName để tìm kiếm theo từ khóa
            List<Thuoc> searchResults = ThuocDAO.SearchByName(keyword);

            // Hiển thị kết quả tìm kiếm, ví dụ: đưa vào DataGridView
            dataGridViewThongTinThuoc.DataSource = searchResults;
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void dataGridViewThongTinThuoc_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}

        
    

