using System;
using System.Windows.Forms;

namespace InvenstoryDB
{
    public partial class MainForm : Form
    {
        private string _username;

        public MainForm(string username)
        {
            InitializeComponent();
            _username = username;
            this.Text = "Main Form";
            SetupMenu();
        }

        private void SetupMenu()
        {
            MenuStrip menuStrip = new MenuStrip();

            // Login As
            ToolStripMenuItem loginAsMenu = new ToolStripMenuItem($"Login As: {_username}");
            loginAsMenu.Click += loginAsToolStripMenuItem_Click;

            // Data Management
            ToolStripMenuItem dataManagementMenu = new ToolStripMenuItem("Data Management");

            ToolStripMenuItem inventoryMenu = new ToolStripMenuItem("Inventory");
            inventoryMenu.Click += invenstoryToolStripMenuItem_Click;

            ToolStripMenuItem userMenu = new ToolStripMenuItem("User");
            userMenu.Click += userToolStripMenuItem_Click;

            dataManagementMenu.DropDownItems.Add(inventoryMenu);
            dataManagementMenu.DropDownItems.Add(userMenu);

            // Setting
            ToolStripMenuItem settingMenu = new ToolStripMenuItem("Setting");
            settingMenu.Click += settingToolStripMenuItem_Click;

            // Sale
            ToolStripMenuItem saleMenu = new ToolStripMenuItem("Sale");
            saleMenu.Click += saleToolStripMenuItem_Click;

            // Add all menus to MenuStrip
            menuStrip.Items.Add(loginAsMenu);
            menuStrip.Items.Add(dataManagementMenu);
            menuStrip.Items.Add(settingMenu);
            menuStrip.Items.Add(saleMenu);

            // Attach MenuStrip to form
            this.MainMenuStrip = menuStrip;
            this.Controls.Add(menuStrip);
        }

        // Menu Item Click Handlers
        private void loginAsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show($"Logged in as {_username}", "Info");
        }

        private void invenstoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Open Invenstory form as MDI child
            Invenstory invForm = new Invenstory();
            invForm.MdiParent = this; // Make it a child of MainForm
            invForm.Show();
        }


        private void userToolStripMenuItem_Click(object sender, EventArgs e)
        {

            Manage_User invForm = new Manage_User();
            invForm.MdiParent = this; // Make it a child of MainForm
            invForm.Show();
            MessageBox.Show("User Management clicked");
        }

        private void settingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Setting clicked");
        }

        private void saleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Sale clicked");
        }
    }
}
