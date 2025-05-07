using OfficeOpenXml.Style;
using OfficeOpenXml;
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
            dataGridViewThongTinThuoc.Columns["ngaySanXuat"].HeaderText = "Ngày Sản Xuất";
            dataGridViewThongTinThuoc.Columns["hanSuDung"].HeaderText = "Hạn Sử Dụng";
            dataGridViewThongTinThuoc.Columns["CongTyThuoc"].HeaderText = "Tên Công Ty";

            // Ẩn cột ngaySanXuatDate và hanSuDungDate
            dataGridViewThongTinThuoc.Columns["ngaySanXuatDate"].Visible = false;
            dataGridViewThongTinThuoc.Columns["maCongTy"].Visible = false;
            dataGridViewThongTinThuoc.Columns["hanSuDungDate"].Visible = false;


            dataGridViewThongTinThuoc.Columns["tenThuoc"].Width = 200;
            dataGridViewThongTinThuoc.Columns["hanSuDung"].Width = 200;
            dataGridViewThongTinThuoc.Columns["ngaySanXuat"].Width = 200;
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
                ngaySanXuatDate = dateTimePickerNgaySanXuat.Value,
                hanSuDungDate = dateTimePickerHanSuDung.Value,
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
                thongTinThuoc.ngaySanXuat = dateTimePickerNgaySanXuat.Value.ToString("yyyy-MM-dd");
                thongTinThuoc.hanSuDung = dateTimePickerHanSuDung.Value.ToString("yyyy-MM-dd");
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


            DateTime ngaySanXuat;
            if (DateTime.TryParse(dataGridView.Rows[currentRow].Cells["ngaySanXuat"].Value.ToString(), out ngaySanXuat))
            {
                dateTimePickerNgaySanXuat.Value = ngaySanXuat;
            }
            DateTime hanSuDung;
            if (DateTime.TryParse(dataGridView.Rows[currentRow].Cells["hanSuDung"].Value.ToString(), out hanSuDung))
            {
                dateTimePickerHanSuDung.Value = hanSuDung;
            }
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
            dateTimePickerNgaySanXuat.Value = DateTime.Now;
            dateTimePickerHanSuDung.Value = DateTime.Now;
        }

        private void textSearch_TextChanged(object sender, EventArgs e)
        {
            string keyword = textSearch.Text;

            // Gọi hàm SearchByName để tìm kiếm theo từ khóa
            List<Thuoc> searchResults = ThuocDAO.SearchByName(keyword);

            // Hiển thị kết quả tìm kiếm, ví dụ: đưa vào DataGridView
            dataGridViewThongTinThuoc.DataSource = searchResults;
        }

        private void ExportToExcel(DataGridView dataGridView)
        {
            // Tạo một hộp thoại chọn đường dẫn lưu tệp
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Excel Files|*.xlsx";
            saveFileDialog.Title = "Chọn đường dẫn lưu tệp Excel";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                string filePath = saveFileDialog.FileName;

                // Tạo một tài liệu Excel mới
                using (ExcelPackage package = new ExcelPackage())
                {
                    // Tạo một worksheet mới
                    ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("DanhSachThuoc");

                    // Thiết lập phông chữ và kích cỡ chữ cho toàn bộ worksheet
                    var style = worksheet.Cells.Style;
                    style.Font.Name = "Times New Roman";
                    style.Font.Size = 13;

                    // Gán giá trị "Danh Sách Thuốc" cho ô merge
                    worksheet.Cells["A1"].Value = "DANH SÁCH THUỐC";
                    worksheet.Cells["A1:H1"].Merge = true;
                    worksheet.Cells["A1:H1"].Style.Font.Bold = true;
                    worksheet.Cells["A1:H1"].Style.Font.Size = 16;
                    worksheet.Cells["A1:H1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    worksheet.Cells["A1:H1"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    worksheet.Cells["A1:H1"].Style.WrapText = true;

                    worksheet.Cells["A2:H2"].Style.Font.Bold = true;

                    // Tạo danh sách các cột cần ẩn
                    List<string> hiddenColumns = new List<string> { "ngaySanXuatDate", "hanSuDungDate", "maCongTy" };

                    // Tạo mapping giữa vị trí cột trong DataGridView và vị trí cột trong Excel
                    Dictionary<int, int> columnMapping = new Dictionary<int, int>();
                    int excelColumnIndex = 1;

                    // Lấy tiêu đề cột từ DataGridView và ghi vào worksheet
                    for (int i = 0; i < dataGridView.Columns.Count; i++)
                    {
                        if (!hiddenColumns.Contains(dataGridView.Columns[i].Name))
                        {
                            worksheet.Cells[2, excelColumnIndex].Value = dataGridView.Columns[i].HeaderText;
                            columnMapping[i] = excelColumnIndex;
                            excelColumnIndex++;
                        }
                    }

                    // Lấy dữ liệu từ DataGridView và ghi vào worksheet
                    for (int i = 0; i < dataGridView.Rows.Count; i++)
                    {
                        excelColumnIndex = 1;
                        for (int j = 0; j < dataGridView.Columns.Count; j++)
                        {
                            if (!hiddenColumns.Contains(dataGridView.Columns[j].Name))
                            {
                                worksheet.Cells[i + 3, excelColumnIndex].Value = dataGridView.Rows[i].Cells[j].Value;
                                excelColumnIndex++;
                            }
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


        private void label2_Click(object sender, EventArgs e)
        {

        }



        private void btnImportExcel_Click_1(object sender, EventArgs e)
        {
            // Tạo hộp thoại chọn file Excel
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "Excel Files|*.xlsx;*.xls",
                Title = "Chọn file Excel thuốc"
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
                                string tenThuoc = worksheet.Cells[hang, 1].Value?.ToString();
                                string giaStr = worksheet.Cells[hang, 2].Value?.ToString();
                                DateTime ngaySanXuat;
                                DateTime.TryParse(worksheet.Cells[hang, 3].Value?.ToString(), out ngaySanXuat);
                                DateTime hanSuDung;
                                DateTime.TryParse(worksheet.Cells[hang, 4].Value?.ToString(), out hanSuDung);
                                string tenCongTy = worksheet.Cells[hang, 5].Value?.ToString();

                                // Kiểm tra các trường bắt buộc
                                if (string.IsNullOrEmpty(tenThuoc))
                                {
                                    danhSachLoi.Add($"Dòng {hang}: Tên thuốc không được để trống");
                                    thatBai++;
                                    continue;
                                }

                                if (!int.TryParse(giaStr, out int gia))
                                {
                                    danhSachLoi.Add($"Dòng {hang}: Giá không hợp lệ");
                                    thatBai++;
                                    continue;
                                }

                                if (ngaySanXuat == DateTime.MinValue)
                                {
                                    danhSachLoi.Add($"Dòng {hang}: Ngày sản xuất không hợp lệ");
                                    thatBai++;
                                    continue;
                                }

                                if (hanSuDung == DateTime.MinValue)
                                {
                                    danhSachLoi.Add($"Dòng {hang}: Hạn sử dụng không hợp lệ");
                                    thatBai++;
                                    continue;
                                }

                                // Kiểm tra hạn sử dụng phải sau ngày sản xuất
                                if (hanSuDung <= ngaySanXuat)
                                {
                                    danhSachLoi.Add($"Dòng {hang}: Hạn sử dụng phải sau ngày sản xuất");
                                    thatBai++;
                                    continue;
                                }

                                // Tìm mã công ty dựa trên tên công ty
                                int maCongTy = -1;
                                if (!string.IsNullOrEmpty(tenCongTy))
                                {
                                    var congTyList = CongTyThuocDAO.List();
                                    var congTy = congTyList.FirstOrDefault(c => c.tenCongTy.Equals(tenCongTy, StringComparison.OrdinalIgnoreCase));

                                    if (congTy != null)
                                    {
                                        maCongTy = congTy.maCongTy;
                                    }
                                    else
                                    {
                                        danhSachLoi.Add($"Dòng {hang}: Không tìm thấy công ty '{tenCongTy}'");
                                        thatBai++;
                                        continue;
                                    }
                                }
                                else
                                {
                                    danhSachLoi.Add($"Dòng {hang}: Tên công ty không được để trống");
                                    thatBai++;
                                    continue;
                                }

                                // Tạo đối tượng Thuoc
                                Thuoc thuoc = new Thuoc
                                {
                                    tenThuoc = tenThuoc,
                                    gia = gia,
                                    ngaySanXuatDate = ngaySanXuat,
                                    hanSuDungDate = hanSuDung,
                                    maCongTy = maCongTy
                                };

                                // Lưu vào cơ sở dữ liệu
                                int ketQua = ThuocDAO.Create(thuoc);
                                if (ketQua > 0)
                                    thanhCong++;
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
                    string thongBao = $"Nhập dữ liệu thuốc từ Excel hoàn tất.\n\n" +
                                     $"Nhập thành công: {thanhCong} thuốc\n" +
                                     $"Nhập thất bại: {thatBai} thuốc";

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

        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            ExportToExcel(dataGridViewThongTinThuoc);

        }
    }
}

        
    

