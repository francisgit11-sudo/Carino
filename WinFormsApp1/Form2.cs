using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }





        private void button1_Click_1(object sender, EventArgs e)
        {
            DialogResult rslt = MessageBox.Show("Are you sure you want to logout?", "LogOut", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (rslt == DialogResult.Yes)
            {

                User_Login logout = new User_Login();
                logout.Show();
                this.Hide();
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            UserSubmit userSubmit = new UserSubmit();
            userSubmit.Show();
            this.Hide();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Viewrequestuser viewrequestuser = new Viewrequestuser();
            viewrequestuser.Show();
            this.Hide();
        }
    }
}
