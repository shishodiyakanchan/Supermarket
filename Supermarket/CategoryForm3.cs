using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Supermarket
{
    public partial class CategoryForm3 : Form
    {
        public CategoryForm3()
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
                string query = "insert into categorytbl (CategoryId,CategoryName,CategoryDescp) values(" + CatId.Text + ",'" + CatName.Text + "','" + CatDescp.Text + "')";
                MySqlCommand cmd = new MySqlCommand(query, con);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Category Added Successfully");
                con.Close();
                displayGrid();
                CatId.Text = "";
                CatName.Text = "";
                CatDescp.Text = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void displayGrid()
        {
            MySqlConnection con = new MySqlConnection();
            string connectstr = "server=localhost;uid=root;pwd=kanchan;database=supermart";
            con.ConnectionString = connectstr;
            con.Open();
            string query = "select * from categorytbl";
            MySqlDataAdapter mysda = new MySqlDataAdapter(query, con);
            MySqlCommandBuilder builder = new MySqlCommandBuilder(mysda);
            var ds = new DataSet();
            mysda.Fill(ds);
            CatDGV.DataSource = ds.Tables[0];
            con.Close();
        }
        private void CategoryForm3_Load(object sender, EventArgs e)
        {
            displayGrid();
        }

        private void CatDGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            CatId.Text = CatDGV.SelectedRows[0].Cells[0].Value.ToString();
            CatName.Text = CatDGV.SelectedRows[0].Cells[1].Value.ToString();
            CatDescp.Text = CatDGV.SelectedRows[0].Cells[2].Value.ToString();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            try
            {
                if (CatId.Text == "")
                {
                    MessageBox.Show("Select Category For Deletion");
                }
                else
                {
                    MySqlConnection con = new MySqlConnection();
                    string connectstr = "server=localhost;uid=root;pwd=kanchan;database=supermart";
                    con.ConnectionString = connectstr;
                    con.Open();
                    string query = "delete from categorytbl where CategoryId = " + CatId.Text + "";
                    MySqlCommand cmd = new MySqlCommand(query, con);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Deleted Successfully");
                    con.Close();
                    displayGrid();
                    CatId.Text = "";
                    CatName.Text = "";
                    CatDescp.Text = "";
                }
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
                if (CatId.Text == "" || CatName.Text == "" || CatDescp.Text == "")
                {
                    MessageBox.Show("Information Not Available");
                }
                else
                {
                    MySqlConnection con = new MySqlConnection();
                    string connectstr = "server=localhost;uid=root;pwd=kanchan;database=supermart";
                    con.ConnectionString = connectstr;
                    con.Open();
                    string query = "update categorytbl set CategoryId = " + CatId.Text + ", CategoryName = '" + CatName.Text + "', CategoryDescp = '" + CatDescp.Text + "' where CategoryId = " + CatId.Text + "";
                    MySqlCommand cmd = new MySqlCommand(query, con);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Edited Successfully");
                    con.Close();
                    displayGrid();
                    CatId.Text = "";
                    CatName.Text = "";
                    CatDescp.Text = "";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            ProductForm3 prodobj = new ProductForm3();
            prodobj.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            SellerForm3 Srobj = new SellerForm3();
            Srobj.Show();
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
