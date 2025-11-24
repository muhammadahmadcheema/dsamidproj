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
    public partial class EditProfileForm : Form
    {
        public string UpdatedFullName { get; private set; }
        public string UpdatedUsername { get; private set; }
        public string UpdatedBio { get; private set; }

        public EditProfileForm(string fullname, string username, string bio)
        {
            InitializeComponent();

            txtFullName.Text = fullname;
            txtUsername.Text = username;
            txtBio.Text = bio;
        }



        private void EditProfileForm_Load(object sender, EventArgs e)
        {

        }

        private void kryptonButton1_Click(object sender, EventArgs e)
        {
            UpdatedFullName = txtFullName.Text.Trim();
            UpdatedUsername = txtUsername.Text.Trim();
            UpdatedBio = txtBio.Text.Trim();

            if (string.IsNullOrWhiteSpace(UpdatedFullName) ||
                string.IsNullOrWhiteSpace(UpdatedUsername))
            {
                MessageBox.Show("Full name and username are required.");
                return;
            }

            DialogResult = DialogResult.OK;



            Close();
        }

        private void kryptonButton4_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            //Close();

            if (BL.NavigationHistory.CanGoBack)
            {
                Form previousForm = BL.NavigationHistory.Pop();
                previousForm.Show();
                this.Close(); // or this.Hide();
            }
            else
            {
                MessageBox.Show("No previous page.");
            }
        }
    }
}
