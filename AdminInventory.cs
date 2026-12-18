using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace possystem
{
    public partial class AdminInventory : Form
    {
        public AdminInventory()
        {
            InitializeComponent();
        }

        private void loadNumbers()
        {
            string constr = "server=localhost;database=posdb;user id=root;password=;";
            MySqlConnection con = new MySqlConnection(constr);
            {
                con.Open();

                string q1 = "select count(*) from inventory";
                MySqlCommand c1 = new MySqlCommand(q1, con);
                lblproduct.Text = c1.ExecuteScalar().ToString();

                string q2 = "select count(*) from inventory where Stock = 0";
                MySqlCommand c2 = new MySqlCommand(q2, con);
                lblstock.Text = c2.ExecuteScalar().ToString();

                string q3 = "select ifnull(sum(Stock), 0) from inventory";
                MySqlCommand c3 = new MySqlCommand(q3, con);
                lbltotal.Text = c3.ExecuteScalar().ToString();

                con.Close();
            }
        }

        private void loadProducts()
        {
            string constr = "server=localhost;database=posdb;user id=root;password=;";
            MySqlConnection con = new MySqlConnection(constr);
            {
                con.Open();

                string query = "select * from inventory";
                MySqlCommand cmd = new MySqlCommand(query, con);
                MySqlDataReader dr = cmd.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(dr);
                dataGridView1.DataSource = dt;
            }
        }




        private void Form5_Load(object sender, EventArgs e)
        {
            loadProducts();
            loadNumbers();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            AdminMenu am = new AdminMenu();
            am.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            AdminReceipts ar = new AdminReceipts();
            ar.Show();
            this.Hide();
        }

        private void btnupd_Click(object sender, EventArgs e)
        {
            dataGridView1.EndEdit();

            string constr = "server=localhost;database=posdb;user id=root;password=;";
            using (MySqlConnection con = new MySqlConnection(constr))
            {
                con.Open();

                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    if (row.IsNewRow) continue;

                    string query = "update inventory set Silog_Meal=@meal, Price=@price, Stock=@stock where No=@no";
                    using (MySqlCommand cmd = new MySqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@meal", row.Cells["Silog_Meal"].Value);
                        cmd.Parameters.AddWithValue("@price", row.Cells["Price"].Value);
                        cmd.Parameters.AddWithValue("@stock", row.Cells["Stock"].Value);
                        cmd.Parameters.AddWithValue("@no", row.Cells["No"].Value);
                        cmd.ExecuteNonQuery();
                    }
                }
            }

            dataGridView1.ReadOnly = true;
            loadProducts();
            loadNumbers();
            MessageBox.Show("Updated Successful!", "Update", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            dataGridView1.Columns["Stock"].ReadOnly = false;
            dataGridView1.Columns["No"].ReadOnly = true;
            dataGridView1.Columns["Silog_Meal"].ReadOnly = true;
            dataGridView1.Columns["Price"].ReadOnly = true;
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

        private void button6_Click(object sender, EventArgs e)
        {
            AdminSales asale = new AdminSales();
            asale.Show();
            this.Hide();
        }
    }
}
