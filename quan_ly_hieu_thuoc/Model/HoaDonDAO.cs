using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using quanLyHieuThuoc.Model;

namespace quan_ly_hieu_thuoc.Model
{
    internal class HoaDonDAO : DAO
    {
        public static List<HoaDon> List()
        {
            List<HoaDon> list = new List<HoaDon>();
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                using (MySqlCommand command = new MySqlCommand("SELECT * FROM HoaDon", connection))
                using (MySqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        HoaDon hoaDon = new HoaDon();
                        hoaDon.maHoaDon = reader.GetInt32(0);
                        hoaDon.maKhachHang = reader.GetInt32(1);
                        hoaDon.maNhanVien = reader.GetInt32(2);
                        hoaDon.maBacSi = reader.GetInt32(3);
                        hoaDon.ngayXuat = reader.GetDateTime(4).ToString("yyyy-MM-dd");
                        hoaDon.ghiChu = reader.GetString(5);
                        list.Add(hoaDon);
                    }
                }
            }
            return list;
        }

        public static HoaDon Find(int id)
        {
            var item = new HoaDon();

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                try
                {
                    using (MySqlCommand command = new MySqlCommand("SELECT * FROM HoaDon WHERE maHoaDon = @maHoaDon;", connection))
                    {
                        command.Parameters.AddWithValue("@maHoaDon", id);
                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                item.maHoaDon = reader.GetInt32(0);
                                item.maKhachHang = reader.GetInt32(1);
                                item.maNhanVien = reader.GetInt32(2);
                                item.maBacSi = reader.GetInt32(3);
                                item.ngayXuat = reader.GetDateTime(4).ToString("yyyy-MM-dd");
                                item.ghiChu = reader.GetString(5);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex);
                }
            }
            return item;
        }

        public static int Create(HoaDon item)
        {
            int rowAffected = 0;
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                using (MySqlCommand command = new MySqlCommand("INSERT INTO HoaDon (maKhachHang, maNhanVien, maBacSi, ngayNhap, ghiChu) VALUES (@maKhachHang, @maNhanVien, @maBacSi, @ngayNhap, @ghiChu)", connection))
                {
                    command.Parameters.AddWithValue("@maKhachHang", item.maKhachHang);
                    command.Parameters.AddWithValue("@maNhanVien", item.maNhanVien);
                    command.Parameters.AddWithValue("@maBacSi", item.maBacSi);
                    command.Parameters.AddWithValue("@ngayNhap", item.ngayXuat);
                    command.Parameters.AddWithValue("@ghiChu", item.ghiChu);

                    rowAffected = command.ExecuteNonQuery();
                }
            }
            return rowAffected;
        }

        public static int Update(HoaDon item)
        {
            int rowAffected = 0;
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                using (MySqlCommand command = new MySqlCommand("UPDATE HoaDon SET maKhachHang = @maKhachHang, maNhanVien = @maNhanVien, maBacSi = @maBacSi, ngayNhap = @ngayNhap, ghiChu = @ghiChu WHERE maHoaDon = @maHoaDon", connection))
                {
                    command.Parameters.AddWithValue("@maKhachHang", item.maKhachHang);
                    command.Parameters.AddWithValue("@maNhanVien", item.maNhanVien);
                    command.Parameters.AddWithValue("@maBacSi", item.maBacSi);
                    command.Parameters.AddWithValue("@ngayNhap", item.ngayXuat);
                    command.Parameters.AddWithValue("@ghiChu", item.ghiChu);
                    command.Parameters.AddWithValue("@maHoaDon", item.maHoaDon);

                    rowAffected = command.ExecuteNonQuery();
                }
            }
            return rowAffected;
        }

        public static int Delete(int id)
        {
            int rowAffected = 0;
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();

                using (MySqlCommand command = new MySqlCommand("DELETE FROM chitiethoadon WHERE maHoaDon = @maHoaDon", connection))
                {
                    command.Parameters.AddWithValue("@maHoaDon", id);
                    command.ExecuteNonQuery();
                }

                
                using (MySqlCommand command = new MySqlCommand("DELETE FROM HoaDon WHERE maHoaDon = @maHoaDon", connection))
                {
                    command.Parameters.AddWithValue("@maHoaDon", id);
                    rowAffected = command.ExecuteNonQuery();
                }
            }
            return rowAffected;
        }
    }
}