using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Drawing.Drawing2D;

namespace WinFormsApp1
{
    public partial class User_Login : Form
    {
        public User_Login()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
        public class Picture : PictureBox
        {
            protected override void OnPaint(PaintEventArgs pe)
            {
                GraphicsPath graphicsPath = new GraphicsPath();
                graphicsPath.AddEllipse(0, 0, ClientSize.Width, ClientSize.Height);
                this.Region = new System.Drawing.Region(graphicsPath);
                base.OnPaint(pe);
            }
        }
        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void tb1_TextChanged(object sender, EventArgs e)
        {

        }



        private void button1_Click(object sender, EventArgs e)
        {
            if (tb1.Text == "admin" && tb2.Text == "admin123")
            {
                Form5 form5 = new Form5();
                form5.Show();
                this.Hide();
            }
            else if (tb1.Text == "user" && tb2.Text == "user123")
            {
                Form2 form2 = new Form2();
                form2.Show();
                this.Hide();
            }
            else if (tb1.Text == "superadmin" && tb2.Text == "superadmin123")
            {
                Form4 form4 = new Form4();
                form4.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid username or password. Please try again.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void User_Login_Load(object sender, EventArgs e)
        {

        }

        private void class11_Click(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                tb2.UseSystemPasswordChar = false;
            }
            else
            {
                tb2.UseSystemPasswordChar = true;
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }
    }
}
