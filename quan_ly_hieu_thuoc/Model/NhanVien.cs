using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static quan_ly_hieu_thuoc.Helps.ConvertDateTime;

namespace quan_ly_hieu_thuoc.Model
{
    public class NhanVien
    {
        public override string ToString()
        {
            return tenNhanVien;
        }
        public int maNhanVien { get; set; }
        public string tenNhanVien { get; set; }
        public string gioiTinh { get; set; }
        public DateTime ngaySinhDate { get; set; }

        public string? ngaySinh
        {
            get { return DataConverter.ConvertDateTimeToString(ngaySinhDate); }
            set { ngaySinhDate = DateTime.Parse(value); }
        }
        public string diaChi { get; set; }
        public string soDienThoai {  get; set; }
        public string email {  get; set; }

        public string taiKhoan { get; set; }
        public string matKhau { get; set; }
    }
}
