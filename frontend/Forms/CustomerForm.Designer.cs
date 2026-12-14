using System.Drawing;
using System.Windows.Forms;
namespace SmartTukTukSystem.Forms {
partial class CustomerForm {
private System.ComponentModel.IContainer components;
private Label lblCustomerID,lblName,lblPhone,lblAddress,label1;
private TextBox txtCustomerID,txtName,txtPhone,txtAddress;
private Button btnAdd,btnUpdate,btnDelete,btnSearch,btnClear;
private DataGridView dgvCustomers;
protected override void Dispose(bool disposing){if(disposing && components!=null) components.Dispose();base.Dispose(disposing);}
private void InitializeComponent(){
SuspendLayout();
AutoScaleDimensions=new SizeF(96F,96F); AutoScaleMode=AutoScaleMode.Dpi;
ClientSize=new Size(1080,620); MinimumSize=new Size(850,520);
BackColor=Color.FromArgb(11,23,38); ForeColor=Color.White; Font=new Font("Segoe UI",10F);
Name="CustomerForm"; Text="Smart TukTuk | Customer Management"; StartPosition=FormStartPosition.CenterParent;
var root=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=1,RowCount=2,Padding=new Padding(22)};
root.RowStyles.Add(new RowStyle(SizeType.Absolute,82));root.RowStyles.Add(new RowStyle(SizeType.Percent,100));
var header=new Panel{Dock=DockStyle.Fill};
label1=new Label{Text="Customer Management",Font=new Font("Segoe UI",25F,FontStyle.Bold),AutoSize=true,Location=new Point(0,0)};
header.Controls.Add(label1);header.Controls.Add(new Label{Text="WORKSHOP  /  CUSTOMERS",ForeColor=Color.FromArgb(255,145,0),AutoSize=true,Location=new Point(2,48)});
root.Controls.Add(header,0,0);
var content=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=2,RowCount=1,Margin=new Padding(0)};
content.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,310));content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));
var editor=new FlowLayoutPanel{Dock=DockStyle.Fill,FlowDirection=FlowDirection.TopDown,WrapContents=false,AutoScroll=true,Padding=new Padding(16),BackColor=Color.FromArgb(22,38,56),Margin=new Padding(0,0,12,0)};
editor.Controls.Add(SectionHeading("Customer details","\uE77B"));
lblCustomerID=new Label{Text="Customer ID",AutoSize=true,ForeColor=Color.FromArgb(173,188,205),Margin=new Padding(0,4,0,4)};txtCustomerID=new TextBox{Name="txtCustomerID",Width=250,Font=new Font("Segoe UI",12F),BackColor=Color.FromArgb(30,48,67),ForeColor=Color.White,BorderStyle=BorderStyle.FixedSingle,Margin=new Padding(0,0,0,8),TabIndex=0,ReadOnly=true};editor.Controls.Add(lblCustomerID);editor.Controls.Add(txtCustomerID);
lblName=new Label{Text="Full name",AutoSize=true,ForeColor=Color.FromArgb(173,188,205),Margin=new Padding(0,4,0,4)};txtName=new TextBox{Name="txtName",Width=250,Font=new Font("Segoe UI",12F),BackColor=Color.FromArgb(30,48,67),ForeColor=Color.White,BorderStyle=BorderStyle.FixedSingle,Margin=new Padding(0,0,0,8),TabIndex=1};editor.Controls.Add(lblName);editor.Controls.Add(txtName);
lblPhone=new Label{Text="Phone",AutoSize=true,ForeColor=Color.FromArgb(173,188,205),Margin=new Padding(0,4,0,4)};txtPhone=new TextBox{Name="txtPhone",Width=250,Font=new Font("Segoe UI",12F),BackColor=Color.FromArgb(30,48,67),ForeColor=Color.White,BorderStyle=BorderStyle.FixedSingle,Margin=new Padding(0,0,0,8),TabIndex=2};editor.Controls.Add(lblPhone);editor.Controls.Add(txtPhone);
lblAddress=new Label{Text="Address",AutoSize=true,ForeColor=Color.FromArgb(173,188,205),Margin=new Padding(0,4,0,4)};txtAddress=new TextBox{Name="txtAddress",Width=250,Font=new Font("Segoe UI",12F),BackColor=Color.FromArgb(30,48,67),ForeColor=Color.White,BorderStyle=BorderStyle.FixedSingle,Margin=new Padding(0,0,0,8),TabIndex=3};editor.Controls.Add(lblAddress);editor.Controls.Add(txtAddress);
lblName.Click+=lblName_Click;lblPhone.Click+=lblPhone_Click;lblAddress.Click+=lblAddress_Click;txtPhone.TextChanged+=txtPhone_TextChanged;txtAddress.TextChanged+=txtAddress_TextChanged;
btnAdd=ActionButton("+  Add customer",true);btnAdd.Click+=btnAdd_Click;editor.Controls.Add(btnAdd);
var actions=new FlowLayoutPanel{Width=250,Height=80,Margin=new Padding(0),WrapContents=true};
btnUpdate=ActionButton("✎  Update",false);btnUpdate.Width=120;btnUpdate.Click+=btnUpdate_Click;actions.Controls.Add(btnUpdate);
btnDelete=ActionButton("×  Delete",false);btnDelete.Width=120;btnDelete.Click+=btnDelete_Click;actions.Controls.Add(btnDelete);
btnSearch=ActionButton("⌕  Search",false);btnSearch.Width=120;btnSearch.Click+=btnSearch_Click;actions.Controls.Add(btnSearch);
btnClear=ActionButton("↺  Clear",false);btnClear.Width=120;btnClear.Click+=btnClear_Click;actions.Controls.Add(btnClear);
btnDelete.ForeColor=Color.FromArgb(255,130,130);editor.Controls.Add(actions);
content.Controls.Add(editor,0,0);
var records=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=1,RowCount=3,Padding=new Padding(16),BackColor=Color.FromArgb(22,38,56),Margin=new Padding(0)};
records.RowStyles.Add(new RowStyle(SizeType.Absolute,36));records.RowStyles.Add(new RowStyle(SizeType.Absolute,28));records.RowStyles.Add(new RowStyle(SizeType.Percent,100));
records.Controls.Add(SectionHeading("Customer records","\uE716"),0,0);
var count=new Label{Text="Select a row to edit customer details",Dock=DockStyle.Fill,ForeColor=Color.FromArgb(255,145,0)};records.Controls.Add(count,0,1);
dgvCustomers=new DataGridView{Name="dgvCustomers",Dock=DockStyle.Fill,ReadOnly=true,AllowUserToAddRows=false,AllowUserToDeleteRows=false,MultiSelect=false,RowHeadersVisible=false,AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill,SelectionMode=DataGridViewSelectionMode.FullRowSelect,BackgroundColor=Color.FromArgb(22,38,56),BorderStyle=BorderStyle.None,EnableHeadersVisualStyles=false,GridColor=Color.FromArgb(44,59,77),CellBorderStyle=DataGridViewCellBorderStyle.SingleHorizontal,ColumnHeadersHeight=38,ColumnHeadersHeightSizeMode=DataGridViewColumnHeadersHeightSizeMode.DisableResizing};
dgvCustomers.ColumnHeadersBorderStyle=DataGridViewHeaderBorderStyle.Single; dgvCustomers.ColumnHeadersDefaultCellStyle=new DataGridViewCellStyle{BackColor=Color.FromArgb(30,48,67),ForeColor=Color.FromArgb(255,145,0),Font=new Font("Segoe UI",10F,FontStyle.Bold)};
dgvCustomers.DefaultCellStyle=new DataGridViewCellStyle{BackColor=Color.FromArgb(22,38,56),ForeColor=Color.White,SelectionBackColor=Color.FromArgb(60,76,94),SelectionForeColor=Color.White};dgvCustomers.AlternatingRowsDefaultCellStyle.BackColor=Color.FromArgb(26,43,61);dgvCustomers.RowTemplate.Height=36;
dgvCustomers.CellClick+=dgvCustomers_CellClick;
dgvCustomers.DataBindingComplete+=(sender,args)=>{if(dgvCustomers.Columns.Contains("CustomerID"))dgvCustomers.Columns["CustomerID"].HeaderText="ID";if(dgvCustomers.Columns.Contains("CustomerName"))dgvCustomers.Columns["CustomerName"].HeaderText="Full name";if(dgvCustomers.Columns.Contains("CustomerID"))dgvCustomers.Columns["CustomerID"].FillWeight=55;if(dgvCustomers.Columns.Contains("CustomerName"))dgvCustomers.Columns["CustomerName"].FillWeight=155;count.Text=dgvCustomers.Rows.Count+" records  |  Select a row to edit";};
records.Controls.Add(dgvCustomers,0,2);content.Controls.Add(records,1,0);root.Controls.Add(content,0,1);Controls.Add(root);Load+=CustomerForm_Load;ResumeLayout(false);
}
private Panel SectionHeading(string title,string glyph){var p=new Panel{Width=250,Height=34,Margin=new Padding(0,0,0,8)};p.Controls.Add(new Label{Text=glyph,Font=new Font("Segoe MDL2 Assets",17F),ForeColor=Color.FromArgb(255,145,0),Location=new Point(0,3),Size=new Size(32,30)});p.Controls.Add(new Label{Text=title,Font=new Font("Segoe UI",15F,FontStyle.Bold),AutoSize=true,Location=new Point(34,0)});return p;}
private Button ActionButton(string text,bool primary){var b=new Button{Text=text,Width=250,Height=34,Margin=new Padding(0,0,5,5),FlatStyle=FlatStyle.Flat,BackColor=primary?Color.FromArgb(255,145,0):Color.FromArgb(30,48,67),ForeColor=primary?Color.FromArgb(11,23,38):Color.White,Font=new Font("Segoe UI",10F,FontStyle.Bold),Cursor=Cursors.Hand,UseVisualStyleBackColor=false};b.FlatAppearance.BorderColor=Color.FromArgb(71,85,105);return b;}
}
}
