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
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void Register_btn_Click(object sender, EventArgs e)
        {
            Users Obj = new Users();
            Obj.Show(); // This means to take you to the User Page to allow the registrstion to happen
        }

        SqlConnection Con = new SqlConnection(
               @"Data Source=.\THELASTSQL;Initial Catalog=Finance;User ID=sa;Password=123456;Encrypt=True;Trust Server Certificate=True");
        public static string User;
        private void LoginBtn_Click(object sender, EventArgs e)
        {
            if (UnameTb.Text == "" || PasswordTb.Text == "")
            {
                MessageBox.Show("Enter Both User Name and Password");
            }
            else
            {
                Con.Open();

                SqlDataAdapter sda = new SqlDataAdapter(
                    "SELECT COUNT(*) FROM UserTbl WHERE UName = '" + UnameTb.Text +
                    "' AND UPass = '" + PasswordTb.Text + "'", Con);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                if (dt.Rows[0][0].ToString() == "1")
                {
                    User = UnameTb.Text;
                    Dashboard Obj = new Dashboard();
                    Obj.Show();
                    this.Hide();
                    Con.Close();
                }
                else
                {
                    MessageBox.Show("Wrong UserName or Password!!!");
                    UnameTb.Text = "";
                    PasswordTb.Text = "";
                }
                Con.Close();
            }

        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
