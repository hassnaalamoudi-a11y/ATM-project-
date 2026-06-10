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
    public partial class minstatment : Form
    {
        public minstatment()
        {
            InitializeComponent();
        }
        SqlConnection conn = new SqlConnection("Data Source=DESKTOP-C8IH8FO;Initial Catalog=\"ATM  Management system\";Integrated Security=True;Encrypt=False");
        string acc = Login.accountnum;
       

        private void poplishmethod()
        {
            conn.Open();
            string query = "SELECT * FROM Account WHERE AccNUM = @AccNUM";
            SqlCommand comm = new SqlCommand(query, conn);
            comm.Parameters.AddWithValue("@AccNUM", int.Parse(acc));
            SqlDataAdapter sda= new SqlDataAdapter(comm);

            SqlCommandBuilder sqb= new SqlCommandBuilder(sda);
            var ds=new DataSet();
            sda.Fill(ds);
            min_statment.DataSource = ds.Tables[0];

            conn.Close();
        }

        private void guna2DataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void guna2ControlBox1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        public void getbalancemethod()
        {

        }
      
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            SqlConnection conn = new SqlConnection("Data Source=DESKTOP-C8IH8FO;Initial Catalog=\"ATM  Management system\";Integrated Security=True;Encrypt=False");
            conn.Open();
            
            try
            {
                conn.Open();
                SqlCommand comm = new SqlCommand("SELECT * FROM Account", conn);
                SqlDataAdapter adapter = new SqlDataAdapter(comm);
                DataTable dataTable = new DataTable();
                adapter.Fill(dataTable);

                // عرض البيانات في DataGridView
                min_statment.DataSource = dataTable; // استبدل dataGridView1 باسم DataGridView الخاص بك
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
            //SqlDataAdapter sda=new SqlDataAdapter("select balance from Account where AccNUM='"++"'")
        }

        private void btnlogout_Click(object sender, EventArgs e)
        {
            Home home = new Home();
            home.Show();
            this.Close();
        }

        private void minstatment_Load(object sender, EventArgs e)
        {
            poplishmethod();
        }
    }
}
