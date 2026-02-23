using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using Org.BouncyCastle.Tls;

namespace Supermarket
{
    public partial class SellerForm3 : Form
    {
        public SellerForm3()
        {
            InitializeComponent();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            try
            {
                MySqlConnection con = new MySqlConnection();
                string connectstr = "server=localhost;uid=root;pwd=kanchan;database=supermart";
                con.ConnectionString = connectstr;
                con.Open();
                string query = "insert into sellertbl (SellerId,SellerName,SellerAge,SellerPhone,SellerPassword) values(" + SrId.Text + ",'" + SrName.Text + "','" + SrAge.Text + "','" + SrPhone.Text + "','" + SrPwd.Text + "')";
                MySqlCommand cmd = new MySqlCommand(query, con);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Seller Added Successfully");
                con.Close();
                displayGrid();
                SrId.Text = "";
                SrName.Text = "";
                SrAge.Text = "";
                SrPhone.Text = "";
                SrPwd.Text = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            try
            {
                if (SrId.Text == "" || SrName.Text == "" || SrAge.Text == "" || SrPhone.Text == "" || SrPwd.Text == "")
                {
                    MessageBox.Show("Information Not Available");
                }
                else
                {
                    MySqlConnection con = new MySqlConnection();
                    string connectstr = "server=localhost;uid=root;pwd=kanchan;database=supermart";
                    con.ConnectionString = connectstr;
                    con.Open();
                    string query = "update sellertbl set SellerId = " + SrId.Text + ", SellerName = '" + SrName.Text + "', SellerAge = '" + SrAge.Text + "', SellerPhone = '" + SrPhone.Text + "', SellerPassword = '" + SrPwd.Text + "'where SellerId = " + SrId.Text + "";
                    MySqlCommand cmd = new MySqlCommand(query, con);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Edited Successfully");
                    con.Close();
                    displayGrid();
                    SrId.Text = "";
                    SrName.Text = "";
                    SrAge.Text = "";
                    SrPhone.Text = "";
                    SrPwd.Text = "";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            try
            {
                if (SrId.Text == "")
                {
                    MessageBox.Show("Select Product For Deletion");
                }
                else
                {
                    MySqlConnection con = new MySqlConnection();
                    string connectstr = "server=localhost;uid=root;pwd=kanchan;database=supermart";
                    con.ConnectionString = connectstr;
                    con.Open();
                    string query = "delete from sellertbl where SellerId = " + SrId.Text + "";
                    MySqlCommand cmd = new MySqlCommand(query, con);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Deleted Successfully");
                    con.Close();
                    displayGrid();
                    SrId.Text = "";
                    SrName.Text = "";
                    SrAge.Text = "";
                    SrPhone.Text = "";
                    SrPwd.Text = "";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            SrId.Text = SrDGV.SelectedRows[0].Cells[0].Value.ToString();
            SrName.Text = SrDGV.SelectedRows[0].Cells[1].Value.ToString();
            SrAge.Text = SrDGV.SelectedRows[0].Cells[2].Value.ToString();
            SrPhone.Text = SrDGV.SelectedRows[0].Cells[3].Value.ToString();
            SrPwd.Text = SrDGV.SelectedRows[0].Cells[4].Value.ToString();
        }

        private void displayGrid()
        {
            MySqlConnection con = new MySqlConnection();
            string connectstr = "server=localhost;uid=root;pwd=kanchan;database=supermart";
            con.ConnectionString = connectstr;
            con.Open();
            string query = "select * from sellertbl";
            MySqlDataAdapter mysda = new MySqlDataAdapter(query, con);
            MySqlCommandBuilder builder = new MySqlCommandBuilder(mysda);
            var ds = new DataSet();
            mysda.Fill(ds);
            SrDGV.DataSource = ds.Tables[0];
            con.Close();
        }
        private void SellerForm3_Load(object sender, EventArgs e)
        {
            displayGrid();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ProductForm3 Prodobj = new ProductForm3();
            Prodobj.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            CategoryForm3 Catobj = new CategoryForm3();
            Catobj.Show();
            this.Hide();
        }


        private void button12_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form1 loginobj = new Form1();
            loginobj.Show();
        }
    }
}
