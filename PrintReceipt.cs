using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace possystem
{
    public partial class PrintReceipt : Form
    {
        public PrintReceipt()
        {
            InitializeComponent();
        }

        public PrintReceipt(string order, float total, float payment, float change)
        {
            InitializeComponent();

            lblorder.Text = order;
            lbltotal.Text = "Total: " + total;
            lblpay.Text = "Payment: " + payment;
            lblchange.Text = "Change: " + change;
        }

        private void Form3_Load(object sender, EventArgs e)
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

        private void btnback_Click(object sender, EventArgs e)
        {
            UserMenu u = new UserMenu();
            u.Show();
            this.Hide();
        }
    }
}
