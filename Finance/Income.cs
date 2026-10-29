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
    public partial class Income : Form
    {
        public Income()
        {
            InitializeComponent();
        }

        private void DashLbl_Click(object sender, EventArgs e)
        {
            Dashboard Obj = new Dashboard();
            Obj.Show();
            this.Hide();
        }

        private void ExpLbl_Click(object sender, EventArgs e)
        {
            Expenses Obj = new Expenses();
            Obj.Show();
            this.Hide();
        }

        private void ViewIncLbl_Click(object sender, EventArgs e)
        {
            ViewIncome Obj = new ViewIncome();
            Obj.Show();
            this.Hide();
        }

        private void ViewExpLbl_Click(object sender, EventArgs e)
        {
            ViewExpense Obj = new ViewExpense();
            Obj.Show();
            this.Hide();
        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        SqlConnection Con = new SqlConnection(
                @"Data Source=.\THELASTSQL;Initial Catalog=Finance;User ID=sa;Password=123456;Encrypt=True;Trust Server Certificate=True");
        private void Clear()
        {
            IncomeNameTb.Text = "";
            IncomeAmountTb.Text = "";
            IncomeDescriptionTb.Text = "";
            CategoriesCb.SelectedIndex = 0;
        }

        private void SaveIncomeBtn_Click(object sender, EventArgs e)
        {
            if (IncomeNameTb.Text == "" || IncomeAmountTb.Text == "" || IncomeDescriptionTb.Text == "" || CategoriesCb.SelectedIndex == -1)
            {
                MessageBox.Show("Missing Information");
            }
            else
            {
                try
                {
                    Con.Open();
                    SqlCommand cmd = new SqlCommand("insert into IncomeTbl(IncName,IncAmt,incCat,IncDate,IncDesc,IncUser)values(@IN,@IA,@IC,@ID,@IDe,@IU)", Con);
                    cmd.Parameters.AddWithValue("@IN", IncomeNameTb.Text);
                    cmd.Parameters.AddWithValue("@IA", IncomeAmountTb.Text);
                    cmd.Parameters.AddWithValue("@IC", CategoriesCb.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@ID", IncomeDate.Value.Date);
                    cmd.Parameters.AddWithValue("@IDe", IncomeDescriptionTb.Text);
                    cmd.Parameters.AddWithValue("@IU", Login.User);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Income Added!!!");
                    Con.Close();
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
