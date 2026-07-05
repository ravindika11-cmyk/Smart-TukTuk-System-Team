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
            this.dtpInvoiceDate = new System.Windows.Forms.DateTimePicker();
            this.lblInvoiceDate = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInvoices)).BeginInit();
            this.SuspendLayout();
            // 
            // txtInvoiceID
            // 
            this.txtInvoiceID.Location = new System.Drawing.Point(150, 9);
            this.txtInvoiceID.Name = "txtInvoiceID";
            this.txtInvoiceID.ReadOnly = true;
            this.txtInvoiceID.Size = new System.Drawing.Size(200, 22);
            this.txtInvoiceID.TabIndex = 0;
            // 
            // cmbCustomer
            // 
            this.cmbCustomer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCustomer.Location = new System.Drawing.Point(150, 37);
            this.cmbCustomer.Name = "cmbCustomer";
            this.cmbCustomer.Size = new System.Drawing.Size(200, 24);
            this.cmbCustomer.TabIndex = 1;
            // 
            // txtServiceCharge
            // 
            this.txtServiceCharge.Location = new System.Drawing.Point(150, 67);
            this.txtServiceCharge.Name = "txtServiceCharge";
            this.txtServiceCharge.Size = new System.Drawing.Size(200, 22);
            this.txtServiceCharge.TabIndex = 2;
            this.txtServiceCharge.TextChanged += new System.EventHandler(this.txtServiceCharge_TextChanged);
            // 
            // txtPartsCharge
            // 
            this.txtPartsCharge.Location = new System.Drawing.Point(150, 95);
            this.txtPartsCharge.Name = "txtPartsCharge";
            this.txtPartsCharge.Size = new System.Drawing.Size(200, 22);
            this.txtPartsCharge.TabIndex = 3;
            this.txtPartsCharge.TextChanged += new System.EventHandler(this.txtPartsCharge_TextChanged);
            // 
            // txtTotalAmount
            // 
            this.txtTotalAmount.Location = new System.Drawing.Point(150, 127);
            this.txtTotalAmount.Name = "txtTotalAmount";
            this.txtTotalAmount.ReadOnly = true;
            this.txtTotalAmount.Size = new System.Drawing.Size(200, 22);
            this.txtTotalAmount.TabIndex = 4;
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(30, 240);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(85, 35);
            this.btnAdd.TabIndex = 5;
            this.btnAdd.Text = "Add";
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.Location = new System.Drawing.Point(125, 240);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(85, 35);
            this.btnUpdate.TabIndex = 6;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(220, 240);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(85, 35);
            this.btnDelete.TabIndex = 7;
            this.btnDelete.Text = "Delete";
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(315, 240);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(85, 35);
            this.btnSearch.TabIndex = 8;
            this.btnSearch.Text = "Search";
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(410, 240);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(85, 35);
            this.btnClear.TabIndex = 9;
            this.btnClear.Text = "Clear";
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // dgvInvoices
            // 
            this.dgvInvoices.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvInvoices.Location = new System.Drawing.Point(30, 290);
            this.dgvInvoices.Name = "dgvInvoices";
            this.dgvInvoices.RowHeadersWidth = 51;
            this.dgvInvoices.Size = new System.Drawing.Size(550, 180);
            this.dgvInvoices.TabIndex = 10;
            this.dgvInvoices.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvInvoices_CellClick);
            // 
            // lblInvoiceID
            // 
            this.lblInvoiceID.Location = new System.Drawing.Point(30, 9);
            this.lblInvoiceID.Name = "lblInvoiceID";
            this.lblInvoiceID.Size = new System.Drawing.Size(100, 23);
            this.lblInvoiceID.TabIndex = 11;
            this.lblInvoiceID.Text = "Invoice ID:";
            // 
            // lblCustomer
            // 
            this.lblCustomer.Location = new System.Drawing.Point(30, 40);
            this.lblCustomer.Name = "lblCustomer";
            this.lblCustomer.Size = new System.Drawing.Size(100, 23);
            this.lblCustomer.TabIndex = 12;
            this.lblCustomer.Text = "Customer:";
            // 
            // lblServiceCharge
            // 
            this.lblServiceCharge.Location = new System.Drawing.Point(30, 66);
            this.lblServiceCharge.Name = "lblServiceCharge";
            this.lblServiceCharge.Size = new System.Drawing.Size(100, 23);
            this.lblServiceCharge.TabIndex = 13;
            this.lblServiceCharge.Text = "Service Charge:";
            // 
            // lblPartsCharge
            // 
            this.lblPartsCharge.Location = new System.Drawing.Point(30, 98);
            this.lblPartsCharge.Name = "lblPartsCharge";
            this.lblPartsCharge.Size = new System.Drawing.Size(100, 23);
            this.lblPartsCharge.TabIndex = 14;
            this.lblPartsCharge.Text = "Parts Charge:";
            // 
            // lblTotalAmount
            // 
            this.lblTotalAmount.Location = new System.Drawing.Point(30, 130);
            this.lblTotalAmount.Name = "lblTotalAmount";
            this.lblTotalAmount.Size = new System.Drawing.Size(100, 23);
            this.lblTotalAmount.TabIndex = 15;
            this.lblTotalAmount.Text = "Total Amount:";
            // 
            // dtpInvoiceDate
            // 
            this.dtpInvoiceDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpInvoiceDate.Location = new System.Drawing.Point(150, 155);
            this.dtpInvoiceDate.Name = "dtpInvoiceDate";
            this.dtpInvoiceDate.Size = new System.Drawing.Size(200, 22);
            this.dtpInvoiceDate.TabIndex = 16;
            // 
            // lblInvoiceDate
            // 
            this.lblInvoiceDate.AutoSize = true;
            this.lblInvoiceDate.Location = new System.Drawing.Point(33, 160);
            this.lblInvoiceDate.Name = "lblInvoiceDate";
            this.lblInvoiceDate.Size = new System.Drawing.Size(82, 16);
            this.lblInvoiceDate.TabIndex = 17;
            this.lblInvoiceDate.Text = "Invoice Date";
            // 
            // BillingForm
            // 
            this.ClientSize = new System.Drawing.Size(620, 500);
            this.Controls.Add(this.lblInvoiceDate);
            this.Controls.Add(this.dtpInvoiceDate);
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
            this.Load += new System.EventHandler(this.BillingForm_Load);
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
        private DateTimePicker dtpInvoiceDate;
        private Label lblInvoiceDate;
    }
}