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
    public partial class UserMenu : Form
    {
        public UserMenu()
        {
            InitializeComponent();
            LoadPrices();
        }

        private void user1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
         
        }

        private void p1_Click(object sender, EventArgs e)
        {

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


        private void SaveMeal(MySqlConnection conn, Label foodLabel, Label priceLabel, NumericUpDown qtyBox)
        {
            int qty = (int)qtyBox.Value;
            if (qty == 0) return;

            float price = float.Parse(priceLabel.Text);

            string sql = "INSERT INTO receipt (Silog_Meal, Price, Quantity, Total) VALUES (@food, @price, @qty, @total)";


            MySqlCommand cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@food", foodLabel.Text);
            cmd.Parameters.AddWithValue("@price", price);
            cmd.Parameters.AddWithValue("@qty", qty);
            cmd.Parameters.AddWithValue("@total", price * qty);
            cmd.ExecuteNonQuery();

            string sql2 = "update inventory set Stock = Stock - @qty where Silog_Meal = @food";
            MySqlCommand cmd2 = new MySqlCommand(sql2, conn);
            cmd2.Parameters.AddWithValue("@qty", qty);
            cmd2.Parameters.AddWithValue("@food", foodLabel.Text);
            cmd2.ExecuteNonQuery();
        }

        private void btnsubmit_Click(object sender, EventArgs e)
        {
            string connStr = "server=localhost;database=posdb;user id=root;password=;";
            float total = Cost(P1, num1) + Cost(P2, num2) +
                               Cost(P3, num3) + Cost(P4, num4) +
                               Cost(P5, num5) + Cost(P6, num6) +
                               Cost(P7, num7) + Cost(P8, num8) +
                               Cost(P9, num9) + Cost(P10, num10);

            if (total == 0)
            {
                MessageBox.Show("Please choose at least one meal", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            float payment;
            if (!float.TryParse(txtPay.Text, out payment) || payment < total)
            {
                MessageBox.Show("Payment is not enough.");
                return;
            }
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();

                if (NoStock(conn, "HOTSILOG", num1) || NoStock(conn, "HUNGSILOG", num2) ||
                    NoStock(conn, "CHICKSILOG", num3) || NoStock(conn, "BANGSILOG", num4) ||
                    NoStock(conn, "SIOMAISILOG", num5) || NoStock(conn, "CORNSILOG", num6) ||
                    NoStock(conn, "TOSILOG", num7) || NoStock(conn, "SISILOG", num8) ||
                    NoStock(conn, "TAPSILOG", num9) || NoStock(conn, "PORKSILOG", num10))
                {
                    return;
                }

                SaveMeal(conn, M1, P1, num1);
                SaveMeal(conn, M2, P2, num2);
                SaveMeal(conn, M3, P3, num3);
                SaveMeal(conn, M4, P4, num4);
                SaveMeal(conn, M5, P5, num5);
                SaveMeal(conn, M6, P6, num6);
                SaveMeal(conn, M7, P7, num7);
                SaveMeal(conn, M8, P8, num8);
                SaveMeal(conn, M9, P9, num9);
                SaveMeal(conn, M10, P10, num10);
            }


            string order = "";
            order = order + OrderLine("HOTSILOG", P1, num1);
            order = order + OrderLine("HUNGSILOG", P2, num2);
            order = order + OrderLine("CHICKSILOG", P3, num3);
            order = order + OrderLine("BANGSILOG", P4, num4);
            order = order + OrderLine("SIOMAISILOG", P5, num5);
            order = order + OrderLine("CORNSILOG", P6, num6);
            order = order + OrderLine("TOSILOG", P7, num7);
            order = order + OrderLine("SISILOG", P8, num8);
            order = order + OrderLine("TAPSILOG", P9, num9);
            order = order + OrderLine("PORKSILOG", P10, num10);

            float change = payment - total;

            MessageBox.Show("Order successful!", "Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);


            PrintReceipt receipt = new PrintReceipt(order, total, payment, change);
            receipt.Show();
            this.Hide();
        }

        private bool NoStock(MySqlConnection conn, string name, NumericUpDown num)
        {
            if (num.Value == 0) return false;

            var cmd = new MySqlCommand("SELECT Stock FROM inventory WHERE Silog_Meal = @name", conn);
            cmd.Parameters.AddWithValue("@name", name);
            int stock = Convert.ToInt32(cmd.ExecuteScalar());

            if (stock >= num.Value) return false;

            MessageBox.Show(name + " stock left: " + Math.Max(stock, 0));
            return true;
        }


        private string OrderLine(string mealName, Label priceLabel, NumericUpDown qtyBox)
        {
            if (qtyBox.Value > 0)
            {
                float subtotal = float.Parse(priceLabel.Text) * (int)qtyBox.Value;
                return mealName + " x" + qtyBox.Value + " = " + subtotal + "\n";
            }
            return "";
        }
        private float Cost(Label priceLabel, NumericUpDown qtyBox)
        {
            return float.Parse(priceLabel.Text) * (int)qtyBox.Value;
        }


        private void num1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void btnlogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to logout?", "Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Loginform login = new Loginform();
                login.Show();
                this.Hide();
            }
        }
    }
}
