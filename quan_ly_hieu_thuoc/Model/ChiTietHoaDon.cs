using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static quan_ly_hieu_thuoc.Helps.ConvertDateTime;

namespace quan_ly_hieu_thuoc.Model
{
    public class ChiTietHoaDon
    {
        public int maChiTiet { get; set; }
        public  int maHoaDon { get; set; }

        public int maThuoc { get; set; }
        public Thuoc ThongTinThuoc { get; set; }
        public int soLuong {  get; set; }


    }
}
