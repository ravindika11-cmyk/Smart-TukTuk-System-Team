using SmartTukTukSystem.Database;
using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SmartTukTukSystem.Forms
{
    public partial class CustomerRegisterForm : Form
    {
        public CustomerRegisterForm()
        {
            InitializeComponent();
            using (var stream = typeof(CustomerRegisterForm).Assembly.GetManifestResourceStream("SmartTukTukSystem.staff_login_art.jpg"))
            {
                if (stream != null)
                {
                    using (var image = System.Drawing.Image.FromStream(stream))
                        artwork.Image = new System.Drawing.Bitmap(image);
                }
            }
            showPassword.CheckedChanged += (sender, args) => txtPassword.UseSystemPasswordChar = !showPassword.Checked;
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            try
            {
                // Basic validation
                if (string.IsNullOrWhiteSpace(txtName.Text) ||
                    string.IsNullOrWhiteSpace(txtUsername.Text) ||
                    string.IsNullOrWhiteSpace(txtPassword.Text))
                {
                    MessageBox.Show("Name, Username, and Password are required.");
                    return;
                }

                DBConnection db = new DBConnection();
                using (SqlConnection con = db.GetConnection())
                {
                    con.Open();

                    // Check if username is already taken
                    string checkQuery = "SELECT COUNT(*) FROM Customers WHERE Username=@username";
                    SqlCommand checkCmd = new SqlCommand(checkQuery, con);
                    checkCmd.Parameters.AddWithValue("@username", txtUsername.Text);

                    int existingCount = (int)checkCmd.ExecuteScalar();

                    if (existingCount > 0)
                    {
                        MessageBox.Show("This username is already taken. Please choose another.");
                        return;
                    }

                    // Insert new customer with login details
                    string query = "INSERT INTO Customers (CustomerName, Phone, Address, Username, Password) " +
                                   "VALUES (@name, @phone, @address, @username, @password)";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@name", txtName.Text);
                    cmd.Parameters.AddWithValue("@phone", txtPhone.Text);
                    cmd.Parameters.AddWithValue("@address", txtAddress.Text);
                    cmd.Parameters.AddWithValue("@username", txtUsername.Text);
                    cmd.Parameters.AddWithValue("@password", txtPassword.Text);
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Registration successful! You can now log in.");

                    CustomerLoginForm loginForm = new CustomerLoginForm();
                    loginForm.Show();
                    this.Close();
                }
            }
            catch (Exception)
            {
                MessageBox.Show("An error occurred. Please try again or contact support.");
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtAddress_TextChanged(object sender, EventArgs e)
        {

        }
    }
}