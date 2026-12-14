using SmartTukTukSystem.Forms;
using System;
using System.Windows.Forms;

namespace SmartTukTukSystem.Forms
{
    public partial class DashboardForm : Form
    {
        private string userRole;

        public DashboardForm(string role)
        {
            InitializeComponent();
            userRole = role;
        }

        private void DashboardForm_Load(object sender, EventArgs e)
        {
            lblTitle.Text = "Smart Tuk-Tuk Service System - Logged in as " + userRole;

            if (userRole == "Receptionist")
            {
                btnMechanics.Visible = false;
                btnInventory.Visible = false;
            }
            else if (userRole == "Mechanic")
            {
                btnCustomers.Visible = false;
                btnVehicles.Visible = false;
                btnMechanics.Visible = false;
                btnInventory.Visible = false;
                btnBilling.Visible = false;
            }
        }

        private void btnCustomers_Click(object sender, EventArgs e)
        {
            CustomerForm form = new CustomerForm();
            form.Show();
        }

        private void btnVehicles_Click(object sender, EventArgs e)
        {
            VehicleForm form = new VehicleForm();
            form.Show();
        }

        private void btnMechanics_Click(object sender, EventArgs e)
        {
            MechanicForm form = new MechanicForm();
            form.Show();
        }

        private void btnBreakdowns_Click(object sender, EventArgs e)
        {
            BreakdownForm form = new BreakdownForm();
            form.Show();
        }

        private void btnInventory_Click(object sender, EventArgs e)
        {
            InventoryForm form = new InventoryForm();
            form.Show();
        }

        private void btnBilling_Click(object sender, EventArgs e)
        {
            BillingForm form = new BillingForm();
            form.Show();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            LoginForm loginForm = new LoginForm();
            loginForm.Show();
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }
    }
}
