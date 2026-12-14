using SmartTukTukSystem.Database;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SmartTukTukSystem.Forms
{
    public partial class BillingForm : Form
    {
        public BillingForm()
        {
            InitializeComponent();
        }

        private void BillingForm_Load(object sender, EventArgs e)
        {
            LoadCustomersIntoComboBox();
            LoadInvoices();
        }

        private void LoadCustomersIntoComboBox()
        {
            try
            {
                DBConnection db = new DBConnection();
                using (SqlConnection con = db.GetConnection())
                {
                    con.Open();
                    string query = "SELECT CustomerID, CustomerName FROM Customers";
                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    cmbCustomer.DataSource = dt;
                    cmbCustomer.DisplayMember = "CustomerName";
                    cmbCustomer.ValueMember = "CustomerID";
                }
            }
            catch (Exception)
            {
                MessageBox.Show("An error occurred. Please try again or contact support.");
            }
        }

        private void LoadInvoices()
        {
            try
            {
                DBConnection db = new DBConnection();
                using (SqlConnection con = db.GetConnection())
                {
                    con.Open();
                    string query = "SELECT * FROM Invoices";
                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvInvoices.DataSource = dt;
                }
            }
            catch (Exception)
            {
                MessageBox.Show("An error occurred. Please try again or contact support.");
            }
        }

        // Auto-calculate Total Amount when Service Charge changes
        private void txtServiceCharge_TextChanged(object sender, EventArgs e)
        {
            CalculateTotal();
        }

        // Auto-calculate Total Amount when Parts Charge changes
        private void txtPartsCharge_TextChanged(object sender, EventArgs e)
        {
            CalculateTotal();
        }

        private void CalculateTotal()
        {
            decimal serviceCharge = 0;
            decimal partsCharge = 0;

            decimal.TryParse(txtServiceCharge.Text, out serviceCharge);
            decimal.TryParse(txtPartsCharge.Text, out partsCharge);

            txtTotalAmount.Text = (serviceCharge + partsCharge).ToString();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                decimal serviceCharge, partsCharge, totalAmount;

                if (!decimal.TryParse(txtServiceCharge.Text, out serviceCharge))
                {
                    MessageBox.Show("Service Charge must be a valid number.");
                    return;
                }

                if (!decimal.TryParse(txtPartsCharge.Text, out partsCharge))
                {
                    MessageBox.Show("Parts Charge must be a valid number.");
                    return;
                }

                decimal.TryParse(txtTotalAmount.Text, out totalAmount);

                DBConnection db = new DBConnection();
                using (SqlConnection con = db.GetConnection())
                {
                    con.Open();
                    string query = "INSERT INTO Invoices (CustomerID, ServiceCharge, PartsCharge, TotalAmount, InvoiceDate) " +
                                   "VALUES (@customerId, @serviceCharge, @partsCharge, @totalAmount, @invoiceDate)";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@customerId", cmbCustomer.SelectedValue);
                    cmd.Parameters.AddWithValue("@serviceCharge", serviceCharge);
                    cmd.Parameters.AddWithValue("@partsCharge", partsCharge);
                    cmd.Parameters.AddWithValue("@totalAmount", totalAmount);
                    cmd.Parameters.AddWithValue("@invoiceDate", dtpInvoiceDate.Value.Date);
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Invoice added successfully!");
                    LoadInvoices();
                    ClearFields();
                }
            }
            catch (Exception)
            {
                MessageBox.Show("An error occurred. Please try again or contact support.");
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtInvoiceID.Text))
                {
                    MessageBox.Show("Please select an invoice from the list first.");
                    return;
                }

                decimal serviceCharge, partsCharge, totalAmount;

                if (!decimal.TryParse(txtServiceCharge.Text, out serviceCharge))
                {
                    MessageBox.Show("Service Charge must be a valid number.");
                    return;
                }

                if (!decimal.TryParse(txtPartsCharge.Text, out partsCharge))
                {
                    MessageBox.Show("Parts Charge must be a valid number.");
                    return;
                }

                decimal.TryParse(txtTotalAmount.Text, out totalAmount);

                DBConnection db = new DBConnection();
                using (SqlConnection con = db.GetConnection())
                {
                    con.Open();
                    string query = "UPDATE Invoices SET CustomerID=@customerId, ServiceCharge=@serviceCharge, " +
                                   "PartsCharge=@partsCharge, TotalAmount=@totalAmount, InvoiceDate=@invoiceDate WHERE InvoiceID=@id";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@customerId", cmbCustomer.SelectedValue);
                    cmd.Parameters.AddWithValue("@serviceCharge", serviceCharge);
                    cmd.Parameters.AddWithValue("@partsCharge", partsCharge);
                    cmd.Parameters.AddWithValue("@totalAmount", totalAmount);
                    cmd.Parameters.AddWithValue("@invoiceDate", dtpInvoiceDate.Value.Date);
                    cmd.Parameters.AddWithValue("@id", txtInvoiceID.Text);
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Invoice updated successfully!");
                    LoadInvoices();
                    ClearFields();
                }
            }
            catch (Exception)
            {
                MessageBox.Show("An error occurred. Please try again or contact support.");
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtInvoiceID.Text))
                {
                    MessageBox.Show("Please select an invoice from the list first.");
                    return;
                }

                DialogResult confirm = MessageBox.Show("Are you sure you want to delete this invoice?", "Confirm Delete", MessageBoxButtons.YesNo);
                if (confirm == DialogResult.Yes)
                {
                    DBConnection db = new DBConnection();
                    using (SqlConnection con = db.GetConnection())
                    {
                        con.Open();
                        string query = "DELETE FROM Invoices WHERE InvoiceID=@id";
                        SqlCommand cmd = new SqlCommand(query, con);
                        cmd.Parameters.AddWithValue("@id", txtInvoiceID.Text);
                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Invoice deleted successfully!");
                        LoadInvoices();
                        ClearFields();
                    }
                }
            }
            catch (Exception)
            {
                MessageBox.Show("An error occurred. Please try again or contact support.");
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                DBConnection db = new DBConnection();
                using (SqlConnection con = db.GetConnection())
                {
                    con.Open();
                    string query = "SELECT Invoices.* FROM Invoices " +
                                   "INNER JOIN Customers ON Invoices.CustomerID = Customers.CustomerID " +
                                   "WHERE Customers.CustomerName LIKE @name";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@name", "%" + cmbCustomer.Text + "%");

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvInvoices.DataSource = dt;
                }
            }
            catch (Exception)
            {
                MessageBox.Show("An error occurred. Please try again or contact support.");
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            txtInvoiceID.Text = "";
            txtServiceCharge.Text = "";
            txtPartsCharge.Text = "";
            txtTotalAmount.Text = "";
            dtpInvoiceDate.Value = DateTime.Now;
            if (cmbCustomer.Items.Count > 0)
                cmbCustomer.SelectedIndex = 0;
        }

        private void dgvInvoices_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvInvoices.Rows[e.RowIndex];
                txtInvoiceID.Text = row.Cells["InvoiceID"].Value.ToString();
                cmbCustomer.SelectedValue = row.Cells["CustomerID"].Value;
                txtServiceCharge.Text = row.Cells["ServiceCharge"].Value.ToString();
                txtPartsCharge.Text = row.Cells["PartsCharge"].Value.ToString();
                txtTotalAmount.Text = row.Cells["TotalAmount"].Value.ToString();
                dtpInvoiceDate.Value = Convert.ToDateTime(row.Cells["InvoiceDate"].Value);
            }
        }

        private void dgvInvoices_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}