using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using quanLyHieuThuoc.Model;

namespace quan_ly_hieu_thuoc.Model
{
    internal class ChiTietHoaDonDAO : DAO
    {
        public static List<ChiTietHoaDon> List()
        {
            List<ChiTietHoaDon> list = new List<ChiTietHoaDon>();
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                using (MySqlCommand command = new MySqlCommand("SELECT * FROM ChiTietHoaDon", connection))
                using (MySqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        ChiTietHoaDon chiTietHoaDon = new ChiTietHoaDon();
                        chiTietHoaDon.maChiTiet = reader.GetInt32(0);
                        chiTietHoaDon.maHoaDon = reader.GetInt32(1);
                        chiTietHoaDon.maThuoc = reader.GetInt32(2);
                        chiTietHoaDon.soLuong = reader.GetInt32(3);
                        list.Add(chiTietHoaDon);
                    }
                }
            }
            return list;
        }

        public static ChiTietHoaDon Find(int id)
        {
            var item = new ChiTietHoaDon();

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                try
                {
                    using (MySqlCommand command = new MySqlCommand("SELECT * FROM ChiTietHoaDon WHERE maChiTiet = @maChiTiet;", connection))
                    {
                        command.Parameters.AddWithValue("@maChiTiet", id);
                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                item.maChiTiet = reader.GetInt32(0);
                                item.maHoaDon = reader.GetInt32(1);
                                item.maThuoc = reader.GetInt32(2);
                                item.soLuong = reader.GetInt32(3);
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

        public static int Create(ChiTietHoaDon item)
        {
            int rowAffected = 0;
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                using (MySqlCommand command = new MySqlCommand("INSERT INTO ChiTietHoaDon (maHoaDon, maThuoc, soLuong) VALUES (@maHoaDon, @maThuoc, @soLuong)", connection))
                {
                    command.Parameters.AddWithValue("@maHoaDon", item.maHoaDon);
                    command.Parameters.AddWithValue("@maThuoc", item.maThuoc);
                    command.Parameters.AddWithValue("@soLuong", item.soLuong);
                    rowAffected = command.ExecuteNonQuery();
                }
            }
            return rowAffected;
        }

        public static int Update(ChiTietHoaDon item)
        {
            int rowAffected = 0;
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                using (MySqlCommand command = new MySqlCommand("UPDATE ChiTietHoaDon SET maHoaDon = @maHoaDon, maThuoc = @maThuoc, soLuong = @soLuong WHERE maChiTiet = @maChiTiet", connection))
                {
                    command.Parameters.AddWithValue("@maHoaDon", item.maHoaDon);
                    command.Parameters.AddWithValue("@maThuoc", item.maThuoc);
                    command.Parameters.AddWithValue("@soLuong", item.soLuong);
                    command.Parameters.AddWithValue("@maChiTiet", item.maChiTiet);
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
                using (MySqlCommand command = new MySqlCommand("DELETE FROM ChiTietHoaDon WHERE maChiTiet = @maChiTiet", connection))
                {
                    command.Parameters.AddWithValue("@maChiTiet", id);
                    rowAffected = command.ExecuteNonQuery();
                }
            }
            return rowAffected;
        }
    }
}