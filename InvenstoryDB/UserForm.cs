using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace InvenstoryDB
{
    public partial class Manage_User : Form
    {
        // ✅ Connection String (Change for your own SQL Server)
        string connectionString = "Server=MSI;Database=InventoryDB;Trusted_Connection=True;TrustServerCertificate=true;";

        public Manage_User()
        {
            InitializeComponent();

            // ✅ Make password always show as stars
            btn_password.UseSystemPasswordChar = true;

            // ✅ Allow only numbers in password field
            btn_password.KeyPress += Btn_password_KeyPress;

            // ✅ Handle DataGridView row click
            dataGridView1.CellClick += dataGridView1_CellClick;

            LoadUsers();
        }

        // ======================
        // Restrict password input to numbers only
        // ======================
        private void Btn_password_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
                MessageBox.Show("⚠️ Password must be numbers only!", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // ======================
        // Load Users
        // ======================
        private void LoadUsers()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM tbl_username", conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dataGridView1.Rows.Clear();
                    int rowNumber = 1;
                    foreach (DataRow row in dt.Rows)
                    {
                        dataGridView1.Rows.Add(
                            rowNumber++,                    // បង្ហាញលេខ 1,2,3...
                            row["username"],
                            row["password"],
                            row["firstname"],
                            row["lastname"]
                        );
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("❌ Error loading users: " + ex.Message);
                }
            }
        }


        // ======================
        // Validation Function
        // ======================
        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(btn_username.Text))
            {
                MessageBox.Show("⚠️ Please enter Username.");
                btn_username.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(btn_password.Text) || btn_password.Text.Length < 6)
            {
                MessageBox.Show("⚠️ Password must be at least 6 numbers.");
                btn_password.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(btn_firstname.Text))
            {
                MessageBox.Show("⚠️ Please enter First Name.");
                btn_firstname.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(btn_lastname.Text))
            {
                MessageBox.Show("⚠️ Please enter Last Name.");
                btn_lastname.Focus();
                return false;
            }

            return true;
        }

        // ======================
        // Add User
        // ======================
        private void btn_add_Click(object sender, EventArgs e)
        {
            if (!ValidateForm()) return;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "INSERT INTO tbl_username (username, password, firstname, lastname) VALUES (@username, @password, @firstname, @lastname)";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@username", btn_username.Text.Trim());
                    cmd.Parameters.AddWithValue("@password", btn_password.Text.Trim());
                    cmd.Parameters.AddWithValue("@firstname", btn_firstname.Text.Trim());
                    cmd.Parameters.AddWithValue("@lastname", btn_lastname.Text.Trim());

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("✅ User Added Successfully!");
                    LoadUsers();
                    ClearForm();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("❌ Error adding user: " + ex.Message);
                }
            }
        }

        // ======================
        // Update User
        // ======================
        private void btn_update_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(btn_id.Text))
            {
                MessageBox.Show("⚠️ Please select a user to update.");
                return;
            }

            if (!ValidateForm()) return;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "UPDATE tbl_username SET username=@username, password=@password, firstname=@firstname, lastname=@lastname WHERE id=@id";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", btn_id.Text);
                    cmd.Parameters.AddWithValue("@username", btn_username.Text.Trim());
                    cmd.Parameters.AddWithValue("@password", btn_password.Text.Trim());
                    cmd.Parameters.AddWithValue("@firstname", btn_firstname.Text.Trim());
                    cmd.Parameters.AddWithValue("@lastname", btn_lastname.Text.Trim());

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("✅ User Updated Successfully!");

                    int updatedRowIndex = -1;
                    if (dataGridView1.CurrentRow != null)
                        updatedRowIndex = dataGridView1.CurrentRow.Index;

                    LoadUsers();

                    if (updatedRowIndex >= 0 && updatedRowIndex < dataGridView1.Rows.Count)
                    {
                        dataGridView1.Rows[updatedRowIndex].Selected = true;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("❌ Error updating user: " + ex.Message);
                }
            }
        }

        // ======================
        // Delete User
        // ======================
        private void btn_delete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(btn_id.Text))
            {
                MessageBox.Show("⚠️ Please select a user to delete.");
                return;
            }

            DialogResult dr = MessageBox.Show("Are you sure you want to delete this user?", "Confirm Delete",
                                              MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (dr == DialogResult.No) return;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "DELETE FROM tbl_username WHERE id=@id";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", btn_id.Text);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("✅ User Deleted Successfully!");
                    LoadUsers();
                    ClearForm();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("❌ Error deleting user: " + ex.Message);
                }
            }
        }

        // ======================
        // Fill TextBoxes when row clicked
        // ======================
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dataGridView1.Rows.Count)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                btn_id.Text = row.Cells["id"].Value?.ToString();
                btn_username.Text = row.Cells["Username"].Value?.ToString();
                btn_password.Text = row.Cells["password"].Value?.ToString();
                btn_firstname.Text = row.Cells["firstname"].Value?.ToString();
                btn_lastname.Text = row.Cells["lastname"].Value?.ToString();
            }
        }


        // ======================
        // Clear Form
        // ======================
        private void ClearForm()
        {
            btn_id.Clear();
            btn_username.Clear();
            btn_password.Clear();
            btn_firstname.Clear();
            btn_lastname.Clear();
        }
    }
}
