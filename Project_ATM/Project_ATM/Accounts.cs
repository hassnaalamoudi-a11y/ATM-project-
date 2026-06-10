using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Net;

namespace Project_ATM
{
    public partial class Accounts : Form
    {
        public Accounts()
        {
            InitializeComponent();
        }
       
        private void Accounts_Load(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void guna2TextBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void guna2TextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void guna2TextBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void guna2TextBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void guna2TextBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void guna2ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }


        private void btnlogin_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection("Data Source=DESKTOP-C8IH8FO;Initial Catalog=\"ATM  Management system\";Integrated Security=True;Encrypt=False");
           
            try
            {
                conn.Open();
                SqlCommand comm = new SqlCommand("INSERT INTO Account (AccNUM, first_name, last_name, Dob, phone,balance, Adress, Education, occupation, PIN) VALUES (@AccNUM, @first_name, @last_name, @Dob, @phone,@balance, @Adress, @Education, @occupation, @PIN);", conn);

                
                comm.Parameters.AddWithValue("@AccNUM", int.Parse(tbaccountnumber.Text));
                
                comm.Parameters.AddWithValue("@first_name", tbfirstname.Text);
                comm.Parameters.AddWithValue("@last_name", tblastname.Text);
                comm.Parameters.AddWithValue("@Dob", DateTime.Parse(dateDOB.Text)); 
                comm.Parameters.AddWithValue("@phone", tbphone.Text);
                comm.Parameters.AddWithValue("@balance",int.Parse(tbbalance.Text));
                comm.Parameters.AddWithValue("@Adress", tbadress.Text);
                comm.Parameters.AddWithValue("@Education", tbneducation.Text);
                comm.Parameters.AddWithValue("@occupation", tbnoccupation.Text);
                comm.Parameters.AddWithValue("@PIN", tbPIN.Text);

                comm.ExecuteNonQuery();
                MessageBox.Show("Successfully ADD Account");

                Login login = new Login();
                login.Show();
                this.Hide();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                conn.Close();
                

            }




        }

        private void guna2Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnsignup_Click(object sender, EventArgs e)
        {
            Login log = new Login();
            log.Show();
            this.Hide();
        }

        private void guna2ControlBox1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }
    }
}
