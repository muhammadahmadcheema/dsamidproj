using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ComponentFactory.Krypton.Toolkit;
using socialfeed.BL;
using socialfeed.DL;

namespace socialfeed.Forms
{
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
            LoadFeed();
            // Set right panel background color to match left panel
            panel1.BackColor = Color.FromArgb(50, 50, 50);
            SetupLeftPanelUserInfo();
        }

        private void kryptonButton1_Click(object sender, EventArgs e)
        {

        }

        private void ViewComments_Click(object sender, EventArgs e)
        {
            //Button btn = sender as Button;
            //int postId = Convert.ToInt32(btn.Tag);

            //List<BL.Comment> comments = BL.Comment.GetCommentsByPost(postId);

            //string commentList = "";
            //foreach (var c in comments)
            //{
            //    commentList += $"{c.Fullname} ({c.CreatedAt:g}): {c.CommentText}\n";
            //}

            //MessageBox.Show(commentList == "" ? "No comments yet." : commentList, "Comments");

            Button btn = sender as Button;
            int postId = Convert.ToInt32(btn.Tag);

            // Push view comments action onto history stack
            BL.HistoryManager.Push(new BL.HistoryAction
            {
                ActionType = BL.HistoryActionType.ViewComments,
                PostId = postId
            });

            // Show comments
            List<BL.Comment> comments = BL.Comment.GetCommentsByPost(postId);

            string commentList = "";
            foreach (var c in comments)
            {
                commentList += $"{c.Fullname} ({c.CreatedAt:g}): {c.CommentText}\n";
            }

            MessageBox.Show(string.IsNullOrEmpty(commentList) ?
                "No comments yet." : commentList,
                "Comments");

        }

        private void LoadFeed(bool latestFirst = true)
        {
            flowLayoutPanel1.Controls.Clear();

            List<BL.Post> dbPosts = BL.Post.GetPosts();
            List<BL.Post> queuePosts = PostQueue.GetAllPostsInQueue();

            List<BL.Post> allPosts = queuePosts.Concat(dbPosts).ToList();

            allPosts = latestFirst
                ? allPosts.OrderByDescending(p => p.CreatedAt).ToList()
                : allPosts.OrderBy(p => p.CreatedAt).ToList();

            // Render posts
            foreach (var post in allPosts)
            {
                Panel postPanel = new Panel();
                postPanel.Width = flowLayoutPanel1.Width - 25;
                postPanel.Height = 140;
                postPanel.BorderStyle = BorderStyle.FixedSingle;
                postPanel.Margin = new Padding(5);

                // Fullname / username label
                Label lblUser = new Label();
                lblUser.Text = post.UserId == UserSession.UserID ? UserSession.Fullname : post.Fullname;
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

                // Like button
                Button btnLike = new Button();
                btnLike.Text = "Like";
                btnLike.Tag = post.PostId;
                btnLike.Location = new Point(80, 90);
                btnLike.Click += LikePost_Click;

                // Add controls to panel
                postPanel.Controls.Add(lblUser);
                postPanel.Controls.Add(lblTime);
                postPanel.Controls.Add(lblContent);
                postPanel.Controls.Add(lblLikes);
                postPanel.Controls.Add(btnLike);

                // Add panel to feed
                flowLayoutPanel1.Controls.Add(postPanel);

                // View Comments button
                Button btnViewComments = new Button();
                btnViewComments.Text = "View Comments";
                btnViewComments.Tag = post.PostId;
                btnViewComments.Location = new Point(160, 90);
                btnViewComments.Click += ViewComments_Click;
                postPanel.Controls.Add(btnViewComments);

                // Add Comment TextBox
                int buttonWidth = 50; // width of Add button
                TextBox txtComment = new TextBox();
                txtComment.Width = postPanel.Width - 20 - buttonWidth - 5; // leave space for button + 5px gap
                txtComment.Location = new Point(10, 115);
                // txtComment.PlaceholderText = "Write a comment..."; // Optional: works only in .NET 6+
                postPanel.Controls.Add(txtComment);

                // Add Comment button
                Button btnAddComment = new Button();
                btnAddComment.Text = "Add";
                btnAddComment.Tag = post.PostId;
                btnAddComment.Width = buttonWidth;
                btnAddComment.Height = txtComment.Height; // same height as TextBox
                btnAddComment.Location = new Point(txtComment.Right + 5, txtComment.Top); // position to the right of TextBox
                btnAddComment.Click += (s, e) =>
                {
                    string commentText = txtComment.Text.Trim();
                    if (!string.IsNullOrEmpty(commentText))
                    {
                        BL.Comment.AddComment(post.PostId, commentText);
                        txtComment.Text = ""; // clear after adding
                        LoadFeed(); // reload posts to show the new comment
                    }
                };
                postPanel.Controls.Add(btnAddComment);

            }

            //flowLayoutPanel1.Controls.Clear();

            //DataTable dt = DL.Post.GetAllPosts();

            //foreach (DataRow row in dt.Rows)
            //{
            //    Panel p = new Panel();
            //    p.Width = flowLayoutPanel1.Width - 25;
            //    p.Height = 140;
            //    p.BorderStyle = BorderStyle.FixedSingle;

            //    Label lblName = new Label();
            //    lblName.Text = row["fullname"].ToString();
            //    lblName.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            //    lblName.Location = new Point(10, 10);
            //    lblName.AutoSize = true;

            //    Label lblContent = new Label();
            //    lblContent.Text = row["content"].ToString();
            //    lblContent.Font = new Font("Segoe UI", 10);
            //    lblContent.Location = new Point(10, 40);
            //    lblContent.Width = p.Width - 20;
            //    lblContent.Height = 50;

            //    Label lblLikes = new Label();
            //    lblLikes.Text = "Likes: " + row["likes"].ToString();
            //    lblLikes.Location = new Point(10, 100);
            //    lblLikes.AutoSize = true;

            //    Button btnLike = new Button();
            //    btnLike.Text = "Like";
            //    btnLike.Location = new Point(100, 95);
            //    btnLike.Tag = row["post_id"];
            //    btnLike.Click += LikePost_Click;

            //    p.Controls.Add(lblName);
            //    p.Controls.Add(lblContent);
            //    p.Controls.Add(lblLikes);
            //    p.Controls.Add(btnLike);

            //    flowLayoutPanel1.Controls.Add(p);
        }



        //infinite likes issue needs to be resolved
        private void LikePost_Click(object sender, EventArgs e)
        {
            //Button btn = sender as Button;
            //int postId = Convert.ToInt32(btn.Tag);

            //BL.Post.ToggleLike(postId);
            //LoadFeed();     // reload with updated like counts

            Button btn = sender as Button;
            int postId = Convert.ToInt32(btn.Tag);

            // 1. Get previous like state BEFORE toggling
            int previousState = DL.Post.HasUserLiked(UserSession.UserID, postId) ? 1 : 0;

            // 2. Push undo action
            BL.HistoryManager.Push(new BL.HistoryAction
            {
                ActionType = BL.HistoryActionType.LikeToggle,
                PostId = postId,
                Extra = previousState
            });

            // 3. Toggle like normally
            BL.Post.ToggleLike(postId);

            LoadFeed();
        }


        private void kryptonButton6_Click(object sender, EventArgs e)
        {
            string content = textBox1.Text.Trim();

            if (BL.Post.CreatePost(content))
            {
                MessageBox.Show("Post created!");
                textBox1.Clear();
                LoadFeed();
            }
            else
            {
                MessageBox.Show("Please write something first.");
            }
        }

        private void kryptonButton3_Click(object sender, EventArgs e)
        {
            // Push current form to history
            BL.NavigationHistory.Push(this);

            this.Hide();
            MyProfile profile = new MyProfile();
            profile.Show();
        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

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

        private void kryptonButton4_Click(object sender, EventArgs e)
        {
            // Push current form to history
            BL.NavigationHistory.Push(this);

            TrendingPosts trendingForm = new TrendingPosts();
            trendingForm.Show();
            this.Hide();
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

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Dashboard_Load(object sender, EventArgs e)
        {

        }

        private void kryptonButton1_Click_1(object sender, EventArgs e)
        {
            // Push current form to history
            BL.NavigationHistory.Push(this);

            this.Hide();
            SearchPosts searchPosts = new SearchPosts();
            searchPosts.Show();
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
            LoadFeed(true);
        }

        private void kryptonButton8_Click(object sender, EventArgs e)
        {
            LoadFeed(false);
        }

        private void kryptonButton9_Click(object sender, EventArgs e)
        {
            var action = BL.HistoryManager.Pop();

            if (action == null)
            {
                MessageBox.Show("No Previous Likes to undo.");
                return;
            }

            // Only handle LikeToggle actions
            if (action.ActionType == BL.HistoryActionType.LikeToggle)
            {
                UndoLike(action);
            }
            else
            {
                MessageBox.Show("The last action is not a like, cannot undo.");
            }
        }

        private void UndoLike(BL.HistoryAction action)
        {
            int postId = action.PostId;
            int previousState = (int)action.Extra;

            bool shouldLike = previousState == 1;

            SetLikeState(postId, shouldLike);

            LoadFeed();
        }

        public static void SetLikeState(int postId, bool shouldBeLiked)
        {
            bool currentlyLiked = DL.Post.HasUserLiked(UserSession.UserID, postId);

            // If current state is same as desired state → do nothing
            if (currentlyLiked == shouldBeLiked)
                return;

            // Otherwise toggle it once
            BL.Post.ToggleLike(postId);
        }

        private void UndoViewComments()
        {
            // Look for the last ViewComments action in the stack
            var action = BL.HistoryManager.Stack.Reverse()  // reverse to check from top
                .FirstOrDefault(a => a.ActionType == BL.HistoryActionType.ViewComments);

            if (action == null)
            {
                MessageBox.Show("No previously viewed comments to undo.");
                return;
            }

            // Get comments for that post
            List<BL.Comment> comments = BL.Comment.GetCommentsByPost(action.PostId);

            string commentList = "";
            foreach (var c in comments)
            {
                commentList += $"{c.Fullname} ({c.CreatedAt:g}): {c.CommentText}\n";
            }

            // Show the popup
            MessageBox.Show(string.IsNullOrEmpty(commentList) ?
                "No comments yet." : commentList,
                "Comments");

            // Optionally: remove this action from stack after undo
            var tempStack = new Stack<BL.HistoryAction>();
            while (BL.HistoryManager.Stack.Count > 0)
            {
                var top = BL.HistoryManager.Stack.Pop();
                if (top != action) tempStack.Push(top); // keep all except the undone action
                else break;
            }
            while (tempStack.Count > 0) BL.HistoryManager.Stack.Push(tempStack.Pop());
        }

        private void kryptonButton10_Click(object sender, EventArgs e)
        {
            UndoViewComments();

        }
    }
}
