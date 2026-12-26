using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bank_Account_Management_system
{
    public partial class Form1 : Form
    {
        string constring = @"data source =BM\SQLEXPRESS;Initial Catalog=Bankk;Integrated Security=True;";

        public Form1()
        {
            InitializeComponent();
        }
        public void loadAccounts()
        {
            using (SqlConnection con =
       new SqlConnection(constring))
            {
                string query = @"SELECT
            AccountID,
            FullName AS [Account Name],
            Deposit,
            DateOfCreateAccount AS [Date Created]
            FROM Accounts";

                SqlDataAdapter da =
                    new SqlDataAdapter(query, con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                dgvAccounts.DataSource = dt;
            }

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            loadAccounts();
            if (txtAccountName.Text.Trim() == "")
            {
                MessageBox.Show("Please enter Account Name");
                txtAccountName.Focus();
                return;
            }

            decimal deposit;

            if (!decimal.TryParse(txtDeposite.Text, out deposit)
                || deposit <= 0)
            {
                MessageBox.Show("Deposit must be greater than 0");
                txtDeposite.Focus();
                return;
            }

            using (SqlConnection con = new SqlConnection(constring))
            {
                string query = @"
            INSERT INTO Accounts
            (FullName, Deposit, DateOfCreateAccount)
            VALUES
            (@FullName, @Deposit,
            CASE
                WHEN @DateCreated = '' THEN GETDATE()
                ELSE @DateCreated
            END)";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@FullName", txtAccountName.Text.Trim());

                cmd.Parameters.AddWithValue(
                    "@Deposit", deposit);

                cmd.Parameters.AddWithValue(
                    "@DateCreated", txtdatecreated.Text.Trim());

                try
                {
                    con.Open();
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Account Saved Successfully!");

                    loadAccounts();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }
        


        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (txtAccountId.Text == "")
            {
                MessageBox.Show("Please select an Account");
                return;
            }

            if (txtAccountName.Text.Trim() == "")
            {
                MessageBox.Show("Enter Account Name");
                return;
            }

            decimal deposit;

            if (!decimal.TryParse(txtDeposite.Text, out deposit)
                || deposit <= 0)
            {
                MessageBox.Show("Deposit must be greater than 0");
                return;
            }

            using (SqlConnection con =
                new SqlConnection(constring))
            {
                string query = @"UPDATE Accounts
            SET FullName = @FullName,
                Deposit = @Deposit,
                DateOfCreateAccount = @DateCreated
            WHERE AccountID = @AccountID";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@AccountID", Convert.ToInt32(txtAccountId.Text));

                cmd.Parameters.AddWithValue(
                    "@FullName", txtAccountName.Text.Trim());

                cmd.Parameters.AddWithValue(
                    "@Deposit", deposit);

                cmd.Parameters.AddWithValue(
                    "@DateCreated", txtdatecreated.Text.Trim());

                try
                {
                    con.Open();

                    int result = cmd.ExecuteNonQuery();

                    if (result > 0)
                    {
                        MessageBox.Show("Account Updated Successfully!");
                        loadAccounts();
                    }
                    else
                    {
                        MessageBox.Show("Account Not Found");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }
        
    


        private void btnDelete_Click(object sender, EventArgs e)
        {

            if (txtAccountId.Text == "")
            {
                MessageBox.Show("Please select an Account");
                return;
            }

            DialogResult answer = MessageBox.Show(
                "Are you sure you want to delete this account?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (answer == DialogResult.Yes)
            {
                using (SqlConnection con =
                    new SqlConnection(constring))
                {
                    string query =
                        "DELETE FROM Accounts WHERE AccountID = @AccountID";

                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue(
                        "@AccountID",
                        Convert.ToInt32(txtAccountId.Text));





                    con.Open();

                    int result = cmd.ExecuteNonQuery();

                    if (result > 0)
                    {
                        MessageBox.Show("Account Deleted Successfully!");


                    }
                    else
                    {
                        MessageBox.Show("Account Not Found");
                    }
                }
            }
        }
                

                   
                       
                    
                
            
        

       private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            txtAccountId.Text="";
            txtAccountName.Clear();
            txtDeposite.Clear();
            txtdatecreated.Clear();

            dgvAccounts.ClearSelection();

            txtAccountName.Focus();
        }

        private void btnCount_Click(object sender, EventArgs e)
        {
            TotalCount();
        }

        private void TotalCount()
        {
            using (SqlConnection con =
                new SqlConnection(constring))
            {
                string query =
                    "SELECT COUNT(*) FROM Accounts";

                SqlCommand cmd = new SqlCommand(query, con);

                try
                {
                    con.Open();

                    int count = Convert.ToInt32(
                        cmd.ExecuteScalar());

                    lblTotalCount.Text = count.ToString();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }
    }
    }
  
        
    

