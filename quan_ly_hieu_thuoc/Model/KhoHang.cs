using quanLyHieuThuoc.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static quan_ly_hieu_thuoc.Helps.ConvertDateTime;
namespace quan_ly_hieu_thuoc.Model
{
    public class KhoHang
    {
        public int maLoThuoc { get; set; }
        public int maThuoc { get; set; }
        public Thuoc Thuoc { get; set; }
        public int soLuong { get; set; } // Số lượng trong kho
        public int soLuongTong { get; set; }
        public string nguoiThucHien { get; set; }
        public int maNhanVien { get; set; }
        public NhanVien NhanVien { get; set; }
        public int maBacSi { get; set; }
        public BacSi BacSi { get; set; }

        public DateTime ngayNhapKho { get; set; } = DateTime.MinValue; // Giá trị mặc định
        public DateTime ngayXuatKho { get; set; } = DateTime.MinValue; // Giá trị mặc định
        public DateTime ngaySanXuat { get; set; }
        public DateTime hanSuDung { get; set; }

        public string ConvertDateTimeToString(DateTime dateTime)
        {
            return dateTime.ToString("yyyy-MM-dd"); // Định dạng chuỗi
        }

        // Nếu cần thiết, có thể tạo các thuộc tính chuỗi cho ngày để hiển thị
       
    }
}
