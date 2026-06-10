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
    public partial class Balance : Form
    {
        public Balance()
        {
            InitializeComponent();
        }
     

        private void Balance_Load(object sender, EventArgs e)
        {

            AccNumlbl.Text=Login.accountnum;
            getbalancemethod();
        }

        
        public void getbalancemethod()
        {
            SqlConnection conn = new SqlConnection("Data Source=DESKTOP-C8IH8FO;Initial Catalog=\"ATM  Management system\";Integrated Security=True;Encrypt=False");
            conn.Open();
            SqlDataAdapter sda = new SqlDataAdapter("select balance from Account where AccNUM='" + AccNumlbl.Text + "'", conn);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            balancelbl.Text = dt.Rows[0][0].ToString()+" RS";
            conn.Close();
        }
        private void btnlogout_Click(object sender, EventArgs e)
        {
            Home home = new Home();
            home.Show();    
            this.Close();

        }

        private void guna2ControlBox1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void balancelbl_Click(object sender, EventArgs e)
        {

        }
    }
}
