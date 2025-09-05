

using Microsoft.Data.SqlClient;

namespace InvenstoryDB
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btn_login_Click(object sender, EventArgs e)
        {
            // Update your server and database name
            string connectionString = "Server=MSI;Database=InventoryDB;Trusted_Connection=True;TrustServerCertificate=true;";
            string query = "SELECT COUNT(1) FROM Users WHERE Username=@user AND Password=@pass";

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@user", btn_username.Text);
                cmd.Parameters.AddWithValue("@pass", btn_password.Text);

                try
                {
                    con.Open();
                    object result = cmd.ExecuteScalar();
                    int count = (result != null) ? Convert.ToInt32(result) : 0;

                    if (count == 1)
                    {
                        MessageBox.Show("Login Success!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.Hide();

                        // Open MainForm and pass username
                        MainForm main = new MainForm(btn_username.Text);
                        main.Show();
                    }
                    else
                    {
                        MessageBox.Show("Invalid Username or Password!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
