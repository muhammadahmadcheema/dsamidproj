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
    public partial class TrendingPosts : Form
    {
        public TrendingPosts()
        {
            InitializeComponent();
            LoadTrendingPosts();
            SetupLeftPanelUserInfo();
            panel1.BackColor = Color.FromArgb(50, 50, 50);

        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            Dashboard dashboard = new Dashboard();
            dashboard.Show();
            this.Hide();
        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void LoadTrendingPosts()
        {
            flowLayoutPanelTrending.Controls.Clear();

            List<BL.Post> trendingPosts = BL.Post.GetTrendingPosts();

            foreach (var post in trendingPosts)
            {
                Panel postPanel = new Panel();
                postPanel.Width = flowLayoutPanelTrending.Width - 25;
                postPanel.Height = 140;
                postPanel.BorderStyle = BorderStyle.FixedSingle;
                postPanel.Margin = new Padding(5);

                // User label
                Label lblUser = new Label();
                lblUser.Text = post.UserId == UserSession.UserID ? UserSession.Fullname : post.Fullname;
                lblUser.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                lblUser.Location = new Point(10, 5);
                lblUser.AutoSize = true;

                // Timestamp
                Label lblTime = new Label();
                lblTime.Text = post.CreatedAt.ToString("g");
                lblTime.Font = new Font("Segoe UI", 8);
                lblTime.Location = new Point(postPanel.Width - 110, 5);
                lblTime.AutoSize = true;

                // Content
                Label lblContent = new Label();
                lblContent.Text = post.Content;
                lblContent.Location = new Point(10, 30);
                lblContent.Width = postPanel.Width - 20;
                lblContent.Height = 60;
                lblContent.AutoSize = false;

                // Likes
                Label lblLikes = new Label();
                lblLikes.Text = "Likes: " + post.Likes;
                lblLikes.Location = new Point(10, 95);
                lblLikes.AutoSize = true;

                // Add controls to panel
                postPanel.Controls.Add(lblUser);
                postPanel.Controls.Add(lblTime);
                postPanel.Controls.Add(lblContent);
                postPanel.Controls.Add(lblLikes);

                // Add panel to FlowLayoutPanel
                flowLayoutPanelTrending.Controls.Add(postPanel);
            }
        }

        private void kryptonButton5_Click(object sender, EventArgs e)
        {
            // Clear session
            UserSession.Clear();

            // Open login form
            Login login = new Login();
            login.Show();

            // Close or hide dashboard
            this.Close();  // or this.Hide() if you want to keep it in memory
        }

        private void kryptonButton3_Click(object sender, EventArgs e)
        {
            // Push current form to history
            BL.NavigationHistory.Push(this);

            this.Hide();
            MyProfile profile = new MyProfile();
            profile.Show();
        }

        // Helper to get initials
        private string GetInitials(string fullname)
        {
            string[] parts = fullname.Split(' ');
            if (parts.Length == 1) return parts[0].Substring(0, 1).ToUpper();
            return (parts[0][0].ToString() + parts[1][0].ToString()).ToUpper();
        }
        private void SetupLeftPanelUserInfo()
        {
            // Set the entire left panel background
            panel2.BackColor = Color.FromArgb(50, 50, 50);
            panel2.Padding = new Padding(10); // optional padding

            int avatarSize = 60;

            // Avatar circle (using initials from Fullname)
            Label lblAvatar = new Label();
            lblAvatar.Width = avatarSize;
            lblAvatar.Height = avatarSize;
            lblAvatar.Text = GetInitials(UserSession.Fullname); // use fullname for initials
            lblAvatar.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            lblAvatar.TextAlign = ContentAlignment.MiddleCenter;
            lblAvatar.BackColor = Color.FromArgb(100, 149, 237); // Cornflower blue
            lblAvatar.ForeColor = Color.White;

            // Make circular
            System.Drawing.Drawing2D.GraphicsPath path = new System.Drawing.Drawing2D.GraphicsPath();
            path.AddEllipse(0, 0, avatarSize, avatarSize);
            lblAvatar.Region = new Region(path);

            // Center avatar horizontally
            lblAvatar.Location = new Point((panel2.Width - avatarSize) / 2, 20);
            panel2.Controls.Add(lblAvatar);

            // Username label (display only username)
            Label lblUsername = new Label();
            lblUsername.Text = "@" + UserSession.Username;
            lblUsername.ForeColor = Color.White;
            lblUsername.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblUsername.AutoSize = true;

            // Center username below avatar
            lblUsername.Location = new Point((panel2.Width - lblUsername.PreferredWidth) / 2, lblAvatar.Bottom + 8);
            panel2.Controls.Add(lblUsername);

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void kryptonButton7_Click(object sender, EventArgs e)
        {
            if (BL.NavigationHistory.CanGoBack)
            {
                Form previousForm = BL.NavigationHistory.Pop();
                previousForm.Show();
                this.Hide(); // or this.Hide();
            }
            else
            {
                MessageBox.Show("No previous page.");
            }
        }
    }
}
