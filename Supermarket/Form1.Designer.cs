namespace Supermarket
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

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
            label1 = new Label();
            password = new Label();
            username = new Label();
            UName = new TextBox();
            Pwd = new TextBox();
            loginbtn = new Button();
            clearbtn = new Button();
            exit = new Label();
            SelectR = new ComboBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Plum;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point);
            label1.ForeColor = Color.Transparent;
            label1.Location = new Point(157, 43);
            label1.Name = "label1";
            label1.Size = new Size(88, 32);
            label1.TabIndex = 0;
            label1.Text = "LOGIN\r\n";
            // 
            // password
            // 
            password.AutoSize = true;
            password.BackColor = Color.Plum;
            password.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point);
            password.ForeColor = Color.Transparent;
            password.Location = new Point(38, 198);
            password.Name = "password";
            password.Size = new Size(96, 25);
            password.TabIndex = 1;
            password.Text = "Password";
            // 
            // username
            // 
            username.AutoSize = true;
            username.BackColor = Color.Plum;
            username.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point);
            username.ForeColor = Color.Transparent;
            username.Location = new Point(38, 151);
            username.Name = "username";
            username.Size = new Size(101, 25);
            username.TabIndex = 2;
            username.Text = "Username";
            // 
            // UName
            // 
            UName.Location = new Point(191, 153);
            UName.Name = "UName";
            UName.Size = new Size(177, 23);
            UName.TabIndex = 3;
            // 
            // Pwd
            // 
            Pwd.Location = new Point(191, 200);
            Pwd.Name = "Pwd";
            Pwd.Size = new Size(177, 23);
            Pwd.TabIndex = 4;
            // 
            // loginbtn
            // 
            loginbtn.BackColor = Color.Violet;
            loginbtn.FlatStyle = FlatStyle.Flat;
            loginbtn.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            loginbtn.ForeColor = Color.Transparent;
            loginbtn.Location = new Point(218, 239);
            loginbtn.Name = "loginbtn";
            loginbtn.Size = new Size(115, 39);
            loginbtn.TabIndex = 5;
            loginbtn.Text = "Login";
            loginbtn.UseVisualStyleBackColor = false;
            loginbtn.Click += loginbtn_Click;
            // 
            // clearbtn
            // 
            clearbtn.BackColor = Color.Plum;
            clearbtn.FlatAppearance.BorderColor = SystemColors.ScrollBar;
            clearbtn.FlatAppearance.BorderSize = 0;
            clearbtn.FlatStyle = FlatStyle.Flat;
            clearbtn.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point);
            clearbtn.ForeColor = Color.Transparent;
            clearbtn.Location = new Point(218, 284);
            clearbtn.Name = "clearbtn";
            clearbtn.Size = new Size(115, 32);
            clearbtn.TabIndex = 6;
            clearbtn.Text = "Clear";
            clearbtn.UseVisualStyleBackColor = false;
            clearbtn.Click += clearbtn_Click;
            // 
            // exit
            // 
            exit.AutoSize = true;
            exit.BackColor = Color.Plum;
            exit.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point);
            exit.ForeColor = Color.Transparent;
            exit.Location = new Point(394, 9);
            exit.Name = "exit";
            exit.Size = new Size(30, 32);
            exit.TabIndex = 7;
            exit.Text = "X";
            exit.Click += exit_Click;
            // 
            // SelectR
            // 
            SelectR.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            SelectR.ForeColor = Color.Purple;
            SelectR.FormattingEnabled = true;
            SelectR.Items.AddRange(new object[] { "Admin", "Seller" });
            SelectR.Location = new Point(191, 111);
            SelectR.Name = "SelectR";
            SelectR.Size = new Size(177, 28);
            SelectR.TabIndex = 8;
            SelectR.Text = "Select your role";
            // 
            // Form1
            // 
            BackColor = Color.Plum;
            ClientSize = new Size(436, 360);
            Controls.Add(SelectR);
            Controls.Add(exit);
            Controls.Add(clearbtn);
            Controls.Add(loginbtn);
            Controls.Add(Pwd);
            Controls.Add(UName);
            Controls.Add(username);
            Controls.Add(password);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ContextMenuStrip contextMenuStrip1;
        private Label label1;
        private Label password;
        private Label username;
        private TextBox UName;
        private TextBox Pwd;
        private Button loginbtn;
        private Button clearbtn;
        private Label exit;
        private ComboBox SelectR;
    }
}