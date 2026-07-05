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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblMechanicID = new System.Windows.Forms.Label();
            this.txtMechanicID = new System.Windows.Forms.TextBox();
            this.lblMechanicName = new System.Windows.Forms.Label();
            this.txtMechanicName = new System.Windows.Forms.TextBox();
            this.lblPhone = new System.Windows.Forms.Label();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.lblAvailablity = new System.Windows.Forms.Label();
            this.cmbAvailability = new System.Windows.Forms.ComboBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btndelete = new System.Windows.Forms.Button();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.dgvMechanics = new System.Windows.Forms.DataGridView();
            this.colMechanicID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMechanicName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPhone = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAvailability = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMechanics)).BeginInit();
            this.SuspendLayout();
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(20, 22);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(265, 31);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Mechanic Management";
            //
            // lblMechanicID
            //
            this.lblMechanicID.AutoSize = true;
            this.lblMechanicID.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold);
            this.lblMechanicID.ForeColor = System.Drawing.Color.FromArgb(61, 47, 140);
            this.lblMechanicID.Location = new System.Drawing.Point(112, 89);
            this.lblMechanicID.Name = "lblMechanicID";
            this.lblMechanicID.TabIndex = 1;
            this.lblMechanicID.Text = "Mechanic ID";
            //
            // txtMechanicID
            //
            this.txtMechanicID.Font = new System.Drawing.Font("Segoe UI", 10.2F);
            this.txtMechanicID.Location = new System.Drawing.Point(222, 87);
            this.txtMechanicID.Name = "txtMechanicID";
            this.txtMechanicID.ReadOnly = true;
            this.txtMechanicID.BackColor = System.Drawing.Color.FromArgb(230, 230, 230);
            this.txtMechanicID.Size = new System.Drawing.Size(200, 25);
            this.txtMechanicID.TabIndex = 2;
            //
            // lblMechanicName
            //
            this.lblMechanicName.AutoSize = true;
            this.lblMechanicName.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold);
            this.lblMechanicName.ForeColor = System.Drawing.Color.FromArgb(61, 47, 140);
            this.lblMechanicName.Location = new System.Drawing.Point(112, 124);
            this.lblMechanicName.Name = "lblMechanicName";
            this.lblMechanicName.TabIndex = 3;
            this.lblMechanicName.Text = "Mechanic Name";
            //
            // txtMechanicName
            //
            this.txtMechanicName.Font = new System.Drawing.Font("Segoe UI", 10.2F);
            this.txtMechanicName.Location = new System.Drawing.Point(222, 122);
            this.txtMechanicName.Name = "txtMechanicName";
            this.txtMechanicName.Size = new System.Drawing.Size(200, 25);
            this.txtMechanicName.TabIndex = 4;
            //
            // lblPhone
            //
            this.lblPhone.AutoSize = true;
            this.lblPhone.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold);
            this.lblPhone.ForeColor = System.Drawing.Color.FromArgb(61, 47, 140);
            this.lblPhone.Location = new System.Drawing.Point(112, 159);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.TabIndex = 5;
            this.lblPhone.Text = "Phone";
            //
            // txtPhone
            //
            this.txtPhone.Font = new System.Drawing.Font("Segoe UI", 10.2F);
            this.txtPhone.Location = new System.Drawing.Point(222, 157);
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(200, 25);
            this.txtPhone.TabIndex = 6;
            //
            // lblAvailablity
            //
            this.lblAvailablity.AutoSize = true;
            this.lblAvailablity.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold);
            this.lblAvailablity.ForeColor = System.Drawing.Color.FromArgb(61, 47, 140);
            this.lblAvailablity.Location = new System.Drawing.Point(112, 194);
            this.lblAvailablity.Name = "lblAvailablity";
            this.lblAvailablity.TabIndex = 7;
            this.lblAvailablity.Text = "Availability";
            //
            // cmbAvailability
            //
            this.cmbAvailability.Font = new System.Drawing.Font("Segoe UI", 10.2F);
            this.cmbAvailability.FormattingEnabled = true;
            this.cmbAvailability.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAvailability.Items.AddRange(new object[] {
            "Available",
            "Not Available"});
            this.cmbAvailability.Location = new System.Drawing.Point(222, 192);
            this.cmbAvailability.Name = "cmbAvailability";
            this.cmbAvailability.Size = new System.Drawing.Size(200, 25);
            this.cmbAvailability.TabIndex = 8;
            //
            // btnAdd
            //
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(107, 92, 203);
            this.btnAdd.FlatAppearance.BorderSize = 0;
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.Location = new System.Drawing.Point(222, 240);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(90, 32);
            this.btnAdd.TabIndex = 9;
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Clic