using MySql.Data.MySqlClient;
using quanLyHieuThuoc.Views;
using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace quan_ly_hieu_thuoc
{
    public partial class FormLogin : Form
    {
        private string connectionString = "Server=localhost;Database=congtythuoc;User ID=root;Password=;"; // Thay chuỗi kết nối của bạn

        public FormLogin()
        {
            InitializeComponent();
        }

        private void FormLogin_Load(object sender, EventArgs e)
        {
            CreateAdminAccountIfNotExists();
        }

        private void CreateAdminAccountIfNotExists()
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT COUNT(*) FROM quanly WHERE taiKhoan = @taiKhoan";
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@taiKhoan", "ThanhDang");
                    int count = (int)(long)command.ExecuteScalar();

                    if (count == 0)
                    {
                        string hashedPassword = HashPassword("ThanhDang"); // Mã hóa mật khẩu để sử dụng
                        string insertQuery = "INSERT INTO quanly (taiKhoan, matKhau) VALUES (@taiKhoan, @matKhau)";
                        using (MySqlCommand insertCommand = new MySqlCommand(insertQuery, connection))
                        {
                            insertCommand.Parameters.AddWithValue("@taiKhoan", "ThanhDang");
                            insertCommand.Parameters.AddWithValue("@matKhau", hashedPassword);
                            insertCommand.ExecuteNonQuery();
                        }
                    }
                }
            }
        }
        //Mã hóa mật khẩu để đảm bảo bảo mật
        private string HashPassword(string password)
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

        private void Login()
        {
            string username = userText.Text;
            string password = passText.Text;

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                // Truy vấn để lấy mật khẩu và vai trò
                string query = "SELECT taiKhoan, matKhau, role FROM quanly WHERE taiKhoan = @taiKhoan " +
                               "UNION SELECT taiKhoan, matKhau, role FROM bacsi WHERE taiKhoan = @taiKhoan " +
                               "UNION SELECT taiKhoan, matKhau, role FROM nhanvien WHERE taiKhoan = @taiKhoan";
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@taiKhoan", username);
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string storedHashedPassword = reader["matKhau"] as string;
                            int role = reader.GetInt32(reader.GetOrdinal("role"));
                            string taiKhoan = reader.GetString(reader.GetOrdinal("taiKhoan"));

                            if (storedHashedPassword != null && storedHashedPassword == HashPassword(password))
                            {
                                FormMain formMain = new FormMain(role, taiKhoan); // Chuyển vai trò vào FormMain

                                formMain.StartPosition = FormStartPosition.CenterScreen;
                                formMain.Show();
                                this.Hide();
                            }
                            else
                            {
                                MessageBox.Show("Sai tên tài khoản hoặc mật khẩu!");
                            }
                        }
                        else
                        {
                            MessageBox.Show("Sai tên tài khoản hoặc mật khẩu!");
                        }
                    }
                }
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            Login();
        }

        private void passText_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                Login();
            }
        }

        private void userText_Enter(object sender, EventArgs e)
        {
            if (userText.Text == "User")
            {
                userText.Text = "";
                userText.ForeColor = Color.Black;
            }
        }

        private void userText_Leave(object sender, EventArgs e)
        {
            if (userText.Text == "")
            {
                userText.Text = "User";
                userText.ForeColor = Color.Silver;
            }
        }

        private void passText_Enter(object sender, EventArgs e)
        {
            if (passText.Text == "Password")
            {
                passText.Text = "";
                passText.ForeColor = Color.Black;
            }
        }

        private void passText_Leave(object sender, EventArgs e)
        {
            if (passText.Text == "")
            {
                passText.Text = "Password";
                passText.ForeColor = Color.Silver;
            }
        }

        private void passText_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnHelp_Click(object sender, EventArgs e)
        {
            MessageBox.Show("1. Nếu bạn quên mật khẩu hoặc tên tài khoản, hãy liên hệ với quản lý gần nhất để lấy lại!" +
                            "                                                                                         " +
                            "2. Nếu bạn chưa có tài khoản, hãy liên hệ với quản lý gần nhất để thiết lập tài khoản mới!");
        }
    }
}