namespace Supermarket
{
    partial class SellerForm3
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
            panel1 = new Panel();
            SrPwd = new TextBox();
            button6 = new Button();
            button7 = new Button();
            button8 = new Button();
            SrDGV = new DataGridView();
            SrPhone = new TextBox();
            label3 = new Label();
            label4 = new Label();
            SrId = new TextBox();
            SrAge = new TextBox();
            button4 = new Button();
            SrName = new TextBox();
            password = new Label();
            label1 = new Label();
            label2 = new Label();
            button3 = new Button();
            button1 = new Button();
            button5 = new Button();
            button12 = new Button();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)SrDGV).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.Plum;
            panel1.Controls.Add(SrPwd);
            panel1.Controls.Add(button6);
            panel1.Controls.Add(button7);
            panel1.Controls.Add(button8);
            panel1.Controls.Add(SrDGV);
            panel1.Controls.Add(SrPhone);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(SrId);
            panel1.Controls.Add(SrAge);
            panel1.Controls.Add(button4);
            panel1.Controls.Add(SrName);
            panel1.Controls.Add(password);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(label2);
            panel1.ForeColor = SystemColors.ControlText;
            panel1.Location = new Point(135, 52);
            panel1.Name = "panel1";
            panel1.Size = new Size(739, 415);
            panel1.TabIndex = 1;
            // 
            // SrPwd
            // 
            SrPwd.Location = new Point(119, 266);
            SrPwd.Name = "SrPwd";
            SrPwd.Size = new Size(177, 23);
            SrPwd.TabIndex = 18;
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
            // SrDGV
            // 
            SrDGV.BackgroundColor = SystemColors.Control;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = Color.Black;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            SrDGV.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            SrDGV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = Color.Black;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            SrDGV.DefaultCellStyle = dataGridViewCellStyle2;
            SrDGV.Location = new Point(336, 80);
            SrDGV.Name = "SrDGV";
            SrDGV.RowTemplate.Height = 25;
            SrDGV.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            SrDGV.Size = new Size(400, 332);
            SrDGV.TabIndex = 17;
            SrDGV.CellContentClick += dataGridView1_CellContentClick;
            // 
            // SrPhone
            // 
            SrPhone.Location = new Point(119, 212);
            SrPhone.Name = "SrPhone";
            SrPhone.Size = new Size(177, 23);
            SrPhone.TabIndex = 15;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Plum;
            label3.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label3.ForeColor = Color.Transparent;
            label3.Location = new Point(20, 214);
            label3.Name = "label3";
            label3.Size = new Size(82, 21);
            label3.TabIndex = 14;
            label3.Text = "Phone No";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Plum;
            label4.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label4.ForeColor = Color.Transparent;
            label4.Location = new Point(20, 264);
            label4.Name = "label4";
            label4.Size = new Size(79, 21);
            label4.TabIndex = 13;
            label4.Text = "Password";
            // 
            // SrId
            // 
            SrId.Location = new Point(119, 80);
            SrId.Name = "SrId";
            SrId.Size = new Size(177, 23);
            SrId.TabIndex = 8;
            // 
            // SrAge
            // 
            SrAge.Location = new Point(119, 167);
            SrAge.Name = "SrAge";
            SrAge.Size = new Size(177, 23);
            SrAge.TabIndex = 12;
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
            button4.Text = "MANAGE SELLER\r\n";
            button4.UseVisualStyleBackColor = false;
            // 
            // SrName
            // 
            SrName.Location = new Point(119, 120);
            SrName.Name = "SrName";
            SrName.Size = new Size(177, 23);
            SrName.TabIndex = 11;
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
            label2.Size = new Size(40, 21);
            label2.TabIndex = 9;
            label2.Text = "Age";
            // 
            // button3
            // 
            button3.BackColor = SystemColors.Control;
            button3.FlatAppearance.BorderSize = 0;
            button3.FlatStyle = FlatStyle.Flat;
            button3.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point);
            button3.ForeColor = Color.Plum;
            button3.Location = new Point(2, 141);
            button3.Name = "button3";
            button3.Size = new Size(127, 41);
            button3.TabIndex = 21;
            button3.Text = "Categories";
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
            button1.Location = new Point(2, 94);
            button1.Name = "button1";
            button1.Size = new Size(114, 41);
            button1.TabIndex = 19;
            button1.Text = "Products";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button5
            // 
            button5.BackColor = SystemColors.Control;
            button5.FlatAppearance.BorderSize = 0;
            button5.FlatStyle = FlatStyle.Flat;
            button5.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point);
            button5.ForeColor = Color.Plum;
            button5.Location = new Point(841, 1);
            button5.Name = "button5";
            button5.Size = new Size(49, 45);
            button5.TabIndex = 19;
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
            button12.Location = new Point(12, 434);
            button12.Name = "button12";
            button12.Size = new Size(107, 33);
            button12.TabIndex = 30;
            button12.Text = "Log Out";
            button12.UseVisualStyleBackColor = false;
            button12.Click += button12_Click;
            // 
            // SellerForm3
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(881, 479);
            Controls.Add(button12);
            Controls.Add(button5);
            Controls.Add(button3);
            Controls.Add(panel1);
            Controls.Add(button1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "SellerForm3";
            StartPosition = FormStartPosition.CenterScreen;
            Load += SellerForm3_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)SrDGV).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button button6;
        private Button button7;
        private Button button8;
        private DataGridView SrDGV;
        private TextBox SrPhone;
        private Label label3;
        private Label label4;
        private TextBox SrId;
        private TextBox SrAge;
        private Button button4;
        private TextBox SrName;
        private Label password;
        private Label label1;
        private Label label2;
        private Button button3;
        private Button button1;
        private TextBox SrPwd;
        private Button button5;
        private Button button12;
    }
}