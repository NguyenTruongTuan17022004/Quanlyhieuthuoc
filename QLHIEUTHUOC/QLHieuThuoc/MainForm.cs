using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace QLHieuThuoc
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            LoadDashboardStats();
        }

        private void LoadDashboardStats()
        {
            try
            {
                // Count Medicines
                object count = DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM Medicines");
                lblDashboardCount.Text = count.ToString();

                // Sum Revenue Today
                object rev = DatabaseHelper.ExecuteScalar("SELECT SUM(TotalAmount) FROM Invoices WHERE CAST(Date AS DATE) = CAST(GETDATE() AS DATE)");
                if (rev != DBNull.Value && rev != null)
                {
                   decimal amount = Convert.ToDecimal(rev);
                   lblDashboardRevenue.Text = amount.ToString("#,##0") + " VNĐ";
                }
                else
                {
                    lblDashboardRevenue.Text = "0 VNĐ";
                }
            }
            catch (Exception ex)
            {
                // Silent fail or log
                Console.WriteLine(ex.Message);
            }
        }

        // --- Navigation Events ---

        private void btnMedicine_Click(object sender, EventArgs e)
        {
            MedicineForm frm = new MedicineForm();
            frm.ShowDialog();
            LoadDashboardStats(); // Refresh stats after closing form
        }

        private void btnCustomer_Click(object sender, EventArgs e)
        {
             CustomerForm frm = new CustomerForm();
             frm.ShowDialog();
        }

        private void btnSupplier_Click(object sender, EventArgs e)
        {
            SupplierForm frm = new SupplierForm();
            frm.ShowDialog();
        }

        private void btnSell_Click(object sender, EventArgs e)
        {
            SellForm frm = new SellForm();
            frm.ShowDialog();
            LoadDashboardStats(); // Refresh stats after closing form
        }

        private void btnHistory_Click(object sender, EventArgs e)
        {
            HistoryForm frm = new HistoryForm();
            frm.ShowDialog();
        }

        private void btnLogOut_Click(object sender, EventArgs e)
        {
            this.Close();
            Application.Restart();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
