using MySql.Data.MySqlClient;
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
    public partial class SellingForm : Form
    {
        public SellingForm()
        {
            InitializeComponent();
        }

        private void displayGrid()
        {
            MySqlConnection con = new MySqlConnection();
            string connectstr = "server=localhost;uid=root;pwd=kanchan;database=supermart";
            con.ConnectionString = connectstr;
            con.Open();
            string query = "select ProductName, ProductQty from producttbl";
            MySqlDataAdapter mysda = new MySqlDataAdapter(query, con);
            MySqlCommandBuilder builder = new MySqlCommandBuilder(mysda);
            var ds = new DataSet();
            mysda.Fill(ds);
            SellDGV.DataSource = ds.Tables[0];
            con.Close();
        }

        int flag = 0;
        private void SellDGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            SellName.Text = SellDGV.SelectedRows[0].Cells[0].Value.ToString();
            SellP.Text = SellDGV.SelectedRows[0].Cells[1].Value.ToString();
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
            con.Close();
        }
        private void SellingForm_Load(object sender, EventArgs e)
        {
            displayGrid();
            displayGridBill();
            connectCatDb();
            SNamelb.Text = Form1.SellerName;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            SDatelb.Text = DateTime.Today.Day.ToString() + "/" + DateTime.Today.Month.ToString() + "/" + DateTime.Today.Year.ToString();
        }
        int DGVTotal = 0, n = 0, total = 0;
        private void button1_Click(object sender, EventArgs e)
        {
            if (SellName.Text == "" || SellQty.Text == "")
            {
                MessageBox.Show("Data Missing!");
            }
            else
            {
                total = Convert.ToInt32(SellP.Text) * Convert.ToInt32(SellQty.Text);
                DataGridViewRow r = new DataGridViewRow();
                r.CreateCells(OrderDGV);
                r.Cells[0].Value = n + 1;
                r.Cells[1].Value = SellName.Text;
                r.Cells[2].Value = SellP.Text;
                r.Cells[3].Value = SellQty.Text;
                r.Cells[4].Value = Convert.ToInt32(SellP.Text) * Convert.ToInt32(SellQty.Text);
                OrderDGV.Rows.Add(r);
                n++;
                DGVTotal = DGVTotal + total;
                Rslb.Text = "" + DGVTotal;
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            if (BIDlb.Text == "")
            {
                MessageBox.Show("Missing Bill ID");
            }
            else
            {
                try
                {
                    MySqlConnection con = new MySqlConnection();
                    string connectstr = "server=localhost;uid=root;pwd=kanchan;database=supermart";
                    con.ConnectionString = connectstr;
                    con.Open();
                    string query = "insert into billtbl (BillId,SellerName,BillDate,TotalAmount) values(" + BIDlb.Text + ",'" + SNamelb.Text + "','" + SDatelb.Text + "','" + Rslb.Text + "')";
                    MySqlCommand cmd = new MySqlCommand(query, con);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Order Added Successfully");
                    con.Close();
                    displayGridBill();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void displayGridBill()
        {
            MySqlConnection con = new MySqlConnection();
            string connectstr = "server=localhost;uid=root;pwd=kanchan;database=supermart";
            con.ConnectionString = connectstr;
            con.Open();
            string query = "select * from billtbl";
            MySqlDataAdapter mysda = new MySqlDataAdapter(query, con);
            MySqlCommandBuilder builder = new MySqlCommandBuilder(mysda);
            var ds = new DataSet();
            mysda.Fill(ds);
            BillDGV.DataSource = ds.Tables[0];
            con.Close();
        }

        private void BillDGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            flag = 1;
        }




        private void button7_Click(object sender, EventArgs e)
        {
            if (printPreviewDialog1.ShowDialog() == DialogResult.OK)
            {
                printDocument1.Print();
            }
        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            e.Graphics.DrawString("SUPERMARKET", new Font("Century Gothic", 40, FontStyle.Bold), Brushes.Black, new Point(250));
            e.Graphics.DrawString("Bill ID : " + BillDGV.SelectedRows[0].Cells[0].Value.ToString(), new Font("Century Gothic", 20, FontStyle.Bold), Brushes.Red, new Point(70, 180));
            e.Graphics.DrawString("Seller Name : " + BillDGV.SelectedRows[0].Cells[1].Value.ToString(), new Font("Century Gothic", 20, FontStyle.Bold), Brushes.Red, new Point(70, 220));
            e.Graphics.DrawString("Date : " + BillDGV.SelectedRows[0].Cells[2].Value.ToString(), new Font("Century Gothic", 20, FontStyle.Bold), Brushes.Red, new Point(70, 270));
            e.Graphics.DrawString("Total Amount : " + BillDGV.SelectedRows[0].Cells[0].Value.ToString(), new Font("Century Gothic", 20, FontStyle.Bold), Brushes.Red, new Point(70, 310));
        }

        private void button12_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form1 loginobj = new Form1();
            loginobj.Show();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            displayGrid();
        }

        private void SelectCat_SelectionChangeCommitted(object sender, EventArgs e)
        {
            MySqlConnection con = new MySqlConnection();
            string connectstr = "server=localhost;uid=root;pwd=kanchan;database=supermart";
            con.ConnectionString = connectstr;
            con.Open();
            string query = "select ProductName, ProductQty from producttbl where ProductCat='" + SelectCat.SelectedValue.ToString() + "'";
            MySqlDataAdapter mysda = new MySqlDataAdapter(query, con);
            MySqlCommandBuilder builder = new MySqlCommandBuilder(mysda);
            var ds = new DataSet();
            mysda.Fill(ds);
            SellDGV.DataSource = ds.Tables[0];
            con.Close();
        }
    }
}
