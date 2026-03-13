using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QLHieuThuoc
{
    public partial class LoginForm : Form
    {
        public bool IsLoggedIn { get; private set; } = false;
        public string Role { get; private set; } = "";
        public string FullName { get; private set; } = "";
        public int UserId { get; private set; } = 0;

        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng nhập tên đăng nhập và mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Simple query to check user. In production, use Hash for password!
                string query = "SELECT Id, FullName, Role FROM Users WHERE Username = @u AND Password = @p";
                SqlParameter[] p = {
                    new SqlParameter("@u", username),
                    new SqlParameter("@p", password)
                };

                DataTable dt = DatabaseHelper.ExecuteQuery(query, p);

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    UserId = Convert.ToInt32(row["Id"]);
                    FullName = row["FullName"].ToString();
                    Role = row["Role"].ToString();
                    IsLoggedIn = true;
                    
                    MessageBox.Show("Đăng nhập thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK; // Important for Program.cs logic
                    this.Close();
                }
                else
                {
                     MessageBox.Show("Tên đăng nhập hoặc mật khẩu không đúng!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối cơ sở dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
