using quanLyHieuThuoc.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static quan_ly_hieu_thuoc.Helps.ConvertDateTime;

namespace quan_ly_hieu_thuoc.Model
{
    public class HoaDon
    {
        public int maHoaDon { get; set; }
        public int maKhachHang { get; set; }
        public KhachHang KhachHang { get; set; }

        public int maNhanVien { get; set; }
        public NhanVien NhanVien { get; set; }

        public int maBacSi { get; set; }
        public BacSi BacSi { get; set; }
        public DateTime ngayXuatString { get; set; }
        public string ngayXuat
        {
            get { return DataConverter.ConvertDateTimeToString(ngayXuatString); }
            set { ngayXuatString = DateTime.Parse(value); }
        }
        public string ghiChu { get; set; }
    }
}
