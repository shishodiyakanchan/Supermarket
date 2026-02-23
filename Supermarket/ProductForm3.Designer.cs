namespace Supermarket
{
    partial class ProductForm3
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            panel1 = new Panel();
            button9 = new Button();
            SelectCate = new ComboBox();
            button6 = new Button();
            button7 = new Button();
            button8 = new Button();
            SelectCat = new ComboBox();
            ProdDGV = new DataGridView();
            ProdP = new TextBox();
            label3 = new Label();
            label4 = new Label();
            ProdId = new TextBox();
            ProdQty = new TextBox();
            button4 = new Button();
            ProdName = new TextBox();
            password = new Label();
            label1 = new Label();
            label2 = new Label();
            button1 = new Button();
            button3 = new Button();
            button5 = new Button();
            button12 = new Button();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)ProdDGV).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.Plum;
            panel1.Controls.Add(button9);
            panel1.Controls.Add(SelectCate);
            panel1.Controls.Add(button6);
            panel1.Controls.Add(button7);
            panel1.Controls.Add(button8);
            panel1.Controls.Add(SelectCat);
            panel1.Controls.Add(ProdDGV);
            panel1.Controls.Add(ProdP);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(ProdId);
            panel1.Controls.Add(ProdQty);
            panel1.Controls.Add(button4);
            panel1.Controls.Add(ProdName);
            panel1.Controls.Add(password);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(label2);
            panel1.ForeColor = SystemColors.ControlText;
            panel1.Location = new Point(132, 52);
            panel1.Name = "panel1";
            panel1.Size = new Size(767, 424);
            panel1.TabIndex = 0;
            // 
            // button9
            // 
            button9.BackColor = SystemColors.Control;
            button9.FlatAppearance.BorderSize = 0;
            button9.FlatStyle = FlatStyle.Flat;
            button9.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            button9.ForeColor = Color.Plum;
            button9.Location = new Point(584, 70);
            button9.Name = "button9";
            button9.Size = new Size(84, 28);
            button9.TabIndex = 20;
            button9.Text = "Refresh";
            button9.UseVisualStyleBackColor = false;
            button9.Click += button9_Click;
            // 
            // SelectCate
            // 
            SelectCate.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            SelectCate.ForeColor = Color.Purple;
            SelectCate.FormattingEnabled = true;
            SelectCate.Items.AddRange(new object[] { "Admin", "Seller" });
            SelectCate.Location = new Point(368, 70);
            SelectCate.Name = "SelectCate";
            SelectCate.Size = new Size(177, 28);
            SelectCate.TabIndex = 19;
            SelectCate.Text = "Select Category";
            SelectCate.SelectedIndexChanged += SelectCate_SelectedIndexChanged;
            // 
            // button6
            // 
            button6.BackColor = SystemColors.Control;
            button6.FlatAppearance.BorderSize = 0;
            button6.FlatStyle = FlatStyle.Flat;
            button6.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            button6.ForeColor = Color.Plum;
            button6.Location = new Point(234, 321);
            button6.Name = "button6";
            button6.Size = new Size(84, 28);
            button6.TabIndex = 5;
            button6.Text = "Delete";
            button6.UseVisualStyleBackColor = false;
            button6.Click += button6_Click;
            // 
            // button7
            // 
            button7.BackColor = SystemColors.Control;
            button7.FlatAppearance.BorderSize = 0;
            button7.FlatStyle = FlatStyle.Flat;
            button7.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            button7.ForeColor = Color.Plum;
            button7.Location = new Point(129, 321);
            button7.Name = "button7";
            button7.Size = new Size(84, 28);
            button7.TabIndex = 6;
            button7.Text = "Edit";
            button7.UseVisualStyleBackColor = false;
            button7.Click += button7_Click;
            // 
            // button8
            // 
            button8.BackColor = SystemColors.Control;
            button8.FlatAppearance.BorderSize = 0;
            button8.FlatStyle = FlatStyle.Flat;
            button8.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            button8.ForeColor = Color.Plum;
            button8.Location = new Point(24, 321);
            button8.Name = "button8";
            button8.Size = new Size(84, 28);
            button8.TabIndex = 7;
            button8.Text = "Add";
            button8.UseVisualStyleBackColor = false;
            button8.Click += button8_Click;
            // 
            // SelectCat
            // 
            SelectCat.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            SelectCat.ForeColor = Color.Purple;
            SelectCat.FormattingEnabled = true;
            SelectCat.Items.AddRange(new object[] { "Admin", "Seller" });
            SelectCat.Location = new Point(119, 257);
            SelectCat.Name = "SelectCat";
            SelectCat.Size = new Size(177, 28);
            SelectCat.TabIndex = 18;
            SelectCat.Text = "Select Category";
            // 
            // ProdDGV
            // 
            dataGridViewCellStyle1.BackColor = Color.White;
            dataGridViewCellStyle1.ForeColor = Color.Black;
            ProdDGV.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            ProdDGV.BackgroundColor = SystemColors.Control;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.ControlLight;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            dataGridViewCellStyle2.ForeColor = Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = Color.Black;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            ProdDGV.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            ProdDGV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Window;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            dataGridViewCellStyle3.ForeColor = Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = Color.Black;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            ProdDGV.DefaultCellStyle = dataGridViewCellStyle3;
            ProdDGV.Location = new Point(335, 108);
            ProdDGV.Name = "ProdDGV";
            ProdDGV.RowTemplate.Height = 25;
            ProdDGV.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            ProdDGV.Size = new Size(424, 309);
            ProdDGV.TabIndex = 17;
            ProdDGV.CellContentClick += ProdDGV_CellContentClick;
            // 
            // ProdP
            // 
            ProdP.Location = new Point(119, 212);
            ProdP.Name = "ProdP";
            ProdP.Size = new Size(177, 23);
            ProdP.TabIndex = 15;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Plum;
            label3.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label3.ForeColor = Color.Transparent;
            label3.Location = new Point(24, 210);
            label3.Name = "label3";
            label3.Size = new Size(46, 21);
            label3.TabIndex = 14;
            label3.Text = "Price";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Plum;
            label4.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label4.ForeColor = Color.Transparent;
            label4.Location = new Point(24, 257);
            label4.Name = "label4";
            label4.Size = new Size(78, 21);
            label4.TabIndex = 13;
            label4.Text = "Category";
            // 
            // ProdId
            // 
            ProdId.Location = new Point(119, 80);
            ProdId.Name = "ProdId";
            ProdId.Size = new Size(177, 23);
            ProdId.TabIndex = 8;
            // 
            // ProdQty
            // 
            ProdQty.Location = new Point(119, 167);
            ProdQty.Name = "ProdQty";
            ProdQty.Size = new Size(177, 23);
            ProdQty.TabIndex = 12;
            // 
            // button4
            // 
            button4.BackColor = Color.Plum;
            button4.FlatAppearance.BorderSize = 0;
            button4.FlatStyle = FlatStyle.Flat;
            button4.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point);
            button4.ForeColor = Color.Transparent;
            button4.Location = new Point(158, 3);
            button4.Name = "button4";
            button4.Size = new Size(451, 58);
            button4.TabIndex = 4;
            button4.Text = "MANAGE PRODUCTS";
            button4.UseVisualStyleBackColor = false;
            // 
            // ProdName
            // 
            ProdName.Location = new Point(119, 120);
            ProdName.Name = "ProdName";
            ProdName.Size = new Size(177, 23);
            ProdName.TabIndex = 11;
            // 
            // password
            // 
            password.AutoSize = true;
            password.BackColor = Color.Plum;
            password.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point);
            password.ForeColor = Color.Transparent;
            password.Location = new Point(24, 78);
            password.Name = "password";
            password.Size = new Size(26, 21);
            password.TabIndex = 5;
            password.Text = "ID";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Plum;
            label1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label1.ForeColor = Color.Transparent;
            label1.Location = new Point(24, 118);
            label1.Name = "label1";
            label1.Size = new Size(53, 21);
            label1.TabIndex = 10;
            label1.Text = "Name";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Plum;
            label2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label2.ForeColor = Color.Transparent;
            label2.Location = new Point(24, 165);
            label2.Name = "label2";
            label2.Size = new Size(72, 21);
            label2.TabIndex = 9;
            label2.Text = "Quantity";
            // 
            // button1
            // 
            button1.BackColor = SystemColors.Control;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point);
            button1.ForeColor = Color.Plum;
            button1.Location = new Point(-1, 85);
            button1.Name = "button1";
            button1.Size = new Size(99, 41);
            button1.TabIndex = 1;
            button1.Text = "Sellers";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button3
            // 
            button3.BackColor = SystemColors.Control;
            button3.FlatAppearance.BorderSize = 0;
            button3.FlatStyle = FlatStyle.Flat;
            button3.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point);
            button3.ForeColor = Color.Plum;
            button3.Location = new Point(-1, 132);
            button3.Name = "button3";
            button3.Size = new Size(127, 41);
            button3.TabIndex = 3;
            button3.Text = "Categories";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // button5
            // 
            button5.BackColor = SystemColors.Control;
            button5.FlatAppearance.BorderSize = 0;
            button5.FlatStyle = FlatStyle.Flat;
            button5.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point);
            button5.ForeColor = Color.Plum;
            button5.Location = new Point(861, 1);
            button5.Name = "button5";
            button5.Size = new Size(49, 45);
            button5.TabIndex = 4;
            button5.Text = "X";
            button5.UseVisualStyleBackColor = false;
            button5.Click += button5_Click;
            // 
            // button12
            // 
            button12.BackColor = Color.Plum;
            button12.FlatAppearance.BorderSize = 0;
            button12.FlatStyle = FlatStyle.Flat;
            button12.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            button12.ForeColor = Color.Transparent;
            button12.Location = new Point(12, 443);
            button12.Name = "button12";
            button12.Size = new Size(107, 33);
            button12.TabIndex = 31;
            button12.Text = "Log Out";
            button12.UseVisualStyleBackColor = false;
            button12.Click += button12_Click;
            // 
            // ProductForm3
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(903, 487);
            Controls.Add(button12);
            Controls.Add(button5);
            Controls.Add(button3);
            Controls.Add(button1);
            Controls.Add(panel1);
            ForeColor = SystemColors.ControlDarkDark;
            FormBorderStyle = FormBorderStyle.None;
            Name = "ProductForm3";
            StartPosition = FormStartPosition.CenterScreen;
            Load += ProductForm3_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)ProdDGV).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button button1;
        private Button button4;
        private Button button3;
        private Button button5;
        private TextBox ProdQty;
        private TextBox ProdName;
        private Label label1;
        private Label label2;
        private TextBox ProdId;
        private Label password;
        private TextBox ProdP;
        private Label label3;
        private Label label4;
        private Button button9;
        private ComboBox SelectCate;
        private Button button6;
        private Button button7;
        private Button button8;
        private ComboBox SelectCat;
        private DataGridView ProdDGV;
        private Button button12;
    }
}