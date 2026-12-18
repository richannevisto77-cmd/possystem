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
    public partial class AdminMenu : Form
    {
        public AdminMenu()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            AdminReceipts ar = new AdminReceipts();
            ar.Show();
            this.Hide();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            AdminInventory ai = new AdminInventory();
            ai.Show();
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

        private void button6_Click(object sender, EventArgs e)
        {
            AdminSales asale = new AdminSales();
            asale.Show();
            this.Hide();
        }

        private void AdminMenu_Load(object sender, EventArgs e)
        {
            LoadPrices();
        }

        private string GetPrice(string meal)
        {
            MySqlConnection con = new MySqlConnection("server=localhost;database=posdb;user id=root;password=;");
            con.Open();

            MySqlCommand cmd = new MySqlCommand("select Price from inventory where Silog_Meal=@meal", con);
            cmd.Parameters.AddWithValue("@meal", meal);
            string price = cmd.ExecuteScalar().ToString();

            con.Close();
            return price;
        }


        private void LoadPrices()
        {
            P1.Text = "Price: " + GetPrice("Hotsilog");
            P2.Text = "Price: " + GetPrice("Hungsilog");
            P3.Text = "Price: " + GetPrice("Chicksilog");
            P4.Text = "Price: " + GetPrice("Bangsilog");
            P5.Text = "Price: " + GetPrice("Siomaisilog");
            P6.Text = "Price: " + GetPrice("Cornsilog");
            P7.Text = "Price: " + GetPrice("Tosilog");
            P8.Text = "Price: " + GetPrice("Sisilog");
            P9.Text = "Price: " + GetPrice("Tapsilog");
            P10.Text = "Price: " + GetPrice("Porksilog");
        }
    }
}
