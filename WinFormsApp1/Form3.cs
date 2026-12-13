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
    public partial class Form3 : Form
    {




        private readonly string connectionStr = "server=127.0.0.1;user id=root;database=employee;password=1234";
        private readonly int? _filterUserId;


        public Form3()
        {
            InitializeComponent();
            this.Load += Dashboard_Load;
            dataGridView1.CellEndEdit += dataGridView1_CellEndEdit;
        }


        private void DataGridView1_CellEndEdit(object? sender, DataGridViewCellEventArgs e)
        {
            throw new NotImplementedException();
        }

        public Form3(int userId) : this()
        {
            _filterUserId = userId;
        }

        private void Dashboard_Load(object sender, EventArgs e)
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
                dataGridView1.ReadOnly = false;
                dataGridView1.AllowUserToAddRows = false;
                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dataGridView1.DataSource = dt;
                dataGridView1.Refresh();
                dataGridView1.EditMode = DataGridViewEditMode.EditOnKeystrokeOrF2;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading requests: " + (ex.InnerException?.Message ?? ex.Message));
            }
        }


        private void button1_Click(object sender, EventArgs e)
        {
            DialogResult rslt = MessageBox.Show("Are you sure you want to logout?", "LogOut", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (rslt == DialogResult.Yes)
            {

                User_Login logout = new User_Login();
                logout.Show();
                this.Hide();
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
        private void dataGridView1_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dataGridView1.Columns[e.ColumnIndex].Name != "Status")
            {
                return;
            }

            DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
            object idValue = row.Cells["Request ID"].Value;
            string rawText = row.Cells["Status"].Value?.ToString()?.Trim();

            if (idValue == null || idValue == DBNull.Value || string.IsNullOrWhiteSpace(rawText))
            {
                MessageBox.Show("Status cannot be blank.");
                LoadRequestsToGrid();
                return;
            }

            
            string normalizedStatus;
            if (string.Equals(rawText, "Pending", StringComparison.OrdinalIgnoreCase))
            {
                normalizedStatus = "Pending";
            }
            else if (string.Equals(rawText, "Approved", StringComparison.OrdinalIgnoreCase))
            {
                normalizedStatus = "Approved";
            }
            else if (string.Equals(rawText, "Declined", StringComparison.OrdinalIgnoreCase))
            {
                normalizedStatus = "Declined";
            }
            else
            {
                MessageBox.Show("Enter Pending, Approved, or Declined.");
                LoadRequestsToGrid();
                return;
            }

            
            row.Cells["Status"].Value = normalizedStatus;

            int requestId = Convert.ToInt32(idValue);
            string updateSql = "UPDATE request SET status = @status WHERE request_id = @requestId";

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionStr))
                using (MySqlCommand cmd = new MySqlCommand(updateSql, conn))
                {
                    cmd.Parameters.AddWithValue("@status", normalizedStatus);
                    cmd.Parameters.AddWithValue("@requestId", requestId);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving status: " + (ex.InnerException?.Message ?? ex.Message));
                LoadRequestsToGrid();
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
