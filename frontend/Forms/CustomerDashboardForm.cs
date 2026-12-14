using SmartTukTukSystem.Database;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SmartTukTukSystem.Forms
{
    public partial class CustomerDashboardForm : Form
    {
        private int customerId;
        private string customerName;

        public CustomerDashboardForm(int id, string name)
        {
            InitializeComponent();
            customerId = id;
            customerName = name;
        }

        private void CustomerDashboardForm_Load(object sender, EventArgs e)
        {
            LoadCustomerInfo();
            LoadMyVehicles();
            LoadMyInvoices();
        }

        // Show the customer's own profile info
        private void LoadCustomerInfo()
        {
            try
            {
                lblWelcome.Text = "Welcome, " + customerName;

                DBConnection db = new DBConnection();
                using (SqlConnection con = db.GetConnection())
                {
                    con.Open();
                    string query = "SELECT Phone, Address FROM Customers WHERE CustomerID=@id";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@id", customerId);

                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        lblPhoneTitle.Text = reader["Phone"].ToString();
                        lblAddressTitle.Text = reader["Address"].ToString();
                    }
                    reader.Close();
                }
            }
            catch (Exception)
            {
                MessageBox.Show("An error occurred. Please try again or contact support.");
            }
        }

        // Show ONLY this customer's vehicles (WHERE CustomerID = logged-in customer's ID)
        private void LoadMyVehicles()
        {
            try
            {
                DBConnection db = new DBConnection();
                using (SqlConnection con = db.GetConnection())
                {
                    con.Open();
                    string query = "SELECT RegistrationNo, Model FROM Vehicles WHERE CustomerID=@id";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@id", customerId);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvVehicles.DataSource = dt;
                }
            }
            catch (Exception)
            {
                MessageBox.Show("An error occurred. Please try again or contact support.");
            }
        }

        // Show ONLY this customer's invoices (WHERE CustomerID = logged-in customer's ID)
        private void LoadMyInvoices()
        {
            try
            {
                DBConnection db = new DBConnection();
                using (SqlConnection con = db.GetConnection())
                {
                    con.Open();
                    string query = "SELECT ServiceCharge, PartsCharge, TotalAmount, InvoiceDate " +
                    "FROM Invoices WHERE CustomerID=@id";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@id", customerId);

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

        private void btnLogout_Click(object sender, EventArgs e)
        {
            CustomerLoginForm loginForm = new CustomerLoginForm();
            loginForm.Show();
            this.Close();
        }

        private void lblAddress_Click(object sender, EventArgs e)
        {

        }

        private void lblPhone_Click(object sender, EventArgs e)
        {

        }

        private void dgvInvoices_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}