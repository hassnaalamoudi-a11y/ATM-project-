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

namespace Project_ATM
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
        public static string accountnum;
        private void btnlogin_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection("Data Source=DESKTOP-C8IH8FO;Initial Catalog=\"ATM  Management system\";Integrated Security=True;Encrypt=False");
            conn.Open();
            if (string.IsNullOrWhiteSpace(tb_account_number.Text) || string.IsNullOrWhiteSpace(pin_code.Text))
            {
                
                MessageBox.Show("Please Enter Your Account and PIN ");
                Login login = new Login();
                login.Show();
            }
                SqlDataAdapter sad = new SqlDataAdapter("select count(*) from Account where AccNUM='"+tb_account_number.Text+"' and PIN="+pin_code.Text+"",conn);
            
          
            DataTable dt= new DataTable();
           
            sad.Fill(dt);
            if (dt.Rows[0][0].ToString()=="1")
            {
                accountnum = tb_account_number.Text;
                Home home = new Home();
                home.Show();
                this.Hide();
                conn.Close();
            }
            else { 
                MessageBox.Show("wrong account number or pin code ");

            }
            conn.Close() ;

            


        }

        private void guna2HtmlLabel1_Click(object sender, EventArgs e)
        {

        }

        private void Login_Load(object sender, EventArgs e)
        {

        }

        private void guna2ControlBox1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnsignup_Click(object sender, EventArgs e)
        {
            Accounts acs=new Accounts();
            acs.Show();
            this.Hide();
        }

        private void pin_code_TextChanged(object sender, EventArgs e)
        {

        }

        private void tb_account_number_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
