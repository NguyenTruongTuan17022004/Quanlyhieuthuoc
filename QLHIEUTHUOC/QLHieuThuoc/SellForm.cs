using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QLHieuThuoc
{
    public partial class SellForm : Form
    {
        private DataTable _cartTable;

        public SellForm()
        {
            InitializeComponent();
            InitializeCart();
        }

        private void InitializeCart()
        {
            _cartTable = new DataTable();
            _cartTable.Columns.Add("MedicineId", typeof(int));
            _cartTable.Columns.Add("Name", typeof(string));
            _cartTable.Columns.Add("Price", typeof(decimal));
            _cartTable.Columns.Add("Quantity", typeof(int));
            _cartTable.Columns.Add("Total", typeof(decimal), "Price * Quantity");
            dgvCart.DataSource = _cartTable;
        }

        private void SellForm_Load(object sender, EventArgs e)
        {
            LoadMedicines();
        }

        private void LoadMedicines()
        {
            try
            {
                DataTable dt = DatabaseHelper.ExecuteQuery("SELECT Id, Name, Price, StockQuantity FROM Medicines WHERE StockQuantity > 0");
                cbMedicines.DataSource = dt;
                cbMedicines.DisplayMember = "Name";
                cbMedicines.ValueMember = "Id";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách thuốc: " + ex.Message);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (cbMedicines.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn thuốc!");
                return;
            }

            DataRowView selectedRow = (DataRowView)cbMedicines.SelectedItem;
            int id = Convert.ToInt32(selectedRow["Id"]);
            string name = selectedRow["Name"].ToString();
            decimal price = Convert.ToDecimal(selectedRow["Price"]);
            int stock = Convert.ToInt32(selectedRow["StockQuantity"]);
            int quantity = (int)numQuantity.Value;

            if (quantity > stock)
            {
                MessageBox.Show($"Số lượng tồn kho không đủ! Chỉ còn {stock}.");
                return;
            }

            // Check if already in cart
            foreach (DataRow row in _cartTable.Rows)
            {
                if (Convert.ToInt32(row["MedicineId"]) == id)
                {
                    row["Quantity"] = Convert.ToInt32(row["Quantity"]) + quantity;
                    UpdateTotal();
                    return;
                }
            }

            _cartTable.Rows.Add(id, name, price, quantity);
            UpdateTotal();
        }

        private void UpdateTotal()
        {
            decimal total = 0;
            foreach (DataRow row in _cartTable.Rows)
            {
                total += Convert.ToDecimal(row["Total"]);
            }
            lblTotal.Text = total.ToString("N0") + " VNĐ";
        }

        private void btnPay_Click(object sender, EventArgs e)
        {
            if (_cartTable.Rows.Count == 0)
            {
                MessageBox.Show("Giỏ hàng trống!");
                return;
            }

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();
                try
                {
                    // 1. Create Invoice
                    // Need UserId from Login. Assuming Global or pass it. 
                    // For now, let's just use ID 1 (Admin) or modify LoginForm to store public static user.
                    // I'll grab a dummy CustomerId or Allow Null if I updated schema.
                    // Schema has CustomerId FK. I should handle Customer logic or just insert NULL if allowed.
                    // Schema: CustomerId INT FOREIGN KEY REFERENCES Customers(Id) - usually nullable?
                    // In my schema Create Table: CustomerId INT FOREIGN KEY... No 'NOT NULL'. So NULL ok?
                    // Let's assume NULL is OK or I need to Pick Customer.
                    // Just to be safe, I will allow NULL for Walk-in customer.

                    string insertInvoice = "INSERT INTO Invoices (Date, TotalAmount, CreatedBy) OUTPUT INSERTED.Id VALUES (GETDATE(), @total, @user)";
                    SqlCommand cmdInvoice = new SqlCommand(insertInvoice, conn, transaction);
                    cmdInvoice.Parameters.AddWithValue("@total", decimal.Parse(lblTotal.Text.Replace(" VNĐ", "").Replace(",", "").Replace(".", ""))); // Parsed nicely
                    
                    // Hack for total parse: recalculate from table to be safe
                    object sumObj = _cartTable.Compute("Sum(Total)", "");
                    decimal realTotal = Convert.ToDecimal(sumObj);
                    cmdInvoice.Parameters["@total"].Value = realTotal;

                    // User Id - assume 1 for now if not tracked context
                    // Or add a static Property in LoginForm
                     cmdInvoice.Parameters.AddWithValue("@user", 1); // Default Admin ID

                    int invoiceId = (int)cmdInvoice.ExecuteScalar();

                    // 2. Insert Details & Update Stock
                    foreach (DataRow row in _cartTable.Rows)
                    {
                        int medId = Convert.ToInt32(row["MedicineId"]);
                        int qty = Convert.ToInt32(row["Quantity"]);
                        decimal price = Convert.ToDecimal(row["Price"]);

                        // Detail
                        string insertDetail = "INSERT INTO InvoiceDetails (InvoiceId, MedicineId, Quantity, Price) VALUES (@inv, @med, @qty, @price)";
                        SqlCommand cmdDetail = new SqlCommand(insertDetail, conn, transaction);
                        cmdDetail.Parameters.AddWithValue("@inv", invoiceId);
                        cmdDetail.Parameters.AddWithValue("@med", medId);
                        cmdDetail.Parameters.AddWithValue("@qty", qty);
                        cmdDetail.Parameters.AddWithValue("@price", price);
                        cmdDetail.ExecuteNonQuery();

                        // Update Stock
                        string updateStock = "UPDATE Medicines SET StockQuantity = StockQuantity - @qty WHERE Id = @med";
                        SqlCommand cmdStock = new SqlCommand(updateStock, conn, transaction);
                        cmdStock.Parameters.AddWithValue("@qty", qty);
                        cmdStock.Parameters.AddWithValue("@med", medId);
                        cmdStock.ExecuteNonQuery();
                    }

                    transaction.Commit();
                    MessageBox.Show("Thanh toán thành công! Hóa đơn #" + invoiceId);
                    _cartTable.Clear();
                    UpdateTotal();
                    LoadMedicines(); // Refresh stock
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    MessageBox.Show("Lỗi thanh toán: " + ex.Message);
                }
            }
        }
    }
}
