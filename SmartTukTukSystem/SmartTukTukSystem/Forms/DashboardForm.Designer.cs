namespace SmartTukTukSystem.Forms
{
    partial class DashboardForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnCustomers = new System.Windows.Forms.Button();
            this.btnVehicles = new System.Windows.Forms.Button();
            this.btnMechanics = new System.Windows.Forms.Button();
            this.btnBreakdowns = new System.Windows.Forms.Button();
            this.btnInventory = new System.Windows.Forms.Button();
            this.btnBilling = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new System.Drawing.Point(290, 41);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(192, 16);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Smart Tuk-Tuk Service System";
            // 
            // btnCustomers
            // 
            this.btnCustomers.Location = new System.Drawing.Point(316, 90);
            this.btnCustomers.Name = "btnCustomers";
            this.btnCustomers.Size = new System.Drawing.Size(133, 39);
            this.btnCustomers.TabIndex = 1;
            this.btnCustomers.Text = "Customers";
            this.btnCustomers.UseVisualStyleBackColor = true;
            this.btnCustomers.Click += new System.EventHandler(this.btnCustomers_Click);
            // 
            // btnVehicles
            // 
            this.btnVehicles.Location = new System.Drawing.Point(316, 135);
            this.btnVehicles.Name = "btnVehicles";
            this.btnVehicles.Size = new System.Drawing.Size(133, 39);
            this.btnVehicles.TabIndex = 2;
            this.btnVehicles.Text = "Vehicles";
            this.btnVehicles.UseVisualStyleBackColor = true;
            this.btnVehicles.Click += new System.EventHandler(this.btnVehicles_Click);
            // 
            // btnMechanics
            // 
            this.btnMechanics.Location = new System.Drawing.Point(316, 180);
            this.btnMechanics.Name = "btnMechanics";
            this.btnMechanics.Size = new System.Drawing.Size(133, 39);
            this.btnMechanics.TabIndex = 3;
            this.btnMechanics.Text = "Mechanics";
            this.btnMechanics.UseVisualStyleBackColor = true;
            this.btnMechanics.Click += new System.EventHandler(this.btnMechanics_Click);
            // 
            // btnBreakdowns
            // 
            this.btnBreakdowns.Location = new System.Drawing.Point(316, 225);
            this.btnBreakdowns.Name = "btnBreakdowns";
            this.btnBreakdowns.Size = new System.Drawing.Size(133, 37);
            this.btnBreakdowns.TabIndex = 4;
            this.btnBreakdowns.Text = "Breakdowns";
            this.btnBreakdowns.UseVisualStyleBackColor = true;
            this.btnBreakdowns.Click += new System.EventHandler(this.btnBreakdowns_Click);
            // 
            // btnInventory
            // 
            this.btnInventory.Location = new System.Drawing.Point(316, 268);
            this.btnInventory.Name = "btnInventory";
            this.btnInventory.Size = new System.Drawing.Size(133, 41);
            this.btnInventory.TabIndex = 5;
            this.btnInventory.Text = "Inventory";
            this.btnInventory.UseVisualStyleBackColor = true;
            this.btnInventory.Click += new System.EventHandler(this.btnInventory_Click);
            // 
            // btnBilling
            // 
            this.btnBilling.Location = new System.Drawing.Point(316, 315);
            this.btnBilling.Name = "btnBilling";
            this.btnBilling.Size = new System.Drawing.Size(133, 36);
            this.btnBilling.TabIndex = 6;
            this.btnBilling.Text = "Billing";
            this.btnBilling.UseVisualStyleBackColor = true;
            this.btnBilling.Click += new System.EventHandler(this.btnBilling_Click);
            // 
            // btnLogout
            // 
            this.btnLogout.Location = new System.Drawing.Point(316, 357);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(133, 37);
            this.btnLogout.TabIndex = 7;
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = true;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // DashboardForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnLogout);
            this.Controls.Add(this.btnBilling);
            this.Controls.Add(this.btnInventory);
            this.Controls.Add(this.btnBreakdowns);
            this.Controls.Add(this.btnMechanics);
            this.Controls.Add(this.btnVehicles);
            this.Controls.Add(this.btnCustomers);
            this.Controls.Add(this.lblTitle);
            this.Name = "DashboardForm";
            this.Text = "DashboardForm";
            this.Load += new System.EventHandler(this.DashboardForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnCustomers;
        private System.Windows.Forms.Button btnVehicles;
        private System.Windows.Forms.Button btnMechanics;
        private System.Windows.Forms.Button btnBreakdowns;
        private System.Windows.Forms.Button btnInventory;
        private System.Windows.Forms.Button btnBilling;
        private System.Windows.Forms.Button btnLogout;
    }
}