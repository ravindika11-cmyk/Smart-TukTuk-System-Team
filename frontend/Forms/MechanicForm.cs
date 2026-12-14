using SmartTukTukSystem.Database;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SmartTukTukSystem.Forms
{
    public partial class MechanicForm : Form
    {
        public MechanicForm()
        {
            InitializeComponent();
        }

        private void MechanicForm_Load(object sender, EventArgs e)
        {
            LoadMechanics();
        }

        private void LoadMechanics()
        {
            try
            {
                DBConnection db = new DBConnection();
                using (SqlConnection con = db.GetConnection())
                {
                    con.Open();
                    string query = "SELECT * FROM Mechanics";
                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvMechanics.DataSource = dt;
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
                if (cmbAvailability.SelectedItem == null)
                {
                    MessageBox.Show("Please select availability status.");
                    return;
                }

                DBConnection db = new DBConnection();
                using (SqlConnection con = db.GetConnection())
                {
                    con.Open();
                    string query = "INSERT INTO Mechanics (MechanicName, Phone, Availability) VALUES (@name, @phone, @availability)";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@name", txtMechanicName.Text);
                    cmd.Parameters.AddWithValue("@phone", txtPhone.Text);
                    cmd.Parameters.AddWithValue("@availability", cmbAvailability.SelectedItem.ToString());
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Mechanic added successfully!");
                    LoadMechanics();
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
                if (string.IsNullOrEmpty(txtMechanicID.Text))
                {
                    MessageBox.Show("Please select a mechanic from the list first.");
                    return;
                }

                DBConnection db = new DBConnection();
                using (SqlConnection con = db.GetConnection())
                {
                    con.Open();
                    string query = "UPDATE Mechanics SET MechanicName=@name, Phone=@phone, Availability=@availability WHERE MechanicID=@id";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@name", txtMechanicName.Text);
                    cmd.Parameters.AddWithValue("@phone", txtPhone.Text);
                    cmd.Parameters.AddWithValue("@availability", cmbAvailability.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@id", txtMechanicID.Text);
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Mechanic updated successfully!");
                    LoadMechanics();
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
                if (string.IsNullOrEmpty(txtMechanicID.Text))
                {
                    MessageBox.Show("Please select a mechanic from the list first.");
                    return;
                }

                DialogResult confirm = MessageBox.Show("Are you sure you want to delete this mechanic?", "Confirm Delete", MessageBoxButtons.YesNo);
                if (confirm == DialogResult.Yes)
                {
                    DBConnection db = new DBConnection();
                    using (SqlConnection con = db.GetConnection())
                    {
                        con.Open();
                        string query = "DELETE FROM Mechanics WHERE MechanicID=@id";
                        SqlCommand cmd = new SqlCommand(query, con);
                        cmd.Parameters.AddWithValue("@id", txtMechanicID.Text);
                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Mechanic deleted successfully!");
                        LoadMechanics();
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
                    string query = "SELECT * FROM Mechanics WHERE MechanicName LIKE @name";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@name", "%" + txtMechanicName.Text + "%");

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvMechanics.DataSource = dt;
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
            txtMechanicID.Text = "";
            txtMechanicName.Text = "";
            txtPhone.Text = "";
            cmbAvailability.SelectedIndex = -1;
        }

        private void dgvMechanics_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvMechanics.Rows[e.RowIndex];
                txtMechanicID.Text = row.Cells["MechanicID"].Value.ToString();
                txtMechanicName.Text = row.Cells["MechanicName"].Value.ToString();
                txtPhone.Text = row.Cells["Phone"].Value.ToString();
                cmbAvailability.SelectedItem = row.Cells["Availability"].Value.ToString();
            }
        }

        private void dgvMechanics_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}