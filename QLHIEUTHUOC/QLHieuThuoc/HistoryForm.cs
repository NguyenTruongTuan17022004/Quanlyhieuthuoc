using System;
using System.Data;
using System.Windows.Forms;

namespace QLHieuThuoc
{
    public partial class HistoryForm : Form
    {
        public HistoryForm()
        {
            InitializeComponent();
        }

        private void HistoryForm_Load(object sender, EventArgs e)
        {
            LoadInvoices();
        }

        private void LoadInvoices()
        {
            try
            {
                // Select invoices ordered by latest first
                string query = "SELECT Id, Date, TotalAmount FROM Invoices ORDER BY Date DESC";
                DataTable dt = DatabaseHelper.ExecuteQuery(query);
                dgvInvoices.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải hóa đơn: " + ex.Message);
            }
        }

        private void dgvInvoices_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                try
                {
                    int invoiceId = Convert.ToInt32(dgvInvoices.Rows[e.RowIndex].Cells["Id"].Value);
                    LoadInvoiceDetails(invoiceId);
                }
                catch { }
            }
        }

        private void LoadInvoiceDetails(int invoiceId)
        {
            try
            {
                // Join with Medicines to show Name instead of ID
                string query = @"
                    SELECT m.Name AS Medicine, d.Quantity, d.Price, (d.Quantity * d.Price) AS Total 
                    FROM InvoiceDetails d
                    JOIN Medicines m ON d.MedicineId = m.Id
                    WHERE d.InvoiceId = " + invoiceId;
                
                DataTable dt = DatabaseHelper.ExecuteQuery(query);
                dgvDetails.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải chi tiết: " + ex.Message);
            }
        }
    }
}
