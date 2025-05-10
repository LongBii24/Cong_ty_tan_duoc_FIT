using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using quanLyHieuThuoc.Model;

namespace quan_ly_hieu_thuoc.Model
{
    internal class KhoHangDAO : DAO
    {
        public static List<KhoHang> List()
        {
            List<KhoHang> list = new List<KhoHang>();
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                using (MySqlCommand command = new MySqlCommand("SELECT * FROM khohang", connection))
                using (MySqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        KhoHang thongTinKhoHang = new KhoHang();
                        thongTinKhoHang.maLoThuoc = reader.GetInt32(0);
                        thongTinKhoHang.ngaySanXuat = reader.GetDateTime(2).ToString("yyyy-MM-dd");
                        thongTinKhoHang.hanSuDung = reader.GetDateTime(3).ToString("yyyy-MM-dd");
                        thongTinKhoHang.ngayNhapKho = reader.GetDateTime(4).ToString("yyyy-MM-dd");
                        thongTinKhoHang.ngayXuatKho = reader.GetDateTime(5).ToString("yyyy-MM-dd");
                        thongTinKhoHang.soLuong = reader.GetInt32(6);
                        thongTinKhoHang.tenThuoc = reader.GetString(1);
                        thongTinKhoHang.nguoiThucHien = reader.GetString(7);
                        thongTinKhoHang.tenNhanVien2 = reader.GetString(10);
                        thongTinKhoHang.tenBacSi2 = reader.GetString(11);
                        list.Add(thongTinKhoHang);
                    }
                }
            }
            return list;
        }
    }
}
