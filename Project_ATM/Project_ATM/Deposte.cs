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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Project_ATM
{
    public partial class Deposte : Form
    {
        public Deposte()
        {
            InitializeComponent();
        }

        int oldbalance, newbalance;
        string acc = Login.accountnum;
        SqlConnection conn = new SqlConnection("Data Source=DESKTOP-C8IH8FO;Initial Catalog=\"ATM  Management system\";Integrated Security=True;Encrypt=False");
        public void getbalancemethod()
        {
            
            conn.Open();
            SqlDataAdapter sda = new SqlDataAdapter("select balance from Account where AccNUM='" + acc + "'", conn);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            oldbalance =Convert.ToInt32(dt.Rows[0][0].ToString());
            conn.Close();
        }
        private void TransctionMethod()
        {
            conn.Open();

            conn.Close();
        }
        private void Deposte_Load(object sender, EventArgs e)
        {
            getbalancemethod();
            
        }

     
           
        private void btnchange_Click(object sender, EventArgs e)
        {
            
            
            if(tbamount.Text=="" || Convert.ToInt32(tbamount.Text) <= 0)
            {
                MessageBox.Show("Enter Amount To Depost");
            }
            else
            {
                
                newbalance = oldbalance + Convert.ToInt32(tbamount.Text);
                try{
                    conn.Open();
                    string query = "Update Account set balance=" + newbalance + " where AccNUM='" + acc + "'";
                    SqlCommand comm= new SqlCommand(query, conn);
                    comm.ExecuteNonQuery();
                    MessageBox.Show("Amount Sucssefuly Deposit");
                    conn.Close();
                   
                    Home home =new Home();
                    home.Show();
                    this.Hide();
                }catch(Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void btnlogout_Click(object sender, EventArgs e)
        {
            Home home =new Home();
            home.Show();
            this.Close();
        }

        private void guna2ControlBox1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
