using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace socialfeed.Forms
{
    public partial class CreateAccount : Form
    {
        public CreateAccount()
        {
            InitializeComponent();
        }

        private void kryptonHeader1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void kryptonLabel7_Paint(object sender, PaintEventArgs e)
        {

        }

        private void kryptonButton1_Click(object sender, EventArgs e)
        {
            string username = username_box.Text.Trim();
            string password = password_box.Text.Trim();
            string fullname = this.fullname_box.Text.Trim();
            string bio = this.bio_box.Text.Trim();

            if (BL.User.CreateUser(username, password, fullname, bio, out string message))
            {
                MessageBox.Show(message, "Success");
                this.Hide();
                Login login = new Login();
                login.Show();


                // Clear fields
                username_box.Text = "";
                password_box.Text = "";
                this.fullname_box.Text = "";
                this.bio_box.Text = "";
            }
            else
            {
                MessageBox.Show(message, "Error");
            }
        }

        private void kryptonHeader3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void kryptonButton7_Click(object sender, EventArgs e)
        {
        }
    }
}
