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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        int starting = 0;
        private void timer1_Tick(object sender, EventArgs e)
        {
            starting += 3;
            progress_bar.Value=starting;
            precentage.Text = "" + starting;
            if (progress_bar.Value == 100)
            {
                progress_bar.Value = 0;
                timer1.Stop();  
                Login login = new Login();
                login.Show();
                this.Hide();
            }

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            timer1.Start();
        }

        private void precentage_Click(object sender, EventArgs e)
        {

        }
    }
}
