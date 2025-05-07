using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace quan_ly_hieu_thuoc.Model
{
    public class CongTyThuoc
    {
        public override string ToString()
        {
            return tenCongTy;
        }

        public int maCongTy { get; set; }
        public string tenCongTy { get; set; }
        public string xuatSu { get; set; }
    }
}
