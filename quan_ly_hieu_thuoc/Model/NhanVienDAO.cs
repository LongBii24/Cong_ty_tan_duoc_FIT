using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using MySql.Data.MySqlClient;
using quanLyHieuThuoc.Model;

namespace quan_ly_hieu_thuoc.Model
{
    internal class NhanVienDAO : DAO
    {
        public static List<NhanVien> List()
        {
            List<NhanVien> list = new List<NhanVien>();
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                using (MySqlCommand command = new MySqlCommand("SELECT * FROM NhanVien", connection))
                using (MySqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        NhanVien nhanVien = new NhanVien();
                        nhanVien.maNhanVien = reader.GetInt32(0);
                        nhanVien.tenNhanVien = reader.GetString(1);
                        nhanVien.gioiTinh = reader.GetString(2);
                        nhanVien.ngaySinh = reader.GetDateTime(3).ToString("yyyy-MM-dd");
                        nhanVien.diaChi = reader.GetString(4);
                        nhanVien.soDienThoai = reader.GetString(5);
                        nhanVien.email = reader.GetString(6);
                        nhanVien.taiKhoan = reader.IsDBNull(7) ? null : reader.GetString(7);
                        nhanVien.matKhau = reader.IsDBNull(8) ? null : reader.GetString(8);
                        list.Add(nhanVien);
                    }
                }
            }
            return list;
        }

        public static List<NhanVien> SearchByName(string keyword)
        {
            List<NhanVien> resultList = new List<NhanVien>();
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT * FROM NhanVien WHERE tenNhanVien LIKE @keyword";
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@keyword", "%" + keyword + "%");
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            NhanVien nhanVien = new NhanVien();
                            nhanVien.maNhanVien = reader.GetInt32(0);
                            nhanVien.tenNhanVien = reader.GetString(1);
                            nhanVien.gioiTinh = reader.GetString(2);
                            nhanVien.ngaySinh = reader.GetDateTime(3).ToString("yyyy-MM-dd");
                            nhanVien.diaChi = reader.GetString(4);
                            nhanVien.soDienThoai = reader.GetString(5);
                            nhanVien.email = reader.GetString(6);
                            nhanVien.taiKhoan = reader.IsDBNull(7) ? null : reader.GetString(7);
                            nhanVien.matKhau = reader.IsDBNull(8) ? null : reader.GetString(8);
                            resultList.Add(nhanVien);
                        }
                    }
                }
            }
            return resultList;
        }

        public static NhanVien Find(int id)
        {
            var item = new NhanVien();

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                try
                {
                    using (MySqlCommand command = new MySqlCommand("SELECT * FROM NhanVien WHERE maNhanVien = @maNhanVien", connection))
                    {
                        command.Parameters.AddWithValue("@maNhanVien", id);
                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                item.maNhanVien = reader.GetInt32(0);
                                item.tenNhanVien = reader.GetString(1);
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

        public static int Create(NhanVien item)
        {
            string hashedPassword = HashPassword(item.matKhau);
            int rowAffected = 0;
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                using (MySqlCommand command = new MySqlCommand("INSERT INTO NhanVien (tenNhanVien, gioiTinh, ngaySinh, diaChi, soDienThoai, email, taiKhoan, matKhau) VALUES (@tenNhanVien, @gioiTinh, @ngaySinh, @diaChi, @soDienThoai, @email, @taiKhoan, @matKhau)", connection))
                {
                    command.Parameters.AddWithValue("@tenNhanVien", item.tenNhanVien);
                    command.Parameters.AddWithValue("@gioiTinh", item.gioiTinh);
                    command.Parameters.AddWithValue("@ngaySinh", item.ngaySinh);
                    command.Parameters.AddWithValue("@diaChi", item.diaChi);
                    command.Parameters.AddWithValue("@soDienThoai", item.soDienThoai);
                    command.Parameters.AddWithValue("@email", item.email);
                    command.Parameters.AddWithValue("@taiKhoan", item.taiKhoan);
                    command.Parameters.AddWithValue("@matKhau", hashedPassword);
                    rowAffected = command.ExecuteNonQuery();
                }
            }
            return rowAffected;
        }

        public static int Update(NhanVien item)
        {
            string hashedPassword = HashPassword(item.matKhau);
            int rowAffected = 0;
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                using (MySqlCommand command = new MySqlCommand("UPDATE NhanVien SET tenNhanVien = @tenNhanVien, gioiTinh = @gioiTinh, ngaySinh = @ngaySinh, diaChi = @diaChi, soDienThoai = @soDienThoai, email = @email, taiKhoan = @taiKhoan, matKhau = @matKhau WHERE maNhanVien = @maNhanVien", connection))
                {
                    command.Parameters.AddWithValue("@tenNhanVien", item.tenNhanVien);
                    command.Parameters.AddWithValue("@gioiTinh", item.gioiTinh);
                    command.Parameters.AddWithValue("@ngaySinh", item.ngaySinh);
                    command.Parameters.AddWithValue("@diaChi", item.diaChi);
                    command.Parameters.AddWithValue("@soDienThoai", item.soDienThoai);
                    command.Parameters.AddWithValue("@email", item.email);
                    command.Parameters.AddWithValue("@maNhanVien", item.maNhanVien);
                    command.Parameters.AddWithValue("@taiKhoan", item.taiKhoan);
                    command.Parameters.AddWithValue("@matKhau", hashedPassword);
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
                using (MySqlCommand command = new MySqlCommand("SELECT COUNT(*) FROM hoadon WHERE maNhanVien = @maNhanVien", connection))
                {
                    command.Parameters.AddWithValue("@maNhanVien", id);
                    int count = Convert.ToInt32(command.ExecuteScalar());
                    if (count > 0)
                    {
                        // Trả về một giá trị đặc biệt hoặc ném ra ngoại lệ
                        throw new InvalidOperationException("Không thể xóa nhân viên này vì đang được sử dụng trong hóa đơn.");
                    }
                }
            }

            int rowAffected = 0;
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                using (MySqlCommand command = new MySqlCommand("DELETE FROM NhanVien WHERE maNhanVien = @maNhanVien", connection))
                {
                    command.Parameters.AddWithValue("@maNhanVien", id);
                    rowAffected = command.ExecuteNonQuery();
                }
            }
            return rowAffected;
        }

        private static string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes)
                {
                    builder.Append(b.ToString("x2"));
                }
                return builder.ToString();
            }
        }
    }
}