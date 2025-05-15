using OfficeOpenXml.Style;
using OfficeOpenXml;
using quan_ly_hieu_thuoc.Model;
using System.IO;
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
using OfficeOpenXml.Drawing;

namespace quan_ly_hieu_thuoc.View
{
    public partial class FormThuoc : Form
    {
        private byte[] selectedImageData;

        public FormThuoc()
        {
            InitializeComponent();
            comboBoxCongTy.DropDownStyle = ComboBoxStyle.DropDownList;
            var listCongTyThuoc = CongTyThuocDAO.List();
            comboBoxCongTy.DataSource = listCongTyThuoc;
            comboBoxCongTy.DisplayMember = "tenCongTy";
            comboBoxCongTy.ValueMember = "maCongTy";
            // Đảm bảo PictureBox được thiết lập đúng
            pictureBoxHinhAnh.SizeMode = PictureBoxSizeMode.Zoom;
            view();
        }



        // Thêm phương thức tối ưu hóa hình ảnh
        private byte[] OptimizeImage(byte[] originalImage, int maxWidth, int maxHeight)
        {
            using (MemoryStream ms = new MemoryStream(originalImage))
            using (Image img = Image.FromStream(ms))
            {
                // Nếu hình ảnh đã nhỏ hơn kích thước tối đa, không cần thay đổi
                if (img.Width <= maxWidth && img.Height <= maxHeight)
                    return originalImage;

                // Tính toán kích thước mới giữ nguyên tỷ lệ
                double ratioX = (double)maxWidth / img.Width;
                double ratioY = (double)maxHeight / img.Height;
                double ratio = Math.Min(ratioX, ratioY);

                int newWidth = (int)(img.Width * ratio);
                int newHeight = (int)(img.Height * ratio);

                using (Bitmap newImage = new Bitmap(newWidth, newHeight))
                using (Graphics g = Graphics.FromImage(newImage))
                {
                    // Thiết lập chất lượng ảnh
                    g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                    g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
                    g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
                    g.CompositingQuality = System.Drawing.Drawing2D.CompositingQuality.HighQuality;

                    // Vẽ lại hình ảnh với kích thước mới
                    g.DrawImage(img, 0, 0, newWidth, newHeight);

                    // Chuyển đổi bitmap thành mảng byte với định dạng JPEG chất lượng cao
                    using (MemoryStream resultStream = new MemoryStream())
                    {
                        // Sử dụng System.Drawing.Imaging.ImageFormat.Jpeg để nén ảnh
                        System.Drawing.Imaging.EncoderParameters encoderParameters = new System.Drawing.Imaging.EncoderParameters(1);
                        encoderParameters.Param[0] = new System.Drawing.Imaging.EncoderParameter(
                            System.Drawing.Imaging.Encoder.Quality, 90L); // Chất lượng 90%

                        // Tìm JPEG encoder
                        System.Drawing.Imaging.ImageCodecInfo jpegCodec = GetEncoderInfo("image/jpeg");

                        newImage.Save(resultStream, jpegCodec, encoderParameters);
                        return resultStream.ToArray();
                    }
                }
            }
        }

        private System.Drawing.Imaging.ImageCodecInfo GetEncoderInfo(string mimeType)
        {
            System.Drawing.Imaging.ImageCodecInfo[] codecs = System.Drawing.Imaging.ImageCodecInfo.GetImageEncoders();

            foreach (System.Drawing.Imaging.ImageCodecInfo codec in codecs)
            {
                if (codec.MimeType == mimeType)
                    return codec;
            }

            return null;
        }

        private void view()
        {
            try
            {
                // Lấy danh sách thuốc từ cơ sở dữ liệu
                List<Thuoc> thongTinThuocList = ThuocDAO.List();

                // Tìm và gán thông tin công ty thuốc cho mỗi thuốc
                foreach (var thuoc in thongTinThuocList)
                {
                    thuoc.CongTyThuoc = CongTyThuocDAO.Find(thuoc.maCongTy);
                }

                // Reset DataGridView
                dataGridViewThongTinThuoc.DataSource = null;
                dataGridViewThongTinThuoc.Columns.Clear();

                // Đặt DataSource của DataGridView là danh sách thuốc
                dataGridViewThongTinThuoc.DataSource = thongTinThuocList;

                // Đặt tên cột và hiển thị tên cột tương ứng với các thuộc tính của thuốc
                dataGridViewThongTinThuoc.Columns["maThuoc"].HeaderText = "Mã Thuốc";
                dataGridViewThongTinThuoc.Columns["tenThuoc"].HeaderText = "Tên Thuốc";
                dataGridViewThongTinThuoc.Columns["gia"].HeaderText = "Giá";
                dataGridViewThongTinThuoc.Columns["CongTyThuoc"].HeaderText = "Tên Công Ty";

                // Ẩn các cột không cần thiết hiển thị
                dataGridViewThongTinThuoc.Columns["ngaySanXuatDate"].Visible = false;
                dataGridViewThongTinThuoc.Columns["maCongTy"].Visible = false;
                dataGridViewThongTinThuoc.Columns["hanSuDungDate"].Visible = false;
                dataGridViewThongTinThuoc.Columns["hanSuDung"].Visible = false;
                dataGridViewThongTinThuoc.Columns["ngaySanXuat"].Visible = false;
                dataGridViewThongTinThuoc.Columns["hinhAnhData"].Visible = false; // Ẩn cột hình ảnh

                // Điều chỉnh độ rộng cột
                dataGridViewThongTinThuoc.Columns["tenThuoc"].Width = 200;
                dataGridViewThongTinThuoc.Columns["CongTyThuoc"].Width = 350;

                // Đặt tất cả các cột ở chế độ chỉ đọc
                foreach (DataGridViewColumn column in dataGridViewThongTinThuoc.Columns)
                {
                    column.ReadOnly = true;
                }

                // Ẩn tiêu đề hàng (cột bên trái trong cùng)
                dataGridViewThongTinThuoc.RowHeadersVisible = false;

                // Làm mới DataGridView để áp dụng các thay đổi
                dataGridViewThongTinThuoc.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải dữ liệu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        // Thêm phương thức này để xử lý sự kiện khi DataSource thay đổi
        private void DataGridViewThongTinThuoc_DataSourceChanged(object sender, EventArgs e)
        {
            // Đảm bảo cột HinhAnh đã được thêm vào
            if (!dataGridViewThongTinThuoc.Columns.Contains("HinhAnh"))
                return;

            // Hiển thị hình ảnh cho mỗi dòng trong DataGridView
            foreach (DataGridViewRow row in dataGridViewThongTinThuoc.Rows)
            {
                if (row.DataBoundItem is Thuoc thuoc && thuoc.hinhAnhData != null && thuoc.hinhAnhData.Length > 0)
                {
                    try
                    {
                        using (MemoryStream ms = new MemoryStream(thuoc.hinhAnhData))
                        {
                            using (Image img = Image.FromStream(ms))
                            {
                                Bitmap bmp = new Bitmap(img); // Tạo bản sao hình ảnh
                                row.Cells["HinhAnh"].Value = bmp;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Lỗi hiển thị hình ảnh: {ex.Message}");
                    }
                }
            }
        }


        private void btnLoad_Click(object sender, EventArgs e)
        {
            view();
        }

        private void dataGridViewThongTinThuoc_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            DataGridView dataGridView = (DataGridView)sender;
            if (dataGridView.CurrentRow == null) return;

            var currentRow = dataGridView.CurrentRow.Index;

            var maThuoc = int.Parse(dataGridView.Rows[currentRow].Cells["maThuoc"].Value.ToString());
            textMaThuoc.Text = maThuoc.ToString();
            Thuoc thuoc = ThuocDAO.Find(maThuoc);
            var congTyThuoc = CongTyThuocDAO.Find(thuoc.maCongTy);
            comboBoxCongTy.SelectedValue = congTyThuoc.maCongTy;

            textTenThuoc.Text = dataGridView.Rows[currentRow].Cells["tenThuoc"].Value.ToString();
            textGia.Text = dataGridView.Rows[currentRow].Cells["gia"].Value.ToString();

            // Hiển thị hình ảnh
            if (thuoc.hinhAnhData != null && thuoc.hinhAnhData.Length > 0)
            {
                try
                {
                    using (MemoryStream ms = new MemoryStream(thuoc.hinhAnhData))
                    {
                        pictureBoxHinhAnh.Image = Image.FromStream(ms);
                    }
                    selectedImageData = thuoc.hinhAnhData;
                }
                catch
                {
                    pictureBoxHinhAnh.Image = null;
                    selectedImageData = null;
                }
            }
            else
            {
                pictureBoxHinhAnh.Image = null;
                selectedImageData = null;
            }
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

        private void btnCreate_Click(object sender, EventArgs e)
        {
            // Kiểm tra dữ liệu đầu vào
            if (string.IsNullOrEmpty(textTenThuoc.Text))
            {
                MessageBox.Show("Vui lòng nhập tên thuốc!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(textGia.Text) || !int.TryParse(textGia.Text, out int gia) || gia <= 0)
            {
                MessageBox.Show("Giá thuốc không hợp lệ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (comboBoxCongTy.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn công ty thuốc!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int maCongTy = (int)comboBoxCongTy.SelectedValue;

            // Tạo đối tượng thuốc mới
            Thuoc thuoc = new Thuoc()
            {
                tenThuoc = textTenThuoc.Text,
                gia = gia,
                maCongTy = maCongTy,
                hinhAnhData = selectedImageData  // Gán dữ liệu hình ảnh đã chọn
            };

            int rowsAffected = ThuocDAO.Create(thuoc);

            if (rowsAffected > 0)
            {
                MessageBox.Show("Thêm mới thuốc thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                // Xóa các trường nhập liệu và cập nhật lại danh sách
                btnClear_Click_1(sender, e);
                view();
            }
            else
            {
                MessageBox.Show("Thêm mới thuốc không thành công!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }




        private void btnUpdate_Click_1(object sender, EventArgs e)
        {
            // Kiểm tra ID
            if (string.IsNullOrEmpty(textMaThuoc.Text) || !int.TryParse(textMaThuoc.Text, out int id))
            {
                MessageBox.Show("Mã thuốc không hợp lệ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Tìm kiếm thuốc
            Thuoc thongTinThuoc = ThuocDAO.Find(id);

            if (thongTinThuoc == null)
            {
                MessageBox.Show("Không tìm thấy thuốc với mã này!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Kiểm tra dữ liệu đầu vào
            if (string.IsNullOrEmpty(textTenThuoc.Text))
            {
                MessageBox.Show("Vui lòng nhập tên thuốc!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(textGia.Text) || !int.TryParse(textGia.Text, out int gia) || gia <= 0)
            {
                MessageBox.Show("Giá thuốc không hợp lệ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (comboBoxCongTy.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn công ty thuốc!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Cập nhật thông tin thuốc
            thongTinThuoc.tenThuoc = textTenThuoc.Text;
            thongTinThuoc.gia = gia;
            thongTinThuoc.maCongTy = (int)comboBoxCongTy.SelectedValue;

            // Cập nhật hình ảnh nếu đã chọn hình mới
            if (selectedImageData != null)
            {
                thongTinThuoc.hinhAnhData = selectedImageData;
            }

            // Gọi hàm Update
            int rowsAffected = ThuocDAO.Update(thongTinThuoc);

            if (rowsAffected > 0)
            {
                MessageBox.Show("Cập nhật thông tin thuốc thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                view();
            }
            else
            {
                MessageBox.Show("Cập nhật thông tin thuốc thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void btnDelete_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textMaThuoc.Text) || !int.TryParse(textMaThuoc.Text, out int id))
            {
                MessageBox.Show("Mã thuốc không hợp lệ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Xác nhận xóa
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa thuốc này?", "Xác nhận xóa",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Gọi hàm Delete để xóa thuốc từ CSDL
                int rowsAffected = ThuocDAO.Delete(id);

                if (rowsAffected > 0)
                {
                    MessageBox.Show("Xóa thuốc thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    // Xóa các trường và cập nhật lại danh sách
                    btnClear_Click_1(sender, e);
                    view();
                }
                else
                {
                    MessageBox.Show("Xóa thuốc thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }



        private void btnClear_Click_1(object sender, EventArgs e)
        {
            textTenThuoc.Clear();
            textGia.Clear();
            comboBoxCongTy.SelectedIndex = -1;

            // Xóa dữ liệu hình ảnh
            pictureBoxHinhAnh.Image = null;
            selectedImageData = null;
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

                    // Danh sách các cột cần ẩn
                    List<string> hiddenColumns = new List<string> {
                "ngaySanXuat", "hanSuDung", "ngaySanXuatDate", "hanSuDungDate",
                "hinhAnhData", "HinhAnh"
            };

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


        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            ExportToExcel(dataGridViewThongTinThuoc);
        }

        private void btnImportExcel_Click(object sender, EventArgs e)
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

                        // Lấy danh sách hình ảnh từ worksheet
                        var pictures = worksheet.Drawings.OfType<ExcelPicture>().ToList();

                        // Bắt đầu từ dòng 2 (giả định dòng 1 là tiêu đề)
                        for (int hang = 2; hang <= soHang; hang++)
                        {
                            try
                            {
                                // Đọc dữ liệu từ Excel
                                string tenThuoc = worksheet.Cells[hang, 1].Value?.ToString();
                                string giaStr = worksheet.Cells[hang, 2].Value?.ToString();
                                string tenCongTy = worksheet.Cells[hang, 3].Value?.ToString();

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

                                // Lấy hình ảnh từ danh sách hình ảnh
                                byte[] hinhAnhData = null;
                                var picture = pictures.FirstOrDefault(p => p.From.Row + 1 == hang); // Hình ảnh nằm trên dòng hiện tại
                                if (picture != null)
                                {
                                    using (var ms = new MemoryStream())
                                    {
                                        if (picture.Image.ImageBytes != null && picture.Image.ImageBytes.Length > 0)
                                        {
                                            // Sao chép dữ liệu hình ảnh vào MemoryStream
                                            ms.Write(picture.Image.ImageBytes, 0, picture.Image.ImageBytes.Length);

                                            // Lưu lại dữ liệu hình ảnh
                                            hinhAnhData = ms.ToArray();

                                            // Tối ưu hóa hình ảnh nếu cần
                                            if (hinhAnhData.Length > 0)
                                            {
                                                hinhAnhData = OptimizeImage(hinhAnhData, 800, 600);
                                            }
                                        }
                                    }
                                }

                                // Tạo đối tượng Thuoc
                                Thuoc thuoc = new Thuoc
                                {
                                    tenThuoc = tenThuoc,
                                    gia = gia,
                                    maCongTy = maCongTy,
                                    hinhAnhData = hinhAnhData // Gán dữ liệu hình ảnh đã được lưu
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
                    MessageBox.Show($"Lỗi khi nhập dữ liệu: {ex.Message}", "Lỗi nhập dữ liệu",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnChonHinhAnh_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
                openFileDialog.Title = "Chọn hình ảnh thuốc";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        // Đọc file hình ảnh thành mảng byte
                        byte[] originalImageData = File.ReadAllBytes(openFileDialog.FileName);

                        // Tối ưu hóa kích thước hình ảnh trước khi lưu
                        selectedImageData = OptimizeImage(originalImageData, 800, 600); // Giới hạn kích thước tối đa

                        // Hiển thị hình ảnh trong PictureBox
                        using (MemoryStream ms = new MemoryStream(selectedImageData))
                        {
                            // Đảm bảo PictureBox hiển thị đúng tỷ lệ và vừa khung
                            pictureBoxHinhAnh.SizeMode = PictureBoxSizeMode.Zoom;
                            pictureBoxHinhAnh.Image = Image.FromStream(ms);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi đọc file hình ảnh: " + ex.Message,
                            "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        selectedImageData = null;
                        pictureBoxHinhAnh.Image = null;
                    }
                }
            }
        }
    }
}
