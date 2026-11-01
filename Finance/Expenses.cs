using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Finance
{
    public partial class Expenses : Form
    {
        public Expenses()
        {
            InitializeComponent();
            GetTotExp();
        }

        private void DashLbl_Click(object sender, EventArgs e)
        {
            Dashboard Obj = new Dashboard(); // Connections for the Tabs to work on the navigation SideBar
            Obj.Show(); 
            this.Hide();
        }

        private void IncLbl_Click(object sender, EventArgs e)
        {
            Income Obj = new Income(); // Connections for the Tabs to work on the navigation SideBar
            Obj.Show();
            this.Hide();
        }

        private void ViewIncLbl_Click(object sender, EventArgs e)
        {
            ViewIncome Obj = new ViewIncome(); // Connections for the Tabs to work on the navigation SideBar
            Obj.Show();
            this.Hide();
        }

        private void ViewExpLbl_Click(object sender, EventArgs e)
        {
            ViewExpense Obj = new ViewExpense(); // Connections for the Tabs to work on the navigation SideBar
            Obj.Show();
            this.Hide();
        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {
            Application.Exit();  // This is to close the page
        }

        private void GetTotExp()
        {
            try
            {
                Con.Open();
                SqlDataAdapter sda = new SqlDataAdapter("select sum(ExpAmount) from ExpensesTbl where ExpUser='" + Login.User + "'", Con);
                DataTable dt = new DataTable();
                sda.Fill(dt);
              //  Exp = Convert.ToInt32(dt.Rows[0][0].ToString());
                ExpensesLbl.Text = "$" + dt.Rows[0][0].ToString();
                Con.Close();
            }
            catch (Exception ex)
            {
                Con.Close();
            }

        }

        SqlConnection Con = new SqlConnection(
                @"Data Source=.\THELASTSQL;Initial Catalog=Finance;User ID=sa;Password=123456;Encrypt=True;Trust Server Certificate=True");
        private void Clear()
        {
            ExpenseNameTb.Text = "";
            ExpenseAmountTb.Text = "";
            ExpenseDescriptionTb.Text = "";
            CategoriesCb.SelectedIndex = 0;
        }

        private void ExpenseSaveBtn_Click(object sender, EventArgs e)
        {
            if (ExpenseNameTb.Text == "" || ExpenseAmountTb.Text == "" || ExpenseDescriptionTb.Text == "" || CategoriesCb.SelectedIndex == -1)
            {
                MessageBox.Show("Missing Information");
            }
            else
            {
                try
                {
                    Con.Open();
                    SqlCommand cmd = new SqlCommand("insert into ExpensesTbl(ExpName,ExpAmount,ExpCat,ExpDate,ExpDesc,ExpUser)values(@EN,@EA,@EC,@ED,@EDe,@EU)", Con);
                    cmd.Parameters.AddWithValue("@EN", ExpenseNameTb.Text);
                    cmd.Parameters.AddWithValue("@EA", ExpenseAmountTb.Text);
                    cmd.Parameters.AddWithValue("@EC", CategoriesCb.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@ED", ExpenseDate.Value.Date);
                    cmd.Parameters.AddWithValue("@EDe", ExpenseDescriptionTb.Text);
                    cmd.Parameters.AddWithValue("@EU", Login.User);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Expense Added!!!");
                    Con.Close();
                    GetTotExp();
                    Clear();
                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
                finally
                {
                    if (Con.State == System.Data.ConnectionState.Open)
                    {
                        Con.Close();
                    }
                }
            }
        }
    }
}
