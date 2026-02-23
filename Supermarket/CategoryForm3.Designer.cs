namespace Supermarket
{
    partial class CategoryForm3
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
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            panel1 = new Panel();
            button6 = new Button();
            button7 = new Button();
            button8 = new Button();
            CatDGV = new DataGridView();
            CatId = new TextBox();
            CatDescp = new TextBox();
            button4 = new Button();
            CatName = new TextBox();
            password = new Label();
            label1 = new Label();
            label2 = new Label();
            button5 = new Button();
            button3 = new Button();
            button1 = new Button();
            button12 = new Button();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)CatDGV).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.Plum;
            panel1.Controls.Add(button6);
            panel1.Controls.Add(button7);
            panel1.Controls.Add(button8);
            panel1.Controls.Add(CatDGV);
            panel1.Controls.Add(CatId);
            panel1.Controls.Add(CatDescp);
            panel1.Controls.Add(button4);
            panel1.Controls.Add(CatName);
            panel1.Controls.Add(password);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(label2);
            panel1.ForeColor = SystemColors.ControlText;
            panel1.Location = new Point(139, 58);
            panel1.Name = "panel1";
            panel1.Size = new Size(752, 423);
            panel1.TabIndex = 2;
            // 
            // button6
            // 
            button6.BackColor = SystemColors.Control;
            button6.FlatAppearance.BorderSize = 0;
            button6.FlatStyle = FlatStyle.Flat;
            button6.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            button6.ForeColor = Color.Plum;
            button6.Location = new Point(240, 226);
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
            button7.Location = new Point(129, 226);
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
            button8.Location = new Point(20, 226);
            button8.Name = "button8";
            button8.Size = new Size(84, 28);
            button8.TabIndex = 7;
            button8.Text = "Add";
            button8.UseVisualStyleBackColor = false;
            button8.Click += button8_Click;
            // 
            // CatDGV
            // 
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.ForeColor = Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = Color.Black;
            CatDGV.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            CatDGV.BackgroundColor = SystemColors.Control;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Control;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            dataGridViewCellStyle2.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            CatDGV.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            CatDGV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Control;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            dataGridViewCellStyle3.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = Color.Black;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            CatDGV.DefaultCellStyle = dataGridViewCellStyle3;
            CatDGV.GridColor = SystemColors.ScrollBar;
            CatDGV.Location = new Point(340, 80);
            CatDGV.Name = "CatDGV";
            CatDGV.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = SystemColors.Control;
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            dataGridViewCellStyle4.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = Color.Black;
            dataGridViewCellStyle4.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            CatDGV.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            CatDGV.RowTemplate.Height = 25;
            CatDGV.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            CatDGV.Size = new Size(409, 334);
            CatDGV.TabIndex = 17;
            CatDGV.CellContentClick += CatDGV_CellContentClick;
            // 
            // CatId
            // 
            CatId.Location = new Point(119, 80);
            CatId.Name = "CatId";
            CatId.Size = new Size(177, 23);
            CatId.TabIndex = 8;
            // 
            // CatDescp
            // 
            CatDescp.Location = new Point(119, 167);
            CatDescp.Name = "CatDescp";
            CatDescp.Size = new Size(177, 23);
            CatDescp.TabIndex = 12;
            // 
            // button4
            // 
            button4.BackColor = Color.Plum;
            button4.FlatAppearance.BorderSize = 0;
            button4.FlatStyle = FlatStyle.Flat;
            button4.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point);
            button4.ForeColor = Color.Transparent;
            button4.Location = new Point(129, 3);
            button4.Name = "button4";
            button4.Size = new Size(451, 58);
            button4.TabIndex = 4;
            button4.Text = "MANAGE CATEGORY\r\n";
            button4.UseVisualStyleBackColor = false;
            // 
            // CatName
            // 
            CatName.Location = new Point(119, 120);
            CatName.Name = "CatName";
            CatName.Size = new Size(177, 23);
            CatName.TabIndex = 11;
            // 
            // password
            // 
            password.AutoSize = true;
            password.BackColor = Color.Plum;
            password.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point);
            password.ForeColor = Color.Transparent;
            password.Location = new Point(20, 78);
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
            label1.Location = new Point(20, 118);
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
            label2.Location = new Point(20, 165);
            label2.Name = "label2";
            label2.Size = new Size(94, 21);
            label2.TabIndex = 9;
            label2.Text = "Description";
            // 
            // button5
            // 
            button5.BackColor = SystemColors.Control;
            button5.FlatAppearance.BorderSize = 0;
            button5.FlatStyle = FlatStyle.Flat;
            button5.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point);
            button5.ForeColor = Color.Plum;
            button5.Location = new Point(835, -2);
            button5.Name = "button5";
            button5.Size = new Size(49, 45);
            button5.TabIndex = 20;
            button5.Text = "X";
            button5.UseVisualStyleBackColor = false;
            button5.Click += button5_Click;
            // 
            // button3
            // 
            button3.BackColor = SystemColors.Control;
            button3.FlatAppearance.BorderSize = 0;
            button3.FlatStyle = FlatStyle.Flat;
            button3.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point);
            button3.ForeColor = Color.Plum;
            button3.Location = new Point(0, 138);
            button3.Name = "button3";
            button3.Size = new Size(133, 41);
            button3.TabIndex = 24;
            button3.Text = "Products";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // button1
            // 
            button1.BackColor = SystemColors.Control;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point);
            button1.ForeColor = Color.Plum;
            button1.Location = new Point(8, 91);
            button1.Name = "button1";
            button1.Size = new Size(99, 41);
            button1.TabIndex = 22;
            button1.Text = "Sellers";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button12
            // 
            button12.BackColor = Color.Plum;
            button12.FlatAppearance.BorderSize = 0;
            button12.FlatStyle = FlatStyle.Flat;
            button12.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            button12.ForeColor = Color.Transparent;
            button12.Location = new Point(12, 448);
            button12.Name = "button12";
            button12.Size = new Size(107, 33);
            button12.TabIndex = 30;
            button12.Text = "Log Out";
            button12.UseVisualStyleBackColor = false;
            button12.Click += button12_Click;
            // 
            // CategoryForm3
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(892, 484);
            Controls.Add(button12);
            Controls.Add(button3);
            Controls.Add(button1);
            Controls.Add(button5);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "CategoryForm3";
            StartPosition = FormStartPosition.CenterScreen;
            Load += CategoryForm3_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)CatDGV).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button button6;
        private Button button7;
        private Button button8;
        private DataGridView CatDGV;
        private TextBox CatId;
        private TextBox CatDescp;
        private Button button4;
        private TextBox CatName;
        private Label password;
        private Label label1;
        private Label label2;
        private Button button5;
        private Button button3;
        private Button button1;
        private Button button12;
    }
}