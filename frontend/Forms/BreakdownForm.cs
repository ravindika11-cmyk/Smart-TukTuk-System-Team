using SmartTukTukSystem.Database;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SmartTukTukSystem.Forms
{
    public partial class BreakdownForm : Form
    {
        public BreakdownForm()
        {
            InitializeComponent();
        }

        private void BreakdownForm_Load(object sender, EventArgs e)
        {
            LoadVehiclesIntoComboBox();
            LoadMechanicsIntoComboBox();
            LoadBreakdowns();
        }

        private void LoadVehiclesIntoComboBox()
        {
            try
            {
                DBConnection db = new DBConnection();
                using (SqlConnection con = db.GetConnection())
                {
                    con.Open();
                    string query = "SELECT VehicleID, RegistrationNo FROM Vehicles";
                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    cmbVehicle.DataSource = dt;
                    cmbVehicle.DisplayMember = "RegistrationNo";
                    cmbVehicle.ValueMember = "VehicleID";
                }
            }
            catch (Exception)
            {
                MessageBox.Show("An error occurred. Please try again or contact support.");
            }
        }

        private void LoadMechanicsIntoComboBox()
        {
            try
            {
                DBConnection db = new DBConnection();
                using (SqlConnection con = db.GetConnection())
                {
                    con.Open();
                    string query = "SELECT MechanicID, MechanicName FROM Mechanics";
                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    cmbMechanic.DataSource = dt;
                    cmbMechanic.DisplayMember = "MechanicName";
                    cmbMechanic.ValueMember = "MechanicID";
                }
            }
            catch (Exception)
            {
                MessageBox.Show("An error occurred. Please try again or contact support.");
            }
        }

        private void LoadBreakdowns()
        {
            try
            {
                DBConnection db = new DBConnection();
                using (SqlConnection con = db.GetConnection())
                {
                    con.Open();
                    string query = "SELECT * FROM BreakdownTickets";
                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvBreakdowns.DataSource = dt;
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
                if (cmbStatus.SelectedItem == null)
                {
                    MessageBox.Show("Please select a status.");
                    return;
                }

                DBConnection db = new DBConnection();
                using (SqlConnection con = db.GetConnection())
                {
                    con.Open();
                    string query = "INSERT INTO BreakdownTickets (VehicleID, MechanicID, BreakdownLocation, Status, DateReported) " +
                                   "VALUES (@vehicleId, @mechanicId, @location, @status, @dateReported)";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@vehicleId", cmbVehicle.SelectedValue);
                    cmd.Parameters.AddWithValue("@mechanicId", cmbMechanic.SelectedValue);
                    cmd.Parameters.AddWithValue("@location", txtLocation.Text);
                    cmd.Parameters.AddWithValue("@status", cmbStatus.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@dateReported", dtpDateReported.Value.Date);
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Breakdown ticket added successfully!");
                    LoadBreakdowns();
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
                if (string.IsNullOrEmpty(txtTicketID.Text))
                {
                    MessageBox.Show("Please select a ticket from the list first.");
                    return;
                }

                DBConnection db = new DBConnection();
                using (SqlConnection con = db.GetConnection())
                {
                    con.Open();
                    string query = "UPDATE BreakdownTickets SET VehicleID=@vehicleId, MechanicID=@mechanicId, " +
                                   "BreakdownLocation=@location, Status=@status, DateReported=@dateReported WHERE TicketID=@id";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@vehicleId", cmbVehicle.SelectedValue);
                    cmd.Parameters.AddWithValue("@mechanicId", cmbMechanic.SelectedValue);
                    cmd.Parameters.AddWithValue("@location", txtLocation.Text);
                    cmd.Parameters.AddWithValue("@status", cmbStatus.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@dateReported", dtpDateReported.Value.Date);
                    cmd.Parameters.AddWithValue("@id", txtTicketID.Text);
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Breakdown ticket updated successfully!");
                    LoadBreakdowns();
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
                if (string.IsNullOrEmpty(txtTicketID.Text))
                {
                    MessageBox.Show("Please select a ticket from the list first.");
                    return;
                }

                DialogResult confirm = MessageBox.Show("Are you sure you want to delete this ticket?", "Confirm Delete", MessageBoxButtons.YesNo);
                if (confirm == DialogResult.Yes)
                {
                    DBConnection db = new DBConnection();
                    using (SqlConnection con = db.GetConnection())
                    {
                        con.Open();
                        string query = "DELETE FROM BreakdownTickets WHERE TicketID=@id";
                        SqlCommand cmd = new SqlCommand(query, con);
                        cmd.Parameters.AddWithValue("@id", txtTicketID.Text);
                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Breakdown ticket deleted successfully!");
                        LoadBreakdowns();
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
                    string query = "SELECT * FROM BreakdownTickets WHERE BreakdownLocation LIKE @location";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@location", "%" + txtLocation.Text + "%");

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvBreakdowns.DataSource = dt;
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
            txtTicketID.Text = "";
            txtLocation.Text = "";
            cmbStatus.SelectedIndex = -1;
            dtpDateReported.Value = DateTime.Now;
            if (cmbVehicle.Items.Count > 0) cmbVehicle.SelectedIndex = 0;
            if (cmbMechanic.Items.Count > 0) cmbMechanic.SelectedIndex = 0;
        }

        private void dgvBreakdowns_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvBreakdowns.Rows[e.RowIndex];
                txtTicketID.Text = row.Cells["TicketID"].Value.ToString();
                cmbVehicle.SelectedValue = row.Cells["VehicleID"].Value;
                cmbMechanic.SelectedValue = row.Cells["MechanicID"].Value;
                txtLocation.Text = row.Cells["BreakdownLocation"].Value.ToString();
                cmbStatus.SelectedItem = row.Cells["Status"].Value.ToString();
                dtpDateReported.Value = Convert.ToDateTime(row.Cells["DateReported"].Value);
            }
        }
    }
}
