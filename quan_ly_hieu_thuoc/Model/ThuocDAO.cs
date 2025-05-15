using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using quanLyHieuThuoc.Model;

namespace quan_ly_hieu_thuoc.Model
{
    internal class ThuocDAO : DAO
    {
        public static List<Thuoc> List()
        {
            List<Thuoc> list = new List<Thuoc>();
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                using (MySqlCommand command = new MySqlCommand("SELECT * FROM Thuoc", connection))
                using (MySqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Thuoc thongTinThuoc = new Thuoc();
                        thongTinThuoc.maThuoc = reader.GetInt32(0);
                        thongTinThuoc.tenThuoc = reader.GetString(1);
                        thongTinThuoc.gia = reader.GetInt32(2);
                        //thongTinThuoc.ngaySanXuat = reader.GetDateTime(3).ToString("yyyy-MM-dd");
                        //thongTinThuoc.hanSuDung = reader.GetDateTime(4).ToString("yyyy-MM-dd");
                        thongTinThuoc.maCongTy = reader.GetInt32(3);
                        list.Add(thongTinThuoc);
                    }
                }
            }
            return list;
        }

        public static List<Thuoc> SearchByName(string keyword)
        {
            List<Thuoc> resultList = new List<Thuoc>();
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT * FROM Thuoc WHERE tenThuoc LIKE @keyword";
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@keyword", "%" + keyword + "%");
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Thuoc thongTinThuoc = new Thuoc();
                            thongTinThuoc.maThuoc = reader.GetInt32(0);
                            thongTinThuoc.tenThuoc = reader.GetString(1);
                            thongTinThuoc.gia = reader.GetInt32(2);
                            //thongTinThuoc.ngaySanXuat = reader.GetDateTime(3).ToString("yyyy-MM-dd");
                            //thongTinThuoc.hanSuDung = reader.GetDateTime(4).ToString("yyyy-MM-dd");
                            thongTinThuoc.maCongTy = reader.GetInt32(3);
                            // Đọc dữ liệu hình ảnh nếu có
                            if (!reader.IsDBNull(4))
                            {
                                // Đọc kích thước dữ liệu hình ảnh
                                long length = reader.GetBytes(4, 0, null, 0, 0);
                                thongTinThuoc.hinhAnhData = new byte[length];
                                reader.GetBytes(4, 0, thongTinThuoc.hinhAnhData, 0, (int)length);
                            }
                            resultList.Add(thongTinThuoc);
                        }
                    }
                }
            }
            return resultList;
        }

        public static Thuoc Find(int id)
        {
            var item = new Thuoc();

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                try
                {
                    using (MySqlCommand command = new MySqlCommand("SELECT * FROM Thuoc WHERE maThuoc = @maThuoc;", connection))
                    {
                        command.Parameters.AddWithValue("@maThuoc", id);
                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                item.maThuoc = reader.GetInt32(0);
                                item.tenThuoc = reader.GetString(1);
                                item.gia = reader.GetInt32(2);
                                //item.ngaySanXuat = reader.GetDateTime(3).ToString("yyyy-MM-dd");
                                //item.hanSuDung = reader.GetDateTime(4).ToString("yyyy-MM-dd");
                                item.maCongTy = reader.GetInt32(3);
                                // Đọc dữ liệu hình ảnh nếu có
                                if (!reader.IsDBNull(4))
                                {
                                    // Đọc kích thước dữ liệu hình ảnh
                                    long length = reader.GetBytes(4, 0, null, 0, 0);
                                    item.hinhAnhData = new byte[length];
                                    reader.GetBytes(4, 0, item.hinhAnhData, 0, (int)length);
                                }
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

        public static int Create(Thuoc item)
        {
            int rowAffected = 0;
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                using (MySqlCommand command = new MySqlCommand("INSERT INTO Thuoc (tenThuoc, gia, maCongTy, hinhAnhData) VALUES (@tenThuoc, @gia, @maCongTy, @hinhAnhData)", connection))
                {
                    command.Parameters.AddWithValue("@tenThuoc", item.tenThuoc);
                    command.Parameters.AddWithValue("@gia", item.gia);
                    //command.Parameters.AddWithValue("@ngaySanXuat", item.ngaySanXuat);
                    //command.Parameters.AddWithValue("@hanSuDung", item.hanSuDung);
                    command.Parameters.AddWithValue("@maCongTy", item.maCongTy);
                    // Thêm tham số cho hình ảnh
                    if (item.hinhAnhData != null)
                        command.Parameters.AddWithValue("@hinhAnhData", item.hinhAnhData);
                    else
                        command.Parameters.AddWithValue("@hinhAnhData", DBNull.Value);


                    rowAffected = command.ExecuteNonQuery();
                }
            }
            return rowAffected;
        }

        public static int Update(Thuoc item)
        {
            int rowAffected = 0;
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                using (MySqlCommand command = new MySqlCommand("UPDATE Thuoc SET tenThuoc = @tenThuoc, gia = @gia, maCongTy = @maCongTy, hinhAnhData = @hinhAnhData WHERE maThuoc = @maThuoc", connection))
                {
                    command.Parameters.AddWithValue("@tenThuoc", item.tenThuoc);
                    command.Parameters.AddWithValue("@gia", item.gia);
                    // command.Parameters.AddWithValue("@ngaySanXuat", item.ngaySanXuat);
                    // command.Parameters.AddWithValue("@hanSuDung", item.hanSuDung);
                    command.Parameters.AddWithValue("@maCongTy", item.maCongTy);
                    command.Parameters.AddWithValue("@maThuoc", item.maThuoc);
                    // Thêm tham số cho hình ảnh
                    if (item.hinhAnhData != null)
                        command.Parameters.AddWithValue("@hinhAnhData", item.hinhAnhData);
                    else
                        command.Parameters.AddWithValue("@hinhAnhData", DBNull.Value);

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
                using (MySqlCommand command = new MySqlCommand("DELETE FROM Thuoc WHERE maThuoc = @maThuoc", connection))
                {
                    command.Parameters.AddWithValue("@maThuoc", id);
                    rowAffected = command.ExecuteNonQuery();
                }
            }
            return rowAffected;
        }
    }
}
