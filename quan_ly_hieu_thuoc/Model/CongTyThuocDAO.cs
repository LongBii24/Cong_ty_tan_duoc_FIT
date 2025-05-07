using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using quanLyHieuThuoc.Model;

namespace quan_ly_hieu_thuoc.Model
{
    internal class CongTyThuocDAO : DAO
    {
        public static List<CongTyThuoc> List()
        {
            List<CongTyThuoc> list = new List<CongTyThuoc>();
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                using (MySqlCommand command = new MySqlCommand("SELECT * FROM CongTyThuoc", connection))
                using (MySqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        CongTyThuoc congTyThuoc = new CongTyThuoc();
                        congTyThuoc.maCongTy = reader.GetInt32(0);
                        congTyThuoc.tenCongTy = reader.GetString(1);
                        congTyThuoc.xuatSu = reader.GetString(2);
                        list.Add(congTyThuoc);
                    }
                }
            }
            return list;
        }

        public static List<CongTyThuoc> SearchByName(string keyword)
        {
            List<CongTyThuoc> resultList = new List<CongTyThuoc>();
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT * FROM CongTyThuoc WHERE tenCongTy LIKE @keyword";
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@keyword", "%" + keyword + "%");
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            CongTyThuoc congTyThuoc = new CongTyThuoc();
                            congTyThuoc.maCongTy = reader.GetInt32(0);
                            congTyThuoc.tenCongTy = reader.GetString(1);
                            congTyThuoc.xuatSu = reader.GetString(2);
                            resultList.Add(congTyThuoc);
                        }
                    }
                }
            }
            return resultList;
        }

        public static CongTyThuoc Find(int id)
        {
            var item = new CongTyThuoc();

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                using (MySqlCommand command = new MySqlCommand("SELECT * FROM CongTyThuoc WHERE maCongTy = @maCongTy;", connection))
                {
                    command.Parameters.AddWithValue("@maCongTy", id);
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            item.maCongTy = reader.GetInt32(0);
                            item.tenCongTy = reader.GetString(1);
                            item.xuatSu = reader.GetString(2);
                        }
                    }
                }
            }
            return item;
        }

        public static int Create(CongTyThuoc item)
        {
            int rowAffected = 0;
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                using (MySqlCommand command = new MySqlCommand("INSERT INTO CongTyThuoc (tenCongTy, xuatSu) VALUES (@tenCongTy, @xuatSu)", connection))
                {
                    command.Parameters.AddWithValue("@tenCongTy", item.tenCongTy);
                    command.Parameters.AddWithValue("@xuatSu", item.xuatSu);
                    rowAffected = command.ExecuteNonQuery();
                }
            }
            return rowAffected;
        }

        public static int Update(CongTyThuoc item)
        {
            int rowAffected = 0;
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                using (MySqlCommand command = new MySqlCommand("UPDATE CongTyThuoc SET tenCongTy = @tenCongTy, xuatSu = @xuatSu WHERE maCongTy = @maCongTy", connection))
                {
                    command.Parameters.AddWithValue("@tenCongTy", item.tenCongTy);
                    command.Parameters.AddWithValue("@xuatSu", item.xuatSu);
                    command.Parameters.AddWithValue("@maCongTy", item.maCongTy);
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
                using (MySqlCommand command = new MySqlCommand("DELETE FROM CongTyThuoc WHERE maCongTy = @maCongTy", connection))
                {
                    command.Parameters.AddWithValue("@maCongTy", id);
                    rowAffected = command.ExecuteNonQuery();
                }
            }
            return rowAffected;
        }
    }
}