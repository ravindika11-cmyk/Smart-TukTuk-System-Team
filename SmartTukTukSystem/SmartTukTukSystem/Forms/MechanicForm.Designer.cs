namespace SmartTukTukSystem.Forms
{
    partial class MechanicForm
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
            this.label1 = new System.Windows.Forms.Label();
            this.lblMechanicID = new System.Windows.Forms.Label();
            this.txtMechanicID = new System.Windows.Forms.TextBox();
            this.lblMechanicName = new System.Windows.Forms.Label();
            this.txtMechanicName = new System.Windows.Forms.TextBox();
            this.lblPhone = new System.Windows.Forms.Label();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.lblAvailablity = new System.Windows.Forms.Label();
            this.cmbAvailability = new System.Windows.Forms.ComboBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.dgvMechanics = new System.Windows.Forms.DataGridView();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btndelete = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMechanics)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(44, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "label1";
            // 
            // lblMechanicID
            // 
            this.lblMechanicID.AutoSize = true;
            this.lblMechanicID.Location = new System.Drawing.Point(111, 41);
            this.lblMechanicID.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblMechanicID.Name = "lblMechanicID";
            this.lblMechanicID.Size = new System.Drawing.Size(84, 16);
            this.lblMechanicID.TabIndex = 1;
            this.lblMechanicID.Text = "Mechanic ID ";
            // 
            // txtMechanicID
            // 
            this.txtMechanicID.Location = new System.Drawing.Point(324, 37);
            this.txtMechanicID.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtMechanicID.Name = "txtMechanicID";
            this.txtMechanicID.ReadOnly = true;
            this.txtMechanicID.Size = new System.Drawing.Size(192, 22);
            this.txtMechanicID.TabIndex = 3;
            // 
            // lblMechanicName
            // 
            this.lblMechanicName.AutoSize = true;
            this.lblMechanicName.Location = new System.Drawing.Point(111, 108);
            this.lblMechanicName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblMechanicName.Name = "lblMechanicName";
            this.lblMechanicName.Size = new System.Drawing.Size(108, 16);
            this.lblMechanicName.TabIndex = 4;
            this.lblMechanicName.Text = "Mechanic Name ";
            // 
            // txtMechanicName
            // 
            this.txtMechanicName.Location = new System.Drawing.Point(324, 108);
            this.txtMechanicName.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtMechanicName.Name = "txtMechanicName";
            this.txtMechanicName.Size = new System.Drawing.Size(132, 22);
            this.txtMechanicName.TabIndex = 5;
            // 
            // lblPhone
            // 
            this.lblPhone.AutoSize = true;
            this.lblPhone.Location = new System.Drawing.Point(111, 170);
            this.lblPhone.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Size = new System.Drawing.Size(46, 16);
            this.lblPhone.TabIndex = 6;
            this.lblPhone.Text = "Phone";
            // 
            // txtPhone
            // 
            this.txtPhone.Location = new System.Drawing.Point(324, 166);
            this.txtPhone.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(132, 22);
            this.txtPhone.TabIndex = 7;
            // 
            // lblAvailablity
            // 
            this.lblAvailablity.AutoSize = true;
            this.lblAvailablity.Location = new System.Drawing.Point(111, 226);
            this.lblAvailablity.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblAvailablity.Name = "lblAvailablity";
            this.lblAvailablity.Size = new System.Drawing.Size(75, 16);
            this.lblAvailablity.TabIndex = 8;
            this.lblAvailablity.Text = "Availability ";
            // 
            // cmbAvailability
            // 
            this.cmbAvailability.FormattingEnabled = true;
            this.cmbAvailability.Items.AddRange(new object[] {
            "Available",
            "Not Available"});
            this.cmbAvailability.Location = new System.Drawing.Point(324, 226);
            this.cmbAvailability.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cmbAvailability.Name = "cmbAvailability";
            this.cmbAvailability.Size = new System.Drawing.Size(160, 24);
            this.cmbAvailability.TabIndex = 9;
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(487, 331);
            this.btnSearch.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(100, 28);
            this.btnSearch.TabIndex = 13;
            this.btnSearch.Text = "Search ";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(624, 331);
            this.btnClear.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(100, 28);
            this.btnClear.TabIndex = 14;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // dgvMechanics
            // 
            this.dgvMechanics.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMechanics.Location = new System.Drawing.Point(607, 41);
            this.dgvMechanics.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dgvMechanics.Name = "dgvMechanics";
            this.dgvMechanics.RowHeadersWidth = 51;
            this.dgvMechanics.Size = new System.Drawing.Size(405, 201);
            this.dgvMechanics.TabIndex = 15;
            this.dgvMechanics.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvMechanics_CellClick);
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(77, 331);
            this.btnAdd.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(100, 28);
            this.btnAdd.TabIndex = 16;
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.Location = new System.Drawing.Point(220, 331);
            this.btnUpdate.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(100, 28);
            this.btnUpdate.TabIndex = 17;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btndelete
            // 
            this.btndelete.Location = new System.Drawing.Point(357, 331);
            this.btndelete.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btndelete.Name = "btndelete";
            this.btndelete.Size = new System.Drawing.Size(100, 28);
            this.btndelete.TabIndex = 18;
            this.btndelete.Text = "Delete";
            this.btndelete.UseVisualStyleBackColor = true;
            this.btndelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // MechanicForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1067, 554);
            this.Controls.Add(this.btndelete);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.dgvMechanics);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.cmbAvailability);
            this.Controls.Add(this.lblAvailablity);
            this.Controls.Add(this.txtPhone);
            this.Controls.Add(this.lblPhone);
            this.Controls.Add(this.txtMechanicName);
            this.Controls.Add(this.lblMechanicName);
            this.Controls.Add(this.txtMechanicID);
            this.Controls.Add(this.lblMechanicID);
            this.Controls.Add(this.label1);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "MechanicForm";
            this.Text = "MechanicForm";
            this.Load += new System.EventHandler(this.MechanicForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMechanics)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblMechanicID;
        private System.Windows.Forms.TextBox txtMechanicID;
        private System.Windows.Forms.Label lblMechanicName;
        private System.Windows.Forms.TextBox txtMechanicName;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Label lblAvailablity;
        private System.Windows.Forms.ComboBox cmbAvailability;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.DataGridView dgvMechanics;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btndelete;
    }
}