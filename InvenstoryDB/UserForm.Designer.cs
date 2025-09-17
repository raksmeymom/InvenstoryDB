namespace InvenstoryDB
{
    partial class Manage_User
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            btn_id = new TextBox();
            btn_password = new TextBox();
            btn_lastname = new TextBox();
            btn_username = new TextBox();
            label5 = new Label();
            btn_firstname = new TextBox();
            label6 = new Label();
            btn_add = new Button();
            btn_update = new Button();
            btn_delete = new Button();
            dataGridView1 = new DataGridView();
            id = new DataGridViewTextBoxColumn();
            Username = new DataGridViewTextBoxColumn();
            password = new DataGridViewTextBoxColumn();
            firstname = new DataGridViewTextBoxColumn();
            lastname = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(295, 31);
            label1.Name = "label1";
            label1.Size = new Size(130, 20);
            label1.TabIndex = 0;
            label1.Text = "User Management";
            //label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(43, 76);
            label2.Name = "label2";
            label2.Size = new Size(24, 20);
            label2.TabIndex = 1;
            label2.Text = "ID";
            //label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(43, 130);
            label3.Name = "label3";
            label3.Size = new Size(70, 20);
            label3.TabIndex = 2;
            label3.Text = "Password";
            //label3.Click += label3_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(43, 185);
            label4.Name = "label4";
            label4.Size = new Size(79, 20);
            label4.TabIndex = 3;
            label4.Text = "Last Name";
            //label4.Click += label4_Click;
            // 
            // btn_id
            // 
            btn_id.Location = new Point(154, 76);
            btn_id.Name = "btn_id";
            btn_id.Size = new Size(252, 27);
            btn_id.TabIndex = 4;
            //btn_id.TextChanged += btn_id_TextChanged;
            // 
            // btn_password
            // 
            btn_password.Location = new Point(154, 130);
            btn_password.Name = "btn_password";
            btn_password.Size = new Size(252, 27);
            btn_password.TabIndex = 5;
            //btn_password.TextChanged += btn_password_TextChanged;
            // 
            // btn_lastname
            // 
            btn_lastname.Location = new Point(154, 182);
            btn_lastname.Name = "btn_lastname";
            btn_lastname.Size = new Size(252, 27);
            btn_lastname.TabIndex = 6;
            //btn_lastname.TextChanged += btn_lastname_TextChanged;
            // 
            // btn_username
            // 
            btn_username.Location = new Point(536, 73);
            btn_username.Name = "btn_username";
            btn_username.Size = new Size(252, 27);
            btn_username.TabIndex = 8;
            //btn_username.TextChanged += btn_username_TextChanged;
            //// 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(425, 76);
            label5.Name = "label5";
            label5.Size = new Size(75, 20);
            label5.TabIndex = 7;
            label5.Text = "Username";
            //label5.Click += label5_Click;
            // 
            // btn_firstname
            // 
            btn_firstname.Location = new Point(536, 130);
            btn_firstname.Name = "btn_firstname";
            btn_firstname.Size = new Size(252, 27);
            btn_firstname.TabIndex = 10;
            //btn_firstname.TextChanged += btn_firstname_TextChanged;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(425, 133);
            label6.Name = "label6";
            label6.Size = new Size(80, 20);
            label6.TabIndex = 9;
            label6.Text = "First Name";
            //label6.Click += label6_Click;
            // 
            // btn_add
            // 
            btn_add.Location = new Point(432, 188);
            btn_add.Name = "btn_add";
            btn_add.Size = new Size(94, 29);
            btn_add.TabIndex = 11;
            btn_add.Text = "Add";
            btn_add.UseVisualStyleBackColor = true;
            btn_add.Click += btn_add_Click;
            // 
            // btn_update
            // 
            btn_update.Location = new Point(566, 188);
            btn_update.Name = "btn_update";
            btn_update.Size = new Size(94, 29);
            btn_update.TabIndex = 12;
            btn_update.Text = "Update";
            btn_update.UseVisualStyleBackColor = true;
            btn_update.Click += btn_update_Click;
            // 
            // btn_delete
            // 
            btn_delete.Location = new Point(694, 188);
            btn_delete.Name = "btn_delete";
            btn_delete.Size = new Size(94, 29);
            btn_delete.TabIndex = 13;
            btn_delete.Text = "Delete";
            btn_delete.UseVisualStyleBackColor = true;
            btn_delete.Click += btn_delete_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { id, Username, password, firstname, lastname });
            dataGridView1.Location = new Point(94, 277);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(678, 280);
            dataGridView1.TabIndex = 14;
            dataGridView1.CellContentClick += dataGridView1_CellClick;
            

            // 
            // id
            // 
            id.HeaderText = "id";
            id.MinimumWidth = 6;
            id.Name = "id";
            id.Width = 125;
            // 
            // Username
            // 
            Username.HeaderText = "username";
            Username.MinimumWidth = 6;
            Username.Name = "Username";
            Username.Width = 125;
            // 
            // password
            // 
            password.HeaderText = "password";
            password.MinimumWidth = 6;
            password.Name = "password";
            password.Width = 125;
            // 
            // firstname
            // 
            firstname.HeaderText = "firstname";
            firstname.MinimumWidth = 6;
            firstname.Name = "firstname";
            firstname.Width = 125;
            // 
            // lastname
            // 
            lastname.HeaderText = "lastname";
            lastname.MinimumWidth = 6;
            lastname.Name = "lastname";
            lastname.Width = 125;
            // 
            // Manage_User
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 686);
            Controls.Add(dataGridView1);
            Controls.Add(btn_delete);
            Controls.Add(btn_update);
            Controls.Add(btn_add);
            Controls.Add(btn_firstname);
            Controls.Add(label6);
            Controls.Add(btn_username);
            Controls.Add(label5);
            Controls.Add(btn_lastname);
            Controls.Add(btn_password);
            Controls.Add(btn_id);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Manage_User";
            Text = "Manage_User";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox btn_id;
        private TextBox btn_password;
        private TextBox btn_lastname;
        private TextBox btn_username;
        private Label label5;
        private TextBox btn_firstname;
        private Label label6;
        private Button btn_add;
        private Button btn_update;
        private Button btn_delete;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn id;
        private DataGridViewTextBoxColumn Username;
        private DataGridViewTextBoxColumn password;
        private DataGridViewTextBoxColumn firstname;
        private DataGridViewTextBoxColumn lastname;
    }
}