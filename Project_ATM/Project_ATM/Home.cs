using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project_ATM
{
    public partial class Home : Form
    {
        public Home()
        {
            InitializeComponent();
        }

        private void btnlogout_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            login.Show();
            this.Hide();

        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            minstatment minstatment = new minstatment();

            minstatment.Show();
            this.Hide();
        }

        private void guna2ControlBox1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void AccNumlbl_Click(object sender, EventArgs e)
        {

        }

        private void Home_Load(object sender, EventArgs e)
        {
            AccNumlbl.Text = "Account Number : " + Login.accountnum;
        }

        private void btnbalance_Click(object sender, EventArgs e)
        {
            Balance balance= new Balance();
            balance.Show();
            this.Close();
        }

        private void btndeposit_Click(object sender, EventArgs e)
        {
            Deposte deposte =new Deposte();
            deposte.Show();
            this.Hide();
        }

        private void btnchangepin_Click(object sender, EventArgs e)
        {
            Changepin changepin = new Changepin();
            changepin.Show();
            this.Close();
        }

        private void btnwithdraw_Click(object sender, EventArgs e)
        {
            withdraw withdraw = new withdraw();
            withdraw.Show();
            this.Hide();

        }

        private void btnfastcash_Click(object sender, EventArgs e)
        {
            fastcash fastcash =new fastcash();
            fastcash.Show();
            this.Hide();
        }
    }
}
