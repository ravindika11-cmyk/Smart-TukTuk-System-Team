using System.Drawing;
using System.Windows.Forms;

namespace SmartTukTukSystem.Forms
{
    partial class CustomerRegisterForm
    {
        private System.ComponentModel.IContainer components;
        private PictureBox artwork;
        private Panel card;
        private TextBox txtName, txtPhone, txtAddress, txtUsername, txtPassword;
        private Button btnRegister, btnCancel;
        private CheckBox showPassword;
        protected override void Dispose(bool disposing)
        {
            if (disposing) {
                if (artwork != null && artwork.Image != null) artwork.Image.Dispose();
                if (components != null) components.Dispose();
            }
            base.Dispose(disposing);
        }
        private void InitializeComponent()
        {
            SuspendLayout();
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(1000, 600);
            BackColor = Color.FromArgb(11,23,38);
            ForeColor = Color.White;
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Smart TukTuk | Customer Registration";
            Name = "CustomerRegisterForm";
            artwork = new PictureBox { Location = new Point(0,0), Size = new Size(500,600), SizeMode = PictureBoxSizeMode.StretchImage, TabStop = false };
            card = new Panel { Location = new Point(535,20), Size = new Size(430,560), BackColor = Color.FromArgb(22,38,56), BorderStyle = BorderStyle.FixedSingle };
            card.Controls.Add(new Label { Text = "Create Account", Font = new Font("Segoe UI",24F,FontStyle.Bold), Location = new Point(30,15), AutoSize = true });
            card.Controls.Add(new Label { Text = "Join the Smart TukTuk customer portal", ForeColor = Color.FromArgb(173,188,205), Location = new Point(34,65), AutoSize = true });
            card.Controls.Add(new Label { Text = "Full Name", Location = new Point(34,100), AutoSize = true });
            txtName = new TextBox { Name = "txtName", Location = new Point(34,122), Size = new Size(360,30), Font = new Font("Segoe UI",13F), BackColor = Color.FromArgb(30,48,67), ForeColor = Color.White, BorderStyle = BorderStyle.FixedSingle, TabIndex = 0 };
            card.Controls.Add(txtName);
            card.Controls.Add(new Label { Text = "Phone", Location = new Point(34,164), AutoSize = true });
            txtPhone = new TextBox { Name = "txtPhone", Location = new Point(34,186), Size = new Size(360,30), Font = new Font("Segoe UI",13F), BackColor = Color.FromArgb(30,48,67), ForeColor = Color.White, BorderStyle = BorderStyle.FixedSingle, TabIndex = 1 };
            card.Controls.Add(txtPhone);
            card.Controls.Add(new Label { Text = "Address", Location = new Point(34,228), AutoSize = true });
            txtAddress = new TextBox { Name = "txtAddress", Location = new Point(34,250), Size = new Size(360,30), Font = new Font("Segoe UI",13F), BackColor = Color.FromArgb(30,48,67), ForeColor = Color.White, BorderStyle = BorderStyle.FixedSingle, TabIndex = 2 };
            card.Controls.Add(txtAddress);
            card.Controls.Add(new Label { Text = "Username", Location = new Point(34,292), AutoSize = true });
            txtUsername = new TextBox { Name = "txtUsername", Location = new Point(34,314), Size = new Size(360,30), Font = new Font("Segoe UI",13F), BackColor = Color.FromArgb(30,48,67), ForeColor = Color.White, BorderStyle = BorderStyle.FixedSingle, TabIndex = 3 };
            card.Controls.Add(txtUsername);
            card.Controls.Add(new Label { Text = "Password", Location = new Point(34,356), AutoSize = true });
            txtPassword = new TextBox { Name = "txtPassword", Location = new Point(34,378), Size = new Size(360,30), Font = new Font("Segoe UI",13F), BackColor = Color.FromArgb(30,48,67), ForeColor = Color.White, BorderStyle = BorderStyle.FixedSingle, TabIndex = 4 };
            card.Controls.Add(txtPassword);
            txtPassword.UseSystemPasswordChar = true;
            txtAddress.TextChanged += txtAddress_TextChanged;
            showPassword = new CheckBox { Text = "Show password", Location = new Point(34,413), AutoSize = true, TabIndex = 5, ForeColor = Color.FromArgb(173,188,205) };
            btnRegister = new Button { Text = "Create Account", Location = new Point(34,450), Size = new Size(360,42), BackColor = Color.FromArgb(255,145,0), ForeColor = Color.FromArgb(11,23,38), FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI",12F,FontStyle.Bold), TabIndex = 6, Cursor = Cursors.Hand, UseVisualStyleBackColor = false };
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.Click += btnRegister_Click;
            btnCancel = new Button { Text = "Cancel", Location = new Point(34,503), Size = new Size(360,36), BackColor = Color.FromArgb(22,38,56), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, TabIndex = 7, Cursor = Cursors.Hand, UseVisualStyleBackColor = false };
            btnCancel.FlatAppearance.BorderColor = Color.FromArgb(120,143,166);
            btnCancel.Click += btnCancel_Click;
            card.Controls.AddRange(new Control[] { showPassword, btnRegister, btnCancel });
            Controls.AddRange(new Control[] { artwork, new Panel { Location = new Point(500,0), Size = new Size(4,600), BackColor = Color.FromArgb(255,145,0) }, card });
            AcceptButton = btnRegister;
            ResumeLayout(false);
        }
    }
}
