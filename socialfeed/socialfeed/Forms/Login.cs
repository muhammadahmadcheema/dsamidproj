using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using socialfeed.DL;

namespace socialfeed.Forms
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void Login_Load(object sender, EventArgs e)
        {

        }

        private void kryptonGroupBox1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtUsername_TextChanged(object sender, EventArgs e)
        {

        }

        private void kryptonButton6_Click(object sender, EventArgs e)
        {
           
        }

        private void kryptonHeader1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void kryptonButton6_Click_1(object sender, EventArgs e)
        {
            //try
            //{
            //    string username = txtUsername.Text.Trim();
            //    string password = txtPassword.Text.Trim();

            //    // Call BL method
            //    if (BL.User.Login(username, password, out string fullname))
            //    {
            //        MessageBox.Show("Login Successful! Welcome " + fullname);

            //        // Open Dashboard Form
            //        // DashboardForm dashboard = new DashboardForm(username);
            //        // dashboard.Show();
            //        this.Hide();
            //    }
            //    else
            //    {
            //        MessageBox.Show("Invalid username or password.");
            //    }
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show("An error occurred: " + ex.Message);
            //}

            try
            {
                string username = txtUsername.Text.Trim();
                string password = txtPassword.Text.Trim();

                if (username == "" || password == "")
                {
                    MessageBox.Show("Please enter both username and password.");
                    return;
                }

                // BL Login Call
                if (BL.User.Login(username, password, out int userId, out string fullname, out string bio))
                {
                    // Store in Global Session
                    UserSession.UserID = userId;
                    UserSession.Username = username;
                    UserSession.Fullname = fullname;
                    UserSession.Bio = bio;

                    MessageBox.Show("Login Successful! Welcome " + fullname);

                    //Open Dashboard
                    Dashboard dashboard = new Dashboard();
                    dashboard.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Invalid username or password.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message);
            }

        }

        private void kryptonLinkLabel1_LinkClicked(object sender, EventArgs e)
        {
           
        }

        private void kryptonButton1_Click(object sender, EventArgs e)
        {
           
            CreateAccount createAccountForm = new CreateAccount();
            createAccountForm.Show();
            this.Hide();
        }
    }
}
