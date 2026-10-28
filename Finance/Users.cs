using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Finance
{
    public partial class Users : Form
    {
        public Users()
        {
            InitializeComponent();
        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        //CODE TODO
        // SOlve the error based on the SqlConnection Class 
        //Use ChatGPT and Maybe Stack Overflow for the solution

        SqlConnection Con = new SqlConnection();

        private void Addbtn_Click(object sender, EventArgs e)
        {

        }
    }
}
