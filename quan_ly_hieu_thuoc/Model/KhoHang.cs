using quanLyHieuThuoc.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static quan_ly_hieu_thuoc.Helps.ConvertDateTime;
namespace quan_ly_hieu_thuoc.Model
{
    public class KhoHang : Thuoc
    {
        public int maLoThuoc { get; set; }
        public int soLuong { get; set; } // Số lượng trong kho
        public string nguoiThucHien { get; set; }
        public int maNhanVien { get; set; }
        public NhanVien NhanVien { get; set; }

        public int maBacSi { get; set; }
        public BacSi BacSi { get; set; }

        public string tenNhanVien2 { get; set; }
        public string tenBacSi2 { get; set; }
        public DateTime ngayNhapKhoString { get; set; }
        public string ngayNhapKho
        {
            get { return DataConverter.ConvertDateTimeToString(ngaySanXuatDate); }
            set { ngayNhapKhoString = DateTime.Parse(value); }
        }

        public DateTime ngayXuatKhoString { get; set; }
        public string ngayXuatKho
        {
            get { return DataConverter.ConvertDateTimeToString(ngaySanXuatDate); }
            set { ngayXuatKhoString = DateTime.Parse(value); }
        }

        public DateTime ngaySanXuatDate { get; set; }
        public string ngaySanXuat
        {
            get { return DataConverter.ConvertDateTimeToString(ngaySanXuatDate); }
            set { ngaySanXuatDate = DateTime.Parse(value); }
        }
        public DateTime hanSuDungDate { get; set; }
        public string hanSuDung
        {
            get { return DataConverter.ConvertDateTimeToString(hanSuDungDate); }
            set { hanSuDungDate = DateTime.Parse(value); }
        }
    }
}
