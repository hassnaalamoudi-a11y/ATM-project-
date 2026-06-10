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
    public partial class withdraw : Form
    {
        public withdraw()
        {
            InitializeComponent();
        }
        SqlConnection conn = new SqlConnection("Data Source=DESKTOP-C8IH8FO;Initial Catalog=\"ATM  Management system\";Integrated Security=True;Encrypt=False");

        public void getbalancemethod()
        {

           
        }
        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btnlogout_Click(object sender, EventArgs e)
        {
            Home home = new Home();
            home.Show();
            this.Hide();
        }
        string acc = Login.accountnum;
        int balance;
        public void getwithdrawmethod()
        {
            
            conn.Open();
            SqlDataAdapter sda = new SqlDataAdapter("select balance from Account where AccNUM='" + acc+ "'", conn);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            textwithdraw.Text = dt.Rows[0][0].ToString();
            balance=Convert.ToInt32(dt.Rows[0][0].ToString());
            conn.Close();
        }

        private void guna2ControlBox1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void withdraw_Load(object sender, EventArgs e)
        {
            getwithdrawmethod();
        }

        private void label3_Click_1(object sender, EventArgs e)
        {

        }
        int newbalance;
        private void btnchange_Click(object sender, EventArgs e)
        {
            if (tbamountwithdraw.Text == "")
            {
                MessageBox.Show("Missing amount");
            }else if(Convert.ToInt32(tbamountwithdraw.Text) <= 0)
            {
                MessageBox.Show("Enter a vaild amount  (error : less than of balance)");

            }else if (Convert.ToInt32(tbamountwithdraw.Text) > balance)
            {
                MessageBox.Show("Enter a vaild amount  (error : large than of balance) ");
            }
            else
            {
                newbalance = balance - Convert.ToInt32(tbamountwithdraw.Text);
                try
                {
                    conn.Open();
                    string query = "Update Account set balance=" + newbalance + " where AccNUM='" + acc + "'";
                    SqlCommand comm = new SqlCommand(query, conn);
                    comm.ExecuteNonQuery();
                    MessageBox.Show("Amount Successfully withdraw");
                    conn.Close();
                    Home home = new Home();
                    home.Show();
                    this.Hide();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            
        }
    }
}
