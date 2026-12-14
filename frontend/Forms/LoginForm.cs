using SmartTukTukSystem.Database;
using SmartTukTukSystem.Forms;
using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SmartTukTukSystem
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            using (var stream = typeof(LoginForm).Assembly.GetManifestResourceStream("SmartTukTukSystem.staff_login_art.jpg"))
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
                    string query = "SELECT * FROM Users WHERE Username=@username AND Password=@password";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@username", txtUsername.Text);
                    cmd.Parameters.AddWithValue("@password", txtPassword.Text);

                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        string role = reader["Role"].ToString();
                        reader.Close();

                        DashboardForm dashboard = new DashboardForm(role);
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

        private void btnCustomerPortal_Click(object sender, EventArgs e)
        {
            CustomerLoginForm customerLogin = new CustomerLoginForm();
            customerLogin.Show();
            this.Hide();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }

        private void lblUsername_Click(object sender, EventArgs e)
        {

        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
