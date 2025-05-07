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
using OfficeOpenXml;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.Windows.Forms;
using OfficeOpenXml.Style;
namespace quan_ly_hieu_thuoc.View
{
    public partial class FormDuocSi : Form
    {
        public FormDuocSi()
        {
            InitializeComponent();
            view();
        }

        //private void view()
        //{
        //    List<BacSi> bacSiList = BacSiDAO.List();

        //    // Đặt DataSource của DataGridView là danh sách BacSi
        //    dataGridViewBacSi.DataSource = bacSiList;

        //    // Đặt tên cột và hiển thị tên cột tương ứng với các thuộc tính của đối tượng BacSi
        //    dataGridViewBacSi.Columns["maBacSi"].HeaderText = "Mã số";
        //    dataGridViewBacSi.Columns["tenBacSi"].HeaderText = "Họ tên";
        //    dataGridViewBacSi.Columns["gioiTinh"].HeaderText = "Giới tính";
        //    dataGridViewBacSi.Columns["ngaySinh"].HeaderText = "Ngày sinh";
        //    dataGridViewBacSi.Columns["diaChi"].HeaderText = "Địa chỉ";
        //    dataGridViewBacSi.Columns["soDienThoai"].HeaderText = "Số điện thoại";
        //    dataGridViewBacSi.Columns["email"].HeaderText = "Email";

        //    // Ẩn cột ngaySinhDate
        //    dataGridViewBacSi.Columns["ngaySinhDate"].Visible = false;

        //    // Chỉ cho xem
        //    foreach (DataGridViewColumn column in dataGridViewBacSi.Columns)
        //    {
        //        column.ReadOnly = true;
        //    }

        //    // Set size
        //    dataGridViewBacSi.Columns["tenBacSi"].Width = 200;
        //    dataGridViewBacSi.Columns["email"].Width = 270;
        //    dataGridViewBacSi.Columns["soDienThoai"].Width = 150;

        //    // ẩn cột bên trái trong cùng
        //    dataGridViewBacSi.RowHeadersVisible = false;
        //}

        private void view()
        {
            List<BacSi> bacSiList = BacSiDAO.List();

            // Đặt DataSource của DataGridView là danh sách BacSi
            dataGridViewBacSi.DataSource = bacSiList;

            // Đặt tên cột và hiển thị tên cột tương ứng với các thuộc tính của đối tượng BacSi
            dataGridViewBacSi.Columns["maBacSi"].HeaderText = "Mã số";
            dataGridViewBacSi.Columns["tenBacSi"].HeaderText = "Họ tên";
            dataGridViewBacSi.Columns["gioiTinh"].HeaderText = "Giới tính";
            dataGridViewBacSi.Columns["ngaySinh"].HeaderText = "Ngày sinh";
            dataGridViewBacSi.Columns["diaChi"].HeaderText = "Địa chỉ";
            dataGridViewBacSi.Columns["soDienThoai"].HeaderText = "Số điện thoại";
            dataGridViewBacSi.Columns["email"].HeaderText = "Email";
            dataGridViewBacSi.Columns["taiKhoan"].HeaderText = "Tài khoản";
            dataGridViewBacSi.Columns["matKhau"].HeaderText = "Mật khẩu";

            // Ẩn cột ngaySinhDate
            dataGridViewBacSi.Columns["ngaySinhDate"].Visible = false;

            // Chỉ cho xem
            foreach (DataGridViewColumn column in dataGridViewBacSi.Columns)
            {
                column.ReadOnly = true;
            }

            // Set size
            dataGridViewBacSi.Columns["tenBacSi"].Width = 200;
            dataGridViewBacSi.Columns["email"].Width = 270;
            dataGridViewBacSi.Columns["soDienThoai"].Width = 150;
            dataGridViewBacSi.Columns["taiKhoan"].Width = 150;

            // For security, you might want to hide the actual password values
            dataGridViewBacSi.Columns["matKhau"].Visible = false;

            // ẩn cột bên trái trong cùng
            dataGridViewBacSi.RowHeadersVisible = false;
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            view();
        }

        //private void btnInsert_Click(object sender, EventArgs e)
        //{
        //    BacSi bacSi = new BacSi()
        //    {
        //        tenBacSi = textTenBacSi.Text,
        //        gioiTinh = radioButtonNam.Checked ? "Nam" : "Nữ",
        //        ngaySinh = dateTimePickerNgaySinh.Value.ToString(),
        //        diaChi = textDiaChi.Text,
        //        soDienThoai = textSoDienThoai.Text,
        //        email = textEmail.Text,
        //    };
        //    int rowsAffected = BacSiDAO.Create(bacSi);

        //    if (rowsAffected > 0)
        //    {
        //        // Hiển thị thông báo hoặc xử lý khi thêm mới thành công
        //        MessageBox.Show("Thêm mới thành công");
        //    }
        //    else
        //    {
        //        // Hiển thị thông báo hoặc xử lý khi thêm mới không thành công
        //        MessageBox.Show("Thêm mới không thành công");
        //    }
        //}

        private void btnInsert_Click(object sender, EventArgs e)
        {
            BacSi bacSi = new BacSi()
            {
                tenBacSi = textTenBacSi.Text,
                gioiTinh = radioButtonNam.Checked ? "Nam" : "Nữ",
                ngaySinh = dateTimePickerNgaySinh.Value.ToString(),
                diaChi = textDiaChi.Text,
                soDienThoai = textSoDienThoai.Text,
                email = textEmail.Text,
                taiKhoan = textTaiKhoan.Text,
                matKhau = textMatKhau.Text
            };
            int rowsAffected = BacSiDAO.Create(bacSi);

            if (rowsAffected > 0)
            {
                MessageBox.Show("Thêm mới thành công");
                view(); // Refresh the data view
            }
            else
            {
                MessageBox.Show("Thêm mới không thành công");
            }
        }


        //private void btnUpdate_Click(object sender, EventArgs e)
        //{
        //    // Lấy ID từ TextBox hoặc từ nguồn khác
        //    int id = int.Parse(textMaBacSi.Text);

        //    // Tìm kiếm bác sĩ dựa trên ID
        //    BacSi bacSi = BacSiDAO.Find(id);

        //    // Kiểm tra xem thông tin bác sĩ đã được tìm thấy hay chưa
        //    if (bacSi != null)
        //    {
        //        // Cập nhật thông tin bác sĩ từ các TextBox
        //        bacSi.tenBacSi = textTenBacSi.Text;
        //        bacSi.gioiTinh = radioButtonNam.Checked ? "Nam" : "Nữ";
        //        bacSi.ngaySinh = dateTimePickerNgaySinh.Value.ToString("yyyy-MM-dd");
        //        bacSi.diaChi = textDiaChi.Text;
        //        bacSi.soDienThoai = textSoDienThoai.Text;
        //        bacSi.email = textEmail.Text;

        //        // Gọi hàm Update để cập nhật thông tin bác sĩ trong CSDL
        //        int rowsAffected = BacSiDAO.Update(bacSi);

        //        if (rowsAffected > 0)
        //        {
        //            MessageBox.Show("Cập nhật thông tin dược sĩ thành công.");
        //        }
        //        else
        //        {
        //            MessageBox.Show("Cập nhật thông tin dược sĩ thất bại.");
        //        }
        //    }
        //    else
        //    {
        //        MessageBox.Show("Không tìm thấy dược sĩ có ID tương ứng.");
        //    }
        //}
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            // Lấy ID từ TextBox
            int id = int.Parse(textMaBacSi.Text);

            // Tìm kiếm bác sĩ dựa trên ID
            BacSi bacSi = BacSiDAO.Find(id);

            // Kiểm tra xem thông tin bác sĩ đã được tìm thấy hay chưa
            if (bacSi != null)
            {
                // Cập nhật thông tin bác sĩ từ các TextBox
                bacSi.tenBacSi = textTenBacSi.Text;
                bacSi.gioiTinh = radioButtonNam.Checked ? "Nam" : "Nữ";
                bacSi.ngaySinh = dateTimePickerNgaySinh.Value.ToString("yyyy-MM-dd");
                bacSi.diaChi = textDiaChi.Text;
                bacSi.soDienThoai = textSoDienThoai.Text;
                bacSi.email = textEmail.Text;
                bacSi.taiKhoan = textTaiKhoan.Text;
                bacSi.matKhau = textMatKhau.Text;

                // Gọi hàm Update để cập nhật thông tin bác sĩ trong CSDL
                int rowsAffected = BacSiDAO.Update(bacSi);

                if (rowsAffected > 0)
                {
                    MessageBox.Show("Cập nhật thông tin bác sĩ thành công.");
                    view(); // Refresh the data view
                }
                else
                {
                    MessageBox.Show("Cập nhật thông tin bác sĩ thất bại.");
                }
            }
            else
            {
                MessageBox.Show("Không tìm thấy bác sĩ có ID tương ứng.");
            }
        }

        //private void dataGridViewBacSi_CellClick(object sender, DataGridViewCellEventArgs e)
        //{
        //    DataGridView dataGridView = (DataGridView)sender;
        //    var currentRow = dataGridView.CurrentRow.Index;

        //    textMaBacSi.Text = dataGridView.Rows[currentRow].Cells[0].Value.ToString();
        //    textTenBacSi.Text = dataGridView.Rows[currentRow].Cells[1].Value.ToString();
        //    string gioiTinh = dataGridView.Rows[currentRow].Cells[2].Value.ToString();
        //    if (gioiTinh == "Nam")
        //    {
        //        radioButtonNam.Checked = true;
        //        radioButtonNu.Checked = false;
        //    }
        //    else
        //    {
        //        radioButtonNam.Checked = false;
        //        radioButtonNu.Checked = true;
        //    }
        //    DateTime ngaySinh;
        //    if (DateTime.TryParse(dataGridView.Rows[currentRow].Cells[3].Value.ToString(), out ngaySinh))
        //    {
        //        dateTimePickerNgaySinh.Value = ngaySinh;
        //    }
        //    textDiaChi.Text = dataGridView.Rows[currentRow].Cells[5].Value.ToString();
        //    textSoDienThoai.Text = dataGridView.Rows[currentRow].Cells[6].Value.ToString();
        //    textEmail.Text = dataGridView.Rows[currentRow].Cells[7].Value.ToString();
        //}

        private void dataGridViewBacSi_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            DataGridView dataGridView = (DataGridView)sender;
            var currentRow = dataGridView.CurrentRow.Index;

            textMaBacSi.Text = dataGridView.Rows[currentRow].Cells[0].Value.ToString();
            textTenBacSi.Text = dataGridView.Rows[currentRow].Cells[1].Value.ToString();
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

            // Load the new fields if they exist in the DataGridView
            if (dataGridView.Columns.Contains("taiKhoan"))
                textTaiKhoan.Text = dataGridView.Rows[currentRow].Cells["taiKhoan"].Value?.ToString() ?? "";

            if (dataGridView.Columns.Contains("matKhau"))
                textMatKhau.Text = dataGridView.Rows[currentRow].Cells["matKhau"].Value?.ToString() ?? "";
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            // Lấy ID từ TextBox hoặc từ nguồn khác
            int id = int.Parse(textMaBacSi.Text);

            // Xác nhận xóa bác sĩ
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa dược sĩ này?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Gọi hàm Delete để xóa bác sĩ từ CSDL
                int rowsAffected = BacSiDAO.Delete(id);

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

        //private void btnClear_Click(object sender, EventArgs e)
        //{
        //    // Xóa nội dung trong các TextBox
        //    textMaBacSi.Clear();
        //    textTenBacSi.Clear();
        //    textDiaChi.Clear();
        //    textSoDienThoai.Clear();
        //    textEmail.Clear();

        //    // Xóa trạng thái của RadioButton
        //    radioButtonNam.Checked = false;
        //    radioButtonNu.Checked = false;

        //    // Set Datetime về ngày hiện tại
        //    dateTimePickerNgaySinh.Value = DateTime.Now;
        //}

        private void btnClear_Click(object sender, EventArgs e)
        {
            // Xóa nội dung trong các TextBox
            textMaBacSi.Clear();
            textTenBacSi.Clear();
            textDiaChi.Clear();
            textSoDienThoai.Clear();
            textEmail.Clear();
            textTaiKhoan.Clear();
            textMatKhau.Clear();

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
            List<BacSi> searchResults = BacSiDAO.SearchByName(keyword);

            // Hiển thị kết quả tìm kiếm, ví dụ: đưa vào DataGridView
            dataGridViewBacSi.DataSource = searchResults;
        }

        private void ExportToPdf(DataGridView dataGridView)
        {
            // Tạo một hộp thoại chọn đường dẫn lưu tệp
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "PDF Files|*.pdf";
            saveFileDialog.Title = "Chọn đường dẫn lưu tệp PDF";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                string filePath = saveFileDialog.FileName;

                // Tạo một tài liệu PDF mới
                Document document = new Document();

                try
                {
                    // Tạo một đối tượng PdfWriter để viết vào tài liệu
                    PdfWriter writer = PdfWriter.GetInstance(document, new FileStream(filePath, FileMode.Create));

                    // Mở tài liệu để bắt đầu viết
                    document.Open();

                    // Tạo một bảng PDF
                    PdfPTable table = new PdfPTable(dataGridView.Columns.Count - 1); // Trừ đi 1 cột "ngaySinhDate"

                    // Đặt các thuộc tính cho bảng
                    table.DefaultCell.Padding = 3;
                    table.WidthPercentage = 100;
                    table.HorizontalAlignment = Element.ALIGN_LEFT;

                    // Thêm tiêu đề cột từ DataGridView vào bảng PDF (trừ cột "ngaySinhDate")
                    foreach (DataGridViewColumn column in dataGridView.Columns)
                    {
                        if (column.Name != "ngaySinhDate") // Ẩn cột "ngaySinhDate"
                        {
                            PdfPCell cell = new PdfPCell(new Phrase(column.HeaderText));
                            table.AddCell(cell);
                        }
                    }

                    // Thêm dữ liệu từ DataGridView vào bảng PDF (trừ cột "ngaySinhDate")
                    foreach (DataGridViewRow row in dataGridView.Rows)
                    {
                        foreach (DataGridViewCell cell in row.Cells)
                        {
                            if (cell.OwningColumn.Name != "ngaySinhDate") // Ẩn cột "ngaySinhDate"
                            {
                                table.AddCell(cell.Value.ToString());
                            }
                        }
                    }

                    // Thêm bảng vào tài liệu
                    document.Add(table);
                }
                catch (Exception ex)
                {
                    // Xử lý ngoại lệ nếu có
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
                finally
                {
                    // Đóng tài liệu
                    document.Close();
                }
            }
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
                    ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Sheet1");

                    // Thiết lập phông chữ và kích cỡ chữ cho toàn bộ worksheet
                    var style = worksheet.Cells.Style;
                    style.Font.Name = "Times New Roman";
                    style.Font.Size = 13;

                    // Gán giá trị "Danh Sách Bác Sĩ" cho ô merge
                    worksheet.Cells["A1"].Value = "DANH SÁCH BÁC SĨ";
                    worksheet.Cells["A1:H1"].Merge = true;
                    worksheet.Cells["A1:H1"].Style.Font.Bold = true;
                    worksheet.Cells["A1:H1"].Style.Font.Size = 16;
                    worksheet.Cells["A1:H1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    worksheet.Cells["A1:H1"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    worksheet.Cells["A1:H1"].Style.WrapText = true;

                    worksheet.Cells["A2:H2"].Style.Font.Bold = true;

                    // Lấy tiêu đề cột từ DataGridView và ghi vào worksheet
                    for (int i = 0; i < dataGridView.Columns.Count; i++)
                    {
                        if (dataGridView.Columns[i].Name != "ngaySinhDate") // Ẩn cột "ngaySinhDate"
                        {
                            worksheet.Cells[2, i + 1].Value = dataGridView.Columns[i].HeaderText;
                        }
                    }

                    // Lấy dữ liệu từ DataGridView và ghi vào worksheet
                    for (int i = 0; i < dataGridView.Rows.Count; i++)
                    {
                        for (int j = 0; j < dataGridView.Columns.Count; j++)
                        {
                            if (dataGridView.Columns[j].Name != "ngaySinhDate") // Ẩn cột "ngaySinhDate"
                            {
                                worksheet.Cells[i + 3, j + 1].Value = dataGridView.Rows[i].Cells[j].Value;
                            }
                        }
                    }

                    // Ẩn cột "ngaySinhDate"
                    int ngaySinhDateColumnIndex = dataGridView.Columns["ngaySinhDate"].Index;
                    ExcelColumn ngaySinhDateColumn = worksheet.Column(ngaySinhDateColumnIndex + 1);
                    ngaySinhDateColumn.Hidden = true;

                    // Tự động điều chỉnh kích thước các cột                                                                          
                    worksheet.Cells.AutoFitColumns();

                    // Lưu tài liệu Excel xuống file
                    package.SaveAs(new FileInfo(filePath));
                }
            }
        }

        private void btnImportExcel_Click(object sender, EventArgs e)
        {
            
        }


        private void button1_Click(object sender, EventArgs e)
        {
            ExportToExcel(dataGridViewBacSi);
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void FormDuocSi_Load(object sender, EventArgs e)
        {

        }

        private void textSoDienThoai_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            // Tạo hộp thoại chọn file Excel
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "Excel Files|*.xlsx;*.xls",
                Title = "Chọn file Excel"
            };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    // Đếm số lượng thành công và thất bại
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
                                string tenBacSi = worksheet.Cells[hang, 1].Value?.ToString();
                                string gioiTinh = worksheet.Cells[hang, 2].Value?.ToString();
                                DateTime ngaySinhDate;
                                DateTime.TryParse(worksheet.Cells[hang, 3].Value?.ToString(), out ngaySinhDate);
                                string diaChi = worksheet.Cells[hang, 4].Value?.ToString();
                                string soDienThoai = worksheet.Cells[hang, 5].Value?.ToString();
                                string email = worksheet.Cells[hang, 6].Value?.ToString();
                                string taiKhoan = worksheet.Cells[hang, 7].Value?.ToString();
                                string matKhau = worksheet.Cells[hang, 8].Value?.ToString();

                                // Kiểm tra trường bắt buộc
                                if (string.IsNullOrEmpty(tenBacSi))
                                {
                                    danhSachLoi.Add($"Dòng {hang}: Tên bác sĩ không được để trống");
                                    thatBai++;
                                    continue;
                                }

                                // Tạo đối tượng BacSi
                                BacSi bacSi = new BacSi
                                {
                                    tenBacSi = tenBacSi,
                                    gioiTinh = gioiTinh ?? "Nam", // Mặc định là "Nam" nếu giá trị null
                                    ngaySinh = ngaySinhDate.ToString("yyyy-MM-dd"),
                                    diaChi = diaChi,
                                    soDienThoai = soDienThoai,
                                    email = email,
                                    taiKhoan = taiKhoan,
                                    matKhau = matKhau
                                };

                                // Lưu vào cơ sở dữ liệu
                                int ketQua = BacSiDAO.Create(bacSi);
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
                    string thongBao = $"Nhập dữ liệu từ Excel hoàn tất.\n\n" +
                                     $"Nhập thành công: {thanhCong} bác sĩ\n" +
                                     $"Nhập thất bại: {thatBai} bác sĩ";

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
