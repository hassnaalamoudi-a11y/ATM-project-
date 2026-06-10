using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project_ATM
{
    public partial class Changepin : Form
    {
        public Changepin()
        {
            InitializeComponent();
        }

        private void btnsignup_Click(object sender, EventArgs e)
        {
            Home home = new Home();
            home.Show();
            this.Close();
        }

        private void btnchange_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection("Data Source=DESKTOP-C8IH8FO;Initial Catalog=\"ATM  Management system\";Integrated Security=True;Encrypt=False");
            string acc = Login.accountnum;
            if (pin_new.Text == "" || sure_pin.Text == "")
            {
                MessageBox.Show("Enter New and Confirm pin Number");
            }
            else if (pin_new.Text != sure_pin.Text)
            {
                MessageBox.Show("New Pin and Confirm pin not equil");

            }
            else
            {

                

                try
                {
                    conn.Open();
                    string query = "Update Account set PIN =" + pin_new.Text + " where AccNUM='" + acc + "'";
                    SqlCommand comm = new SqlCommand(query, conn);
                    comm.ExecuteNonQuery();
                    MessageBox.Show("PIN Change Sucssefuly ");
                    conn.Close();
                    Login login = new Login();
                    login.Show();
                    this.Hide();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }
        

        private void Changepin_Load(object sender, EventArgs e)
        {

        }

        private void pin_new_TextChanged(object sender, EventArgs e)
        { 
        
        }

        private void sure_pin_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
