using SmartTukTukSystem.Database;
using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SmartTukTukSystem.Forms
{
    public partial class CustomerLoginForm : Form
    {
        public CustomerLoginForm()
        {
            InitializeComponent();
            using (var stream = typeof(CustomerLoginForm).Assembly.GetManifestResourceStream("SmartTukTukSystem.staff_login_art.jpg"))
            {
                if (stream != null)
                {
                    using (var image = System.Drawing.Image.FromStream(stream))
                        artwork.Image = new System.Drawing.Bitmap(image);
                }
            }
            showPassword.CheckedChanged += (sender, args) => txtPassword.UseSystemPasswordChar = !showPassword.Checked;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                DBConnection db = new DBConnection();
                using (SqlConnection con = db.GetConnection())
                {
                    con.Open();

                    string query = "SELECT * FROM Customers WHERE Username=@username AND Password=@password";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@username", txtUsername.Text);
                    cmd.Parameters.AddWithValue("@password", txtPassword.Text);

                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        int customerId = Convert.ToInt32(reader["CustomerID"]);
                        string customerName = reader["CustomerName"].ToString();

                        reader.Close();

                        CustomerDashboardForm dashboard = new CustomerDashboardForm(customerId, customerName);
                        dashboard.Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Invalid Username or Password!");
                    }
                }
            }
            catch (Exception)
            {
                MessageBox.Show("An error occurred. Please try again or contact support.");
            }
        }

        private void btnRegisterLink_Click(object sender, EventArgs e)
        {
            CustomerRegisterForm registerForm = new CustomerRegisterForm();
            registerForm.Show();
            this.Close();
        }

        private void CustomerLoginForm_Load(object sender, EventArgs e)
        {

        }
    }
}