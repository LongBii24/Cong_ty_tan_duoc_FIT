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
using OfficeOpenXml;
using OfficeOpenXml.Style;
namespace quan_ly_hieu_thuoc.Views
{
    public partial class FormChiTietHoaDon : Form
    {
        private HoaDon hoaDon;
        public FormChiTietHoaDon(HoaDon _hoaDon)
        {
            InitializeComponent();

            hoaDon = _hoaDon;

            textMaHoaDon.Text = _hoaDon.maHoaDon.ToString();

            textNgayXuat.Text = _hoaDon.ngayXuat.ToString();
            _hoaDon.KhachHang = KhachHangDAO.Find(hoaDon.maKhachHang);
            textKhachHang.Text = _hoaDon.KhachHang.ToString();


            comboBoxThuoc.DropDownStyle = ComboBoxStyle.DropDownList;
            var listThuoc = ThuocDAO.List();
            comboBoxThuoc.DataSource = listThuoc;
            comboBoxThuoc.DisplayMember = "tenThuoc";
            comboBoxThuoc.ValueMember = "maThuoc";


            view();
        }

        private void view()
        {
            int id = int.Parse(textMaHoaDon.Text);

            List<ChiTietHoaDon> chiTietHoaDonList = ChiTietHoaDonDAO.List();
            foreach (var chitiethoadon in chiTietHoaDonList)
            {
                chitiethoadon.ThongTinThuoc = ThuocDAO.Find(chitiethoadon.maThuoc);
            }

            var filteredList = chiTietHoaDonList.Where(chitiethoadon => chitiethoadon.maHoaDon == id).ToList();

            // Đặt DataSource của DataGridView
            dataGridViewThuoc.DataSource = filteredList;

            // Đặt tên cột và hiển thị tên cột tương ứng với các thuộc tính
            dataGridViewThuoc.Columns["maChiTiet"].HeaderText = "Mã số";
            dataGridViewThuoc.Columns["ThongTinThuoc"].HeaderText = "Tên thuốc";
            dataGridViewThuoc.Columns["soLuong"].HeaderText = "Số lượng";


            // Ẩn cột 
            dataGridViewThuoc.Columns["maThuoc"].Visible = false;
            dataGridViewThuoc.Columns["maHoaDon"].Visible = false;


            // Chỉ cho xem
            foreach (DataGridViewColumn column in dataGridViewThuoc.Columns)
            {
                column.ReadOnly = true;
            }

            dataGridViewThuoc.Columns["ThongTinThuoc"].Width = 350;
            // ẩn cột bên trái trong cùng
            dataGridViewThuoc.RowHeadersVisible = false;


        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            DataGridView dataGridView = (DataGridView)sender;
            var currentRow = dataGridView.CurrentRow.Index;

            var MaChiTiet = int.Parse(dataGridView.Rows[currentRow].Cells[0].Value.ToString());
            textMaChiTiet.Text = MaChiTiet.ToString();
            var Soluong = int.Parse(dataGridView.Rows[currentRow].Cells["soLuong"].Value.ToString());
            textBoxSoLuong.Text = Soluong.ToString();
            ChiTietHoaDon CT = ChiTietHoaDonDAO.Find(MaChiTiet);
            var thuoc = ThuocDAO.Find(CT.maThuoc);
            comboBoxThuoc.SelectedValue = thuoc.maThuoc;
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            // Kiểm tra xem có thuốc nào được chọn không
            if (comboBoxThuoc.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn thuốc.");
                return; // Thoát khỏi phương thức nếu không có thuốc được chọn
            }

            int maThuoc = (int)comboBoxThuoc.SelectedValue;

            if (string.IsNullOrEmpty(textBoxSoLuong.Text))
            {
                MessageBox.Show("Vui lòng nhập số lượng.");
                return; // Thoát khỏi phương thức nếu không có số lượng
            }
            int soLuong;
            if (!int.TryParse(textBoxSoLuong.Text, out soLuong))
            {
                MessageBox.Show("Số lượng không hợp lệ.");
                return; // Thoát khỏi phương thức nếu số lượng không hợp lệ
            }

            int id = int.Parse(textMaHoaDon.Text);
            ChiTietHoaDon chiTietHoaDon = new ChiTietHoaDon()
            {
                maThuoc = maThuoc,
                soLuong = soLuong,
                maHoaDon = id
            };

            int rowsAffected = ChiTietHoaDonDAO.Create(chiTietHoaDon);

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
            if (string.IsNullOrEmpty(textMaChiTiet.Text) & string.IsNullOrEmpty(textMaHoaDon.Text))
            {
                MessageBox.Show("Vui lòng nhập ID thuốc và thông tin chi tiết để cập nhật.");
                return; // Thoát khỏi phương thức nếu không có ID
            }
            int idCT, idHD;
            if (int.TryParse(textMaChiTiet.Text, out idCT) & int.TryParse(textMaHoaDon.Text, out idHD))
            {

                ChiTietHoaDon chiTietHoaDon = ChiTietHoaDonDAO.Find(idCT);
                ChiTietHoaDon chiTiet = ChiTietHoaDonDAO.Find(idHD);

                // Kiểm tra xem thông tin đã được tìm thấy hay chưa
                if (chiTietHoaDon != null)
                {
                    // Cập nhật thông tin  từ các TextBox

                    int maThuoc = (int)comboBoxThuoc.SelectedValue;
                    var soLuong = int.Parse(textBoxSoLuong.Text);


                    chiTietHoaDon.maThuoc = maThuoc;
                    chiTietHoaDon.soLuong = soLuong;




                    // Gọi hàm Update để cập nhật thông tin bác sĩ trong CSDL
                    int rowsAffected = ChiTietHoaDonDAO.Update(chiTietHoaDon);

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

        private void btnClear_Click(object sender, EventArgs e)
        {
            textMaChiTiet.Clear();
            comboBoxThuoc.SelectedIndex = -1;
            textBoxSoLuong.Clear();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textMaChiTiet.Text))
            {
                MessageBox.Show("Vui lòng nhập ID thuốc và thông tin chi tiết để xóa.");
                return; // Thoát khỏi phương thức nếu không có ID
            }
            // Lấy ID từ TextBox hoặc từ nguồn khác
            int id;
            if (int.TryParse(textMaChiTiet.Text, out id))
            {


                // Xác 
                DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa không?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    // Gọi hàm Delete để xóa bác sĩ từ CSDL
                    int rowsAffected = ChiTietHoaDonDAO.Delete(id);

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
                MessageBox.Show("Không tìm thấy ID tương ứng");
            }
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            view();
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
                    worksheet.Cells["A1"].Value = "THÔNG TIN HÓA ĐƠN";
                    worksheet.Cells["A1:H1"].Merge = true;
                    worksheet.Cells["A1:H1"].Style.Font.Bold = true;
                    worksheet.Cells["A1:H1"].Style.Font.Size = 15;
                    worksheet.Cells["A1:H1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    worksheet.Cells["A1:H1"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    worksheet.Cells["A1:H1"].Style.WrapText = true;

                    worksheet.Cells["E2"].Value = textKhachHang.Text;
                    worksheet.Cells["E3"].Value = textNgayXuat.Text;

                    worksheet.Cells["D2"].Value = "Tên khách hàng";
                    worksheet.Cells["D3"].Value = "Ngày xuất hóa đơn";
                    worksheet.Cells["D4"].Value = "Tên thuốc";
                    worksheet.Cells["E4"].Value = "Số lượng";
                    worksheet.Cells["F4"].Value = "Đơn giá";
                    worksheet.Cells["G4"].Value = "Thành tiền";

                    worksheet.Cells["D4:H4"].Style.Font.Bold = true;

                    // Lấy dữ liệu từ DataGridView và ghi vào worksheet
                    for (int i = 0; i < dataGridView.Rows.Count; i++)
                    {
                        for (int j = 0; j < dataGridView.Columns.Count; j++)
                        {
                            worksheet.Cells[i + 5, j + 1].Value = dataGridView.Rows[i].Cells[j].Value;
                        }
                    }
                    for (int i = 0; i < dataGridView.Rows.Count; i++)
                    {
                        int maChiTiet = int.Parse(dataGridView.Rows[i].Cells["maChiTiet"].Value.ToString());
                        ChiTietHoaDon chiTietHoaDon = ChiTietHoaDonDAO.Find(maChiTiet);

                        int maThuoc = int.Parse(chiTietHoaDon.maThuoc.ToString());
                        Thuoc thuoc = ThuocDAO.Find(maThuoc);

                        // Lấy giá trị từ cột trước (cột 5) và nhân với giá thuốc
                        decimal quantity = Convert.ToDecimal(dataGridView.Rows[i].Cells[4].Value);
                        decimal giaThuoc = Convert.ToDecimal(thuoc.gia);
                        decimal total = quantity * giaThuoc;

                        // Gán giá trị tính toán vào cột mới (cột 6)
                        worksheet.Cells[i + 5, 6].Value = thuoc.gia;
                        worksheet.Cells[i + 5, 7].Value = total;
                    }

                    // Tính tổng tiền
                    decimal totalAmount = 0;
                    for (int i = 0; i < dataGridView.Rows.Count; i++)
                    {
                        decimal total = Convert.ToDecimal(worksheet.Cells[i + 5, 7].Value);
                        totalAmount += total;
                    }

                    // Ghi tổng tiền vào ô cuối cùng
                    int lastRowIndex = dataGridView.Rows.Count + 6;
                    worksheet.Cells[lastRowIndex, 6].Value = "Tổng tiền:";
                    worksheet.Cells[lastRowIndex, 7].Value = totalAmount;
                    worksheet.Cells[lastRowIndex, 7].Style.Font.Bold = true;


                    worksheet.Column(1).Hidden = true;
                    worksheet.Column(2).Hidden = true;
                    worksheet.Column(3).Hidden = true;


                    // Tự động điều chỉnh kích thước các cột
                    worksheet.Cells.AutoFitColumns();

                    // Lưu tài liệu Excel xuống file
                    package.SaveAs(new FileInfo(filePath));
                }
            }
        }


        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            ExportToExcel(dataGridViewThuoc);
        }
    }
}
