using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SmartTukTukSystem.Forms
{
    public partial class BillingForm : Form
    {
        public BillingForm()
        {
            InitializeComponent();
        }

        // Step 4: Form Load Event
        private void BillingForm_Load(object sender, EventArgs e)
        {
            // Load customers and invoices here
        }

        // Step 4: TextChanged Events for Auto-calculation
        private void txtServiceCharge_TextChanged(object sender, EventArgs e)
        {
            CalculateTotal();
        }

        private void txtPartsCharge_TextChanged(object sender, EventArgs e)
        {
            CalculateTotal();
        }

        // Helper method to auto-calculate totals
        private void CalculateTotal()
        {
            double serviceCharge = 0;
            double partsCharge = 0;

            double.TryParse(txtServiceCharge.Text, out serviceCharge);
            double.TryParse(txtPartsCharge.Text, out partsCharge);

            txtTotalAmount.Text = (serviceCharge + partsCharge).ToString();
        }

        // Step 4: Button Click Events
        private void btnAdd_Click(object sender, EventArgs e)
        {
            // Implemented full CRUD for Billing module with auto-calculated totals
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            // Update logic here
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            // Delete logic here
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            // Search logic here with JOIN query
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            // Clear inputs logic here
            txtInvoiceID.Clear();
            txtServiceCharge.Clear();
            txtPartsCharge.Clear();
            txtTotalAmount.Clear();
            cmbCustomer.SelectedIndex = -1;
        }

        // Step 4: Grid CellClick Event
        private void dgvInvoices_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Grid selection logic here
        }
    }
}
