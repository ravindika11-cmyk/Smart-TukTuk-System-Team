using System.Drawing;
using System.Windows.Forms;

namespace SmartTukTukSystem.Forms
{
    partial class CustomerLoginForm
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblUsername, lblPassword, label1, label2;
        private TextBox txtUsername, txtPassword;
        private Button btnLogin, btnRegisterLink;
        private PictureBox artwork;
        private Panel card, divider;
        private CheckBox showPassword;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (artwork != null && artwork.Image != null) artwork.Image.Dispose();
                if (components != null) components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.artwork = new PictureBox();
            this.card = new Panel();
            this.divider = new Panel();
            this.label1 = new Label();
            this.label2 = new Label();
            this.lblUsername = new Label();
            this.lblPassword = new Label();
            this.txtUsername = new TextBox();
            this.txtPassword = new TextBox();
            this.btnLogin = new Button();
            this.btnRegisterLink = new Button();
            this.showPassword = new CheckBox();
            this.SuspendLayout();
            this.card.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)this.artwork).BeginInit();
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.ClientSize = new Size(1000, 600);
            this.BackColor = Color.FromArgb(11, 23, 38);
            this.ForeColor = Color.White;
            this.Font = new Font("Segoe UI", 10F);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Smart TukTuk | Customer Login";
            this.Name = "CustomerLoginForm";
            this.DoubleBuffered = true;
            this.artwork.Location = new Point(0, 0);
            this.artwork.Size = new Size(500, 600);
            this.artwork.SizeMode = PictureBoxSizeMode.StretchImage;
            this.artwork.TabStop = false;
            this.divider.Location = new Point(500, 0);
            this.divider.Size = new Size(4, 600);
            this.divider.BackColor = Color.FromArgb(255, 145, 0);
            this.card.Location = new Point(535, 48);
            this.card.Size = new Size(430, 504);
            this.card.BackColor = Color.FromArgb(22, 38, 56);
            this.card.BorderStyle = BorderStyle.FixedSingle;
            this.label1.Text = "Welcome Back";
            this.label1.Font = new Font("Segoe UI", 25F, FontStyle.Bold);
            this.label1.Location = new Point(30, 25);
            this.label1.AutoSize = true;
            this.label2.Text = "Sign in to your customer account";
            this.label2.ForeColor = Color.FromArgb(173, 188, 205);
            this.label2.Location = new Point(34, 82);
            this.label2.AutoSize = true;
            this.lblUsername.Text = "Username";
            this.lblUsername.Location = new Point(34, 135);
            this.lblUsername.AutoSize = true;
            this.txtUsername.Location = new Point(34, 162);
            this.txtUsername.Size = new Size(360, 34);
            this.txtUsername.Font = new Font("Segoe UI", 15F);
            this.txtUsername.BackColor = Color.FromArgb(30, 48, 67);
            this.txtUsername.ForeColor = Color.White;
            this.txtUsername.BorderStyle = BorderStyle.FixedSingle;
            this.txtUsername.TabIndex = 0;
            this.lblPassword.Text = "Password";
            this.lblPassword.Location = new Point(34, 218);
            this.lblPassword.AutoSize = true;
            this.txtPassword.Location = new Point(34, 245);
            this.txtPassword.Size = new Size(360, 34);
            this.txtPassword.Font = new Font("Segoe UI", 15F);
            this.txtPassword.BackColor = Color.FromArgb(30, 48, 67);
            this.txtPassword.ForeColor = Color.White;
            this.txtPassword.BorderStyle = BorderStyle.FixedSingle;
            this.txtPassword.UseSystemPasswordChar = true;
            this.txtPassword.TabIndex = 1;
            this.showPassword.Text = "Show password";
            this.showPassword.Location = new Point(34, 288);
            this.showPassword.AutoSize = true;
            this.showPassword.ForeColor = Color.FromArgb(173, 188, 205);
            this.showPassword.TabIndex = 2;
            this.btnLogin.Text = "Sign in";
            this.btnLogin.Location = new Point(34, 330);
            this.btnLogin.Size = new Size(360, 50);
            this.btnLogin.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            this.btnLogin.BackColor = Color.FromArgb(255, 145, 0);
            this.btnLogin.ForeColor = Color.FromArgb(11, 23, 38);
            this.btnLogin.FlatStyle = FlatStyle.Flat;
            this.btnLogin.FlatAppearance.BorderSize = 0;
            this.btnLogin.UseVisualStyleBackColor = false;
            this.btnLogin.Cursor = Cursors.Hand;
            this.btnLogin.TabIndex = 3;
            this.btnLogin.Click += this.btnLogin_Click;
            this.btnRegisterLink.Text = "New customer? Create account";
            this.btnRegisterLink.Location = new Point(34, 400);
            this.btnRegisterLink.Size = new Size(360, 48);
            this.btnRegisterLink.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.btnRegisterLink.BackColor = Color.FromArgb(22, 38, 56);
            this.btnRegisterLink.ForeColor = Color.White;
            this.btnRegisterLink.FlatStyle = FlatStyle.Flat;
            this.btnRegisterLink.FlatAppearance.BorderColor = Color.FromArgb(120, 143, 166);
            this.btnRegisterLink.UseVisualStyleBackColor = false;
            this.btnRegisterLink.Cursor = Cursors.Hand;
            this.btnRegisterLink.TabIndex = 4;
            this.btnRegisterLink.Click += this.btnRegisterLink_Click;
            this.card.Controls.AddRange(new Control[] { this.label1, this.label2, this.lblUsername, this.txtUsername, this.lblPassword, this.txtPassword, this.showPassword, this.btnLogin, this.btnRegisterLink });
            this.Controls.AddRange(new Control[] { this.artwork, this.divider, this.card });
            this.AcceptButton = this.btnLogin;
            this.Load += this.CustomerLoginForm_Load;
            ((System.ComponentModel.ISupportInitialize)this.artwork).EndInit();
            this.card.ResumeLayout(false);
            this.card.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
