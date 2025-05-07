using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static quan_ly_hieu_thuoc.Helps.ConvertDateTime;
namespace quanLyHieuThuoc.Model
{
    public class BacSi
    {
        public override string ToString()
        {
            return tenBacSi;
        }
        public int maBacSi { get; set; }
        public string tenBacSi { get; set; }
        public string gioiTinh { get; set; }
        public DateTime ngaySinhDate { get; set; }

        public string? ngaySinh
        {
            get { return DataConverter.ConvertDateTimeToString(ngaySinhDate); }
            set { ngaySinhDate = DateTime.Parse(value); }
        }
        public string? diaChi { get; set; }
        public string? soDienThoai { get; set; }
        public string? email { get; set; }

        public string? taiKhoan { get; set; }

        public string? matKhau { get; set; }
    }
}
