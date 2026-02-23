namespace Supermarket
{
    partial class Form2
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form2));
            Supermarketlb = new Label();
            progress = new ProgressBar();
            pictureBox1 = new PictureBox();
            modelb = new Label();
            timer1 = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // Supermarketlb
            // 
            Supermarketlb.AutoSize = true;
            Supermarketlb.BackColor = Color.Plum;
            Supermarketlb.Font = new Font("Segoe UI", 18F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point);
            Supermarketlb.Location = new Point(43, 27);
            Supermarketlb.Name = "Supermarketlb";
            Supermarketlb.Size = new Size(464, 32);
            Supermarketlb.TabIndex = 1;
            Supermarketlb.Text = " SUPERMARKET MANAGEMENT SYSTEM\r\n";
            // 
            // progress
            // 
            progress.BackColor = Color.Plum;
            progress.ForeColor = Color.Plum;
            progress.Location = new Point(-3, 308);
            progress.Name = "progress";
            progress.Size = new Size(553, 14);
            progress.TabIndex = 2;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(204, 138);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(157, 118);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 3;
            pictureBox1.TabStop = false;
            // 
            // modelb
            // 
            modelb.AutoSize = true;
            modelb.BackColor = Color.Plum;
            modelb.Font = new Font("Segoe UI", 12F, FontStyle.Italic, GraphicsUnit.Point);
            modelb.ForeColor = Color.Transparent;
            modelb.Location = new Point(190, 77);
            modelb.Name = "modelb";
            modelb.Size = new Size(186, 21);
            modelb.TabIndex = 4;
            modelb.Text = "Online And Offline  Mode";
            // 
            // timer1
            // 
            timer1.Tick += timer1_Tick;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Plum;
            ClientSize = new Size(549, 321);
            Controls.Add(modelb);
            Controls.Add(pictureBox1);
            Controls.Add(progress);
            Controls.Add(Supermarketlb);
            ForeColor = Color.Transparent;
            FormBorderStyle = FormBorderStyle.None;
            Name = "Form2";
            StartPosition = FormStartPosition.CenterScreen;
            Load += Form2_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Supermarketlb;
        private ProgressBar progress;
        private PictureBox pictureBox1;
        private Label modelb;
        private System.Windows.Forms.Timer timer1;
    }
}