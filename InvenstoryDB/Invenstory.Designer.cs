namespace InvenstoryDB
{
    partial class Invenstory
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
            btn_id = new TextBox();
            btn_bacode = new TextBox();
            label2 = new Label();
            btn_product = new TextBox();
            btn_quantity = new TextBox();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            btn_price = new TextBox();
            formimage = new PictureBox();
            btn_add = new Button();
            btn_update = new Button();
            btn_delete = new Button();
            btn_browser = new Button();
            btn_search = new ComboBox();
            label6 = new Label();
            textBox6 = new TextBox();
            dataGridView1 = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)formimage).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(21, 30);
            label1.Name = "label1";
            label1.Size = new Size(24, 20);
            label1.TabIndex = 0;
            label1.Text = "ID";
            // 
            // btn_id
            // 
            btn_id.Location = new Point(92, 27);
            btn_id.Name = "btn_id";
            btn_id.Size = new Size(200, 27);
            btn_id.TabIndex = 1;
            btn_id.TextChanged += btn_id_TextChanged;
            // 
            // btn_bacode
            // 
            btn_bacode.Location = new Point(423, 35);
            btn_bacode.Name = "btn_bacode";
            btn_bacode.Size = new Size(221, 27);
            btn_bacode.TabIndex = 3;
            btn_bacode.TextChanged += btn_bacode_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(21, 94);
            label2.Name = "label2";
            label2.Size = new Size(60, 20);
            label2.TabIndex = 5;
            label2.Text = "Product";
            // 
            // btn_product
            // 
            btn_product.Location = new Point(92, 87);
            btn_product.Name = "btn_product";
            btn_product.Size = new Size(200, 27);
            btn_product.TabIndex = 6;
            btn_product.TextChanged += btn_product_TextChanged;
            // 
            // btn_quantity
            // 
            btn_quantity.Location = new Point(92, 156);
            btn_quantity.Name = "btn_quantity";
            btn_quantity.Size = new Size(200, 27);
            btn_quantity.TabIndex = 7;
            btn_quantity.TextChanged += btn_quantity_TextChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(21, 159);
            label3.Name = "label3";
            label3.Size = new Size(65, 20);
            label3.TabIndex = 8;
            label3.Text = "Quantity";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(343, 38);
            label4.Name = "label4";

            label4.Size = new Size(59, 20);
            label4.TabIndex = 9;
            label4.Text = "Bacode";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(343, 94);
            label5.Name = "label5";
            label5.Size = new Size(41, 20);
            label5.TabIndex = 10;
            label5.Text = "Price";
            // 
            // btn_price
            // 
            btn_price.Location = new Point(423, 94);
            btn_price.Name = "btn_price";
            btn_price.Size = new Size(221, 27);
            btn_price.TabIndex = 11;
            btn_price.TextChanged += btn_price_TextChanged;
            // 
            // formimage
            // 
            formimage.Location = new Point(668, 30);
            formimage.Name = "formimage";
            formimage.Size = new Size(125, 145);
            formimage.TabIndex = 12;
            formimage.TabStop = false;
            formimage.Click += formimage_Click;
            // 
            // btn_add
            // 
            btn_add.Location = new Point(339, 206);
            btn_add.Name = "btn_add";
            btn_add.Size = new Size(94, 29);
            btn_add.TabIndex = 14;
            btn_add.Text = "Add";
            btn_add.UseVisualStyleBackColor = true;
            btn_add.Click += btn_add_Click;
            // 
            // btn_update
            // 
            btn_update.Location = new Point(475, 206);
            btn_update.Name = "btn_update";
            btn_update.Size = new Size(94, 29);
            btn_update.TabIndex = 15;
            btn_update.Text = "Update";
            btn_update.UseVisualStyleBackColor = true;
            btn_update.Click += btn_update_Click;
            // 
            // btn_delete
            // 
            btn_delete.Location = new Point(607, 206);
            btn_delete.Name = "btn_delete";
            btn_delete.Size = new Size(94, 29);
            btn_delete.TabIndex = 16;
            btn_delete.Text = "Delete";
            btn_delete.UseVisualStyleBackColor = true;
            btn_delete.Click += btn_delete_Click;
            // 
            // btn_browser
            // 
            btn_browser.Location = new Point(813, 85);
            btn_browser.Name = "btn_browser";
            btn_browser.Size = new Size(94, 29);
            btn_browser.TabIndex = 17;
            btn_browser.Text = "Browser";
            btn_browser.UseVisualStyleBackColor = true;
            btn_browser.Click += btn_browser_Click;
            // 
            // btn_search
            // 
            btn_search.FormattingEnabled = true;
            btn_search.Location = new Point(92, 280);
            btn_search.Name = "btn_search";
            btn_search.Size = new Size(200, 28);
            btn_search.TabIndex = 18;
            btn_search.SelectedIndexChanged += btn_search_SelectedIndexChanged;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(21, 280);
            label6.Name = "label6";
            label6.Size = new Size(53, 20);
            label6.TabIndex = 19;
            label6.Text = "Search";
            // 
            // textBox6
            // 
            textBox6.Location = new Point(318, 280);
            textBox6.Name = "textBox6";
            textBox6.Size = new Size(251, 27);
            textBox6.TabIndex = 20;
            textBox6.TextChanged += textBox6_TextChanged;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(21, 336);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(886, 377);
            dataGridView1.TabIndex = 21;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // Invenstory
            //

            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(995, 743);
            Controls.Add(dataGridView1);
            Controls.Add(textBox6);
            Controls.Add(label6);
            Controls.Add(btn_search);
            Controls.Add(btn_browser);
            Controls.Add(btn_delete);
            Controls.Add(btn_update);
            Controls.Add(btn_add);
            Controls.Add(formimage);
            Controls.Add(btn_price);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(btn_quantity);
            Controls.Add(btn_product);
            Controls.Add(label2);
            Controls.Add(btn_bacode);
            Controls.Add(btn_id);
            Controls.Add(label1);
            Name = "Invenstory";
            Text = " ";
            Load += Invenstory_Load;
            ((System.ComponentModel.ISupportInitialize)formimage).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox btn_id;
        private TextBox btn_bacode;
        private Label label2;
        private TextBox btn_product;
        private TextBox btn_quantity;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox btn_price;
        private PictureBox formimage;
        private Button btn_add;
        private Button btn_update;
        private Button btn_delete;
        private Button btn_browser;
        private ComboBox btn_search;
        private Label label6;
        private TextBox textBox6;
        private DataGridView dataGridView1;
    }
}
