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

namespace Supermarket
{
    public partial class ProductForm3 : Form
    {
        public ProductForm3()
        {
            InitializeComponent();
        }
        private void button5_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        private void connectCatDb()
        {
            MySqlConnection con = new MySqlConnection();
            string connectstr = "server=localhost;uid=root;pwd=kanchan;database=supermart";
            con.ConnectionString = connectstr;
            con.Open();
            MySqlCommand cmd = new MySqlCommand("select CategoryName from categorytbl", con);
            MySqlDataReader mysdr;
            mysdr = cmd.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Columns.Add("CategoryName", typeof(string));
            dt.Load(mysdr);
            SelectCat.ValueMember = "categoryName";
            SelectCat.DataSource = dt;
            SelectCate.ValueMember = "categoryName";
            SelectCate.DataSource = dt;
            con.Close();
        }


        private void displayGrid()
        {
            MySqlConnection con = new MySqlConnection();
            string connectstr = "server=localhost;uid=root;pwd=kanchan;database=supermart";
            con.ConnectionString = connectstr;
            con.Open();
            string query = "select * from producttbl";
            MySqlDataAdapter mysda = new MySqlDataAdapter(query, con);
            MySqlCommandBuilder builder = new MySqlCommandBuilder(mysda);
            var ds = new DataSet();
            mysda.Fill(ds);
            ProdDGV.DataSource = ds.Tables[0];
            con.Close();
        }
        private void ProductForm3_Load(object sender, EventArgs e)
        {
            connectCatDb();
            displayGrid();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            CategoryForm3 catobj = new CategoryForm3();
            catobj.Show();
            this.Hide();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            try
            {
                MySqlConnection con = new MySqlConnection();
                string connectstr = "server=localhost;uid=root;pwd=kanchan;database=supermart";
                con.ConnectionString = connectstr;
                con.Open();
                string query = "insert into producttbl (ProductId,ProductName,ProductQty,ProductPrice,ProductCat) values(" + ProdId.Text + ",'" + ProdName.Text + "','" + ProdQty.Text + "','" + ProdP.Text + "','" + SelectCat.Text + "')";
                MySqlCommand cmd = new MySqlCommand(query, con);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Product Added Successfully");
                con.Close();
                displayGrid();
                ProdId.Text = "";
                ProdName.Text = "";
                ProdQty.Text = "";
                ProdP.Text = "";
                SelectCat.Text = "";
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
                if (ProdId.Text == "")
                {
                    MessageBox.Show("Select Product For Deletion");
                }
                else
                {
                    MySqlConnection con = new MySqlConnection();
                    string connectstr = "server=localhost;uid=root;pwd=kanchan;database=supermart";
                    con.ConnectionString = connectstr;
                    con.Open();
                    string query = "delete from producttbl where ProductId = " + ProdId.Text + "";
                    MySqlCommand cmd = new MySqlCommand(query, con);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Deleted Successfully");
                    con.Close();
                    displayGrid();
                    ProdId.Text = "";
                    ProdName.Text = "";
                    ProdQty.Text = "";
                    ProdP.Text = "";
                    SelectCat.Text = "";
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
                if (ProdId.Text == "" || ProdName.Text == "" || ProdQty.Text == "" || ProdP.Text == "" || ProdQty.Text == "")
                {
                    MessageBox.Show("Information Not Available");
                }
                else
                {
                    MySqlConnection con = new MySqlConnection();
                    string connectstr = "server=localhost;uid=root;pwd=kanchan;database=supermart";
                    con.ConnectionString = connectstr;
                    con.Open();
                    string query = "update producttbl set ProductId = " + ProdId.Text + ", ProductName = '" + ProdName.Text + "', ProductQty = '" + ProdQty.Text + "', ProductPrice = '" + ProdP.Text + "' where ProductId = " + ProdId.Text + "";
                    MySqlCommand cmd = new MySqlCommand(query, con);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Edited Successfully");
                    con.Close();
                    displayGrid();
                    ProdId.Text = "";
                    ProdName.Text = "";
                    ProdQty.Text = "";
                    ProdP.Text = "";
                    SelectCat.Text = "";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void ProdDGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            ProdId.Text = ProdDGV.SelectedRows[0].Cells[0].Value.ToString();
            ProdName.Text = ProdDGV.SelectedRows[0].Cells[1].Value.ToString();
            ProdQty.Text = ProdDGV.SelectedRows[0].Cells[2].Value.ToString();
            ProdP.Text = ProdDGV.SelectedRows[0].Cells[3].Value.ToString();
            SelectCat.Text = ProdDGV.SelectedRows[0].Cells[4].Value.ToString();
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

        private void SelectCate_SelectedIndexChanged(object sender, EventArgs e)
        {
            MySqlConnection con = new MySqlConnection();
            string connectstr = "server=localhost;uid=root;pwd=kanchan;database=supermart";
            con.ConnectionString = connectstr;
            con.Open();
            string query = "select * from producttbl where ProductCat='" + SelectCate.SelectedValue + "'";
            MySqlDataAdapter mysda = new MySqlDataAdapter(query, con);
            MySqlCommandBuilder builder = new MySqlCommandBuilder(mysda);
            var ds = new DataSet();
            mysda.Fill(ds);
            ProdDGV.DataSource = ds.Tables[0];
            con.Close();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            displayGrid();
        }
    }
}
