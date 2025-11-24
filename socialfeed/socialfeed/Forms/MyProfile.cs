using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySqlX.XDevAPI;
using socialfeed.BL;
using socialfeed.DL;

namespace socialfeed.Forms
{
    public partial class MyProfile : Form
    {
        public MyProfile()
        {
            InitializeComponent();
            LoadMyPosts();
            MyProfileForm_Load();
            panel1.BackColor = Color.FromArgb(50, 50, 50);

        }

        private void kryptonHeader1_Paint(object sender, PaintEventArgs e)
        {

        }


        // Example: dynamic creation in Form Load
        private void MyProfileForm_Load()
        {
            // Full Name
            Label lblFN = new Label();
            lblFN.Text = "Full Name: " + UserSession.Fullname;
            lblFN.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblFN.Location = new Point(20, 10);
            lblFN.AutoSize = true;

            // Username
            Label lblUN = new Label();
            lblUN.Text = "Username: " + UserSession.Username;
            lblUN.Font = new Font("Segoe UI", 10);
            lblUN.Location = new Point(20, 35);
            lblUN.AutoSize = true;

            // Bio
            Label lblB = new Label();
            lblB.Text = "Bio: " + UserSession.Bio;
            lblB.Font = new Font("Segoe UI", 9);
            lblB.Location = new Point(20, 60);
            lblB.AutoSize = true;

            // Add labels to top panel
            panel4.Controls.Add(lblFN);
            panel4.Controls.Add(lblUN);
            panel4.Controls.Add(lblB);
        }



        private void LoadMyPosts()
        {
            flowLayoutPanel1.Controls.Clear();

            // 1. Posts from DB
            List<BL.Post> dbPosts = BL.Post.GetPosts();

            // 2. Posts in Queue
            List<BL.Post> queuePosts = PostQueue.GetAllPostsInQueue();

            // Combine: queue posts first
            List<BL.Post> allPosts = new List<BL.Post>();
            allPosts.AddRange(queuePosts);
            allPosts.AddRange(dbPosts);

            // Filter: only posts by logged-in user
            var myPosts = allPosts.Where(p => p.UserId == UserSession.UserID).ToList();

            foreach (var post in myPosts)
            {
                Panel postPanel = new Panel();
                postPanel.Width = flowLayoutPanel1.Width - 25;
                postPanel.Height = 140;
                postPanel.BorderStyle = BorderStyle.FixedSingle;
                postPanel.Margin = new Padding(5);

                // Fullname / username label
                Label lblUser = new Label();
                lblUser.Text = UserSession.Fullname;
                lblUser.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                lblUser.Location = new Point(10, 5);
                lblUser.AutoSize = true;

                // Timestamp label
                Label lblTime = new Label();
                lblTime.Text = post.CreatedAt.ToString("g"); // general datetime format
                lblTime.Font = new Font("Segoe UI", 8);
                lblTime.Location = new Point(postPanel.Width - 110, 5);
                lblTime.AutoSize = true;

                // Content label
                Label lblContent = new Label();
                lblContent.Text = post.Content;
                lblContent.Location = new Point(10, 30);
                lblContent.Width = postPanel.Width - 20;
                lblContent.Height = 60;
                lblContent.AutoSize = false;

                // Likes label
                Label lblLikes = new Label();
                lblLikes.Text = "Likes: " + post.Likes;
                lblLikes.Location = new Point(10, 95);
                lblLikes.AutoSize = true;

                // Edit button
                Button btnEdit = new Button();
                btnEdit.Text = "Edit";
                btnEdit.Tag = post.PostId;
                btnEdit.Location = new Point(80, 90);
                btnEdit.Click += EditPost_Click;

                // Delete button
                Button btnDelete = new Button();
                btnDelete.Text = "Delete";
                btnDelete.Tag = post.PostId;
                btnDelete.Location = new Point(150, 90);
                btnDelete.Click += DeletePost_Click;

                postPanel.Controls.Add(lblUser);
                postPanel.Controls.Add(lblTime);
                postPanel.Controls.Add(lblContent);
                postPanel.Controls.Add(lblLikes);
                postPanel.Controls.Add(btnEdit);
                postPanel.Controls.Add(btnDelete);

                flowLayoutPanel1.Controls.Add(postPanel);
            }
        }

        private void EditPost_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            if (btn == null) return;

            int postId = Convert.ToInt32(btn.Tag);

            // 1. Get current post content
            BL.Post currentPost = BL.Post.GetPostsByUser(UserSession.UserID)
                                         .FirstOrDefault(p => p.PostId == postId);
            if (currentPost == null) return;

            // 2. Show popup with current content
            string newContent = Prompt.ShowDialog("Edit your post:", "Edit Post", currentPost.Content);

            // 3. Validate input
            if (string.IsNullOrWhiteSpace(newContent))
            {
                MessageBox.Show("Post content cannot be empty.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 4. Escape single quotes to avoid SQL errors
            newContent = newContent.Replace("'", "''");

            // 5. Update post in DB
            bool success = BL.Post.UpdatePost(postId, newContent);
            if (success)
            {
                LoadMyPosts(); // Refresh feed
            }
            else
            {
                MessageBox.Show("Failed to update post.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void DeletePost_Click(object sender, EventArgs e)
        {
            //Button btn = sender as Button;
            //int postId = Convert.ToInt32(btn.Tag);

            //if (MessageBox.Show("Are you sure to delete this post?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
            //{
            //    BL.Post.DeletePost(postId);  // implement DeletePost in BL/DL
            //    LoadMyPosts();
            //}

            Button btn = sender as Button;
            int postId = Convert.ToInt32(btn.Tag);

            if (MessageBox.Show("Are you sure to delete this post?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            // Get the full post details before deleting
            BL.Post postToDelete = BL.Post.GetPosts().FirstOrDefault(p => p.PostId == postId);
            if (postToDelete == null) return;

            // Push delete action to history stack
            BL.HistoryManager.Push(new BL.HistoryAction
            {
                ActionType = BL.HistoryActionType.DeletePost,
                PostId = postId,
                Extra = postToDelete
            });

            // Delete the post
            BL.Post.DeletePost(postId);

            // Reload posts
            LoadMyPosts();

        }



        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblFullname_Click(object sender, EventArgs e)
        {

        }

        private void kryptonLabel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void kryptonLabel1_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void kryptonButton3_Click(object sender, EventArgs e)
        {
            // Push current form to history
            BL.NavigationHistory.Push(this);

            // Pass current values to edit popup
            EditProfileForm editForm = new EditProfileForm(
                UserSession.Fullname,
                UserSession.Username,
                UserSession.Bio
            );

            if (editForm.ShowDialog() == DialogResult.OK)
            {
                // Update DB
                bool updated = BL.User.UpdateUser(
                    UserSession.UserID,               // correct session class
                    editForm.UpdatedFullName,
                    editForm.UpdatedUsername,
                    editForm.UpdatedBio
                );

                if (updated)
                {
                    MessageBox.Show("Profile updated successfully.");
                    // Update session
                    UserSession.Fullname = editForm.UpdatedFullName;
                    UserSession.Username = editForm.UpdatedUsername;
                    UserSession.Bio = editForm.UpdatedBio;
                    MyProfileForm_Load();               // refresh UI properly
                }
                else
                {
                    MessageBox.Show("Failed to update profile (username may already exist).");
                }
            }
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            Dashboard dashboard = new Dashboard();
            dashboard.Show();
            this.Hide();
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

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void kryptonButton1_Click(object sender, EventArgs e)
        {
            // Push current form to history
            BL.NavigationHistory.Push(this);

            this.Hide();
            SearchPosts searchPosts = new SearchPosts();
            searchPosts.Show();
        }

        private void kryptonButton4_Click(object sender, EventArgs e)
        {
            // Push current form to history
            BL.NavigationHistory.Push(this);

            TrendingPosts trendingForm = new TrendingPosts();
            trendingForm.Show();
            this.Hide();
        }

        private void kryptonButton2_Click(object sender, EventArgs e)
        {
            // Push current form to history
            BL.NavigationHistory.Push(this);

            Friends friendsForm = new Friends();
            friendsForm.Show();
            this.Hide();
        }

        private void UndoDeletePost()
        {
            var action = BL.HistoryManager.Pop();
            if (action == null || action.ActionType != BL.HistoryActionType.DeletePost)
            {
                MessageBox.Show("Nothing to undo.");
                return;
            }

            BL.Post deletedPost = action.Extra as BL.Post;
            if (deletedPost != null)
            {
                // Re-insert post into DB
                string query = $"INSERT INTO posts (post_id, user_id, content, likes, created_at) " +
                               $"VALUES ({deletedPost.PostId}, {deletedPost.UserId}, '{deletedPost.Content}', {deletedPost.Likes}, '{deletedPost.CreatedAt:yyyy-MM-dd HH:mm:ss}')";
                SqlHelper.executeDML(query);

                // Reload posts
                LoadMyPosts();
            }
        }
        private void kryptonButton6_Click(object sender, EventArgs e)
        {
            UndoDeletePost();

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
