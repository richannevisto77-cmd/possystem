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
    public partial class SuperadminMenu : Form
    {
        public SuperadminMenu()
        {
            InitializeComponent();
        }

        private void P2_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            SuperadminReceipt f = new SuperadminReceipt();
            f.Show();
            this.Hide();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            SuperadminInventory f = new SuperadminInventory();
            f.Show();
            this.Hide();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            SuperadminSales f = new SuperadminSales();
            f.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            UpdatePrice("Hotsilog", txtP1);
            UpdatePrice("Hungsilog", txtP2);
            UpdatePrice("Chicksilog", txtP3);
            UpdatePrice("Bangsilog", txtP4);
            UpdatePrice("Siomaisilog", txtP5);
            UpdatePrice("Cornsilog", txtP6);
            UpdatePrice("Tosilog", txtP7);
            UpdatePrice("Sisilog", txtP8);
            UpdatePrice("Tapsilog", txtP9);
            UpdatePrice("Porksilog", txtP10);

            LoadPrices();

            txtP1.Clear(); txtP2.Clear(); txtP3.Clear(); txtP4.Clear(); txtP5.Clear();
            txtP6.Clear(); txtP7.Clear(); txtP8.Clear(); txtP9.Clear(); txtP10.Clear();


            MessageBox.Show("Price updated!", "Updtae", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            P1.Text = GetPrice("Hotsilog");
            P2.Text = GetPrice("Hungsilog");
            P3.Text = GetPrice("Chicksilog");
            P4.Text = GetPrice("Bangsilog");
            P5.Text = GetPrice("Siomaisilog");
            P6.Text = GetPrice("Cornsilog");
            P7.Text = GetPrice("Tosilog");
            P8.Text = GetPrice("Sisilog");
            P9.Text = GetPrice("Tapsilog");
            P10.Text = GetPrice("Porksilog");
        }

        private void UpdatePrice(string meal, TextBox box)
        {
            if (box.Text == "") return;

            MySqlConnection con = new MySqlConnection("server=localhost;database=posdb;user id=root;password=;");
            con.Open();

            MySqlCommand cmd = new MySqlCommand("update inventory set Price=@price where Silog_Meal=@meal", con);
            cmd.Parameters.AddWithValue("@price", box.Text);
            cmd.Parameters.AddWithValue("@meal", meal);
            cmd.ExecuteNonQuery();

            con.Close();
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

        private void SuperadminMenu_Load(object sender, EventArgs e)
        {
            LoadPrices();
        }
    }
}
