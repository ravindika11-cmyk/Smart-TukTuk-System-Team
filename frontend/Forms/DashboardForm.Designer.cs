using System.Drawing;
using System.Windows.Forms;
namespace SmartTukTukSystem.Forms
{
    partial class DashboardForm
    {
        private System.ComponentModel.IContainer components;
        private Label lblTitle, label1;
        private Button btnCustomers, btnVehicles, btnMechanics, btnBreakdowns, btnInventory, btnBilling, button1;
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }
        private void InitializeComponent()
        {
            SuspendLayout();
            AutoScaleDimensions = new SizeF(96F,96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(1120,650);
            MinimumSize = new Size(1000,650);
            BackColor = Color.FromArgb(11,23,38);
            ForeColor = Color.White;
            Font = new Font("Segoe UI",10F);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Smart TukTuk | Dashboard";
            Name = "DashboardForm";
            var sidebar = new Panel { Dock = DockStyle.Left, Width = 235, BackColor = Color.FromArgb(22,38,56) };
            sidebar.Controls.Add(new Label { Text = "SMART TUKTUK", Location = new Point(20,30), AutoSize = true, Font = new Font("Segoe UI",17F,FontStyle.Bold), ForeColor = Color.FromArgb(255,145,0) });
            sidebar.Controls.Add(new Label { Text = "Service & Breakdown", Location = new Point(20,68), AutoSize = true, ForeColor = Color.FromArgb(173,188,205), UseMnemonic = false });
            sidebar.Controls.Add(new Label { Text = "WORKSPACE", Location = new Point(20,130), AutoSize = true, ForeColor = Color.FromArgb(173,188,205) });
            sidebar.Controls.Add(new Label { Text = "  Dashboard", Location = new Point(12,160), Size = new Size(210,46), TextAlign = ContentAlignment.MiddleLeft, BackColor = Color.FromArgb(255,145,0), ForeColor = Color.FromArgb(11,23,38), Font = new Font("Segoe UI",12F,FontStyle.Bold) });
            button1 = new Button { Text = "Sign out", Location = new Point(20,570), Size = new Size(195,42), Anchor = AnchorStyles.Left | AnchorStyles.Bottom, FlatStyle = FlatStyle.Flat, ForeColor = Color.White, Cursor = Cursors.Hand };
            button1.Click += btnLogout_Click;
            sidebar.Controls.Add(button1);
            var body = new Panel { Dock = DockStyle.Fill, Padding = new Padding(28), AutoScroll = true };
            label1 = new Label { Text = "Dashboard", Location = new Point(28,25), AutoSize = true, Font = new Font("Segoe UI",28F,FontStyle.Bold) };
            lblTitle = new Label { Location = new Point(30,86), AutoSize = true, ForeColor = Color.FromArgb(173,188,205) };
            body.Controls.Add(label1);
            body.Controls.Add(lblTitle);
            body.Controls.Add(new Label { Text = "Management modules", Location = new Point(30,150), AutoSize = true, Font = new Font("Segoe UI",16F,FontStyle.Bold) });
            var modules = new FlowLayoutPanel { Location = new Point(28,195), Size = new Size(810,410), Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom, AutoScroll = true };
            btnCustomers = new Button { Name = "btnCustomers", Text = "Customers\r\n\r\nManage customer records   →", Size = new Size(250,145), Margin = new Padding(0,0,15,15), BackColor = Color.FromArgb(22,38,56), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI",12F,FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(14), Cursor = Cursors.Hand, UseVisualStyleBackColor = false };
            btnCustomers.FlatAppearance.BorderColor = Color.FromArgb(71,85,105);
            btnCustomers.FlatAppearance.MouseOverBackColor = Color.FromArgb(44,59,77);
            btnCustomers.Click += btnCustomers_Click;
            modules.Controls.Add(btnCustomers);
            btnVehicles = new Button { Name = "btnVehicles", Text = "Vehicles\r\n\r\nManage registered vehicles   →", Size = new Size(250,145), Margin = new Padding(0,0,15,15), BackColor = Color.FromArgb(22,38,56), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI",12F,FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(14), Cursor = Cursors.Hand, UseVisualStyleBackColor = false };
            btnVehicles.FlatAppearance.BorderColor = Color.FromArgb(71,85,105);
            btnVehicles.FlatAppearance.MouseOverBackColor = Color.FromArgb(44,59,77);
            btnVehicles.Click += btnVehicles_Click;
            modules.Controls.Add(btnVehicles);
            btnMechanics = new Button { Name = "btnMechanics", Text = "Mechanics\r\n\r\nManage workshop staff   →", Size = new Size(250,145), Margin = new Padding(0,0,15,15), BackColor = Color.FromArgb(22,38,56), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI",12F,FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(14), Cursor = Cursors.Hand, UseVisualStyleBackColor = false };
            btnMechanics.FlatAppearance.BorderColor = Color.FromArgb(71,85,105);
            btnMechanics.FlatAppearance.MouseOverBackColor = Color.FromArgb(44,59,77);
            btnMechanics.Click += btnMechanics_Click;
            modules.Controls.Add(btnMechanics);
            btnBreakdowns = new Button { Name = "btnBreakdowns", Text = "Breakdowns\r\n\r\nManage breakdown requests   →", Size = new Size(250,145), Margin = new Padding(0,0,15,15), BackColor = Color.FromArgb(22,38,56), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI",12F,FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(14), Cursor = Cursors.Hand, UseVisualStyleBackColor = false };
            btnBreakdowns.FlatAppearance.BorderColor = Color.FromArgb(71,85,105);
            btnBreakdowns.FlatAppearance.MouseOverBackColor = Color.FromArgb(44,59,77);
            btnBreakdowns.Click += btnBreakdowns_Click;
            modules.Controls.Add(btnBreakdowns);
            btnInventory = new Button { Name = "btnInventory", Text = "Inventory\r\n\r\nManage parts and stock   →", Size = new Size(250,145), Margin = new Padding(0,0,15,15), BackColor = Color.FromArgb(22,38,56), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI",12F,FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(14), Cursor = Cursors.Hand, UseVisualStyleBackColor = false };
            btnInventory.FlatAppearance.BorderColor = Color.FromArgb(71,85,105);
            btnInventory.FlatAppearance.MouseOverBackColor = Color.FromArgb(44,59,77);
            btnInventory.Click += btnInventory_Click;
            modules.Controls.Add(btnInventory);
            btnBilling = new Button { Name = "btnBilling", Text = "Billing\r\n\r\nManage invoices   →", Size = new Size(250,145), Margin = new Padding(0,0,15,15), BackColor = Color.FromArgb(22,38,56), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI",12F,FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(14), Cursor = Cursors.Hand, UseVisualStyleBackColor = false };
            btnBilling.FlatAppearance.BorderColor = Color.FromArgb(71,85,105);
            btnBilling.FlatAppearance.MouseOverBackColor = Color.FromArgb(44,59,77);
            btnBilling.Click += btnBilling_Click;
            modules.Controls.Add(btnBilling);
            body.Controls.Add(modules);
            Controls.Add(body);
            Controls.Add(sidebar);
            Load += DashboardForm_Load;
            ResumeLayout(false);
        }
    }
}
