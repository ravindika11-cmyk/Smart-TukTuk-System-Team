namespace SmartTukTukSystem
{
    partial class LoginForm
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
            this.lblUsername = new System.Windows.Forms.Label();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.btnLogin = new System.Windows.Forms.Button();
            this.btnCustomerPortal = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            this.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.ForeColor = System.Drawing.Color.White;
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Smart TukTuk | Staff Login";
            this.Name = "LoginForm";
            this.DoubleBuffered = true;
            this.label1.Text = "SMART TUKTUK";
            this.label1.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(245, 158, 11);
            this.label1.Location = new System.Drawing.Point(40, 100);
            this.label1.AutoSize = true;
            this.label2.Text = "Service & Breakdown\r\nManagement System\r\n\r\nManage. Maintain. Move forward.";
            this.label2.Font = new System.Drawing.Font("Segoe UI", 17F);
            this.label2.Location = new System.Drawing.Point(40, 175);
            this.label2.Size = new System.Drawing.Size(440, 200);
            this.lblUsername.Text = "Username";
            this.lblUsername.Location = new System.Drawing.Point(555, 180);
            this.lblUsername.AutoSize = true;
            this.lblUsername.Click += new System.EventHandler(this.lblUsername_Click);
            this.txtUsername.Location = new System.Drawing.Point(555, 210);
            this.txtUsername.Size = new System.Drawing.Size(375, 34);
            this.txtUsername.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.txtUsername.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.txtUsername.ForeColor = System.Drawing.Color.White;
            this.txtUsername.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtUsername.TabIndex = 0;
            this.lblPassword.Text = "Password";
            this.lblPassword.Location = new System.Drawing.Point(555, 270);
            this.lblPassword.AutoSize = true;
            this.txtPassword.Location = new System.Drawing.Point(555, 300);
            this.txtPassword.Size = new System.Drawing.Size(375, 34);
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.txtPassword.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.txtPassword.ForeColor = System.Drawing.Color.White;
            this.txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPassword.UseSystemPasswordChar = true;
            this.txtPassword.TabIndex = 1;
            this.txtPassword.TextChanged += new System.EventHandler(this.txtPassword_TextChanged);
            this.btnLogin.Text = "Sign in";
            this.btnLogin.Location = new System.Drawing.Point(555, 365);
            this.btnLogin.Size = new System.Drawing.Size(375, 48);
            this.btnLogin.BackColor = System.Drawing.Color.FromArgb(245, 158, 11);
            this.btnLogin.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogin.FlatAppearance.BorderSize = 0;
            this.btnLogin.UseVisualStyleBackColor = false;
            this.btnLogin.TabIndex = 2;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            this.btnCustomerPortal.Text = "Customer Portal";
            this.btnCustomerPortal.Location = new System.Drawing.Point(555, 430);
            this.btnCustomerPortal.Size = new System.Drawing.Size(375, 48);
            this.btnCustomerPortal.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnCustomerPortal.ForeColor = System.Drawing.Color.White;
            this.btnCustomerPortal.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCustomerPortal.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.btnCustomerPortal.UseVisualStyleBackColor = false;
            this.btnCustomerPortal.TabIndex = 3;
            this.btnCustomerPortal.Click += new System.EventHandler(this.btnCustomerPortal_Click);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lblUsername);
            this.Controls.Add(this.txtUsername);
            this.Controls.Add(this.lblPassword);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.btnLogin);
            this.Controls.Add(this.btnCustomerPortal);
            this.AcceptButton = this.btnLogin;
            this.Load += new System.EventHandler(this.LoginForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Button btnCustomerPortal;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
    }
}