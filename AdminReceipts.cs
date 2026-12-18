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
    public partial class AdminReceipts : Form
    {
        public AdminReceipts()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void receiptLoad()
        {
            string constr = "server=localhost;database=posdb;user id=root;password=;";
            MySqlConnection con = new MySqlConnection(constr);
            {
                con.Open();
                string query = "select No, Silog_Meal, Price, Quantity, Total from receipt";
                MySqlCommand cmd = new MySqlCommand(query, con);
                MySqlDataReader re = cmd.ExecuteReader();
                DataTable da = new DataTable();
                da.Load(re);
                dataGridView1.DataSource = da;
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            DialogResult dresult = MessageBox.Show("Are you sure you want to delete this?", "Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dresult == DialogResult.No)
            {
                return;
            }
            int row = Convert.ToInt32(dataGridView1.CurrentRow.Cells["No"].Value);

            string constr = "server=localhost;database=posdb;user id=root;password=;";
            MySqlConnection con = new MySqlConnection(constr);
            {
                con.Open();

                string query = "delete from receipt where No=@no";
                MySqlCommand cmd = new MySqlCommand(query, con);
                cmd.Parameters.AddWithValue("@no", row);
                cmd.ExecuteNonQuery();

                con.Close();
            }
            MessageBox.Show("Receipt deleted successful", "Delete", MessageBoxButtons.OK, MessageBoxIcon.Information);

            receiptLoad();

        }

        private void button4_Click(object sender, EventArgs e)
        {
            AdminMenu am = new AdminMenu();
            am.Show();
            this.Hide();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            AdminInventory ai = new AdminInventory();
            ai.Show();
            this.Hide();
        }

        private void AdminReceipts_Load(object sender, EventArgs e)
        {
            receiptLoad();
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
