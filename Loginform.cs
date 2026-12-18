using MySql.Data.MySqlClient;

namespace possystem
{
    public partial class Loginform : Form
    {
        public Loginform()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string constring = "server=localhost;database=posdb;user id=root;password=;";

            MySqlConnection con = new MySqlConnection(constring);
            {
                con.Open();

                string query = "select role from login where username=@u and password=@p";
                MySqlCommand cmd = new MySqlCommand(query, con);
                cmd.Parameters.AddWithValue("@u", textBox1.Text);
                cmd.Parameters.AddWithValue("@p", textBox2.Text);

                object result = cmd.ExecuteScalar();

                if (result != null)
                {
                    string role = result.ToString();
                    MessageBox.Show("Login Successful", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    if (role == "user")
                    {
                        UserMenu uForm = new UserMenu();
                        uForm.Show();
                        this.Hide();
                    }
                    else if (role == "admin")
                    {
                        AdminMenu aForm = new AdminMenu();
                        aForm.Show();
                        this.Hide();
                    }
                    else if (role == "superadmin")
                    {
                        SuperadminMenu sForm = new SuperadminMenu();
                        sForm.Show();
                        this.Hide();
                    }

                }
                else
                {
                    MessageBox.Show("Invalid username or password", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                con.Close();

            }



        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void chkpass_CheckedChanged(object sender, EventArgs e)
        {
            if (chkpass.Checked)
            {
                textBox2.UseSystemPasswordChar = false;
            }
            else
            {
                textBox2.UseSystemPasswordChar = true;
            }
        }

        private void login_Load(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_Enter(object sender, EventArgs e)
        {

        }
    }
}
