using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static quan_ly_hieu_thuoc.Helps.ConvertDateTime;

namespace quan_ly_hieu_thuoc.Model
{
    public class Thuoc
    {
        public override string ToString()
        {
            return tenThuoc;
        }
        public int maThuoc {  get; set; }
        public string tenThuoc { get; set; }
        public int gia { get; set; }
        public DateTime ngaySanXuatDate {  get; set; }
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
        public int maCongTy {  get; set; }
        public CongTyThuoc CongTyThuoc { get; set; }

        public byte[] hinhAnhData { get; set; }
    }
}
