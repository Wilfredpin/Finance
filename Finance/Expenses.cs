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
                Con.Open();  // Opens a Database connection
                SqlDataAdapter sda = new SqlDataAdapter("" +        // Creates a query, runs the MySQL inside it and produce result
                    "select sum(ExpAmount)" +                       // In the query, add all data in the ExpAmount 
                    " from ExpensesTbl " +                          // You can find the ExpAmount in ExpensesTbl
                    "where ExpUser='" + Login.User + "'", Con);     // where the data should only belong to the current user Logged in 
                DataTable dt = new DataTable();                     // DataTable is the temporaty table in the C# program
                sda.Fill(dt);                                       // This means "Put the executed result from the SqlAdaptor in the DataTable" 
              //  Exp = Convert.ToInt32(dt.Rows[0][0].ToString());
                ExpensesLbl.Text = "$" + dt.Rows[0][0].ToString();  // This is to locate the first data in the DataTable and display it in the ExpensesLbl
                Con.Close();  // Closes a Database connection
            }
            catch (Exception ex)
            {
                Con.Close();
            }

        }

        SqlConnection Con = new SqlConnection(
                @"Data Source=.\THELASTSQL;Initial Catalog=Finance;User ID=sa;Password=123456;Encrypt=True;Trust Server Certificate=True"); // This allows the database to make a connection with the C# program
        private void Clear()
        {
            ExpenseNameTb.Text = "";
            ExpenseAmountTb.Text = "";
            ExpenseDescriptionTb.Text = "";
            CategoriesCb.SelectedIndex = 0;
        }

        private void ExpenseSaveBtn_Click(object sender, EventArgs e)
        {
            if (ExpenseNameTb.Text == "" || ExpenseAmountTb.Text == "" || ExpenseDescriptionTb.Text == "" || CategoriesCb.SelectedIndex == -1)  // This line is to check if any of the fields are missing and if they are, display "Missing Information"
            {
                MessageBox.Show("Missing Information");  // This display a message box saying "Missing Information"
            }
            else
            {
                try
                {
                    Con.Open(); // Open a SQL Server connection
                    SqlCommand cmd = new SqlCommand(
                        "insert into ExpensesTbl" +                                                 // This is to create new row in the Expenses Table in the Database 
                        "(ExpName,ExpAmount,ExpCat,ExpDate,ExpDesc,ExpUser)" +                      // These are the columns in the new row you want data to enter or save information in.
                        "values(@EN,@EA,@EC,@ED,@EDe,@EU)", Con);                                   // These are placeholders that take up temporary space before the data is save in the table 

                    cmd.Parameters.AddWithValue("@EN", ExpenseNameTb.Text);                         // This Line means whatever the users types in the ExpenseNameTextBox, assign it to the placeholder "@EN" and then put it into the table column ExpName
                    cmd.Parameters.AddWithValue("@EA", ExpenseAmountTb.Text);                       // This Line means whatever the users types in the ExpenseAmountTextBox, assign it to the placeholder "@EA" and then put it into the table column ExpAmount
                    cmd.Parameters.AddWithValue("@EC", CategoriesCb.SelectedItem.ToString());       // This is a bit different from the others because it is a comboBox(dropdown menu), So you select an item not type data that is why "SelectedItem was used" and them convert to string to allow it to be stored in the database
                    cmd.Parameters.AddWithValue("@ED", ExpenseDate.Value.Date);                     // Saves the Date
                    cmd.Parameters.AddWithValue("@EDe", ExpenseDescriptionTb.Text);                 // Saves the Description the user inputs
                    cmd.Parameters.AddWithValue("@EU", Login.User);                                 // Saves the User Name

                    cmd.ExecuteNonQuery();                                                          //ExecuteNonQuery is used when your SQL COMMAND does
                                                                                                    //not not return a table of data but instead updates
                                                                                                    //the database. Other COMMAND that could use this are
                                                                                                    //"INSERT, UPDATE, DELETE"
                                                                                                    // It means to execute the SQL COMMAND MOW.

                    MessageBox.Show("Expense Added!!!");                                            // This display a message Box that tells you that the command worked
                    Con.Close(); // Close a SQL Server connection
                    GetTotExp(); // Run the GetTotExp method to update the previous amount 
                    Clear(); // Run the clear method 
                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);                                                    // This is an error message that will show if it does not work. It also display the type of error your ran into.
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
