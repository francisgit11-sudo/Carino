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
    public partial class Viewrequestuser : Form
    {

        private readonly string connectionStr = "server=127.0.0.1;user id=root;database=employee;password=1234";
        private readonly int? _filterUserId;

        
        public Viewrequestuser()
        {
            InitializeComponent();
            this.Load += Viewrequestuser_Load;
        }

        
        public Viewrequestuser(int userId) : this()
        {
            _filterUserId = userId;
        }

        private void Viewrequestuser_Load(object sender, EventArgs e)
        {
            LoadRequestsToGrid();
        }

        public void LoadRequestsToGrid()
        {
            string query = @"
                SELECT 
                    r.request_id AS 'Request ID',
                    e.first_name AS 'First Name',
                    e.last_name AS 'Last Name',
                    r.title AS 'Title',
                    r.requests AS 'Report / Request',
                    r.request_date AS 'Date',
                    r.status AS 'Status'
                FROM request r
                INNER JOIN employee_list e ON r.request_userID = e.id";

            if (_filterUserId.HasValue)
            {
                query += " WHERE r.request_userID = @userId";
            }

            query += " ORDER BY r.request_id DESC";

            try
            {
                DataTable dt = new DataTable();

                using (MySqlConnection conn = new MySqlConnection(connectionStr))
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    if (_filterUserId.HasValue)
                    {
                        cmd.Parameters.AddWithValue("@userId", _filterUserId.Value);
                    }

                    conn.Open();
                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }

                dataGridView1.DataSource = null;
                dataGridView1.AutoGenerateColumns = true;
                dataGridView1.ReadOnly = true;
                dataGridView1.AllowUserToAddRows = false;
                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dataGridView1.DataSource = dt;
                dataGridView1.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading requests: " + (ex.InnerException?.Message ?? ex.Message));
            }
        }



        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            form2.Show();
            this.Hide();
        }
    }
}
