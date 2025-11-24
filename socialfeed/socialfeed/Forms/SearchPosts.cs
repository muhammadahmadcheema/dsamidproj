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
    public partial class SearchPosts : Form
    {
        public SearchPosts()
        {
            InitializeComponent();
            // Optional: preload the fill panel empty or with all posts
            LoadSearchResults("");
            panel1.BackColor = Color.FromArgb(50, 50, 50);
            SetupLeftPanelUserInfo();

        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void LoadSearchResults(string keyword)
        {
            flowLayoutPanel1.Controls.Clear(); // clear previous results

            List<BL.Post> posts;

            if (string.IsNullOrEmpty(keyword))
            {
                posts = BL.Post.GetPosts(); // all posts
            }
            else
            {
                posts = BL.Post.SearchPostsByKeyword(keyword); // filtered posts
            }

            if (posts.Count == 0)
            {
                // No posts found message
                Label lblNoPosts = new Label();
                lblNoPosts.Text = "No posts found with the specified keywords.";
                lblNoPosts.ForeColor = Color.Black;
                lblNoPosts.Font = new Font("Segoe UI", 12, FontStyle.Bold);
                lblNoPosts.AutoSize = true;
                lblNoPosts.Location = new Point(10, 10);

                flowLayoutPanel1.Controls.Add(lblNoPosts);
                return;
            }

            int yOffset = 10;

            foreach (var post in posts)
            {
                Panel postPanel = new Panel();
                postPanel.Width = flowLayoutPanel1.Width - 25;
                postPanel.Height = 140;
                postPanel.BorderStyle = BorderStyle.FixedSingle;
                postPanel.Location = new Point(10, yOffset);

                // User label
                Label lblUser = new Label();
                lblUser.Text = post.UserId == UserSession.UserID ? UserSession.Username : post.Fullname;
                lblUser.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                lblUser.Location = new Point(10, 5);
                lblUser.AutoSize = true;
                postPanel.Controls.Add(lblUser);

                // Timestamp
                Label lblTime = new Label();
                lblTime.Text = post.CreatedAt.ToString("g");
                lblTime.Font = new Font("Segoe UI", 8);
                lblTime.Location = new Point(postPanel.Width - 110, 5);
                lblTime.AutoSize = true;
                postPanel.Controls.Add(lblTime);

                // Content
                Label lblContent = new Label();
                lblContent.Text = post.Content;
                lblContent.Location = new Point(10, 30);
                lblContent.Width = postPanel.Width - 20;
                lblContent.Height = 60;
                lblContent.AutoSize = false;
                postPanel.Controls.Add(lblContent);

                // Likes
                Label lblLikes = new Label();
                lblLikes.Text = "Likes: " + post.Likes;
                lblLikes.Location = new Point(10, 95);
                lblLikes.AutoSize = true;
                postPanel.Controls.Add(lblLikes);

                flowLayoutPanel1.Controls.Add(postPanel);

                yOffset += postPanel.Height + 10;
            }
        }

        private void kryptonButton6_Click(object sender, EventArgs e)
        {
            string keyword = textBox1.Text.Trim();
            LoadSearchResults(keyword);
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            Dashboard dashboard = new Dashboard();
            dashboard.Show();
            this.Hide();
        }

        private void kryptonButton3_Click(object sender, EventArgs e)
        {
            // Push current form to history
            BL.NavigationHistory.Push(this);

            this.Hide();
            MyProfile profile = new MyProfile();
            profile.Show();
        }

        private void kryptonButton4_Click(object sender, EventArgs e)
        {
            // Push current form to history
            BL.NavigationHistory.Push(this);

            this.Hide();
            TrendingPosts trending = new TrendingPosts();
            trending.Show();
        }

        private void kryptonButton5_Click(object sender, EventArgs e)
        {
            this.Close();
            Login login = new Login();
            login.Show();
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

        private void kryptonButton2_Click(object sender, EventArgs e)
        {
            // Push current form to history
            BL.NavigationHistory.Push(this);

            Friends friendsForm = new Friends();
            friendsForm.Show();
            this.Hide();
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
