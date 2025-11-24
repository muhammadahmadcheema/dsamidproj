using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using socialfeed.BL;
using socialfeed.DL;

namespace socialfeed.Forms
{
    public partial class Friends : Form
    {
        private BL.Friends myFriends;

        public Friends()
        {
            InitializeComponent();
            // Initialize after components and session are ready
            myFriends = new BL.Friends(UserSession.UserID);

            // Set right panel background color to match left panel
            panel1.BackColor = Color.FromArgb(50, 50, 50);
            SetupLeftPanelUserInfo();

            // Optional: load initial unadded friends
            LoadFriendsPanel(GetInitialUnaddedFriends(), true);
        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void LoadFriendsPanel(List<int> friendIds, bool showAddButton)
        {
            flowLayoutPanel1.Controls.Clear();

            foreach (var id in friendIds)
            {
                Panel friendPanel = new Panel();
                friendPanel.Width = flowLayoutPanel1.Width - 25;
                friendPanel.Height = 60;
                friendPanel.BorderStyle = BorderStyle.FixedSingle;
                friendPanel.Margin = new Padding(5);

                // Fetch user details from your Users table (DL method)
                var user = BL.User.GetUserById(id); // implement in DL: returns object with Username, Fullname, etc.

                Label lblUsername = new Label();
                lblUsername.Text = "@" + user.Username;
                lblUsername.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                lblUsername.Location = new Point(10, 15);
                lblUsername.AutoSize = true;
                friendPanel.Controls.Add(lblUsername);

                Button actionButton = new Button();
                actionButton.Width = 60;
                actionButton.Height = 30;
                actionButton.Location = new Point(friendPanel.Width - 70, 15);
                actionButton.Tag = id;

                if (showAddButton)
                {
                    actionButton.Text = "Add";
                    actionButton.Click += (s, e) =>
                    {
                        int friendId = (int)((Button)s).Tag;
                        if (myFriends.AddFriend(friendId))
                        {
                            MessageBox.Show("Friend added!");
                            LoadFriendsPanel(GetInitialUnaddedFriends(), true); // reload unadded friends
                        }
                    };
                }
                else
                {
                    actionButton.Text = "Remove";
                    actionButton.Click += (s, e) =>
                    {
                        int friendId = (int)((Button)s).Tag;
                        if (myFriends.RemoveFriend(friendId))
                        {
                            MessageBox.Show("Friend removed!");
                            LoadFriendsPanel(myFriends.FriendsList.ToList(), false); // reload added friends
                        }
                    };
                }

                friendPanel.Controls.Add(actionButton);
                flowLayoutPanel1.Controls.Add(friendPanel);
            }
        }

        private List<int> GetInitialUnaddedFriends()
        {
            // Fetch all users except current user
            DataTable dt = DL.User.GetAllUsers(); // Returns DataTable
            List<int> allUsers = new List<int>();

            foreach (DataRow row in dt.Rows)
            {
                int uid = Convert.ToInt32(row["user_id"]);
                if (uid != UserSession.UserID)
                    allUsers.Add(uid);
            }

            // Remove already added friends
            var unadded = allUsers.Except(myFriends.FriendsList).ToList();
            return unadded;
        }

        private void kryptonButton3_Click(object sender, EventArgs e)
        {
            LoadFriendsPanel(myFriends.FriendsList.ToList(), false); // show remove button

        }

        private void kryptonButton4_Click(object sender, EventArgs e)
        {
            myFriends.SortFriends(true); // latest first
            LoadFriendsPanel(myFriends.FriendsList.ToList(), false);
        }

        private void kryptonButton2_Click(object sender, EventArgs e)
        {
            myFriends.SortFriends(false); // oldest first
            LoadFriendsPanel(myFriends.FriendsList.ToList(), false);
        }

        private void kryptonButton1_Click(object sender, EventArgs e)
        {
            LoadFriendsPanel(GetInitialUnaddedFriends(), true); // show add button

        }

        private void kryptonButton6_Click(object sender, EventArgs e)
        {
            string keyword = textBox1.Text.Trim().ToLower();
            var results = myFriends.FriendsList
                                   .Where(id => BL.User.GetUserById(id).Username.ToLower().Contains(keyword))
                                   .ToList();
            LoadFriendsPanel(results, false); // show remove button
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

        private void kryptonButton7_Click(object sender, EventArgs e)
        {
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

