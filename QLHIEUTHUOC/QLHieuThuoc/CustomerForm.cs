using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QLHieuThuoc
{
    public partial class CustomerForm : Form
    {
        private int _selectedId = -1;

        public CustomerForm()
        {
            InitializeComponent();
        }

        private void CustomerForm_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                string query = "SELECT * FROM Customers";
                DataTable dt = DatabaseHelper.ExecuteQuery(query);
                dgvCustomers.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadData();
            ClearInput();
        }

        private void ClearInput()
        {
            txtName.Text = "";
            txtPhone.Text = "";
            _selectedId = -1;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtName.Text))
            {
                MessageBox.Show("Vui lòng nhập tên khách hàng!");
                return;
            }

            try
            {
                string query = "INSERT INTO Customers (Name, Phone, Points) VALUES (@n, @p, 0)";
                SqlParameter[] p = {
                    new SqlParameter("@n", txtName.Text),
                    new SqlParameter("@p", txtPhone.Text)
                };

                DatabaseHelper.ExecuteNonQuery(query, p);
                MessageBox.Show("Thêm thành công!");
                LoadData();
                ClearInput();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm: " + ex.Message);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (_selectedId == -1)
            {
                MessageBox.Show("Vui lòng chọn để sửa!");
                return;
            }

            try
            {
                string query = "UPDATE Customers SET Name = @n, Phone = @p WHERE Id = @id";
                SqlParameter[] p = {
                    new SqlParameter("@n", txtName.Text),
                    new SqlParameter("@p", txtPhone.Text),
                    new SqlParameter("@id", _selectedId)
                };

                DatabaseHelper.ExecuteNonQuery(query, p);
                MessageBox.Show("Cập nhật thành công!");
                LoadData();
                ClearInput();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi sửa: " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedId == -1)
            {
                MessageBox.Show("Vui lòng chọn để xóa!");
                return;
            }

            if (MessageBox.Show("Bạn có chắc chắn muốn xóa?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    string query = "DELETE FROM Customers WHERE Id = @id";
                    SqlParameter[] p = { new SqlParameter("@id", _selectedId) };
                    DatabaseHelper.ExecuteNonQuery(query, p);
                    MessageBox.Show("Xóa thành công!");
                    LoadData();
                    ClearInput();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi xóa: " + ex.Message);
                }
            }
        }

        private void dgvCustomers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                try
                {
                    DataGridViewRow row = dgvCustomers.Rows[e.RowIndex];
                    _selectedId = Convert.ToInt32(row.Cells["Id"].Value);
                    txtName.Text = row.Cells["Name"].Value.ToString();
                    txtPhone.Text = row.Cells["Phone"].Value.ToString();
                }
                catch { }
            }
        }
    }
}
