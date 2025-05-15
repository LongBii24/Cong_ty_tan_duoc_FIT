using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using quanLyHieuThuoc.Model;

namespace quan_ly_hieu_thuoc.Model
{
    internal class KhachHangDAO : DAO
    {
        public static List<KhachHang> List()
        {
            List<KhachHang> list = new List<KhachHang>();
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                using (MySqlCommand command = new MySqlCommand("SELECT * FROM KhachHang", connection))
                using (MySqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        KhachHang khachHang = new KhachHang();
                        khachHang.maKhachHang = reader.GetInt32(0);
                        khachHang.tenKhachHang = reader.GetString(1);
                        khachHang.gioiTinh = reader.GetString(2);
                        khachHang.ngaySinh = reader.GetDateTime(3).ToString("yyyy-MM-dd");
                        khachHang.diaChi = reader.GetString(4);
                        khachHang.soDienThoai = reader.GetString(5);
                        khachHang.email = reader.GetString(6);
                        list.Add(khachHang);
                    }
                }
            }
            return list;
        }

        public static List<KhachHang> SearchByName(string keyword)
        {
            List<KhachHang> resultList = new List<KhachHang>();
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT * FROM KhachHang WHERE tenKhachHang LIKE @keyword";
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@keyword", "%" + keyword + "%");
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            KhachHang khachHang = new KhachHang();
                            khachHang.maKhachHang = reader.GetInt32(0);
                            khachHang.tenKhachHang = reader.GetString(1);
                            khachHang.gioiTinh = reader.GetString(2);
                            khachHang.ngaySinh = reader.GetDateTime(3).ToString("yyyy-MM-dd");
                            khachHang.diaChi = reader.GetString(4);
                            khachHang.soDienThoai = reader.GetString(5);
                            khachHang.email = reader.GetString(6);
                            resultList.Add(khachHang);
                        }
                    }
                }
            }
            return resultList;
        }

        public static KhachHang Find(int id)
        {
            var item = new KhachHang();

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                try
                {
                    using (MySqlCommand command = new MySqlCommand("SELECT * FROM KhachHang WHERE maKhachHang = @maKhachHang;", connection))
                    {
                        command.Parameters.AddWithValue("@maKhachHang", id);
                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                item.maKhachHang = reader.GetInt32(0);
                                item.tenKhachHang = reader.GetString(1);
                                item.gioiTinh = reader.GetString(2);
                                item.ngaySinh = reader.GetDateTime(3).ToString("yyyy-MM-dd");
                                item.diaChi = reader.GetString(4);
                                item.soDienThoai = reader.GetString(5);
                                item.email = reader.GetString(6);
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

        public static int Create(KhachHang item)
        {
            int rowAffected = 0;
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                using (MySqlCommand command = new MySqlCommand("INSERT INTO KhachHang (tenKhachHang, gioiTinh, ngaySinh, diaChi, soDienThoai, email) VALUES (@tenKhachHang, @gioiTinh, @ngaySinh, @diaChi, @soDienThoai, @email)", connection))
                {
                    command.Parameters.AddWithValue("@tenKhachHang", item.tenKhachHang);
                    command.Parameters.AddWithValue("@gioiTinh", item.gioiTinh);
                    command.Parameters.AddWithValue("@ngaySinh", item.ngaySinh);
                    command.Parameters.AddWithValue("@diaChi", item.diaChi);
                    command.Parameters.AddWithValue("@soDienThoai", item.soDienThoai);
                    command.Parameters.AddWithValue("@email", item.email);
                    rowAffected = command.ExecuteNonQuery();
                }
            }
            return rowAffected;
        }

        public static int Update(KhachHang item)
        {
            int rowAffected = 0;
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                using (MySqlCommand command = new MySqlCommand("UPDATE KhachHang SET tenKhachHang = @tenKhachHang, gioiTinh = @gioiTinh, ngaySinh = @ngaySinh, diaChi = @diaChi, soDienThoai = @soDienThoai, email = @email WHERE maKhachHang = @maKhachHang", connection))
                {
                    command.Parameters.AddWithValue("@tenKhachHang", item.tenKhachHang);
                    command.Parameters.AddWithValue("@gioiTinh", item.gioiTinh);
                    command.Parameters.AddWithValue("@ngaySinh", item.ngaySinh);
                    command.Parameters.AddWithValue("@diaChi", item.diaChi);
                    command.Parameters.AddWithValue("@soDienThoai", item.soDienThoai);
                    command.Parameters.AddWithValue("@email", item.email);
                    command.Parameters.AddWithValue("@maKhachHang", item.maKhachHang);
                    rowAffected = command.ExecuteNonQuery();
                }
            }
            return rowAffected;
        }

        public static int Delete(int id)
        {
            
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                using (MySqlCommand command = new MySqlCommand("SELECT COUNT(*) FROM hoadon WHERE maKhachHang = @maKhachHang", connection))
                {
                    command.Parameters.AddWithValue("@maKhachHang", id);
                    int count = Convert.ToInt32(command.ExecuteScalar());
                    if (count > 0)
                    {
                        // Trả về một giá trị đặc biệt hoặc ném ra ngoại lệ
                        throw new InvalidOperationException("Không thể xóa khách hàng này vì đang được sử dụng trong hóa đơn.");
                    }
                }
            }
            int rowAffected = 0;
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                using (MySqlCommand command = new MySqlCommand("DELETE FROM KhachHang WHERE maKhachHang = @maKhachHang", connection))
                {
                    command.Parameters.AddWithValue("@maKhachHang", id);
                    rowAffected = command.ExecuteNonQuery();
                }
            }
            return rowAffected;
        }
    }
}