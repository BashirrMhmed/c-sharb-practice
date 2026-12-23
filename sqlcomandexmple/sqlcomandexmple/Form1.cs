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

namespace sqlcomandexmple    
{
    public partial class Form1 : Form
    {
        SqlConnection con = new SqlConnection(
            @"Data Source=BM\SQLEXPRESS;
              Initial Catalog=StudentDB;
              Integrated Security=True;
              ");

        SqlConnection SqlConnection;
        SqlDataAdapter adapter;
        SqlCommandBuilder builder;
        DataTable dt = new DataTable();
        public Form1()
        {
            InitializeComponent();
        }
        // Load Data
        private void Form1_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            dt.Clear();

            adapter = new SqlDataAdapter(
                "SELECT * FROM Students", con);

            builder = new SqlCommandBuilder(adapter);

            adapter.Fill(dt);

            dgvStudents.DataSource = dt;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            DataRow row = dt.NewRow();

            row["Names"] = txtNames.Text;
            row["Age"] = int.Parse(txtAge.Text);
            row["City"] = txtCity.Text;

            if (RadioMale.Checked)
                row["Gender"] = "Male";
            else
                row["Gender"] = "Female";

            dt.Rows.Add(row);

            adapter.Update(dt);

            MessageBox.Show("Student Saved Successfully");

            LoadData();
            ClearFields();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvStudents.CurrentRow != null)
            {
                int index = dgvStudents.CurrentRow.Index;

                DataRow row = dt.Rows[index];

                row["Name"] = txtNames.Text;
                row["Age"] = int.Parse(txtAge.Text);
                row["City"] = txtCity.Text;

                if (RadioMale.Checked)
                    row["Gender"] = "Male";
                else
                    row["Gender"] = "Female";

                adapter.Update(dt);

                MessageBox.Show("Student Updated Successfully");

                LoadData();
                ClearFields();

            }
    }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvStudents.CurrentRow != null)
            {
                int index = dgvStudents.CurrentRow.Index;

                dt.Rows[index].Delete();

                adapter.Update(dt);

                MessageBox.Show("Student Deleted Successfully");

                LoadData();
                ClearFields();
            }
        }
            private void ClearFields()
        {
            txtNames.Clear();
            txtAge.Clear();
            txtCity.Clear();

            RadioMale.Checked = false;
            radioFemale.Checked = false;
        }

        

        // Select Data from DataGridView
        private void dgvStudents_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtNames.Text =
                    dgvStudents.Rows[e.RowIndex].Cells["Name"].Value.ToString();

                txtAge.Text =
                    dgvStudents.Rows[e.RowIndex].Cells["Age"].Value.ToString();

                txtCity.Text =
                    dgvStudents.Rows[e.RowIndex].Cells["City"].Value.ToString();

                string gender =
                    dgvStudents.Rows[e.RowIndex].Cells["Gender"].Value.ToString();

                RadioMale.Checked = gender == "Male";
                RadioMale.Checked = gender == "Female";
            }
        }
    }
    }
