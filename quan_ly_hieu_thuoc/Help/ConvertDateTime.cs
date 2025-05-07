using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace quan_ly_hieu_thuoc.Helps
{
    internal class ConvertDateTime
    {
        public static class DataConverter
        {
            // Phương thức chuyển đổi DateTime thành chuỗi
            public static string ConvertDateTimeToString(DateTime dateTime)
            {
                return dateTime.ToString("yyyy-MM-dd");
            }
        }

    }
}
