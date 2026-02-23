using MySql.Data.MySqlClient;
using System.Data;

namespace Supermarket
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        public static string SellerName = "";
        private void exit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void clearbtn_Click(object sender, EventArgs e)
        {
            UName.Text = "";
            Pwd.Text = "";
        }

        private void loginbtn_Click(object sender, EventArgs e)
        {
            if (UName.Text == "" || Pwd.Text == "")
            {
                MessageBox.Show("Enter Username and Password");
            }
            else
            {
                if (SelectR.SelectedIndex > -1)
                {


                    if (SelectR.SelectedItem.ToString() == "Admin")
                    {
                        if (UName.Text == "Admin" && Pwd.Text == "Admin")
                        {
                            ProductForm3 Prodobj = new ProductForm3();
                            Prodobj.Show();
                            this.Hide();
                        }
                        else
                        {
                            MessageBox.Show("Invalid Username or Password");
                        }
                    }
                    else
                    {
                        MySqlConnection con = new MySqlConnection();
                        string connectstr = "server=localhost;uid=root;pwd=kanchan;database=supermart";
                        con.ConnectionString = connectstr;
                        con.Open();
                        MySqlDataAdapter mysda = new MySqlDataAdapter("Select count(8) from sellertbl where SellerName='"+UName.Text+"' and SellerPassword='"+Pwd.Text+"'",con);
                        DataTable dt = new DataTable();
                        mysda.Fill(dt);
                        if (dt.Rows[0][0].ToString() == "1")
                        {
                            SellerName = UName.Text;
                            SellingForm sellobj = new SellingForm();
                            sellobj.Show();
                            this.Hide();
                            con.Close();
                        }
                        else
                        {
                            MessageBox.Show("Invalid Username or Password");
                        }
                        con.Close();
                    }
                }
                else
                {
                    MessageBox.Show("Select your Role");
                }
            }
        }
    }
}