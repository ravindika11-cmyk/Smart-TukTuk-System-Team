using System.Drawing;
using System.Windows.Forms;
namespace SmartTukTukSystem.Forms {
partial class DashboardForm {
private System.ComponentModel.IContainer components;
private Label lblTitle, label1;
private readonly System.Collections.Generic.Dictionary<Button,string> moduleCounts = new System.Collections.Generic.Dictionary<Button,string>();
private Button btnCustomers, btnVehicles, btnMechanics, btnBreakdowns, btnInventory, btnBilling, button1;
protected override void Dispose(bool disposing) { if(disposing && components != null) components.Dispose(); base.Dispose(disposing); }
private void InitializeComponent() {
SuspendLayout();
AutoScaleDimensions = new SizeF(96F,96F); AutoScaleMode = AutoScaleMode.Dpi;
ClientSize = new Size(1120,650); MinimumSize = new Size(1000,650);
BackColor = Color.FromArgb(11,23,38); ForeColor = Color.White; Font = new Font("Segoe UI",10F);
StartPosition = FormStartPosition.CenterScreen; Text = "Smart TukTuk | Dashboard"; Name = "DashboardForm";
var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Margin = new Padding(0) };
root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,225)); root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));
var side = new TableLayoutPanel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(22,38,56), ColumnCount=1, RowCount=3, Margin=new Padding(0), Padding=new Padding(15) };
side.RowStyles.Add(new RowStyle(SizeType.Absolute,110)); side.RowStyles.Add(new RowStyle(SizeType.Percent,100)); side.RowStyles.Add(new RowStyle(SizeType.Absolute,50));
side.Controls.Add(new Label { Text="SMART TUKTUK\r\nWORKSHOP", Dock=DockStyle.Fill, Font=new Font("Segoe UI",14F,FontStyle.Bold), ForeColor=Color.FromArgb(255,145,0), UseMnemonic=false, TextAlign=ContentAlignment.MiddleLeft },0,0);
var nav = new FlowLayoutPanel { Dock=DockStyle.Fill, FlowDirection=FlowDirection.TopDown, WrapContents=false, AutoScroll=true };
nav.Controls.Add(new Label { Text="  DASHBOARD", Size=new Size(180,42), BackColor=Color.FromArgb(255,145,0), ForeColor=Color.FromArgb(11,23,38), TextAlign=ContentAlignment.MiddleLeft, Font=new Font("Segoe UI",11F,FontStyle.Bold) });
side.Controls.Add(nav,0,1);
button1=new Button { Text="Sign out", Dock=DockStyle.Fill, FlatStyle=FlatStyle.Flat, ForeColor=Color.White, Cursor=Cursors.Hand }; button1.Click+=btnLogout_Click; side.Controls.Add(button1,0,2);
var body=new TableLayoutPanel { Dock=DockStyle.Fill, ColumnCount=1, RowCount=3, Padding=new Padding(24), Margin=new Padding(0) };
body.RowStyles.Add(new RowStyle(SizeType.Absolute,80)); body.RowStyles.Add(new RowStyle(SizeType.Absolute,145)); body.RowStyles.Add(new RowStyle(SizeType.Percent,100));
var header=new Panel { Dock=DockStyle.Fill };
label1=new Label { Text="Dashboard", Font=new Font("Segoe UI",26F,FontStyle.Bold), AutoSize=true, Location=new Point(0,0) };
lblTitle=new Label { AutoSize=true, Location=new Point(2,48), ForeColor=Color.FromArgb(173,188,205) }; header.Controls.Add(label1); header.Controls.Add(lblTitle); body.Controls.Add(header,0,0);
var banner=new TableLayoutPanel { Dock=DockStyle.Fill, ColumnCount=2, RowCount=1, BackColor=Color.FromArgb(22,38,56), Margin=new Padding(0,0,0,15) };
banner.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,68)); banner.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,32));
banner.Controls.Add(new Label { Text="Welcome to your workspace\r\n\r\nManage. Maintain. Move forward.", Dock=DockStyle.Fill, Padding=new Padding(18), TextAlign=ContentAlignment.MiddleLeft, Font=new Font("Segoe UI",14F,FontStyle.Bold) },0,0);
var art=new PictureBox { Dock=DockStyle.Fill, SizeMode=PictureBoxSizeMode.Zoom };
using(var stream=typeof(DashboardForm).Assembly.GetManifestResourceStream("SmartTukTukSystem.staff_login_art.jpg")) { if(stream!=null) using(var img=Image.FromStream(stream)) { var crop=new Rectangle(0,img.Height/2,img.Width,img.Height-img.Height/2); using(var bmp=new Bitmap(img)) art.Image=bmp.Clone(crop,System.Drawing.Imaging.PixelFormat.Format32bppArgb); } }
art.Disposed += (sender,args)=> { if(art.Image!=null) art.Image.Dispose(); }; banner.Controls.Add(art,1,0); body.Controls.Add(banner,0,1);
var grid=new TableLayoutPanel { Dock=DockStyle.Fill, ColumnCount=3, RowCount=2, Margin=new Padding(0) };
for(int i=0;i<3;i++) grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100F/3)); for(int i=0;i<2;i++) grid.RowStyles.Add(new RowStyle(SizeType.Percent,50));
btnCustomers=new Button { Name="btnCustomers", Text="Customers", Dock=DockStyle.Fill, Margin=new Padding(0,0,10,10), Padding=new Padding(12), BackColor=Color.FromArgb(22,38,56), ForeColor=Color.White, FlatStyle=FlatStyle.Flat, Font=new Font("Segoe UI",11F,FontStyle.Bold), TextAlign=ContentAlignment.MiddleLeft, Cursor=Cursors.Hand, UseVisualStyleBackColor=false }; btnCustomers.FlatAppearance.BorderColor=Color.FromArgb(71,85,105); btnCustomers.FlatAppearance.MouseOverBackColor=Color.FromArgb(44,59,77); btnCustomers.Click+=btnCustomers_Click; grid.Controls.Add(btnCustomers,0,0); StyleModule(btnCustomers, "Customers", "Customer records", "\uE716"); moduleCounts.Add(btnCustomers, "Customers");
var navCustomers=new Button { Text="Customers", Size=new Size(180,38), FlatStyle=FlatStyle.Flat, TextAlign=ContentAlignment.MiddleLeft, ForeColor=Color.White, Cursor=Cursors.Hand }; navCustomers.FlatAppearance.BorderSize=0; navCustomers.FlatAppearance.MouseOverBackColor=Color.FromArgb(44,59,77); navCustomers.Click+=btnCustomers_Click; nav.Controls.Add(navCustomers); btnCustomers.VisibleChanged+=(sender,args)=>navCustomers.Visible=btnCustomers.Visible;
btnVehicles=new Button { Name="btnVehicles", Text="Vehicles", Dock=DockStyle.Fill, Margin=new Padding(0,0,10,10), Padding=new Padding(12), BackColor=Color.FromArgb(22,38,56), ForeColor=Color.White, FlatStyle=FlatStyle.Flat, Font=new Font("Segoe UI",11F,FontStyle.Bold), TextAlign=ContentAlignment.MiddleLeft, Cursor=Cursors.Hand, UseVisualStyleBackColor=false }; btnVehicles.FlatAppearance.BorderColor=Color.FromArgb(71,85,105); btnVehicles.FlatAppearance.MouseOverBackColor=Color.FromArgb(44,59,77); btnVehicles.Click+=btnVehicles_Click; grid.Controls.Add(btnVehicles,1,0); StyleModule(btnVehicles, "Vehicles", "Registered vehicles", "\uE804"); moduleCounts.Add(btnVehicles, "Vehicles");
var navVehicles=new Button { Text="Vehicles", Size=new Size(180,38), FlatStyle=FlatStyle.Flat, TextAlign=ContentAlignment.MiddleLeft, ForeColor=Color.White, Cursor=Cursors.Hand }; navVehicles.FlatAppearance.BorderSize=0; navVehicles.FlatAppearance.MouseOverBackColor=Color.FromArgb(44,59,77); navVehicles.Click+=btnVehicles_Click; nav.Controls.Add(navVehicles); btnVehicles.VisibleChanged+=(sender,args)=>navVehicles.Visible=btnVehicles.Visible;
btnMechanics=new Button { Name="btnMechanics", Text="Mechanics", Dock=DockStyle.Fill, Margin=new Padding(0,0,10,10), Padding=new Padding(12), BackColor=Color.FromArgb(22,38,56), ForeColor=Color.White, FlatStyle=FlatStyle.Flat, Font=new Font("Segoe UI",11F,FontStyle.Bold), TextAlign=ContentAlignment.MiddleLeft, Cursor=Cursors.Hand, UseVisualStyleBackColor=false }; btnMechanics.FlatAppearance.BorderColor=Color.FromArgb(71,85,105); btnMechanics.FlatAppearance.MouseOverBackColor=Color.FromArgb(44,59,77); btnMechanics.Click+=btnMechanics_Click; grid.Controls.Add(btnMechanics,2,0); StyleModule(btnMechanics, "Mechanics", "Workshop staff", "\uE90F"); moduleCounts.Add(btnMechanics, "Mechanics");
var navMechanics=new Button { Text="Mechanics", Size=new Size(180,38), FlatStyle=FlatStyle.Flat, TextAlign=ContentAlignment.MiddleLeft, ForeColor=Color.White, Cursor=Cursors.Hand }; navMechanics.FlatAppearance.BorderSize=0; navMechanics.FlatAppearance.MouseOverBackColor=Color.FromArgb(44,59,77); navMechanics.Click+=btnMechanics_Click; nav.Controls.Add(navMechanics); btnMechanics.VisibleChanged+=(sender,args)=>navMechanics.Visible=btnMechanics.Visible;
btnBreakdowns=new Button { Name="btnBreakdowns", Text="Breakdowns", Dock=DockStyle.Fill, Margin=new Padding(0,0,10,10), Padding=new Padding(12), BackColor=Color.FromArgb(22,38,56), ForeColor=Color.White, FlatStyle=FlatStyle.Flat, Font=new Font("Segoe UI",11F,FontStyle.Bold), TextAlign=ContentAlignment.MiddleLeft, Cursor=Cursors.Hand, UseVisualStyleBackColor=false }; btnBreakdowns.FlatAppearance.BorderColor=Color.FromArgb(71,85,105); btnBreakdowns.FlatAppearance.MouseOverBackColor=Color.FromArgb(44,59,77); btnBreakdowns.Click+=btnBreakdowns_Click; grid.Controls.Add(btnBreakdowns,0,1); StyleModule(btnBreakdowns, "Breakdowns", "Service requests", "\uE7BA"); moduleCounts.Add(btnBreakdowns, "BreakdownTickets");
var navBreakdowns=new Button { Text="Breakdowns", Size=new Size(180,38), FlatStyle=FlatStyle.Flat, TextAlign=ContentAlignment.MiddleLeft, ForeColor=Color.White, Cursor=Cursors.Hand }; navBreakdowns.FlatAppearance.BorderSize=0; navBreakdowns.FlatAppearance.MouseOverBackColor=Color.FromArgb(44,59,77); navBreakdowns.Click+=btnBreakdowns_Click; nav.Controls.Add(navBreakdowns); btnBreakdowns.VisibleChanged+=(sender,args)=>navBreakdowns.Visible=btnBreakdowns.Visible;
btnInventory=new Button { Name="btnInventory", Text="Inventory", Dock=DockStyle.Fill, Margin=new Padding(0,0,10,10), Padding=new Padding(12), BackColor=Color.FromArgb(22,38,56), ForeColor=Color.White, FlatStyle=FlatStyle.Flat, Font=new Font("Segoe UI",11F,FontStyle.Bold), TextAlign=ContentAlignment.MiddleLeft, Cursor=Cursors.Hand, UseVisualStyleBackColor=false }; btnInventory.FlatAppearance.BorderColor=Color.FromArgb(71,85,105); btnInventory.FlatAppearance.MouseOverBackColor=Color.FromArgb(44,59,77); btnInventory.Click+=btnInventory_Click; grid.Controls.Add(btnInventory,1,1); StyleModule(btnInventory, "Inventory", "Parts and stock", "\uE7B8"); moduleCounts.Add(btnInventory, "Inventory");
var navInventory=new Button { Text="Inventory", Size=new Size(180,38), FlatStyle=FlatStyle.Flat, TextAlign=ContentAlignment.MiddleLeft, ForeColor=Color.White, Cursor=Cursors.Hand }; navInventory.FlatAppearance.BorderSize=0; navInventory.FlatAppearance.MouseOverBackColor=Color.FromArgb(44,59,77); navInventory.Click+=btnInventory_Click; nav.Controls.Add(navInventory); btnInventory.VisibleChanged+=(sender,args)=>navInventory.Visible=btnInventory.Visible;
btnBilling=new Button { Name="btnBilling", Text="Billing", Dock=DockStyle.Fill, Margin=new Padding(0,0,10,10), Padding=new Padding(12), BackColor=Color.FromArgb(22,38,56), ForeColor=Color.White, FlatStyle=FlatStyle.Flat, Font=new Font("Segoe UI",11F,FontStyle.Bold), TextAlign=ContentAlignment.MiddleLeft, Cursor=Cursors.Hand, UseVisualStyleBackColor=false }; btnBilling.FlatAppearance.BorderColor=Color.FromArgb(71,85,105); btnBilling.FlatAppearance.MouseOverBackColor=Color.FromArgb(44,59,77); btnBilling.Click+=btnBilling_Click; grid.Controls.Add(btnBilling,2,1); StyleModule(btnBilling, "Billing", "Invoices and payments", "\uE8C7"); moduleCounts.Add(btnBilling, "Invoices");
var navBilling=new Button { Text="Billing", Size=new Size(180,38), FlatStyle=FlatStyle.Flat, TextAlign=ContentAlignment.MiddleLeft, ForeColor=Color.White, Cursor=Cursors.Hand }; navBilling.FlatAppearance.BorderSize=0; navBilling.FlatAppearance.MouseOverBackColor=Color.FromArgb(44,59,77); navBilling.Click+=btnBilling_Click; nav.Controls.Add(navBilling); btnBilling.VisibleChanged+=(sender,args)=>navBilling.Visible=btnBilling.Visible;
body.Controls.Add(grid,0,2); root.Controls.Add(side,0,0); root.Controls.Add(body,1,0); Controls.Add(root); Load+=DashboardForm_Load; Shown += (sender,args) => RefreshModuleCounts(); ResumeLayout(false);
}
private void StyleModule(Button button, string title, string description, string glyph)
{
    button.AccessibleName = title;
    button.Paint += (sender,args) => {
        var g=args.Graphics;
        var bg=button.ClientRectangle;
        bg.Inflate(-3,-3);
        using(var brush=new SolidBrush(button.ClientRectangle.Contains(button.PointToClient(Cursor.Position)) ? Color.FromArgb(44,59,77) : Color.FromArgb(22,38,56))) g.FillRectangle(brush,bg);
        using(var iconFont=new Font("Segoe MDL2 Assets",19F))
        using(var titleFont=new Font("Segoe UI",14F,FontStyle.Bold))
        using(var smallFont=new Font("Segoe UI",9F))
        {
            TextRenderer.DrawText(g,glyph,iconFont,new Point(14,10),Color.FromArgb(255,145,0));
            TextRenderer.DrawText(g,title,titleFont,new Rectangle(12,42,button.Width-24,30),Color.White,TextFormatFlags.EndEllipsis);
            TextRenderer.DrawText(g,description,smallFont,new Rectangle(14,73,button.Width-28,22),Color.FromArgb(173,188,205),TextFormatFlags.EndEllipsis);
            TextRenderer.DrawText(g,button.Tag as string ?? "—",smallFont,new Rectangle(14,96,button.Width-28,22),Color.FromArgb(255,145,0),TextFormatFlags.EndEllipsis);
        }
    };
    button.MouseEnter += (sender,args)=>button.Invalidate();
    button.MouseLeave += (sender,args)=>button.Invalidate();
}
private async void RefreshModuleCounts()
{
    foreach(var entry in moduleCounts)
    {
        if(!entry.Key.Visible) continue;
        try {
            var table=entry.Value;
            var count=await System.Threading.Tasks.Task.Run(() => {
                using(var con=new SmartTukTukSystem.Database.DBConnection().GetConnection())
                { con.Open(); using(var cmd=new System.Data.SqlClient.SqlCommand("SELECT COUNT(*) FROM ["+table+"]",con)) return cmd.ExecuteScalar(); }
            });
            if(IsDisposed) return;
            entry.Key.Tag=System.Convert.ToString(count)+" records";
        } catch(System.Exception) { if(IsDisposed) return; entry.Key.Tag="Count unavailable"; }
        entry.Key.Invalidate();
    }
}
}
}
