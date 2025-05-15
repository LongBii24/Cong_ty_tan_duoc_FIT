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
                        thongTinKhoHang.maThuoc = reader.IsDBNull(1) ? 0 : reader.GetInt32(1);

                        // Kiểm tra giá trị DateTime
                        thongTinKhoHang.ngaySanXuat = reader.IsDBNull(2) ? DateTime.MinValue : reader.GetDateTime(2);
                        thongTinKhoHang.hanSuDung = reader.IsDBNull(3) ? DateTime.MinValue : reader.GetDateTime(3);
                        thongTinKhoHang.ngayNhapKho = reader.IsDBNull(4) ? DateTime.MinValue : reader.GetDateTime(4);
                        thongTinKhoHang.ngayXuatKho = reader.IsDBNull(5) ? DateTime.MinValue : reader.GetDateTime(5);
                        thongTinKhoHang.soLuong = reader.IsDBNull(6) ? 0 : reader.GetInt32(6); // Hoặc một giá trị mặc định khác
                        thongTinKhoHang.maNhanVien = reader.IsDBNull(7) ? 0 : reader.GetInt32(7);
                        thongTinKhoHang.maBacSi = reader.IsDBNull(8) ? 0 : reader.GetInt32(8);
                        thongTinKhoHang.soLuongTong = reader.IsDBNull(9) ? 0 : reader.GetInt32(9);

                        list.Add(thongTinKhoHang);
                    }
                }
            }
            return list;
        }

        public static bool CheckIfThuocExists(int maThuoc)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                using (MySqlCommand command = new MySqlCommand("SELECT COUNT(*) FROM thuoc WHERE maThuoc = @maThuoc", connection))
                {
                    command.Parameters.AddWithValue("@maThuoc", maThuoc);
                    int count = Convert.ToInt32(command.ExecuteScalar());
                    return count > 0;
                }
            }
        }
        public static KhoHang Find(int id)
        {
            var item = new KhoHang();

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                using (MySqlCommand command = new MySqlCommand("SELECT * FROM khohang WHERE maLoThuoc = @maLoThuoc;", connection))
                {
                    command.Parameters.AddWithValue("@maLoThuoc", id);
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            item.maLoThuoc = reader.GetInt32(0);
                            item.maThuoc = reader.IsDBNull(1) ? 0 : reader.GetInt32(1);
                            item.ngaySanXuat = reader.IsDBNull(2) ? DateTime.MinValue : reader.GetDateTime(2);
                            item.hanSuDung = reader.IsDBNull(3) ? DateTime.MinValue : reader.GetDateTime(3);
                            item.ngayNhapKho = reader.IsDBNull(4) ? DateTime.MinValue : reader.GetDateTime(4);
                            item.ngayXuatKho = reader.IsDBNull(5) ? DateTime.MinValue : reader.GetDateTime(5);
                            item.soLuong = reader.IsDBNull(6) ? 0 : reader.GetInt32(6);
                            item.maNhanVien = reader.IsDBNull(7) ? 0 : reader.GetInt32(7);
                            item.maBacSi = reader.IsDBNull(8) ? 0 : reader.GetInt32(8);
                            item.soLuongTong = reader.IsDBNull(9) ? 0 : reader.GetInt32(9);


                        }
                    }
                }
            }
            return item;
        }

        public static int Create(KhoHang item)
        {
            if (!CheckIfThuocExists(item.maThuoc))
            {
                throw new InvalidOperationException("Mã thuốc không tồn tại trong bảng thuoc.");
            }

            int rowAffected = 0;

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();

                var sql = new StringBuilder("INSERT INTO khohang (IDThuoc, ngaySanXuat, hanSuDung, soLuong, soLuongTong");

                // Thêm các trường nếu có giá trị hợp lệ
                if (item.maNhanVien > 0)
                {
                    sql.Append(", maNhanVien");
                }

                if (item.maBacSi > 0)
                {
                    sql.Append(", maBacSi");
                }

                if (item.ngayNhapKho != new DateTime(1753, 1, 1) && item.ngayNhapKho != new DateTime(1, 1, 1))
                {
                    sql.Append(", ngayNhapKho");
                }

                if (item.ngayXuatKho != new DateTime(1753, 1, 1) && item.ngayXuatKho != new DateTime(1, 1, 1))
                {
                    sql.Append(", ngayXuatKho");
                }

                sql.Append(") VALUES (@IDThuoc, @ngaySanXuat, @hanSuDung, @soLuong, @soLuongTong");

                // Khai báo command bên trong using
                using (MySqlCommand command = new MySqlCommand(sql.ToString(), connection))
                {
                    command.Parameters.AddWithValue("@IDThuoc", item.maThuoc);
                    command.Parameters.AddWithValue("@ngaySanXuat", item.ngaySanXuat);
                    command.Parameters.AddWithValue("@hanSuDung", item.hanSuDung);
                    command.Parameters.AddWithValue("@soLuong", item.soLuong);
                    command.Parameters.AddWithValue("@soLuongTong", item.soLuongTong);

                    // Thêm các tham số cho nhân viên và bác sĩ nếu có
                    if (item.maNhanVien > 0)
                    {
                        sql.Append(", @maNhanVien");
                        command.Parameters.AddWithValue("@maNhanVien", item.maNhanVien);
                    }

                    if (item.maBacSi > 0)
                    {
                        sql.Append(", @maBacSi");
                        command.Parameters.AddWithValue("@maBacSi", item.maBacSi);
                    }

                    // Thêm tham số cho ngày nhập và ngày xuất nếu có giá trị hợp lệ
                    if (item.ngayNhapKho != new DateTime(1753, 1, 1) && item.ngayNhapKho != new DateTime(1, 1, 1))
                    {
                        sql.Append(", @ngayNhapKho");
                        command.Parameters.AddWithValue("@ngayNhapKho", item.ngayNhapKho);
                    }

                    if (item.ngayXuatKho != new DateTime(1753, 1, 1) && item.ngayXuatKho != new DateTime(1, 1, 1))
                    {
                        sql.Append(", @ngayXuatKho");
                        command.Parameters.AddWithValue("@ngayXuatKho", item.ngayXuatKho);
                    }

                    sql.Append(")");  // Đóng câu lệnh VALUES

                    // Gán lại câu lệnh SQL cho command
                    command.CommandText = sql.ToString();

                    // In ra câu lệnh SQL và các tham số để kiểm tra
                    Console.WriteLine(command.CommandText);
                    foreach (MySqlParameter param in command.Parameters)
                    {
                        Console.WriteLine($"{param.ParameterName}: {param.Value}");
                    }

                    rowAffected = command.ExecuteNonQuery();
                }
            }
            return rowAffected;
        }

        public static bool CheckIfNhanVienExists(int maNhanVien)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                using (MySqlCommand command = new MySqlCommand("SELECT COUNT(*) FROM nhanvien WHERE maNhanVien = @maNhanVien", connection))
                {
                    command.Parameters.AddWithValue("@maNhanVien", maNhanVien);
                    int count = Convert.ToInt32(command.ExecuteScalar());
                    return count > 0;
                }
            }
        }

        public static int Update(KhoHang item)
        {
            if (!CheckIfThuocExists(item.maThuoc))
            {
                throw new InvalidOperationException("Mã thuốc không tồn tại trong bảng thuoc.");
            }
            int rowAffected = 0;
            //string hashedPassword = HashPassword(item.matKhau);
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                using (MySqlCommand command = new MySqlCommand("UPDATE khohang SET IDThuoc = @IDThuoc, ngaySanXuat = @ngaySanXuat, hanSuDung = @hanSuDung, ngayNhapKho = @ngayNhapKho, ngayXuatKho = @ngayXuatKho, soLuong = @soLuong,soLuongTong = @soLuongTong, maNhanVien = @maNhanVien, maBacSi = @maBacSi WHERE maLoThuoc = @maLoThuoc", connection))
                {
                    command.Parameters.AddWithValue("@IDThuoc", item.maThuoc); // Thêm IDThuoc
                    command.Parameters.AddWithValue("@ngaySanXuat", item.ngaySanXuat);
                    command.Parameters.AddWithValue("@hanSuDung", item.hanSuDung);
                    command.Parameters.AddWithValue("@ngayNhapKho", item.ngayNhapKho);
                    command.Parameters.AddWithValue("@ngayXuatKho", item.ngayXuatKho);
                    command.Parameters.AddWithValue("@soLuong", item.soLuong);
                    command.Parameters.AddWithValue("@soLuongTong", item.soLuongTong);
                    command.Parameters.AddWithValue("@maNhanVien", item.maNhanVien);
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
                using (MySqlCommand command = new MySqlCommand("DELETE FROM khohang WHERE maLoThuoc = @maLoThuoc", connection))
                {
                    command.Parameters.AddWithValue("@maLoThuoc", id);
                    rowAffected = command.ExecuteNonQuery();
                }
            }
            return rowAffected;
        }


    }
}
