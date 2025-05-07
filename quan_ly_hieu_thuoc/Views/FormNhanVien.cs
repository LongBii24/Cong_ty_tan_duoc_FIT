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

namespace quan_ly_hieu_thuoc.View
{
    public partial class FormNhanVien : Form
    {
        public FormNhanVien()
        {
            InitializeComponent();
            view();
        }
        //private void view()
        //{
        //    List<NhanVien> nhanVienList = NhanVienDAO.List();

        //    // Đặt DataSource của DataGridView là danh sách BacSi
        //    dataGridViewNhanVien.DataSource = nhanVienList;

        //    // Đặt tên cột và hiển thị tên cột tương ứng với các thuộc tính của đối tượng BacSi
        //    dataGridViewNhanVien.Columns["maNhanVien"].HeaderText = "Mã số";
        //    dataGridViewNhanVien.Columns["tenNhanVien"].HeaderText = "Họ tên";
        //    dataGridViewNhanVien.Columns["gioiTinh"].HeaderText = "Giới tính";
        //    dataGridViewNhanVien.Columns["ngaySinh"].HeaderText = "Ngày sinh";
        //    dataGridViewNhanVien.Columns["diaChi"].HeaderText = "Địa chỉ";
        //    dataGridViewNhanVien.Columns["soDienThoai"].HeaderText = "Số điện thoại";
        //    dataGridViewNhanVien.Columns["email"].HeaderText = "Email";

        //    // Ẩn cột ngaySinhDate
        //    dataGridViewNhanVien.Columns["ngaySinhDate"].Visible = false;

        //    // Chỉ cho xem
        //    foreach (DataGridViewColumn column in dataGridViewNhanVien.Columns)
        //    {
        //        column.ReadOnly = true;
        //    }

        //    // Set size
        //    dataGridViewNhanVien.Columns["tenNhanVien"].Width = 200;
        //    dataGridViewNhanVien.Columns["email"].Width = 270;
        //    dataGridViewNhanVien.Columns["soDienThoai"].Width = 150;

        //    // ẩn cột bên trái trong cùng
        //    dataGridViewNhanVien.RowHeadersVisible = false;
        //}

        private void view()
        {
            List<NhanVien> nhanVienList = NhanVienDAO.List();

            // Đặt DataSource của DataGridView là danh sách NhanVien
            dataGridViewNhanVien.DataSource = nhanVienList;

            // Đặt tên cột và hiển thị tên cột tương ứng với các thuộc tính của đối tượng NhanVien
            dataGridViewNhanVien.Columns["maNhanVien"].HeaderText = "Mã số";
            dataGridViewNhanVien.Columns["tenNhanVien"].HeaderText = "Họ tên";
            dataGridViewNhanVien.Columns["gioiTinh"].HeaderText = "Giới tính";
            dataGridViewNhanVien.Columns["ngaySinh"].HeaderText = "Ngày sinh";
            dataGridViewNhanVien.Columns["diaChi"].HeaderText = "Địa chỉ";
            dataGridViewNhanVien.Columns["soDienThoai"].HeaderText = "Số điện thoại";
            dataGridViewNhanVien.Columns["email"].HeaderText = "Email";
            dataGridViewNhanVien.Columns["taiKhoan"].HeaderText = "Tài khoản";
            dataGridViewNhanVien.Columns["matKhau"].HeaderText = "Mật khẩu";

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
            dataGridViewNhanVien.Columns["taiKhoan"].Width = 150;

            // Vì lý do bảo mật, bạn có thể ẩn cột mật khẩu
            dataGridViewNhanVien.Columns["matKhau"].Visible = false;

            // ẩn cột bên trái trong cùng
            dataGridViewNhanVien.RowHeadersVisible = false;
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            view();
        }

        //private void btnInsert_Click(object sender, EventArgs e)
        //{
        //    NhanVien nhanVien = new NhanVien()
        //    {
        //        tenNhanVien = textTenNhanVien.Text,
        //        gioiTinh = radioButtonNam.Checked ? "Nam" : "Nu",
        //        ngaySinh = dateTimePickerNgaySinh.Value.ToString(),
        //        diaChi = textDiaChi.Text,
        //        soDienThoai = textSoDienThoai.Text,
        //        email = textEmail.Text,
        //    };
        //    int rowsAffected = NhanVienDAO.Create(nhanVien);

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
            NhanVien nhanVien = new NhanVien()
            {
                tenNhanVien = textTenNhanVien.Text,
                gioiTinh = radioButtonNam.Checked ? "Nam" : "Nu",
                ngaySinh = dateTimePickerNgaySinh.Value.ToString(),
                diaChi = textDiaChi.Text,
                soDienThoai = textSoDienThoai.Text,
                email = textEmail.Text,
                taiKhoan = textTaiKhoan.Text,
                matKhau = textMatKhau.Text
            };
            int rowsAffected = NhanVienDAO.Create(nhanVien);

            if (rowsAffected > 0)
            {
                // Hiển thị thông báo hoặc xử lý khi thêm mới thành công
                MessageBox.Show("Thêm mới nhân viên thành công");
                view(); // Cập nhật lại danh sách sau khi thêm
            }
            else
            {
                // Hiển thị thông báo hoặc xử lý khi thêm mới không thành công
                MessageBox.Show("Thêm mới nhân viên không thành công");
            }
        }

        //private void btnUpdate_Click(object sender, EventArgs e)
        //{
        //    // Lấy ID từ TextBox hoặc từ nguồn khác
        //    int id = int.Parse(textMaNhanVien.Text);

        //    // Tìm kiếm nhân viên dựa trên ID
        //    NhanVien nhanVien = NhanVienDAO.Find(id);

        //    // Kiểm tra xem thông tin bác sĩ đã được tìm thấy hay chưa
        //    if (nhanVien != null)
        //    {
        //        // Cập nhật thông tin bác sĩ từ các TextBox
        //        nhanVien.tenNhanVien = textTenNhanVien.Text;
        //        nhanVien.gioiTinh = radioButtonNam.Checked ? "Nam" : "Nữ";
        //        nhanVien.ngaySinh = dateTimePickerNgaySinh.Value.ToString("yyyy-MM-dd");
        //        nhanVien.diaChi = textDiaChi.Text;
        //        nhanVien.soDienThoai = textSoDienThoai.Text;
        //        nhanVien.email = textEmail.Text;

        //        // Gọi hàm Update để cập nhật thông tin bác sĩ trong CSDL
        //        int rowsAffected = NhanVienDAO.Update(nhanVien);

        //        if (rowsAffected > 0)
        //        {
        //            MessageBox.Show("Cập nhật thông tin bác sĩ thành công.");
        //        }
        //        else
        //        {
        //            MessageBox.Show("Cập nhật thông tin bác sĩ thất bại.");
        //        }
        //    }
        //    else
        //    {
        //        MessageBox.Show("Không tìm thấy bác sĩ có ID tương ứng.");
        //    }
        //}

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            // Lấy ID từ TextBox hoặc từ nguồn khác
            int id = int.Parse(textMaNhanVien.Text);

            // Tìm kiếm nhân viên dựa trên ID
            NhanVien nhanVien = NhanVienDAO.Find(id);

            // Kiểm tra xem thông tin nhân viên đã được tìm thấy hay chưa
            if (nhanVien != null)
            {
                // Cập nhật thông tin nhân viên từ các TextBox
                nhanVien.tenNhanVien = textTenNhanVien.Text;
                nhanVien.gioiTinh = radioButtonNam.Checked ? "Nam" : "Nữ";
                nhanVien.ngaySinh = dateTimePickerNgaySinh.Value.ToString("yyyy-MM-dd");
                nhanVien.diaChi = textDiaChi.Text;
                nhanVien.soDienThoai = textSoDienThoai.Text;
                nhanVien.email = textEmail.Text;
                nhanVien.taiKhoan = textTaiKhoan.Text;
                nhanVien.matKhau = textMatKhau.Text;

                // Gọi hàm Update để cập nhật thông tin nhân viên trong CSDL
                int rowsAffected = NhanVienDAO.Update(nhanVien);

                if (rowsAffected > 0)
                {
                    MessageBox.Show("Cập nhật thông tin nhân viên thành công.");
                    view(); // Cập nhật lại danh sách sau khi sửa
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

        //private void dataGridViewNhanVien_CellClick(object sender, DataGridViewCellEventArgs e)
        //{
        //    DataGridView dataGridView = (DataGridView)sender;
        //    var currentRow = dataGridView.CurrentRow.Index;

        //    textMaNhanVien.Text = dataGridView.Rows[currentRow].Cells[0].Value.ToString();
        //    textTenNhanVien.Text = dataGridView.Rows[currentRow].Cells[1].Value.ToString();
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

            // Hiển thị thông tin tài khoản và mật khẩu
            if (dataGridView.Columns.Contains("taiKhoan"))
                textTaiKhoan.Text = dataGridView.Rows[currentRow].Cells["taiKhoan"].Value?.ToString() ?? "";

            if (dataGridView.Columns.Contains("matKhau"))
                textMatKhau.Text = dataGridView.Rows[currentRow].Cells["matKhau"].Value?.ToString() ?? "";
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            // Lấy ID từ TextBox hoặc từ nguồn khác
            int id = int.Parse(textMaNhanVien.Text);

            // Xác nhận xóa nhân viên
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa bác sĩ này?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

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

        //private void btnClear_Click(object sender, EventArgs e)
        //{
        //    // Xóa nội dung trong các TextBox
        //    textMaNhanVien.Clear();
        //    textTenNhanVien.Clear();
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
            textMaNhanVien.Clear();
            textTenNhanVien.Clear();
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
            List<NhanVien> searchResults = NhanVienDAO.SearchByName(keyword);

            // Hiển thị kết quả tìm kiếm, ví dụ: đưa vào DataGridView
            dataGridViewNhanVien.DataSource = searchResults;
        }

        private void label10_Click(object sender, EventArgs e)
        {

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
                    worksheet.Cells["A1"].Value = "DANH SÁCH NHÂN VIÊN";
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
        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            ExportToExcel(dataGridViewNhanVien);
        }

        private void btnImportExcel_Click(object sender, EventArgs e)
        {
            // Tạo hộp thoại chọn file Excel
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "Excel Files|*.xlsx;*.xls",
                Title = "Chọn file Excel nhân viên"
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
                        ExcelWorksheet worksheet = package.Workbook.Worksheets.FirstOrDefault();

                        if (worksheet == null || worksheet.Dimension == null)
                        {
                            MessageBox.Show("File Excel không có dữ liệu hoặc định dạng không đúng!",
                                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        int soHang = worksheet.Dimension.Rows;

                        // Bắt đầu từ dòng 2 (giả định dòng 1 là tiêu đề)
                        for (int hang = 2; hang <= soHang; hang++)
                        {
                            try
                            {
                                // Đọc dữ liệu từ Excel
                                string tenNhanVien = worksheet.Cells[hang, 1].Value?.ToString()?.Trim();
                                string gioiTinh = worksheet.Cells[hang, 2].Value?.ToString()?.Trim();
                                string ngaySinhStr = worksheet.Cells[hang, 3].Value?.ToString()?.Trim();
                                string diaChi = worksheet.Cells[hang, 4].Value?.ToString()?.Trim();
                                string soDienThoai = worksheet.Cells[hang, 5].Value?.ToString()?.Trim();
                                string email = worksheet.Cells[hang, 6].Value?.ToString()?.Trim();
                                string taiKhoan = worksheet.Cells[hang, 7].Value?.ToString()?.Trim();
                                string matKhau = worksheet.Cells[hang, 8].Value?.ToString()?.Trim();

                                // Bỏ qua dòng trống
                                if (string.IsNullOrEmpty(tenNhanVien) && string.IsNullOrEmpty(soDienThoai) && string.IsNullOrEmpty(email))
                                {
                                    continue;
                                }

                                // Kiểm tra trường bắt buộc
                                if (string.IsNullOrEmpty(tenNhanVien))
                                {
                                    danhSachLoi.Add($"Dòng {hang}: Tên nhân viên không được để trống");
                                    thatBai++;
                                    continue;
                                }

                                // Xử lý ngày sinh
                                DateTime ngaySinhDate;
                                if (!string.IsNullOrEmpty(ngaySinhStr))
                                {
                                    if (!DateTime.TryParse(ngaySinhStr, out ngaySinhDate))
                                    {
                                        danhSachLoi.Add($"Dòng {hang}: Ngày sinh không đúng định dạng");
                                        ngaySinhDate = new DateTime(1990, 1, 1); // Giá trị mặc định
                                    }
                                    else if (ngaySinhDate > DateTime.Now)
                                    {
                                        danhSachLoi.Add($"Dòng {hang}: Ngày sinh không hợp lệ (trong tương lai)");
                                        ngaySinhDate = new DateTime(1990, 1, 1); // Giá trị mặc định
                                    }
                                }
                                else
                                {
                                    ngaySinhDate = new DateTime(1990, 1, 1); // Giá trị mặc định
                                }

                                // Xử lý giới tính
                                if (string.IsNullOrEmpty(gioiTinh))
                                {
                                    gioiTinh = "Nam"; // Mặc định
                                }
                                else if (gioiTinh.ToLower().Contains("nam"))
                                {
                                    gioiTinh = "Nam";
                                }
                                else
                                {
                                    gioiTinh = "Nu";
                                }

                                // Tạo đối tượng NhanVien
                                NhanVien nhanVien = new NhanVien
                                {
                                    tenNhanVien = tenNhanVien,
                                    gioiTinh = gioiTinh,
                                    ngaySinhDate = ngaySinhDate,
                                    ngaySinh = ngaySinhDate.ToString("yyyy-MM-dd"),
                                    diaChi = diaChi ?? "",
                                    soDienThoai = soDienThoai ?? "",
                                    email = email ?? "",
                                    taiKhoan = taiKhoan ?? "",
                                    matKhau = matKhau ?? ""
                                };

                                // Lưu vào cơ sở dữ liệu
                                int ketQua = NhanVienDAO.Create(nhanVien);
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
                                    $"Nhập thành công: {thanhCong} nhân viên\n" +
                                    $"Nhập thất bại: {thatBai} nhân viên";

                    if (thanhCong > 0)
                    {
                        view(); // Cập nhật lại danh sách nếu có nhân viên được thêm thành công
                    }

                    if (danhSachLoi.Count > 0)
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
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi khi xử lý file Excel: {ex.Message}",
                        "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

    }
}


