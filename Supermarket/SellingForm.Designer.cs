namespace Supermarket
{
    partial class SellingForm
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
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle9 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SellingForm));
            panel1 = new Panel();
            Rslb = new Button();
            button10 = new Button();
            TotalAlb = new Button();
            SNamelb = new Button();
            OrderDGV = new DataGridView();
            ProductID = new DataGridViewTextBoxColumn();
            ProductName = new DataGridViewTextBoxColumn();
            Price = new DataGridViewTextBoxColumn();
            Ouantity = new DataGridViewTextBoxColumn();
            Total = new DataGridViewTextBoxColumn();
            button1 = new Button();
            SellDGV = new DataGridView();
            SDatelb = new Label();
            button9 = new Button();
            button7 = new Button();
            button8 = new Button();
            SelectCat = new ComboBox();
            BillDGV = new DataGridView();
            SellQty = new TextBox();
            label3 = new Label();
            BIDlb = new TextBox();
            SellP = new TextBox();
            button4 = new Button();
            SellName = new TextBox();
            password = new Label();
            label1 = new Label();
            label2 = new Label();
            button5 = new Button();
            printPreviewDialog1 = new PrintPreviewDialog();
            printDocument1 = new System.Drawing.Printing.PrintDocument();
            button12 = new Button();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)OrderDGV).BeginInit();
            ((System.ComponentModel.ISupportInitialize)SellDGV).BeginInit();
            ((System.ComponentModel.ISupportInitialize)BillDGV).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.Plum;
            panel1.Controls.Add(Rslb);
            panel1.Controls.Add(button10);
            panel1.Controls.Add(TotalAlb);
            panel1.Controls.Add(SNamelb);
            panel1.Controls.Add(OrderDGV);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(SellDGV);
            panel1.Controls.Add(SDatelb);
            panel1.Controls.Add(button9);
            panel1.Controls.Add(button7);
            panel1.Controls.Add(button8);
            panel1.Controls.Add(SelectCat);
            panel1.Controls.Add(BillDGV);
            panel1.Controls.Add(SellQty);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(BIDlb);
            panel1.Controls.Add(SellP);
            panel1.Controls.Add(button4);
            panel1.Controls.Add(SellName);
            panel1.Controls.Add(password);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(label2);
            panel1.ForeColor = SystemColors.ControlText;
            panel1.Location = new Point(135, 40);
            panel1.Name = "panel1";
            panel1.Size = new Size(827, 577);
            panel1.TabIndex = 1;
            panel1.Paint += panel1_Paint;
            // 
            // Rslb
            // 
            Rslb.BackColor = Color.Plum;
            Rslb.FlatAppearance.BorderSize = 0;
            Rslb.FlatStyle = FlatStyle.Flat;
            Rslb.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            Rslb.ForeColor = Color.Transparent;
            Rslb.Location = new Point(562, 279);
            Rslb.Name = "Rslb";
            Rslb.Size = new Size(258, 33);
            Rslb.TabIndex = 28;
            Rslb.Text = "Rs";
            Rslb.UseVisualStyleBackColor = false;
            // 
            // button10
            // 
            button10.BackColor = Color.Plum;
            button10.FlatAppearance.BorderSize = 0;
            button10.FlatStyle = FlatStyle.Flat;
            button10.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            button10.ForeColor = Color.Transparent;
            button10.Location = new Point(324, 318);
            button10.Name = "button10";
            button10.Size = new Size(148, 33);
            button10.TabIndex = 27;
            button10.Text = "SELLS LIST";
            button10.UseVisualStyleBackColor = false;
            // 
            // TotalAlb
            // 
            TotalAlb.BackColor = Color.Plum;
            TotalAlb.FlatAppearance.BorderSize = 0;
            TotalAlb.FlatStyle = FlatStyle.Flat;
            TotalAlb.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            TotalAlb.ForeColor = Color.Transparent;
            TotalAlb.Location = new Point(394, 279);
            TotalAlb.Name = "TotalAlb";
            TotalAlb.Size = new Size(130, 33);
            TotalAlb.TabIndex = 26;
            TotalAlb.Text = "Amount   Rs";
            TotalAlb.UseVisualStyleBackColor = false;
            // 
            // SNamelb
            // 
            SNamelb.BackColor = Color.Plum;
            SNamelb.FlatAppearance.BorderSize = 0;
            SNamelb.FlatStyle = FlatStyle.Flat;
            SNamelb.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            SNamelb.ForeColor = Color.Transparent;
            SNamelb.Location = new Point(36, 22);
            SNamelb.Name = "SNamelb";
            SNamelb.Size = new Size(87, 33);
            SNamelb.TabIndex = 25;
            SNamelb.Text = "Seller";
            SNamelb.UseVisualStyleBackColor = false;
            // 
            // OrderDGV
            // 
            dataGridViewCellStyle1.BackColor = Color.White;
            dataGridViewCellStyle1.ForeColor = Color.Black;
            OrderDGV.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            OrderDGV.BackgroundColor = SystemColors.Control;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.ControlLight;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            dataGridViewCellStyle2.ForeColor = Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = Color.Black;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            OrderDGV.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            OrderDGV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            OrderDGV.Columns.AddRange(new DataGridViewColumn[] { ProductID, ProductName, Price, Ouantity, Total });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Window;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            dataGridViewCellStyle3.ForeColor = Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = Color.Black;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            OrderDGV.DefaultCellStyle = dataGridViewCellStyle3;
            OrderDGV.Location = new Point(324, 94);
            OrderDGV.Name = "OrderDGV";
            OrderDGV.RowTemplate.Height = 25;
            OrderDGV.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            OrderDGV.Size = new Size(496, 179);
            OrderDGV.TabIndex = 24;
            // 
            // ProductID
            // 
            ProductID.HeaderText = "ProdID";
            ProductID.Name = "ProductID";
            // 
            // ProductName
            // 
            ProductName.HeaderText = "ProductName";
            ProductName.Name = "ProductName";
            // 
            // Price
            // 
            Price.HeaderText = "Price";
            Price.Name = "Price";
            // 
            // Ouantity
            // 
            Ouantity.HeaderText = "Quantity";
            Ouantity.Name = "Ouantity";
            // 
            // Total
            // 
            Total.HeaderText = "Total";
            Total.Name = "Total";
            // 
            // button1
            // 
            button1.BackColor = SystemColors.Control;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            button1.ForeColor = Color.Plum;
            button1.Location = new Point(12, 257);
            button1.Name = "button1";
            button1.Size = new Size(294, 28);
            button1.TabIndex = 23;
            button1.Text = "Add Product";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // SellDGV
            // 
            dataGridViewCellStyle4.BackColor = Color.White;
            dataGridViewCellStyle4.ForeColor = Color.Black;
            SellDGV.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            SellDGV.BackgroundColor = SystemColors.Control;
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = SystemColors.ControlLight;
            dataGridViewCellStyle5.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            dataGridViewCellStyle5.ForeColor = Color.Black;
            dataGridViewCellStyle5.SelectionBackColor = Color.Black;
            dataGridViewCellStyle5.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.True;
            SellDGV.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            SellDGV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = SystemColors.Window;
            dataGridViewCellStyle6.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            dataGridViewCellStyle6.ForeColor = Color.Black;
            dataGridViewCellStyle6.SelectionBackColor = Color.Black;
            dataGridViewCellStyle6.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.False;
            SellDGV.DefaultCellStyle = dataGridViewCellStyle6;
            SellDGV.Location = new Point(12, 340);
            SellDGV.Name = "SellDGV";
            SellDGV.RowTemplate.Height = 25;
            SellDGV.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            SellDGV.Size = new Size(294, 226);
            SellDGV.TabIndex = 22;
            SellDGV.CellContentClick += SellDGV_CellContentClick;
            // 
            // SDatelb
            // 
            SDatelb.AutoSize = true;
            SDatelb.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            SDatelb.ForeColor = Color.White;
            SDatelb.Location = new Point(728, 22);
            SDatelb.Name = "SDatelb";
            SDatelb.Size = new Size(42, 20);
            SDatelb.TabIndex = 21;
            SDatelb.Text = "Date";
            // 
            // button9
            // 
            button9.BackColor = SystemColors.Control;
            button9.FlatAppearance.BorderSize = 0;
            button9.FlatStyle = FlatStyle.Flat;
            button9.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            button9.ForeColor = Color.Plum;
            button9.Location = new Point(186, 302);
            button9.Name = "button9";
            button9.Size = new Size(120, 28);
            button9.TabIndex = 20;
            button9.Text = "Refresh";
            button9.UseVisualStyleBackColor = false;
            button9.Click += button9_Click;
            // 
            // button7
            // 
            button7.BackColor = SystemColors.Control;
            button7.FlatAppearance.BorderSize = 0;
            button7.FlatStyle = FlatStyle.Flat;
            button7.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            button7.ForeColor = Color.Plum;
            button7.Location = new Point(590, 541);
            button7.Name = "button7";
            button7.Size = new Size(217, 28);
            button7.TabIndex = 6;
            button7.Text = "Print";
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
            button8.Location = new Point(353, 541);
            button8.Name = "button8";
            button8.Size = new Size(203, 28);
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
            SelectCat.Location = new Point(12, 302);
            SelectCat.Name = "SelectCat";
            SelectCat.Size = new Size(168, 28);
            SelectCat.TabIndex = 18;
            SelectCat.Text = "Select Category";
            SelectCat.SelectionChangeCommitted += SelectCat_SelectionChangeCommitted;
            // 
            // BillDGV
            // 
            dataGridViewCellStyle7.BackColor = Color.White;
            dataGridViewCellStyle7.ForeColor = Color.Black;
            BillDGV.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle7;
            BillDGV.BackgroundColor = SystemColors.Control;
            dataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = SystemColors.ControlLight;
            dataGridViewCellStyle8.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            dataGridViewCellStyle8.ForeColor = Color.Black;
            dataGridViewCellStyle8.SelectionBackColor = Color.Black;
            dataGridViewCellStyle8.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = DataGridViewTriState.True;
            BillDGV.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle8;
            BillDGV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle9.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = SystemColors.Window;
            dataGridViewCellStyle9.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            dataGridViewCellStyle9.ForeColor = Color.Black;
            dataGridViewCellStyle9.SelectionBackColor = Color.Black;
            dataGridViewCellStyle9.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle9.WrapMode = DataGridViewTriState.False;
            BillDGV.DefaultCellStyle = dataGridViewCellStyle9;
            BillDGV.Location = new Point(327, 357);
            BillDGV.Name = "BillDGV";
            BillDGV.RowTemplate.Height = 25;
            BillDGV.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            BillDGV.Size = new Size(493, 174);
            BillDGV.TabIndex = 17;
            BillDGV.CellContentClick += BillDGV_CellContentClick;
            // 
            // SellQty
            // 
            SellQty.Location = new Point(129, 228);
            SellQty.Name = "SellQty";
            SellQty.Size = new Size(177, 23);
            SellQty.TabIndex = 15;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Plum;
            label3.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label3.ForeColor = Color.Transparent;
            label3.Location = new Point(12, 226);
            label3.Name = "label3";
            label3.Size = new Size(72, 21);
            label3.TabIndex = 14;
            label3.Text = "Quantity";
            // 
            // BIDlb
            // 
            BIDlb.Location = new Point(129, 96);
            BIDlb.Name = "BIDlb";
            BIDlb.Size = new Size(177, 23);
            BIDlb.TabIndex = 8;
            // 
            // SellP
            // 
            SellP.Enabled = false;
            SellP.Location = new Point(129, 181);
            SellP.Name = "SellP";
            SellP.Size = new Size(177, 23);
            SellP.TabIndex = 12;
            // 
            // button4
            // 
            button4.BackColor = Color.Plum;
            button4.FlatAppearance.BorderSize = 0;
            button4.FlatStyle = FlatStyle.Flat;
            button4.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point);
            button4.ForeColor = Color.Transparent;
            button4.Location = new Point(164, 3);
            button4.Name = "button4";
            button4.Size = new Size(451, 45);
            button4.TabIndex = 4;
            button4.Text = "SELLING";
            button4.UseVisualStyleBackColor = false;
            // 
            // SellName
            // 
            SellName.Enabled = false;
            SellName.Location = new Point(129, 136);
            SellName.Name = "SellName";
            SellName.Size = new Size(177, 23);
            SellName.TabIndex = 11;
            // 
            // password
            // 
            password.AutoSize = true;
            password.BackColor = Color.Plum;
            password.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point);
            password.ForeColor = Color.Transparent;
            password.Location = new Point(12, 94);
            password.Name = "password";
            password.Size = new Size(52, 21);
            password.TabIndex = 5;
            password.Text = "Bill ID";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Plum;
            label1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label1.ForeColor = Color.Transparent;
            label1.Location = new Point(12, 138);
            label1.Name = "label1";
            label1.Size = new Size(111, 21);
            label1.TabIndex = 10;
            label1.Text = "ProductName";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Plum;
            label2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label2.ForeColor = Color.Transparent;
            label2.Location = new Point(12, 181);
            label2.Name = "label2";
            label2.Size = new Size(46, 21);
            label2.TabIndex = 9;
            label2.Text = "Price";
            // 
            // button5
            // 
            button5.BackColor = SystemColors.Control;
            button5.FlatAppearance.BorderSize = 0;
            button5.FlatStyle = FlatStyle.Flat;
            button5.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point);
            button5.ForeColor = Color.Plum;
            button5.Location = new Point(915, 0);
            button5.Name = "button5";
            button5.Size = new Size(47, 34);
            button5.TabIndex = 23;
            button5.Text = "X";
            button5.UseVisualStyleBackColor = false;
            button5.Click += button5_Click;
            // 
            // printPreviewDialog1
            // 
            printPreviewDialog1.AutoScrollMargin = new Size(0, 0);
            printPreviewDialog1.AutoScrollMinSize = new Size(0, 0);
            printPreviewDialog1.ClientSize = new Size(400, 300);
            printPreviewDialog1.Document = printDocument1;
            printPreviewDialog1.Enabled = true;
            printPreviewDialog1.Icon = (Icon)resources.GetObject("printPreviewDialog1.Icon");
            printPreviewDialog1.Name = "printPreviewDialog1";
            printPreviewDialog1.Visible = false;
            // 
            // printDocument1
            // 
            printDocument1.PrintPage += printDocument1_PrintPage;
            // 
            // button12
            // 
            button12.BackColor = Color.Plum;
            button12.FlatAppearance.BorderSize = 0;
            button12.FlatStyle = FlatStyle.Flat;
            button12.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            button12.ForeColor = Color.Transparent;
            button12.Location = new Point(12, 584);
            button12.Name = "button12";
            button12.Size = new Size(107, 33);
            button12.TabIndex = 29;
            button12.Text = "Log Out";
            button12.UseVisualStyleBackColor = false;
            button12.Click += button12_Click;
            // 
            // SellingForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(967, 621);
            Controls.Add(button12);
            Controls.Add(button5);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "SellingForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SellingForm";
            Load += SellingForm_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)OrderDGV).EndInit();
            ((System.ComponentModel.ISupportInitialize)SellDGV).EndInit();
            ((System.ComponentModel.ISupportInitialize)BillDGV).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private DataGridView SellDGV;
        private Label SDatelb;
        private Button button9;
        private Button button7;
        private Button button8;
        private ComboBox SelectCat;
        private DataGridView BillDGV;
        private TextBox SellQty;
        private Label label3;
        private TextBox BIDlb;
        private TextBox SellP;
        private Button button4;
        private TextBox SellName;
        private Label password;
        private Label label1;
        private Label label2;
        private Button button5;
        private Button Rslb;
        private Button button10;
        private Button TotalAlb;
        private Button SNamelb;
        private DataGridView OrderDGV;
        private Button button1;
        private DataGridViewTextBoxColumn ProductID;
        private DataGridViewTextBoxColumn ProductName;
        private DataGridViewTextBoxColumn Price;
        private DataGridViewTextBoxColumn Ouantity;
        private DataGridViewTextBoxColumn Total;
        private PrintPreviewDialog printPreviewDialog1;
        private System.Drawing.Printing.PrintDocument printDocument1;
        private Button button12;
    }
}