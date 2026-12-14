using SmartTukTukSystem.Database;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SmartTukTukSystem.Forms
{
    public partial class CustomerForm : Form
    {
        public CustomerForm()
        {
            InitializeComponent();
        }

        private void CustomerForm_Load(object sender, EventArgs e)
        {
            LoadCustomers();
        }

        
        private void LoadCustomers()
        {
            try
            {
                DBConnection db = new DBConnection();
                using (SqlConnection con = db.GetConnection())
                {
                    con.Open();
                    string query = "SELECT CustomerID, CustomerName, Phone, Address, Username FROM Customers";
                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvCustomers.DataSource = dt;
                }
            }
            catch (Exception)
            {
                MessageBox.Show("An error occurred. Please try again or contact support.");
            }
        }

        
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                DBConnection db = new DBConnection();
                using (SqlConnection con = db.GetConnection())
                {
                    con.Open();
                    string query = "INSERT INTO Customers (CustomerName, Phone, Address) VALUES (@name, @phone, @address)";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@name", txtName.Text);
                    cmd.Parameters.AddWithValue("@phone", txtPhone.Text);
                    cmd.Parameters.AddWithValue("@address", txtAddress.Text);
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Customer added successfully!");
                    LoadCustomers();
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
                if (string.IsNullOrEmpty(txtCustomerID.Text))
                {
                    MessageBox.Show("Please select a customer from the list first.");
                    return;
                }

                DBConnection db = new DBConnection();
                using (SqlConnection con = db.GetConnection())
                {
                    con.Open();
                    string query = "UPDATE Customers SET CustomerName=@name, Phone=@phone, Address=@address WHERE CustomerID=@id";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@name", txtName.Text);
                    cmd.Parameters.AddWithValue("@phone", txtPhone.Text);
                    cmd.Parameters.AddWithValue("@address", txtAddress.Text);
                    cmd.Parameters.AddWithValue("@id", txtCustomerID.Text);
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Customer updated successfully!");
                    LoadCustomers();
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
                if (string.IsNullOrEmpty(txtCustomerID.Text))
                {
                    MessageBox.Show("Please select a customer from the list first.");
                    return;
                }

                DialogResult confirm = MessageBox.Show("Are you sure you want to delete this customer?", "Confirm Delete", MessageBoxButtons.YesNo);
                if (confirm == DialogResult.Yes)
                {
                    DBConnection db = new DBConnection();
                    using (SqlConnection con = db.GetConnection())
                    {
                        con.Open();
                        string query = "DELETE FROM Customers WHERE CustomerID=@id";
                        SqlCommand cmd = new SqlCommand(query, con);
                        cmd.Parameters.AddWithValue("@id", txtCustomerID.Text);
                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Customer deleted successfully!");
                        LoadCustomers();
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
                    string query = "SELECT CustomerID, CustomerName, Phone, Address, Username FROM Customers WHERE CustomerName LIKE @name";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@name", "%" + txtName.Text + "%");

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvCustomers.DataSource = dt;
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
            txtCustomerID.Text = "";
            txtName.Text = "";
            txtPhone.Text = "";
            txtAddress.Text = "";
        }

        
        private void dgvCustomers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvCustomers.Rows[e.RowIndex];
                txtCustomerID.Text = row.Cells["CustomerID"].Value.ToString();
                txtName.Text = row.Cells["CustomerName"].Value.ToString();
                txtPhone.Text = row.Cells["Phone"].Value.ToString();
                txtAddress.Text = row.Cells["Address"].Value.ToString();
            }
        }

        private void txtAddress_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblName_Click(object sender, EventArgs e)
        {

        }

        private void lblAddress_Click(object sender, EventArgs e)
        {

        }

        private void lblPhone_Click(object sender, EventArgs e)
        {

        }

        private void txtPhone_TextChanged(object sender, EventArgs e)
        {

        }
    }
}