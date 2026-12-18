using MySql.Data.MySqlClient;
using Org.BouncyCastle.Pqc.Crypto.Lms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace possystem
{
    public partial class AdminSales : Form
    {
        public AdminSales()
        {
            InitializeComponent();
        }

        private void AdminSales_Load(object sender, EventArgs e)
        {
            LoadSales();
        }


        private void LoadSales()
        {
            string constr = "server=localhost;database=posdb;user id=root;password=;";

            using (MySqlConnection con = new MySqlConnection(constr))
            {
                con.Open();

                string query1 = "select ifnull(sum(Total),0) from receipt where date(DateSold) = curdate()";
                MySqlCommand cmd1 = new MySqlCommand(query1, con);
                lbldaily.Text = "₱" + cmd1.ExecuteScalar().ToString();

                string query2 = "select ifnull(sum(Total),0) from receipt where yearweek(DateSold,1) = yearweek(curdate(),1)";
                MySqlCommand cmd2 = new MySqlCommand(query2, con);
                lblweekly.Text = "₱" + cmd2.ExecuteScalar().ToString();

                string query3 = "select ifnull(sum(Total),0) from receipt where month(DateSold) = month(curdate()) and year(DateSold) = year(curdate())";
                MySqlCommand cmd3 = new MySqlCommand(query3, con);
                lblmonthly.Text = "₱" + cmd3.ExecuteScalar().ToString();

                string query4 = "select time_format(DateSold,'%h:%i %p') as TimeSold, Total as SalesAmount " +
                        "from receipt where date(DateSold) = curdate() " +
                        "order by DateSold";
                MySqlCommand cmd4 = new MySqlCommand(query4, con);
                MySqlDataAdapter da = new MySqlDataAdapter(cmd4);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
                dataGridView1.Columns["TimeSold"].HeaderText = "Time";
                dataGridView1.Columns["SalesAmount"].HeaderText = "Sales Amount";

                string query5 = "select dayname(DateSold) as DayName, sum(Total) as SalesAmount " +
                "from receipt where yearweek(DateSold,1) = yearweek(curdate(),1) " +
                "group by date(DateSold), dayname(DateSold) " +
                "order by date(DateSold)";
                MySqlCommand cmd5 = new MySqlCommand(query5, con);
                MySqlDataAdapter da1 = new MySqlDataAdapter(cmd5);
                DataTable dt1 = new DataTable();
                da1.Fill(dt1);
                dataGridView2.DataSource = dt1;
                dataGridView2.Columns["DayName"].HeaderText = "Day";
                dataGridView2.Columns["SalesAmount"].HeaderText = "Sales Amount";

                string query6 = "select concat('Week ', floor((dayofmonth(DateSold)-1)/7)+1) as WeekNo, sum(Total) as SalesAmount " +
                                "from receipt where month(DateSold) = month(curdate()) and year(DateSold) = year(curdate()) " +
                                "group by WeekNo " +
                                "order by min(DateSold)";
                MySqlCommand cmd6 = new MySqlCommand(query6, con);
                MySqlDataAdapter da2 = new MySqlDataAdapter(cmd6);
                DataTable dt2 = new DataTable();
                da2.Fill(dt2);
                dataGridView3.DataSource = dt2;
                dataGridView3.Columns["WeekNo"].HeaderText = "Week";
                dataGridView3.Columns["SalesAmount"].HeaderText = "Sales Amount";
            }
        }

        private void lblweekly_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            AdminMenu f = new AdminMenu();
            f.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            AdminReceipts a = new AdminReceipts();
            a.Show();
            this.Hide();
        }

        private void button6_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            AdminInventory f = new AdminInventory();
            f.Show();
            this.Hide();
        }

        private void btnlog_Click(object sender, EventArgs e)
        {
            DialogResult diasult = MessageBox.Show("Are you sure you want to logout?", "Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (diasult == DialogResult.Yes)
            {
                Loginform lf = new Loginform();
                lf.Show();
                this.Hide();
            }
        }
    }
}
        

