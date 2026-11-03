using Microsoft.Data.SqlClient;
using System.Data;

namespace Finance
{
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
            GetTotInc();
            GetTotExp();
            GetNumExp();
            GetNumInc();
            GetIncomeLastDate();
            GetExpenseLastDate();
            GetMaximumIncome();
            GetMinimumIncome();
            GetMaximumExpense();
            GetMinimumExpense();
            GetBalance();
            GetMaxExpCat();
            GetMaxIncCat();
        }

        private void IncLbl_Click(object sender, EventArgs e)
        {
            Income Obj = new Income();   // This is a tab link that allow you to go to the Income form when you click on the Income label in the Dashboard form.
            Obj.Show();
            this.Hide();
        }

        private void ExpLbl_Click(object sender, EventArgs e)
        {
            Expenses Obj = new Expenses();  // This is a tab link that allow you to go to the Expenses form when you click on the Expenses label in the Dashboard form.
            Obj.Show();
            this.Hide();
        }

        private void ViewIncLbl_Click(object sender, EventArgs e)
        {
            ViewIncome Obj = new ViewIncome();  // This is a tab link that allow you to go to the ViewIncome form when you click on the ViewIncome label in the Dashboard form.
            Obj.Show();
            this.Hide();
        }

        private void ViewExpLbl_Click(object sender, EventArgs e)
        {
            ViewExpense Obj = new ViewExpense();  // This is a tab link that allow you to go to the ViewExpense form when you click on the ViewExpense label in the Dashboard form.
            Obj.Show();
            this.Hide();
        }

        SqlConnection Con = new SqlConnection(
                @"Data Source=.\THELASTSQL;Initial Catalog=Finance;User ID=sa;Password=123456;Encrypt=True;Trust Server Certificate=True");  // This opens the connection that allows you to access the database

        private void GetTotInc()
        {
            try
            {
                Con.Open();                                                                                                                     // This opens the SQL Server
                SqlDataAdapter sda = new SqlDataAdapter("select sum(IncAmt) from IncomeTbl where IncUser='" + Login.User + "'", Con);           // This is an SQL Query that want to add all the data in the IncAmt that was inputted by a particular user
                DataTable dt = new DataTable();                                                                                                 // Created a dataTable that will temporarily hold sum of all data in IncAmt
                sda.Fill(dt);                                                                                                                   // This is you putting the data into the DataTable
                Inc = Convert.ToInt32(dt.Rows[0][0].ToString());
                TextIncomeLbl.Text = "$" + dt.Rows[0][0].ToString();                                                                            // This allow you to display the total sum of the IncAmt
                Con.Close();                                                                                                                    // This closes the connection that allows you to access the database
            }catch (Exception ex)
            {
                Con.Close();                                                                                                                    // It also has an Exception Handler that prevents or predicts an error from happening
            }
            
        }

        int Inc, Exp;

        private void GetTotExp()
        {
            try 
            {
                Con.Open();                                                                                                                     // This opens the SQL Server
                SqlDataAdapter sda = new SqlDataAdapter("select sum(ExpAmount) from ExpensesTbl where ExpUser='" + Login.User + "'", Con);      // This is an SQL Query that want to add all the data in the ExpAmount that was inputted by a particular user
                DataTable dt = new DataTable();                                                                                                 // Created a dataTable that will temporarily hold sum of all data in IncAmt
                sda.Fill(dt);                                                                                                                   // This is you putting the data into the DataTable
                Exp = Convert.ToInt32(dt.Rows[0][0].ToString());
                TotalExpensesLbl.Text = "$" + dt.Rows[0][0].ToString();                                                                         // This allow you to display the total sum of the ExpAmount
                Con.Close();                                                                                                                    // This closes the connection that allows you to access the database
            }
            catch(Exception ex)                                                                                                                 // It also has an Exception Handler that prevents or predicts an error from happening
            {
                Con.Close();
            }
            
        }

        private void GetBalance()
        {
            double Bal = Inc - Exp;
            BalanceLbl.Text = "$" + Bal;  // A simple calculation that finds the difference between the User Income and Expenses then stores it inside a placeholder called "Bal"
        }

        private void GetNumExp()
        {
            try
            {
                Con.Open();
                SqlDataAdapter sda = new SqlDataAdapter("select Count(*) from ExpensesTbl where ExpUser='" + Login.User + "'", Con);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                NumberExpenseLbl.Text = dt.Rows[0][0].ToString();
                Con.Close();
            }
            catch(Exception ex)
            {
                Con.Close();
            }
            
        }

        private void GetNumInc()
        {
            try
            {
                Con.Open();
                SqlDataAdapter sda = new SqlDataAdapter("select Count(*) from IncomeTbl where IncUser='" + Login.User + "'", Con);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                NumberIncomeLbl.Text = dt.Rows[0][0].ToString();
                Con.Close();
            }
            catch (Exception ex)
            {
                Con.Close();
            }
            
        }

        private void GetIncomeLastDate()
        {
            try
            {
                Con.Open();
                SqlDataAdapter sda = new SqlDataAdapter("select Max(IncDate) from IncomeTbl where IncUser='" + Login.User + "'", Con);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                DateIncomeLbl.Text = dt.Rows[0][0].ToString();
                DateIncomeLbl1.Text = dt.Rows[0][0].ToString();
                Con.Close();
            }
            catch (Exception ex)
            {
                Con.Close();
            }
            
        }

        private void GetMaximumIncome()
        {
            try
            {
                Con.Open();
                SqlDataAdapter sda = new SqlDataAdapter("select Max(IncAmt) from IncomeTbl where IncUser='" + Login.User + "'", Con);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                MaxIncLbl.Text = "$" + dt.Rows[0][0].ToString();
                Con.Close();
            }
            catch (Exception ex)
            {
                Con.Close();
            }
        }

        private void GetMinimumIncome()
        {
            try
            {
                Con.Open();
                SqlDataAdapter sda = new SqlDataAdapter("select Min(IncAmt) from IncomeTbl where IncUser='" + Login.User + "'", Con);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                MinIncLbl.Text = "$" + dt.Rows[0][0].ToString();
                Con.Close();
            }catch (Exception ex)
            {
                Con.Close();
            }
            
        }

        private void GetMaximumExpense()
        {
            try
            {
                Con.Open();
                SqlDataAdapter sda = new SqlDataAdapter("select Max(ExpAmount) from ExpensesTbl where ExpUser='" + Login.User + "'", Con);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                MaxExpLbl.Text = "$" + dt.Rows[0][0].ToString();
                Con.Close();
            }
            catch (Exception ex)
            {
                Con.Close();
            }
            
        }

        private void GetMinimumExpense()
        {
            try
            {
                Con.Open();
                SqlDataAdapter sda = new SqlDataAdapter("select Min(ExpAmount) from ExpensesTbl where ExpUser='" + Login.User + "'", Con);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                MinExpLbl.Text = "$" + dt.Rows[0][0].ToString();
                Con.Close();
            }
            catch (Exception ex)
            {
                Con.Close();
            }
        }

        private void GetExpenseLastDate()
        {
            try
            {
                Con.Open();
                SqlDataAdapter sda = new SqlDataAdapter("select Max(ExpDate) from ExpensesTbl where ExpUser='" + Login.User + "'", Con);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                DateExpenseLbl.Text = dt.Rows[0][0].ToString();
                DateExpenseLbl1.Text = dt.Rows[0][0].ToString();
                Con.Close();
            }
            catch (Exception ex)
            {
                Con.Close();
            }
        }

        private void GetMaxExpCat()
        {
            try
            {
                Con.Open();
                string InnerQuery = "select Max(ExpAmount) from ExpensesTbl";
                DataTable dt1 = new DataTable();
                SqlDataAdapter sda1 = new SqlDataAdapter(InnerQuery, Con);
                sda1.Fill(dt1);
                string Query = "select ExpCat from ExpensesTbl where ExpAmount = '" + dt1.Rows[0][0].ToString() + "'";
                SqlDataAdapter sda = new SqlDataAdapter(Query, Con);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                BestExpLbl.Text = dt.Rows[0][0].ToString();
                Con.Close();
            } catch (Exception ex)
            {
                Con.Close();
            }
            
        }

        private void GetMaxIncCat()
        {
            try
            {
                Con.Open();
                string InnerQuery = "select Max(IncAmt) from IncomeTbl";
                DataTable dt1 = new DataTable();
                SqlDataAdapter sda1 = new SqlDataAdapter(InnerQuery, Con);
                sda1.Fill(dt1);
                string Query = "select IncCat from IncomeTbl where IncAmt = '" + dt1.Rows[0][0].ToString() + "'";
                SqlDataAdapter sda = new SqlDataAdapter(Query, Con);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                BestIncLbl.Text = dt.Rows[0][0].ToString();
                Con.Close();
            }catch(Exception ex)
            {
                Con.Close();
            }            
        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
