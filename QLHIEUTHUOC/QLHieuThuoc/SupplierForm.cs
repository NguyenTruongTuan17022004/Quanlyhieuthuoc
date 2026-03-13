using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QLHieuThuoc
{
    public partial class SupplierForm : Form
    {
        private int _selectedId = -1;

        public SupplierForm()
        {
            InitializeComponent();
        }

        private void SupplierForm_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                string query = "SELECT * FROM Suppliers";
                DataTable dt = DatabaseHelper.ExecuteQuery(query);
                dgvSuppliers.DataSource = dt;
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
            txtAddress.Text = "";
            _selectedId = -1;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtName.Text))
            {
                MessageBox.Show("Vui lòng nhập tên nhà cung cấp!");
                return;
            }

            try
            {
                string query = "INSERT INTO Suppliers (Name, Phone, Address) VALUES (@n, @p, @a)";
                SqlParameter[] p = {
                    new SqlParameter("@n", txtName.Text),
                    new SqlParameter("@p", txtPhone.Text),
                    new SqlParameter("@a", txtAddress.Text)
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
                string query = "UPDATE Suppliers SET Name = @n, Phone = @p, Address = @a WHERE Id = @id";
                SqlParameter[] p = {
                    new SqlParameter("@n", txtName.Text),
                    new SqlParameter("@p", txtPhone.Text),
                    new SqlParameter("@a", txtAddress.Text),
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
                    string query = "DELETE FROM Suppliers WHERE Id = @id";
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

        private void dgvSuppliers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                try
                {
                    DataGridViewRow row = dgvSuppliers.Rows[e.RowIndex];
                    _selectedId = Convert.ToInt32(row.Cells["Id"].Value);
                    txtName.Text = row.Cells["Name"].Value.ToString();
                    txtPhone.Text = row.Cells["Phone"].Value.ToString();
                    txtAddress.Text = row.Cells["Address"].Value.ToString();
                }
                catch { }
            }
        }
    }
}
