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
    public partial class fastcash : Form
    {
        public fastcash()
        {
            InitializeComponent();
        }
        SqlConnection conn = new SqlConnection("Data Source=DESKTOP-C8IH8FO;Initial Catalog=\"ATM  Management system\";Integrated Security=True;Encrypt=False");
        string acc = Login.accountnum;
        int balance,newbalance;

        public void getfastcash()
        {

            conn.Open();
            SqlDataAdapter sda = new SqlDataAdapter("select balance from Account where AccNUM='" + acc + "'", conn);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            textfastcashbalance.Text = "Balance RS :"+dt.Rows[0][0].ToString();
            balance = Convert.ToInt32(dt.Rows[0][0].ToString());
            conn.Close();
        }
        private void fastcash_Load(object sender, EventArgs e)
        {
            getfastcash();
        }

        private void guna2ControlBox1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnlogout_Click(object sender, EventArgs e)
        {
            Home home = new Home ();
            home.Show();
            this.Hide();
        }
        private void ADDTransctionMethod()
        {
            conn.Open();

            try
            {
                conn.Open();
                SqlCommand comm = new SqlCommand("INSERT INTO Account (AccNUM, first_name, last_name, Dob, phone,balance, Adress, Education, occupation, PIN) VALUES (@AccNUM, @first_name, @last_name, @Dob, @phone,@balance, @Adress, @Education, @occupation, @PIN);", conn);

                // تأكد من إضافة جميع المعلمات
               
                 
                comm.ExecuteNonQuery();
                MessageBox.Show("Successfully inserted");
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
            conn.Close();
        }

        private void btnRS1000_Click(object sender, EventArgs e)
        {
            if (balance < 1000)
            {
                MessageBox.Show("balance can't be negetive ");
            }
            else
            {
                newbalance = balance - 1000;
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

        private void BTNRS5000_Click(object sender, EventArgs e)
        {
            if (balance < 5000)
            {
                MessageBox.Show("balance can't be negetive ");
            }
            else
            {
                newbalance = balance - 5000;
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

        private void btnrsS500_Click(object sender, EventArgs e)
        {
            if (balance < 500)
            {
                MessageBox.Show("balance can't be negetive ");
            }
            else
            {
                newbalance = balance - 500;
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

        private void BTNRSA2000_Click(object sender, EventArgs e)
        {
            if (balance < 2000)
            {
                MessageBox.Show("balance can't be negetive ");
            }
            else
            {
                newbalance = balance -2000;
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

        private void btnRS10000_Click(object sender, EventArgs e)
        {
            if (balance < 10000)
            {
                MessageBox.Show("balance can't be negetive ");
            }
            else 
            {
                newbalance = balance - 10000;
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
        

        private void btnRS100_Click(object sender, EventArgs e)
        {
            if (balance < 100)
            {
                MessageBox.Show("balance can't be negetive ");
            }
            else
            {
                newbalance = balance - 100;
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
