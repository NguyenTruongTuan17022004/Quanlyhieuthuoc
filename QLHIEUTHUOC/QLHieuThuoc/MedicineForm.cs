using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QLHieuThuoc
{
    public partial class MedicineForm : Form
    {
        private int _selectedId = -1;

        public MedicineForm()
        {
            InitializeComponent();
        }

        private void MedicineForm_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData(string searchTerm = "")
        {
            try
            {
                string query = "SELECT Id, Name, Price, StockQuantity, ExpiryDate FROM Medicines";
                if (!string.IsNullOrEmpty(searchTerm))
                {
                    query += " WHERE Name LIKE @search";
                }
                
                SqlParameter[] p = null;
                if (!string.IsNullOrEmpty(searchTerm))
                {
                    p = new SqlParameter[] { new SqlParameter("@search", "%" + searchTerm + "%") };
                }

                DataTable dt = DatabaseHelper.ExecuteQuery(query, p);
                dgvMedicines.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message);
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadData(txtSearch.Text.Trim());
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadData();
            ClearInput();
        }

        private void ClearInput()
        {
            txtName.Text = "";
            txtPrice.Text = "";
            txtStock.Text = "";
            dtpExpiry.Value = DateTime.Now;
            _selectedId = -1;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtName.Text) || string.IsNullOrEmpty(txtPrice.Text))
            {
                MessageBox.Show("Vui lòng nhập đủ thông tin!");
                return;
            }

            try
            {
                string query = "INSERT INTO Medicines (Name, Price, StockQuantity, ExpiryDate) VALUES (@n, @p, @s, @e)";
                SqlParameter[] p = {
                    new SqlParameter("@n", txtName.Text),
                    new SqlParameter("@p", Convert.ToDecimal(txtPrice.Text)),
                    new SqlParameter("@s", Convert.ToInt32(txtStock.Text)),
                    new SqlParameter("@e", dtpExpiry.Value)
                };

                DatabaseHelper.ExecuteNonQuery(query, p);
                MessageBox.Show("Thêm thuốc thành công!");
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
                MessageBox.Show("Vui lòng chọn thuốc để sửa!");
                return;
            }

            try
            {
                string query = "UPDATE Medicines SET Name = @n, Price = @p, StockQuantity = @s, ExpiryDate = @e WHERE Id = @id";
                SqlParameter[] p = {
                    new SqlParameter("@n", txtName.Text),
                    new SqlParameter("@p", Convert.ToDecimal(txtPrice.Text)),
                    new SqlParameter("@s", Convert.ToInt32(txtStock.Text)),
                    new SqlParameter("@e", dtpExpiry.Value),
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
                MessageBox.Show("Vui lòng chọn thuốc để xóa!");
                return;
            }

            if (MessageBox.Show("Bạn có chắc chắn muốn xóa thuốc này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    string query = "DELETE FROM Medicines WHERE Id = @id";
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

        private void dgvMedicines_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                try {
                DataGridViewRow row = dgvMedicines.Rows[e.RowIndex];
                _selectedId = Convert.ToInt32(row.Cells["Id"].Value);
                txtName.Text = row.Cells["Name"].Value.ToString();
                txtPrice.Text = row.Cells["Price"].Value.ToString();
                txtStock.Text = row.Cells["StockQuantity"].Value.ToString();
                if (row.Cells["ExpiryDate"].Value != DBNull.Value)
                    dtpExpiry.Value = Convert.ToDateTime(row.Cells["ExpiryDate"].Value);
                }
                catch {}
            }
        }
    }
}
