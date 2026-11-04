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
            if (UnameTb.Text == "" || PasswordTb.Text == "")                        // This checks whether the username or password textbox is empty. 
            {
                MessageBox.Show("Enter Both User Name and Password");             
            }
            else
            {
                Con.Open();                                                         // This opens the connection of the SQL Server

                SqlDataAdapter sda = new SqlDataAdapter(
                    "SELECT COUNT(*)" +                                             // Check if there is a record that exist
                    "FROM UserTbl " +                                               // Specifies where you are checking
                    "WHERE UName = '" + UnameTb.Text +                              // Specifies if what the user typed as "Username" exist
                    "'AND UPass = '" + PasswordTb.Text + "'", Con);                 // Specifies if what the user typed as "Password" exist
                DataTable dt = new DataTable();                                     // Creating a DataTable for temporal storage
                sda.Fill(dt);                                                       // Stored the record from the database "UserTbl"
                if (dt.Rows[0][0].ToString() == "1")                                // This checks the first row in the DataTable if there is a record proving that the earlier SQL commands worked
                {
                    User = UnameTb.Text;                                            //Stores  the user's name which will be used throughout the application
                    Dashboard Obj = new Dashboard();                                // Create an object for a new page
                    Obj.Show();                                                     // Takes you to the new Tab
                    this.Hide();                                                    // Closes the old Tab
                    Con.Close();                                                    // This closes the connection of the SQL Server
                }
                else
                {
                    MessageBox.Show("Wrong UserName or Password!!!");               // Displays a message
                    UnameTb.Text = "";                                              // Reset the Username TextBox to empty
                    PasswordTb.Text = "";                                           // Reset the Password TextBox to empty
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
