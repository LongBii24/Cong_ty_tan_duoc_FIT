using OfficeOpenXml.Style;
using OfficeOpenXml;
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

        private void dataGridViewBacSi_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            DataGridView dataGridView = (DataGridView)sender;
            var currentRow = dataGridView.CurrentRow.Index;

            textMaCongTy.Text = dataGridView.Rows[currentRow].Cells[0].Value.ToString();
            textTenCongTy.Text = dataGridView.Rows[currentRow].Cells[1].Value.ToString();
            textXuatSu.Text = dataGridView.Rows[currentRow].Cells[2].Value.ToString();

        }


        private void textSearch_TextChanged(object sender, EventArgs e)
        {
            string keyword = textSearch.Text;

            // Gọi hàm SearchByName để tìm kiếm theo từ khóa
            List<CongTyThuoc> searchResults = CongTyThuocDAO.SearchByName(keyword);

            // Hiển thị kết quả tìm kiếm, ví dụ: đưa vào DataGridView
            dataGridViewCongTyThuoc.DataSource = searchResults;
        }

        private void btnCreate_Click(object sender, EventArgs e)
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

        private void btnUpdate_Click_1(object sender, EventArgs e)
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

        private void btnDelete_Click_1(object sender, EventArgs e)
        {
            int id = int.Parse(textMaCongTy.Text);


            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {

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

        private void btnClear_Click_1(object sender, EventArgs e)
        {
            textTenCongTy.Clear();
            textXuatSu.Clear();
        }

        private void ExportToExcel(DataGridView dataGridView)
        {
            // Tạo một hộp thoại chọn đường dẫn lưu tệp
            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "Excel Files|*.xlsx",
                Title = "Chọn đường dẫn lưu tệp Excel"
            };

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                string filePath = saveFileDialog.FileName;

                // Tạo một tài liệu Excel mới
                using (ExcelPackage package = new ExcelPackage())
                {
                    // Tạo một worksheet mới
                    ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("DanhSachCongTyThuoc");

                    // Thiết lập phông chữ và kích cỡ chữ cho toàn bộ worksheet
                    var style = worksheet.Cells.Style;
                    style.Font.Name = "Times New Roman";
                    style.Font.Size = 13;

                    // Gán giá trị "Danh Sách Công Ty Thuốc" cho ô merge
                    worksheet.Cells["A1"].Value = "DANH SÁCH CÔNG TY THUỐC";
                    worksheet.Cells["A1:D1"].Merge = true;
                    worksheet.Cells["A1:D1"].Style.Font.Bold = true;
                    worksheet.Cells["A1:D1"].Style.Font.Size = 16;
                    worksheet.Cells["A1:D1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    worksheet.Cells["A1:D1"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    worksheet.Cells["A1:D1"].Style.WrapText = true;

                    worksheet.Cells["A2:D2"].Style.Font.Bold = true;

                    // Lấy tiêu đề cột từ DataGridView và ghi vào worksheet
                    for (int i = 0; i < dataGridView.Columns.Count; i++)
                    {
                        worksheet.Cells[2, i + 1].Value = dataGridView.Columns[i].HeaderText;
                    }

                    // Lấy dữ liệu từ DataGridView và ghi vào worksheet
                    for (int i = 0; i < dataGridView.Rows.Count; i++)
                    {
                        for (int j = 0; j < dataGridView.Columns.Count; j++)
                        {
                            worksheet.Cells[i + 3, j + 1].Value = dataGridView.Rows[i].Cells[j].Value;
                        }
                    }

                    // Tự động điều chỉnh kích thước các cột
                    worksheet.Cells.AutoFitColumns();

                    // Lưu tài liệu Excel xuống file
                    package.SaveAs(new FileInfo(filePath));

                    MessageBox.Show("Xuất file Excel thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            ExportToExcel(dataGridViewCongTyThuoc);
        }

        private void btnImportExcel_Click(object sender, EventArgs e)
        {
            // Tạo hộp thoại chọn file Excel
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "Excel Files|*.xlsx;*.xls",
                Title = "Chọn file Excel công ty thuốc"
            };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    // Đếm số lượng nhập thành công và thất bại
                    int thanhCong = 0;
                    int thatBai = 0;
                    List<string> danhSachLoi = new List<string>();

                    using (var package = new ExcelPackage(new FileInfo(openFileDialog.FileName)))
                    {
                        ExcelWorksheet worksheet = package.Workbook.Worksheets[0]; // Lấy worksheet đầu tiên
                        int soHang = worksheet.Dimension.Rows;

                        // Bắt đầu từ dòng 2 (giả định dòng 1 là tiêu đề)
                        for (int hang = 2; hang <= soHang; hang++)
                        {
                            try
                            {
                                // Đọc dữ liệu từ Excel
                                string tenCongTy = worksheet.Cells[hang, 1].Value?.ToString()?.Trim();
                                string xuatSu = worksheet.Cells[hang, 2].Value?.ToString()?.Trim();

                                // Kiểm tra các trường bắt buộc
                                if (string.IsNullOrEmpty(tenCongTy))
                                {
                                    danhSachLoi.Add($"Dòng {hang}: Tên công ty không được để trống");
                                    thatBai++;
                                    continue;
                                }

                                if (string.IsNullOrEmpty(xuatSu))
                                {
                                    danhSachLoi.Add($"Dòng {hang}: Xuất sứ không được để trống");
                                    thatBai++;
                                    continue;
                                }

                                // Tạo đối tượng CongTyThuoc
                                CongTyThuoc congTyThuoc = new CongTyThuoc
                                {
                                    tenCongTy = tenCongTy,
                                    xuatSu = xuatSu
                                };

                                // Lưu vào cơ sở dữ liệu
                                int ketQua = CongTyThuocDAO.Create(congTyThuoc);
                                if (ketQua > 0)
                                {
                                    thanhCong++;
                                }
                                else
                                {
                                    thatBai++;
                                    danhSachLoi.Add($"Dòng {hang}: Lỗi khi thêm vào cơ sở dữ liệu");
                                }
                            }
                            catch (Exception ex)
                            {
                                thatBai++;
                                danhSachLoi.Add($"Dòng {hang}: {ex.Message}");
                            }
                        }
                    }

                    // Hiển thị thông báo kết quả
                    string thongBao = $"Nhập dữ liệu công ty thuốc từ Excel hoàn tất.\n\n" +
                                     $"Nhập thành công: {thanhCong} công ty\n" +
                                     $"Nhập thất bại: {thatBai} công ty";

                    if (thatBai > 0)
                    {
                        thongBao += "\n\nCác lỗi:";
                        foreach (var loi in danhSachLoi.Take(5)) // Hiển thị 5 lỗi đầu tiên
                        {
                            thongBao += "\n- " + loi;
                        }

                        if (danhSachLoi.Count > 5)
                            thongBao += $"\n...và {danhSachLoi.Count - 5} lỗi khác";
                    }

                    MessageBox.Show(thongBao, "Kết quả nhập dữ liệu", MessageBoxButtons.OK,
                        thatBai > 0 ? MessageBoxIcon.Warning : MessageBoxIcon.Information);

                    // Cập nhật lại giao diện
                    view();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi nhập dữ liệu: " + ex.Message, "Lỗi nhập dữ liệu",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

    }
}
