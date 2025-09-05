namespace InvenstoryDB
{
    partial class LoginForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        private void username_Click(object sender, EventArgs e) { }
        private void password_Click(object sender, EventArgs e) { }
        private void btn_username_TextChanged(object sender, EventArgs e) { }
        private void btn_password_TextChanged(object sender, EventArgs e) { }
        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            username = new Label();
            password = new Label();
            label3 = new Label();
            btn_username = new TextBox();
            btn_password = new TextBox();
            btn_login = new Button();
            SuspendLayout();
            // 
            // username
            // 
            username.AutoSize = true;
            username.Location = new Point(136, 69);
            username.Name = "username";
            username.Size = new Size(75, 20);
            username.TabIndex = 0;
            username.Text = "Username";
            username.Click += username_Click;
            // 
            // password
            // 
            password.AutoSize = true;
            password.Location = new Point(136, 121);
            password.Name = "password";
            password.Size = new Size(70, 20);
            password.TabIndex = 1;
            password.Text = "Password";
            password.Click += password_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(138, 125);
            label3.Name = "label3";
            label3.Size = new Size(0, 20);
            label3.TabIndex = 2;
            // 
            // btn_username
            // 
            btn_username.Location = new Point(228, 69);
            btn_username.Name = "btn_username";
            btn_username.Size = new Size(270, 27);
            btn_username.TabIndex = 3;
            btn_username.TextChanged += btn_username_TextChanged;
            // 
            // btn_password
            // 
            btn_password.Location = new Point(228, 114);
            btn_password.Name = "btn_password";
            btn_password.Size = new Size(272, 27);
            btn_password.TabIndex = 4;
            btn_password.TextChanged += btn_password_TextChanged;
            // 
            // btn_login
            // 
            btn_login.Location = new Point(483, 187);
            btn_login.Name = "btn_login";
            btn_login.Size = new Size(94, 29);
            btn_login.TabIndex = 5;
            btn_login.Text = "Login";
            btn_login.UseVisualStyleBackColor = true;
            btn_login.Click += btn_login_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btn_login);
            Controls.Add(btn_password);
            Controls.Add(btn_username);
            Controls.Add(label3);
            Controls.Add(password);
            Controls.Add(username);
            Name = "Form1";
            Text = "LoginForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label username;
        private Label password;
        private Label label3;
        private TextBox btn_username;
        private TextBox btn_password;
        private Button btn_login;
    }


}

