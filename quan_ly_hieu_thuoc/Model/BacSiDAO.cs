using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;

namespace quanLyHieuThuoc.Model
{
    internal class BacSiDAO : DAO
    {
        //public static List<BacSi> List()
        //{
        //    List<BacSi> list = new List<BacSi>();
        //    using (MySqlConnection connection = new MySqlConnection(connectionString))
        //    {
        //        connection.Open();
        //        using (MySqlCommand command = new MySqlCommand("SELECT * FROM BacSi", connection))
        //        using (MySqlDataReader reader = command.ExecuteReader())
        //        {
        //            while (reader.Read())
        //            {
        //                BacSi bacSi = new BacSi();
        //                bacSi.maBacSi = reader.GetInt32(0);
        //                bacSi.tenBacSi = reader.GetString(1);
        //                bacSi.gioiTinh = reader.GetString(2);
        //                bacSi.ngaySinh = reader.GetDateTime(3).ToString("yyyy-MM-dd");
        //                bacSi.diaChi = reader.GetString(4);
        //                bacSi.soDienThoai = reader.GetString(5);
        //                bacSi.email = reader.GetString(6);
        //                list.Add(bacSi);
        //            }
        //        }
        //    }
        //    return list;
        //}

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
                        bacSi.tenBacSi = reader.GetString(1);
                        bacSi.gioiTinh = reader.GetString(2);
                        bacSi.ngaySinh = reader.GetDateTime(3).ToString("yyyy-MM-dd");
                        bacSi.diaChi = reader.GetString(4);
                        bacSi.soDienThoai = reader.GetString(5);
                        bacSi.email = reader.GetString(6);

                        // Thêm phần đọc tài khoản và mật khẩu
                        bacSi.taiKhoan = reader.IsDBNull(7) ? null : reader.GetString(7);
                        bacSi.matKhau = reader.IsDBNull(8) ? null : reader.GetString(8);

                        list.Add(bacSi);
                    }
                }
            }
            return list;
        }

        //public static List<BacSi> SearchByName(string keyword)
        //{
        //    List<BacSi> resultList = new List<BacSi>();
        //    using (MySqlConnection connection = new MySqlConnection(connectionString))
        //    {
        //        connection.Open();
        //        string query = "SELECT * FROM BacSi WHERE tenBacSi LIKE @keyword";
        //        using (MySqlCommand command = new MySqlCommand(query, connection))
        //        {
        //            command.Parameters.AddWithValue("@keyword", "%" + keyword + "%");
        //            using (MySqlDataReader reader = command.ExecuteReader())
        //            {
        //                while (reader.Read())
        //                {
        //                    BacSi bacSi = new BacSi();
        //                    bacSi.maBacSi = reader.GetInt32(0);
        //                    bacSi.tenBacSi = reader.GetString(1);
        //                    bacSi.gioiTinh = reader.GetString(2);
        //                    bacSi.ngaySinh = reader.GetDateTime(3).ToString("yyyy-MM-dd");
        //                    bacSi.diaChi = reader.GetString(4);
        //                    bacSi.soDienThoai = reader.GetString(5);
        //                    bacSi.email = reader.GetString(6);
        //                    resultList.Add(bacSi);
        //                }
        //            }
        //        }
        //    }
        //    return resultList;
        //}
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

                            // Thêm phần đọc tài khoản và mật khẩu
                            bacSi.taiKhoan = reader.IsDBNull(7) ? null : reader.GetString(7);
                            bacSi.matKhau = reader.IsDBNull(8) ? null : reader.GetString(8);

                            resultList.Add(bacSi);
                        }
                    }
                }
            }
            return resultList;
        }

        //public static BacSi Find(int id)
        //{
        //    var item = new BacSi();

        //    using (MySqlConnection connection = new MySqlConnection(connectionString))
        //    {
        //        connection.Open();
        //        using (MySqlCommand command = new MySqlCommand("SELECT * FROM BacSi WHERE maBacSi = @maBacSi;", connection))
        //        {
        //            command.Parameters.AddWithValue("@maBacSi", id);
        //            using (MySqlDataReader reader = command.ExecuteReader())
        //            {
        //                while (reader.Read())
        //                {
        //                    item.maBacSi = reader.GetInt32(0);
        //                    item.tenBacSi = reader.GetString(1);
        //                    item.gioiTinh = reader.GetString(2);
        //                    item.ngaySinh = reader.GetDateTime(3).ToString("yyyy-MM-dd");
        //                    item.diaChi = reader.GetString(4);
        //                    item.soDienThoai = reader.GetString(5);
        //                    item.email = reader.GetString(6);
        //                }
        //            }
        //        }
        //    }
        //    return item;
        //}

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

                            // Thêm phần đọc tài khoản và mật khẩu
                            item.taiKhoan = reader.IsDBNull(7) ? null : reader.GetString(7);
                            item.matKhau = reader.IsDBNull(8) ? null : reader.GetString(8);
                        }
                    }
                }
            }
            return item;
        }

        //public static int Create(BacSi item)
        //{
        //    int rowAffected = 0;
        //    using (MySqlConnection connection = new MySqlConnection(connectionString))
        //    {
        //        connection.Open();
        //        using (MySqlCommand command = new MySqlCommand("INSERT INTO BacSi (tenBacSi, gioiTinh, ngaySinh, diaChi, soDienThoai, email) VALUES (@tenBacSi, @gioiTinh, @ngaySinh, @diaChi, @soDienThoai, @email)", connection))
        //        {
        //            command.Parameters.AddWithValue("@tenBacSi", item.tenBacSi);
        //            command.Parameters.AddWithValue("@gioiTinh", item.gioiTinh);
        //            command.Parameters.AddWithValue("@ngaySinh", item.ngaySinh);
        //            command.Parameters.AddWithValue("@diaChi", item.diaChi);
        //            command.Parameters.AddWithValue("@soDienThoai", item.soDienThoai);
        //            command.Parameters.AddWithValue("@email", item.email);
        //            rowAffected = command.ExecuteNonQuery();
        //        }
        //    }
        //    return rowAffected;
        //}

        public static int Create(BacSi item)
        {
            int rowAffected = 0;
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                using (MySqlCommand command = new MySqlCommand(
                    "INSERT INTO BacSi (tenBacSi, gioiTinh, ngaySinh, diaChi, soDienThoai, email, taiKhoan, matKhau) " +
                    "VALUES (@tenBacSi, @gioiTinh, @ngaySinh, @diaChi, @soDienThoai, @email, @taiKhoan, @matKhau)",
                    connection))
                {
                    command.Parameters.AddWithValue("@tenBacSi", item.tenBacSi);
                    command.Parameters.AddWithValue("@gioiTinh", item.gioiTinh);
                    command.Parameters.AddWithValue("@ngaySinh", item.ngaySinh);
                    command.Parameters.AddWithValue("@diaChi", item.diaChi);
                    command.Parameters.AddWithValue("@soDienThoai", item.soDienThoai);
                    command.Parameters.AddWithValue("@email", item.email);
                    command.Parameters.AddWithValue("@taiKhoan", item.taiKhoan ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("@matKhau", item.matKhau ?? (object)DBNull.Value);
                    rowAffected = command.ExecuteNonQuery();
                }
            }
            return rowAffected;
        }

        //public static int Update(BacSi item)
        //{
        //    int rowAffected = 0;
        //    using (MySqlConnection connection = new MySqlConnection(connectionString))
        //    {
        //        connection.Open();
        //        using (MySqlCommand command = new MySqlCommand("UPDATE BacSi SET tenBacSi = @tenBacSi, gioiTinh = @gioiTinh, ngaySinh = @ngaySinh, diaChi = @diaChi, soDienThoai = @soDienThoai, email = @email WHERE maBacSi = @maBacSi", connection))
        //        {
        //            command.Parameters.AddWithValue("@tenBacSi", item.tenBacSi);
        //            command.Parameters.AddWithValue("@gioiTinh", item.gioiTinh);
        //            command.Parameters.AddWithValue("@ngaySinh", item.ngaySinh);
        //            command.Parameters.AddWithValue("@diaChi", item.diaChi);
        //            command.Parameters.AddWithValue("@soDienThoai", item.soDienThoai);
        //            command.Parameters.AddWithValue("@email", item.email);
        //            command.Parameters.AddWithValue("@maBacSi", item.maBacSi);
        //            rowAffected = command.ExecuteNonQuery();
        //        }
        //    }
        //    return rowAffected;
        //}

        public static int Update(BacSi item)
        {
            int rowAffected = 0;
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                using (MySqlCommand command = new MySqlCommand(
                    "UPDATE BacSi SET tenBacSi = @tenBacSi, gioiTinh = @gioiTinh, ngaySinh = @ngaySinh, " +
                    "diaChi = @diaChi, soDienThoai = @soDienThoai, email = @email, " +
                    "taiKhoan = @taiKhoan, matKhau = @matKhau " +
                    "WHERE maBacSi = @maBacSi",
                    connection))
                {
                    command.Parameters.AddWithValue("@tenBacSi", item.tenBacSi);
                    command.Parameters.AddWithValue("@gioiTinh", item.gioiTinh);
                    command.Parameters.AddWithValue("@ngaySinh", item.ngaySinh);
                    command.Parameters.AddWithValue("@diaChi", item.diaChi);
                    command.Parameters.AddWithValue("@soDienThoai", item.soDienThoai);
                    command.Parameters.AddWithValue("@email", item.email);
                    command.Parameters.AddWithValue("@taiKhoan", item.taiKhoan ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("@matKhau", item.matKhau ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("@maBacSi", item.maBacSi);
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
                using (MySqlCommand command = new MySqlCommand("DELETE FROM BacSi WHERE maBacSi = @maBacSi", connection))
                {
                    command.Parameters.AddWithValue("@maBacSi", id);
                    rowAffected = command.ExecuteNonQuery();
                }
            }
            return rowAffected;
        }
    }
}