using System;
using System.Windows.Forms;

namespace SmartTukTukSystem.Forms
{
    partial class BillingForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.txtInvoiceID = new System.Windows.Forms.TextBox();
            this.cmbCustomer = new System.Windows.Forms.ComboBox();
            this.txtServiceCharge = new System.Windows.Forms.TextBox();
            this.txtPartsCharge = new System.Windows.Forms.TextBox();
            this.txtTotalAmount = new System.Windows.Forms.TextBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.dgvInvoices = new System.Windows.Forms.DataGridView();
            this.lblInvoiceID = new System.Windows.Forms.Label();
            this.lblCustomer = new System.Windows.Forms.Label();
            this.lblServiceCharge = new System.Windows.Forms.Label();
            this.lblPartsCharge = new System.Windows.Forms.Label();
            this.lblTotalAmount = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInvoices)).BeginInit();
            this.SuspendLayout();
            // 
            // txtInvoiceID
            // 
            this.txtInvoiceID.Location = new System.Drawing.Point(150, 30);
            this.txtInvoiceID.Name = "txtInvoiceID";
            this.txtInvoiceID.Size = new System.Drawing.Size(200, 22);
            // 
            // cmbCustomer
            // 
            this.cmbCustomer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCustomer.Location = new System.Drawing.Point(150, 70);
            this.cmbCustomer.Name = "cmbCustomer";
            this.cmbCustomer.Size = new System.Drawing.Size(200, 24);
            // 
            // txtServiceCharge
            // 
            this.txtServiceCharge.Location = new System.Drawing.Point(150, 110);
            this.txtServiceCharge.Name = "txtServiceCharge";
            this.txtServiceCharge.Size = new System.Drawing.Size(200, 22);
            // 
            // txtPartsCharge
            // 
            this.txtPartsCharge.Location = new System.Drawing.Point(150, 150);
            this.txtPartsCharge.Name = "txtPartsCharge";
            this.txtPartsCharge.Size = new System.Drawing.Size(200, 22);
            // 
            // txtTotalAmount
            // 
            this.txtTotalAmount.Location = new System.Drawing.Point(150, 190);
            this.txtTotalAmount.Name = "txtTotalAmount";
            this.txtTotalAmount.ReadOnly = true;
            this.txtTotalAmount.Size = new System.Drawing.Size(200, 22);
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(30, 240);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(85, 35);
            this.btnAdd.Text = "Add";
            // 
            // btnUpdate
            // 
            this.btnUpdate.Location = new System.Drawing.Point(125, 240);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(85, 35);
            this.btnUpdate.Text = "Update";
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(220, 240);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(85, 35);
            this.btnDelete.Text = "Delete";
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(315, 240);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(85, 35);
            this.btnSearch.Text = "Search";
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(410, 240);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(85, 35);
            this.btnClear.Text = "Clear";
            // 
            // dgvInvoices
            // 
            this.dgvInvoices.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvInvoices.Location = new System.Drawing.Point(30, 290);
            this.dgvInvoices.Name = "dgvInvoices";
            this.dgvInvoices.Size = new System.Drawing.Size(550, 180);
            // 
            // lblInvoiceID
            // 
            this.lblInvoiceID.Location = new System.Drawing.Point(30, 30);
            this.lblInvoiceID.Text = "Invoice ID:";
            // 
            // lblCustomer
            // 
            this.lblCustomer.Location = new System.Drawing.Point(30, 70);
            this.lblCustomer.Text = "Customer:";
            // 
            // lblServiceCharge
            // 
            this.lblServiceCharge.Location = new System.Drawing.Point(30, 110);
            this.lblServiceCharge.Text = "Service Charge:";
            // 
            // lblPartsCharge
            // 
            this.lblPartsCharge.Location = new System.Drawing.Point(30, 150);
            this.lblPartsCharge.Text = "Parts Charge:";
            // 
            // lblTotalAmount
            // 
            this.lblTotalAmount.Location = new System.Drawing.Point(30, 190);
            this.lblTotalAmount.Text = "Total Amount:";
            // 
            // BillingForm
            // 
            this.ClientSize = new System.Drawing.Size(620, 500);
            this.Controls.Add(this.txtInvoiceID);
            this.Controls.Add(this.cmbCustomer);
            this.Controls.Add(this.txtServiceCharge);
            this.Controls.Add(this.txtPartsCharge);
            this.Controls.Add(this.txtTotalAmount);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.dgvInvoices);
            this.Controls.Add(this.lblInvoiceID);
            this.Controls.Add(this.lblCustomer);
            this.Controls.Add(this.lblServiceCharge);
            this.Controls.Add(this.lblPartsCharge);
            this.Controls.Add(this.lblTotalAmount);
            this.Name = "BillingForm";
            this.Text = "Billing Management System";
            ((System.ComponentModel.ISupportInitialize)(this.dgvInvoices)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.TextBox txtInvoiceID;
        private System.Windows.Forms.ComboBox cmbCustomer;
        private System.Windows.Forms.TextBox txtServiceCharge;
        private System.Windows.Forms.TextBox txtPartsCharge;
        private System.Windows.Forms.TextBox txtTotalAmount;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.DataGridView dgvInvoices;
        private System.Windows.Forms.Label lblInvoiceID;
        private System.Windows.Forms.Label lblCustomer;
        private System.Windows.Forms.Label lblServiceCharge;
        private System.Windows.Forms.Label lblPartsCharge;
        private System.Windows.Forms.Label lblTotalAmount;
    }
}