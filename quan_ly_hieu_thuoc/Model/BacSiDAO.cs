using System;
using System.Collections.Generic;
using System.Text;
using MySql.Data.MySqlClient;
using System.Security.Cryptography;

namespace quanLyHieuThuoc.Model
{
    internal class BacSiDAO : DAO
    {
        public static List<BacSi> List()
        {
            List<BacSi> list = new List<BacSi>();
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                using (MySqlCommand command = new MySqlCommand("SELECT * FROM BacSi", connection))
                using (MySqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        BacSi bacSi = new BacSi();
                        bacSi.maBacSi = reader.GetInt32(0);
                        bacSi.tenBacSi = reader.IsDBNull(1) ? null : reader.GetString(1);
                        bacSi.gioiTinh = reader.IsDBNull(2) ? null : reader.GetString(2);
                        bacSi.ngaySinh = reader.IsDBNull(3) ? null : reader.GetDateTime(3).ToString("yyyy-MM-dd");
                        bacSi.diaChi = reader.IsDBNull(4) ? null : reader.GetString(4);
                        bacSi.soDienThoai = reader.IsDBNull(5) ? null : reader.GetString(5);
                        bacSi.email = reader.IsDBNull(6) ? null : reader.GetString(6);
                        bacSi.taiKhoan = reader.IsDBNull(7) ? null : reader.GetString(7);
                        bacSi.matKhau = reader.IsDBNull(8) ? null : reader.GetString(8);
                        list.Add(bacSi);
                    }
                }
            }
            return list;
        }

        public static List<BacSi> SearchByName(string keyword)
        {
            List<BacSi> resultList = new List<BacSi>();
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT * FROM BacSi WHERE tenBacSi LIKE @keyword";
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@keyword", "%" + keyword + "%");
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            BacSi bacSi = new BacSi();
                            bacSi.maBacSi = reader.GetInt32(0);
                            bacSi.tenBacSi = reader.GetString(1);
                            bacSi.gioiTinh = reader.GetString(2);
                            bacSi.ngaySinh = reader.GetDateTime(3).ToString("yyyy-MM-dd");
                            bacSi.diaChi = reader.GetString(4);
                            bacSi.soDienThoai = reader.GetString(5);
                            bacSi.email = reader.GetString(6);
                            bacSi.taiKhoan = reader.IsDBNull(7) ? null : reader.GetString(7);
                            bacSi.matKhau = reader.IsDBNull(8) ? null : reader.GetString(8);
                            resultList.Add(bacSi);
                        }
                    }
                }
            }
            return resultList;
        }

        public static BacSi Find(int id)
        {
            var item = new BacSi();

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                using (MySqlCommand command = new MySqlCommand("SELECT * FROM BacSi WHERE maBacSi = @maBacSi;", connection))
                {
                    command.Parameters.AddWithValue("@maBacSi", id);
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            item.maBacSi = reader.GetInt32(0);
                            item.tenBacSi = reader.GetString(1);
                            item.gioiTinh = reader.GetString(2);
                            item.ngaySinh = reader.GetDateTime(3).ToString("yyyy-MM-dd");
                            item.diaChi = reader.GetString(4);
                            item.soDienThoai = reader.GetString(5);
                            item.email = reader.GetString(6);
                            //item.taiKhoan = reader.GetString(7);
                            //item.matKhau = reader.GetString(8);

                            item.taiKhoan = reader.IsDBNull(7) ? null : reader.GetString(7);
                            item.matKhau = reader.IsDBNull(8) ? null : reader.GetString(8);
                        }
                    }
                }
            }
            return item;
        }

        public static int Create(BacSi item)
        {
            int rowAffected = 0;
            string hashedPassword = HashPassword(item.matKhau);
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                using (MySqlCommand command = new MySqlCommand("INSERT INTO BacSi (tenBacSi, gioiTinh, ngaySinh, diaChi, soDienThoai, email, taiKhoan, matKhau) VALUES (@tenBacSi, @gioiTinh, @ngaySinh, @diaChi, @soDienThoai, @email, @taiKhoan, @matKhau)", connection))
                {
                    
                    
                    command.Parameters.AddWithValue("@tenBacSi", item.tenBacSi);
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

        public static int Update(BacSi item)
        {
            int rowAffected = 0;
            string hashedPassword = HashPassword(item.matKhau);
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                using (MySqlCommand command = new MySqlCommand("UPDATE BacSi SET tenBacSi = @tenBacSi, gioiTinh = @gioiTinh, ngaySinh = @ngaySinh, diaChi = @diaChi," +
                    "soDienThoai = @soDienThoai, email = @email, taiKhoan = @taiKhoan, matKhau = @matKhau WHERE maBacSi = @maBacSi", connection))
                {
                    command.Parameters.AddWithValue("@tenBacSi", item.tenBacSi);
                    command.Parameters.AddWithValue("@gioiTinh", item.gioiTinh);
                    command.Parameters.AddWithValue("@ngaySinh", item.ngaySinh);
                    command.Parameters.AddWithValue("@diaChi", item.diaChi);
                    command.Parameters.AddWithValue("@soDienThoai", item.soDienThoai);
                    command.Parameters.AddWithValue("@email", item.email);
                    command.Parameters.AddWithValue("@maBacSi", item.maBacSi);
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
                using (MySqlCommand command = new MySqlCommand("SELECT COUNT(*) FROM hoadon WHERE maBacSi = @maBacSi", connection))
                {
                    command.Parameters.AddWithValue("@maBacSi", id);
                    int count = Convert.ToInt32(command.ExecuteScalar());
                    if (count > 0)
                    {
                        // Trả về một giá trị đặc biệt hoặc ném ra ngoại lệ
                        throw new InvalidOperationException("Không thể xóa dược sĩ này vì đang được sử dụng trong hóa đơn.");
                    }
                }
            }

            int rowAffected = 0;
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                using (MySqlCommand command = new MySqlCommand("DELETE FROM BacSi WHERE maBacSi = @maBacSi", connection))
                {
                    command.Parameters.AddWithValue("@maBacSi", id);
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