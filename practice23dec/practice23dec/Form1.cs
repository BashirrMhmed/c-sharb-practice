using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace practice23dec
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        string constring = @"data source =BM\SQLEXPRESS;Initial Catalog=uuniversityy;Integrated Security=True;";
        //SqlConnection cnn = new SqlConnection(" data source =BM\\SQLEXPRESS;Initial Catalog=uuniversityy;Integrated Security=True");
        private void btnRead_Click(object sender, EventArgs e)
        {
            try
            {
                SqlConnection cnn = new SqlConnection(constring);

                //string query
                string query = "select *from student";

                // load data source to sql data adapter
                SqlDataAdapter da = new SqlDataAdapter(query, cnn);

        
                DataSet dt = new DataSet();

                //fill data to datatable using fill method
                da.Fill(dt);
                // disply data into grid view
                dataGridView1.DataSource = dt.Tables[0];

            }
            catch (Exception ex) {
                MessageBox.Show(ex.Message);

            }
            


        }

        private void btnInsert_Click(object sender, EventArgs e)
        {

            try
            {
                ////create query-insert
                SqlConnection cnn = new SqlConnection(constring);

                string quary = "insert into Student values (@ID  , @FullName, @Age ,@Mobile)";

                cnn.Open();

                SqlCommand cmd = new SqlCommand(quary, cnn);

                ////REDING AND SAVE
                cmd.Parameters.AddWithValue("@ID", txtid.Text);
                cmd.Parameters.AddWithValue("@FullName", txtfullname.Text);
                cmd.Parameters.AddWithValue("@Age", txtAge.Text);
                cmd.Parameters.AddWithValue("@Mobile", txtmobile.Text);

                cmd.ExecuteNonQuery();

                MessageBox.Show("waa la xareyey ");

                cnn.Close();
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                SqlConnection cnn = new SqlConnection(constring);

                string query = "UPDATE student SET fullname=@fullname, Age=@Age, Mobile=@Mobile WHERE Mobile=@Mobile";

                cnn.Open();

                SqlCommand cmd = new SqlCommand(query, cnn);

                cmd.Parameters.AddWithValue("@fullname", txtfullname.Text);
                cmd.Parameters.AddWithValue("@Age", txtAge.Text);
                cmd.Parameters.AddWithValue("@Mobile", txtmobile.Text);

                cmd.ExecuteNonQuery();

                cnn.Close();

                MessageBox.Show("Record Updated Successfully");

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                SqlConnection cnn = new SqlConnection(constring);

                string query = "DELETE FROM student WHERE Mobile=@Mobile";

                cnn.Open();

                SqlCommand cmd = new SqlCommand(query, cnn);

                cmd.Parameters.AddWithValue("@Mobile", txtmobile.Text);

                cmd.ExecuteNonQuery();

                cnn.Close();

                MessageBox.Show("Record Deleted Successfully");

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
