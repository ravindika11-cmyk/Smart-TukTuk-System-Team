using SmartTukTukSystem.Database;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SmartTukTukSystem.Forms
{
    public partial class VehicleForm : Form
    {
        public VehicleForm()
        {
            InitializeComponent();
        }

        private void VehicleForm_Load(object sender, EventArgs e)
        {
            LoadCustomersIntoComboBox();
            LoadVehicles();
        }

        // Fill the Customer dropdown with names from the Customers table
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
                    cmbCustomer.DisplayMember = "CustomerName"; // what the user SEES
                    cmbCustomer.ValueMember = "CustomerID";     // what the code USES behind the scenes
                }
            }
            catch (Exception)
            {
                MessageBox.Show("An error occurred. Please try again or contact support.");
            }
        }

        private void LoadVehicles()
        {
            try
            {
                DBConnection db = new DBConnection();
                using (SqlConnection con = db.GetConnection())
                {
                    con.Open();
                    string query = "SELECT * FROM Vehicles";
                    SqlDataAdapter da = new SqlDataAdapter(query, con);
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

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                DBConnection db = new DBConnection();
                using (SqlConnection con = db.GetConnection())
                {
                    con.Open();
                    string query = "INSERT INTO Vehicles (CustomerID, RegistrationNo, Model) VALUES (@customerId, @regNo, @model)";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@customerId", cmbCustomer.SelectedValue);
                    cmd.Parameters.AddWithValue("@regNo", txtRegNo.Text);
                    cmd.Parameters.AddWithValue("@model", txtModel.Text);
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Vehicle added successfully!");
                    LoadVehicles();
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
                if (string.IsNullOrEmpty(txtVehicleID.Text))
                {
                    MessageBox.Show("Please select a vehicle from the list first.");
                    return;
                }

                DBConnection db = new DBConnection();
                using (SqlConnection con = db.GetConnection())
                {
                    con.Open();
                    string query = "UPDATE Vehicles SET CustomerID=@customerId, RegistrationNo=@regNo, Model=@model WHERE VehicleID=@id";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@customerId", cmbCustomer.SelectedValue);
                    cmd.Parameters.AddWithValue("@regNo", txtRegNo.Text);
                    cmd.Parameters.AddWithValue("@model", txtModel.Text);
                    cmd.Parameters.AddWithValue("@id", txtVehicleID.Text);
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Vehicle updated successfully!");
                    LoadVehicles();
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
                if (string.IsNullOrEmpty(txtVehicleID.Text))
                {
                    MessageBox.Show("Please select a vehicle from the list first.");
                    return;
                }

                DialogResult confirm = MessageBox.Show("Are you sure you want to delete this vehicle?", "Confirm Delete", MessageBoxButtons.YesNo);
                if (confirm == DialogResult.Yes)
                {
                    DBConnection db = new DBConnection();
                    using (SqlConnection con = db.GetConnection())
                    {
                        con.Open();
                        string query = "DELETE FROM Vehicles WHERE VehicleID=@id";
                        SqlCommand cmd = new SqlCommand(query, con);
                        cmd.Parameters.AddWithValue("@id", txtVehicleID.Text);
                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Vehicle deleted successfully!");
                        LoadVehicles();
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
                    string query = "SELECT * FROM Vehicles WHERE RegistrationNo LIKE @regNo";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@regNo", "%" + txtRegNo.Text + "%");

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

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            txtVehicleID.Text = "";
            txtRegNo.Text = "";
            txtModel.Text = "";
            if (cmbCustomer.Items.Count > 0)
                cmbCustomer.SelectedIndex = 0;
        }

        private void dgvVehicles_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvVehicles.Rows[e.RowIndex];
                txtVehicleID.Text = row.Cells["VehicleID"].Value.ToString();
                cmbCustomer.SelectedValue = row.Cells["CustomerID"].Value;
                txtRegNo.Text = row.Cells["RegistrationNo"].Value.ToString();
                txtModel.Text = row.Cells["Model"].Value.ToString();
            }
        }
    }
}