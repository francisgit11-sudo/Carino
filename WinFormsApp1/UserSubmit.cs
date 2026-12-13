using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace WinFormsApp1
{
    public partial class UserSubmit : Form
    {
        public UserSubmit()
        {
            InitializeComponent();
        }

        private void UserSubmit_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

            submitBtn();


        }

        private void submitBtn()
        {
            
            string firstName = textBox2.Text.Trim();
            string lastName = textBox3.Text.Trim();
            string title = textBox4.Text.Trim();
            string description = textBox1.Text.Trim();

            if (string.IsNullOrEmpty(firstName) || string.IsNullOrEmpty(lastName) || string.IsNullOrEmpty(description))
            {
                MessageBox.Show("Please fill in First Name, Last Name, and Description.");
                return;
            }

            string connectionStr = "server=127.0.0.1;user id=root;database=employee;password=1234";
            string findUserSql = @"
        SELECT id 
        FROM employee_list 
        WHERE LOWER(first_name) = LOWER(@firstName) 
          AND LOWER(last_name) = LOWER(@lastName) 
        LIMIT 1";

            string insertSql = @"
        INSERT INTO request (request_userID, title, requests, request_date)
        VALUES (@requestUserId, @title, @requests, CURDATE())";

            using (MySqlConnection conn = new MySqlConnection(connectionStr))
            {
                try
                {
                    conn.Open();

                    object employeeId;
                    using (MySqlCommand findCmd = new MySqlCommand(findUserSql, conn))
                    {
                        findCmd.Parameters.AddWithValue("@firstName", firstName);
                        findCmd.Parameters.AddWithValue("@lastName", lastName);
                        employeeId = findCmd.ExecuteScalar();
                    }

                    if (employeeId == null)
                    {
                        MessageBox.Show("No matching employee found in employee_list.");
                        return;
                    }

                    using (MySqlCommand insertCmd = new MySqlCommand(insertSql, conn))
                    {
                        insertCmd.Parameters.AddWithValue("@requestUserID", employeeId);
                        insertCmd.Parameters.AddWithValue("@title", title);
                        insertCmd.Parameters.AddWithValue("@requests", description);
                        insertCmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Request submitted successfully.");
                    textBox4.Clear();
                    textBox1.Clear();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error submitting request: " + ex.Message);
                }
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            form2.Show();
            this.Hide();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
