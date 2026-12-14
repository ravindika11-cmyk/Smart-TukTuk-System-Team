using System.Drawing;
using System.Windows.Forms;
namespace SmartTukTukSystem.Forms
{
 partial class CustomerDashboardForm
 {
  private System.ComponentModel.IContainer components;
  private Label lblWelcome,lblPhoneTitle,lblAddressTitle,lblVehicleTitle,lblInvoicesRitle,lblAddress,lblPhone;
  private DataGridView dgvVehicles,dgvInvoices;
  private Button btnLogout;
  protected override void Dispose(bool disposing) { if(disposing && components!=null) components.Dispose(); base.Dispose(disposing); }
  private void InitializeComponent()
  {
   SuspendLayout();
   AutoScaleDimensions=new SizeF(96F,96F); AutoScaleMode=AutoScaleMode.Dpi;
   ClientSize=new Size(1120,710); MinimumSize=new Size(1000,690);
   BackColor=Color.FromArgb(11,23,38); ForeColor=Color.White; Font=new Font("Segoe UI",10F);
   StartPosition=FormStartPosition.CenterScreen; Text="Smart TukTuk | Customer Dashboard"; Name="CustomerDashboardForm";
   var root=new TableLayoutPanel { Dock=DockStyle.Fill,ColumnCount=2,RowCount=1,Margin=new Padding(0) };
   root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,225)); root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));
   var side=new TableLayoutPanel { Dock=DockStyle.Fill,ColumnCount=1,RowCount=4,Padding=new Padding(15),Margin=new Padding(0),BackColor=Color.FromArgb(22,38,56) };
   side.RowStyles.Add(new RowStyle(SizeType.Absolute,100)); side.RowStyles.Add(new RowStyle(SizeType.Absolute,48)); side.RowStyles.Add(new RowStyle(SizeType.Percent,100)); side.RowStyles.Add(new RowStyle(SizeType.Absolute,50));
   side.Controls.Add(new Label { Text="SMART TUKTUK\r\nCUSTOMER PORTAL",Dock=DockStyle.Fill,Font=new Font("Segoe UI",14F,FontStyle.Bold),ForeColor=Color.FromArgb(255,145,0),TextAlign=ContentAlignment.MiddleLeft },0,0);
   side.Controls.Add(new Label { Text="  MY DASHBOARD",Dock=DockStyle.Fill,BackColor=Color.FromArgb(255,145,0),ForeColor=Color.FromArgb(11,23,38),TextAlign=ContentAlignment.MiddleLeft,Font=new Font("Segoe UI",11F,FontStyle.Bold) },0,1);
   var profile=new FlowLayoutPanel { Dock=DockStyle.Top,Height=280,FlowDirection=FlowDirection.TopDown,WrapContents=false,AutoScroll=true,Padding=new Padding(10,14,10,10),BackColor=Color.FromArgb(30,48,67),Margin=new Padding(3,16,3,16) };
   profile.Controls.Add(new Label { Text="\uE77B",Font=new Font("Segoe MDL2 Assets",30F),ForeColor=Color.FromArgb(255,145,0),Size=new Size(160,56),Margin=new Padding(0),TextAlign=ContentAlignment.MiddleCenter });
   profile.Controls.Add(new Label { Text="MY PROFILE",Size=new Size(160,28),Margin=new Padding(0),TextAlign=ContentAlignment.MiddleCenter,ForeColor=Color.FromArgb(255,145,0),Font=new Font("Segoe UI",11F,FontStyle.Bold) });
   lblPhone=new Label { Text="Phone",AutoSize=true,Margin=new Padding(3,20,3,4),ForeColor=Color.FromArgb(173,188,205) };
   lblPhoneTitle=new Label { Text="—",AutoSize=true,MaximumSize=new Size(150,0) }; lblPhoneTitle.Click+=lblPhone_Click;
   lblAddress=new Label { Text="Address",AutoSize=true,Margin=new Padding(3,20,3,4),ForeColor=Color.FromArgb(173,188,205) };
   lblAddressTitle=new Label { Text="—",AutoSize=true,MaximumSize=new Size(150,0) }; lblAddressTitle.Click+=lblAddress_Click;
   profile.Controls.AddRange(new Control[]{lblPhone,lblPhoneTitle,lblAddress,lblAddressTitle}); profile.Resize+=(sender,args)=>{for(int i=0;i<2;i++) profile.Controls[i].Width=System.Math.Max(1,profile.ClientSize.Width-profile.Padding.Horizontal);}; side.Controls.Add(profile,0,2);
   btnLogout=new Button { Text="Sign out",Dock=DockStyle.Fill,FlatStyle=FlatStyle.Flat,Cursor=Cursors.Hand }; btnLogout.Click+=btnLogout_Click; side.Controls.Add(btnLogout,0,3);
   var body=new TableLayoutPanel { Dock=DockStyle.Fill,ColumnCount=1,RowCount=5,Padding=new Padding(24),Margin=new Padding(0) };
   body.RowStyles.Add(new RowStyle(SizeType.Absolute,76)); body.RowStyles.Add(new RowStyle(SizeType.Absolute,132)); body.RowStyles.Add(new RowStyle(SizeType.Absolute,88)); body.RowStyles.Add(new RowStyle(SizeType.Percent,50)); body.RowStyles.Add(new RowStyle(SizeType.Percent,50));
   var header=new Panel { Dock=DockStyle.Fill };
   lblWelcome=new Label { Text="Welcome",Font=new Font("Segoe UI",24F,FontStyle.Bold),Dock=DockStyle.Top,Height=42,AutoEllipsis=true,UseMnemonic=false };
   header.Controls.Add(new Label { Text="Your vehicles and service invoices, in one place.",Dock=DockStyle.Bottom,Height=25,ForeColor=Color.FromArgb(173,188,205) }); header.Controls.Add(lblWelcome); body.Controls.Add(header,0,0);
   var banner=new TableLayoutPanel { Dock=DockStyle.Fill,ColumnCount=2,RowCount=1,BackColor=Color.FromArgb(22,38,56),Margin=new Padding(0,0,0,12) };
   banner.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,52)); banner.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,48));
   var bannerText=new Panel { Dock=DockStyle.Fill,Margin=new Padding(0) }; bannerText.Controls.Add(new Label { Text="Your journey. Our care.",Location=new Point(20,22),AutoSize=true,Font=new Font("Segoe UI",18F,FontStyle.Bold) }); bannerText.Controls.Add(new Label { Text="Manage. Maintain. Move forward.",Location=new Point(21,59),AutoSize=true,Font=new Font("Segoe UI",11F),ForeColor=Color.FromArgb(173,188,205) }); banner.Controls.Add(bannerText,0,0);
   var art=new PictureBox { Dock=DockStyle.Right,Width=240,SizeMode=PictureBoxSizeMode.StretchImage,Margin=new Padding(0) };
   using(var stream=typeof(CustomerDashboardForm).Assembly.GetManifestResourceStream("SmartTukTukSystem.staff_login_art.jpg")) { if(stream!=null) using(var img=Image.FromStream(stream)) using(var bmp=new Bitmap(img)) art.Image=bmp.Clone(new Rectangle(0,img.Height/2,img.Width,img.Height-img.Height/2),System.Drawing.Imaging.PixelFormat.Format32bppArgb); }
   art.Disposed+=(sender,args)=>{if(art.Image!=null) art.Image.Dispose();}; banner.Controls.Add(art,1,0); body.Controls.Add(banner,0,1);
   lblVehicleTitle=new Label { Text="My Vehicles",Dock=DockStyle.Fill,Font=new Font("Segoe UI",14F,FontStyle.Bold),TextAlign=ContentAlignment.MiddleLeft };
   lblInvoicesRitle=new Label { Text="My Invoices",Dock=DockStyle.Fill,Font=new Font("Segoe UI",14F,FontStyle.Bold),TextAlign=ContentAlignment.MiddleLeft };
   dgvVehicles=CreateGrid("dgvVehicles"); dgvInvoices=CreateGrid("dgvInvoices"); dgvInvoices.CellContentClick+=dgvInvoices_CellContentClick;
   dgvVehicles.DataBindingComplete+=(sender,args)=>{RenameColumn(dgvVehicles,"RegistrationNo","Registration No.");};
   dgvInvoices.DataBindingComplete+=(sender,args)=>{RenameColumn(dgvInvoices,"ServiceCharge","Service Charge"); RenameColumn(dgvInvoices,"PartsCharge","Parts Charge"); RenameColumn(dgvInvoices,"TotalAmount","Total Amount"); RenameColumn(dgvInvoices,"InvoiceDate","Invoice Date");};
   var summary=new TableLayoutPanel { Dock=DockStyle.Fill,ColumnCount=2,RowCount=1,Margin=new Padding(0,0,0,10) };
   summary.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,50)); summary.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,50));
   var vehicleCount=SummaryCard(summary,0,"Registered vehicles");
   var invoiceCount=SummaryCard(summary,1,"Service invoices");
   dgvVehicles.DataBindingComplete+=(sender,args)=>vehicleCount.Text=dgvVehicles.Rows.Count.ToString();
   dgvInvoices.DataBindingComplete+=(sender,args)=>invoiceCount.Text=dgvInvoices.Rows.Count.ToString();
   body.Controls.Add(summary,0,2);
   body.Controls.Add(CreateSection(lblVehicleTitle,dgvVehicles),0,3); body.Controls.Add(CreateSection(lblInvoicesRitle,dgvInvoices),0,4);
   EmptyMessage(dgvVehicles,"No vehicles registered yet.");
   EmptyMessage(dgvInvoices,"No invoices available yet.");
   root.Controls.Add(side,0,0); root.Controls.Add(body,1,0); Controls.Add(root); Load+=CustomerDashboardForm_Load; ResumeLayout(false);
  }
  private Label SummaryCard(TableLayoutPanel parent,int column,string title) {
   var card=new Panel { Dock=DockStyle.Fill,BackColor=Color.FromArgb(22,38,56),Margin=new Padding(0,0,8,0) };
   card.Controls.Add(new Label { Text=title,Location=new Point(14,9),AutoSize=true,ForeColor=Color.FromArgb(173,188,205) });
   var count=new Label { Text="—",Location=new Point(14,29),AutoSize=true,Font=new Font("Segoe UI",21F,FontStyle.Bold),ForeColor=Color.FromArgb(255,145,0) };
   var glyph=new Label { Text=column==0?"\uE804":"\uE8C7",Font=new Font("Segoe MDL2 Assets",26F),ForeColor=Color.FromArgb(255,145,0),Size=new Size(55,55),TextAlign=ContentAlignment.MiddleCenter,Anchor=AnchorStyles.Top|AnchorStyles.Right }; card.Controls.Add(glyph); card.Resize+=(sender,args)=>glyph.Location=new Point(System.Math.Max(0,card.ClientSize.Width-68),10); glyph.Location=new Point(System.Math.Max(0,card.ClientSize.Width-68),10);
   card.Controls.Add(count); parent.Controls.Add(card,column,0); return count;
  }
  private void EmptyMessage(DataGridView grid,string message) {
   grid.Paint+=(sender,args)=>{
    if(grid.DataSource==null || grid.Rows.Count!=0) return;
    var area=new Rectangle(0,grid.ColumnHeadersHeight,grid.ClientSize.Width,System.Math.Max(0,grid.ClientSize.Height-grid.ColumnHeadersHeight));
    if(area.Height>=48) { using(var iconFont=new Font("Segoe MDL2 Assets",16F)) TextRenderer.DrawText(args.Graphics,grid==dgvVehicles?"\uE804":"\uE8C7",iconFont,new Rectangle(0,area.Y,area.Width,area.Height/2),Color.FromArgb(255,145,0),TextFormatFlags.HorizontalCenter|TextFormatFlags.Bottom); area.Y+=area.Height/2; area.Height-=area.Height/2; }
    TextRenderer.DrawText(args.Graphics,message,grid.Font,area,Color.FromArgb(173,188,205),TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter);
   };
   grid.DataBindingComplete+=(sender,args)=>grid.Invalidate();
  }
  private void RenameColumn(DataGridView grid,string name,string title) { if(grid.Columns.Contains(name)) grid.Columns[name].HeaderText=title; }
  private TableLayoutPanel CreateSection(Label title,DataGridView grid) {
   var panel=new TableLayoutPanel { Dock=DockStyle.Fill,ColumnCount=1,RowCount=2,Padding=new Padding(12),Margin=new Padding(0,0,0,10),BackColor=Color.FromArgb(22,38,56) };
   panel.RowStyles.Add(new RowStyle(SizeType.Absolute,34)); panel.RowStyles.Add(new RowStyle(SizeType.Percent,100)); panel.Controls.Add(title,0,0); panel.Controls.Add(grid,0,1); return panel;
  }
  private DataGridView CreateGrid(string name) {
   var grid=new DataGridView { Name=name,Dock=DockStyle.Fill,ReadOnly=true,AllowUserToAddRows=false,AllowUserToDeleteRows=false,RowHeadersVisible=false,AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill,BackgroundColor=Color.FromArgb(22,38,56),BorderStyle=BorderStyle.None,GridColor=Color.FromArgb(44,59,77),EnableHeadersVisualStyles=false,SelectionMode=DataGridViewSelectionMode.FullRowSelect,ColumnHeadersHeight=32,ColumnHeadersHeightSizeMode=DataGridViewColumnHeadersHeightSizeMode.DisableResizing };
   grid.ColumnHeadersBorderStyle=DataGridViewHeaderBorderStyle.Single; grid.CellBorderStyle=DataGridViewCellBorderStyle.SingleHorizontal; grid.ColumnHeadersDefaultCellStyle=new DataGridViewCellStyle { BackColor=Color.FromArgb(30,48,67),ForeColor=Color.FromArgb(255,145,0),Font=new Font("Segoe UI",10F,FontStyle.Bold) };
   grid.DefaultCellStyle=new DataGridViewCellStyle { BackColor=Color.FromArgb(22,38,56),ForeColor=Color.White,SelectionBackColor=Color.FromArgb(60,76,94),SelectionForeColor=Color.White };
   grid.AlternatingRowsDefaultCellStyle.BackColor=Color.FromArgb(26,43,61); grid.RowTemplate.Height=30; return grid;
  }
 }
}
