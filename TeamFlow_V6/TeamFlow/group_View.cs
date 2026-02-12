using Guna.UI2.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TeamFlow
{
    public partial class group_View : Form
    {
        public event EventHandler CloseClicked;
        Guna2Button x;
        public group_View(string gname)
        {
            InitializeComponent();
            this.hideGroupView.Click += (s, e) => CloseClicked?.Invoke(this, EventArgs.Empty);
            groupNameLabel.Text = gname;
            groupNameField.Text = DataAccess.getData($"SELECT name FROM groups WHERE id='{DataAccess.gid}'").Rows[0]["name"].ToString();
            groupDescField.Text = DataAccess.getData($"SELECT descri FROM groups WHERE id='{DataAccess.gid}'").Rows[0]["descri"].ToString();
            if (DataAccess.getCount($"SELECT COUNT(*) FROM teamConn WHERE uid='{DataAccess.loggedUID}' AND position>1")>0)
            {
                controlPanel.Show();
                updateTasks.Start();
            }
            else
            {
                controlPanel.Hide();
            }

            if(DataAccess.getCount($"SELECT COUNT(*) FROM teamConn WHERE uid='{DataAccess.loggedUID}' AND position=3") > 0)
            {
                deleteGroupBtn.Show();
                groupSettingsTab.Visible = true;
                makeLeaderBtn.Visible = true;
            }
            else
            {
                groupSettingsTab.Visible = false;
                makeLeaderBtn.Visible = false;
                deleteGroupBtn.Hide();
            }

            DataTable x = DataAccess.getData($"SELECT * FROM posts WHERE gid='{DataAccess.gid}' ORDER BY id DESC");

            foreach (DataRow pInfo in x.Rows)
            {
                int postAuthor = Convert.ToInt32(pInfo["pby"].ToString());

                

                PostCard ca = new PostCard();
                ca.postAuthor = DataAccess.getData($"SELECT name FROM users WHERE id='{postAuthor}'").Rows[0]["name"].ToString();
                ca.postID = Convert.ToInt32(pInfo["id"].ToString());
                ca.postMessage = pInfo["text"].ToString();
                ca.postTitle = pInfo["subj"].ToString();
                int pos = Convert.ToInt32(DataAccess.getData($"SELECT position FROM teamConn WHERE uid='{postAuthor}' AND tid='{DataAccess.gid}'").Rows[0]["position"]);
                    switch (pos)
                    {
                        case 1:
                            ca.authorTitle = "General Member";
                            break;
                        case 2:
                            ca.authorTitle = "Group Leader";
                            break;
                        case 3:
                            ca.authorTitle = "Group Creator";
                            break;
                        default:
                            ca.authorTitle = "Undefined";
                            break;
                    }
                if (postAuthor == DataAccess.loggedUID)
                {
                    ca.execute(true);
                }
                else
                {
                    ca.execute();
                }
                showPostsBox.Controls.Add(ca);
            }


            DataTable q = DataAccess.getData($"select * from teamConn where tid='{DataAccess.gid}' AND position>0");
            foreach (DataRow member in q.Rows)
            {
                DataRow userInfo = DataAccess.getData($"SELECT * FROM users WHERE id='{Convert.ToInt32(member["uid"])}'").Rows[0];
                string role;
                int taskCount = DataAccess.getCount($"SELECT COUNT(*) FROM tasks WHERE assignedTo='{member["uid"].ToString()}' AND tid='{DataAccess.gid}'");
                int pendingTask = DataAccess.getCount($"SELECT COUNT(*) FROM tasks WHERE assignedTo='{member["uid"].ToString()}' AND tid='{DataAccess.gid}' AND status<2");
                switch (Convert.ToInt32(member["position"]))
                {
                    case 1:
                        role = "General Member";
                        break;
                    case 2:
                        role = "Group Leader";
                        break;
                    case 3:
                        role = "Group Creator";
                        break;
                    default:
                        role = "Unidentified";
                        break;
                }
                membersView.Rows.Add(Convert.ToInt32(userInfo["id"]), userInfo["name"].ToString(), userInfo["email"].ToString(), role, userInfo["rating"].ToString(), taskCount, taskTotal);
            }

            DataTable dt = DataAccess.getData($"SELECT * FROM tasks WHERE tid='{DataAccess.gid}'");
            foreach(DataRow task in dt.Rows)
            {
                int assignedTo = Convert.ToInt32(task["assignedTo"]);
                string assignedName = DataAccess.getData($"SELECT name FROM users WHERE id='{assignedTo}'").Rows[0]["name"].ToString();
                string status;
                string lastUpdateBy = DataAccess.getData($"SELECT name FROM users WHERE id='{task["lastUpdateBy"].ToString()}'").Rows[0]["name"].ToString();
                switch (Convert.ToInt32(task["status"]))
                {
                    case 0:
                        status = "Pending";
                        break;
                    case 1:
                        status = "In Progress";
                        break;
                    case 2:
                        status = "Completed";
                        break;
                    default:
                        status = "Unknown";
                        break;
                }
                allTasksView.Rows.Add(Convert.ToInt32(task["id"]), task["taskName"].ToString(), assignedName, status, lastUpdateBy, task["deadline"].ToString().ToString());
            }

        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            guna2ShadowPanel2.Size = new Size(649, 357);
            guna2ShadowPanel2.Location = new Point(8, 393);
            guna2ShadowPanel2.Refresh();
            x = (Guna2Button)sender;
            guna2ShadowPanel2.Controls.Clear();
            newPostCard u = new newPostCard();
            guna2ShadowPanel2.Controls.Add(u);
            u.Dock = DockStyle.Fill;
            u.CloseClicked += HideNewPost;
            guna2ShadowPanel2.BringToFront();
            showPostsBox.SendToBack();

        }
        private void HideNewPost(object sender, EventArgs e)
        {
            guna2ShadowPanel2.Size = new Size(137, 45);
            guna2ShadowPanel2.Location = new Point(523, 706);
            guna2ShadowPanel2.Refresh();
            guna2ShadowPanel2.Controls.Clear();
            guna2ShadowPanel2.Controls.Add(x);
            showPostsBox.BringToFront();
            guna2ShadowPanel2.SendToBack();
        }

        private void hideGroupView_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void assign_Click(object sender, EventArgs e)
        {
            assignTask x = new assignTask(Convert.ToInt32(membersView.SelectedRows[0].Cells["idHeader"].Value), membersView.SelectedRows[0].Cells["nameHeader"].Value.ToString());
            x.ShowDialog();
        }

        private void showPendingMembers_CheckStateChanged(object sender, EventArgs e)
        {
            membersView.Rows.Clear();
            DataTable q = DataAccess.getData($"select * from teamConn where tid='{DataAccess.gid}' AND position>0");
            if (showPendingMembers.Checked == true)
            {
                q = DataAccess.getData($"select * from teamConn where tid='{DataAccess.gid}' AND position>-1");
            }
            foreach (DataRow member in q.Rows)
            {
                DataRow userInfo = DataAccess.getData($"SELECT * FROM users WHERE id='{Convert.ToInt32(member["uid"])}'").Rows[0];
                string role;
                switch (Convert.ToInt32(member["position"]))
                {
                    case 0:
                        role = "Pending";
                        break;
                    case 1:
                        role = "General Member";
                        break;
                    case 2:
                        role = "Group Leader";
                        break;
                    case 3:
                        role = "Group Creator";
                        break;
                    default:
                        role = "Unidentified";
                        break;
                }
                membersView.Rows.Add(Convert.ToInt32(userInfo["id"]), userInfo["name"].ToString(), userInfo["email"].ToString(), role, userInfo["rating"].ToString(), 0, 0);
            }
        }
        private void loadUsers()
        {
            DataTable q = DataAccess.getData($"select * from teamConn where tid='{DataAccess.gid}' AND position>0");
            foreach (DataRow member in q.Rows)
            {
                DataRow userInfo = DataAccess.getData($"SELECT * FROM users WHERE id='{Convert.ToInt32(member["uid"])}'").Rows[0];
                string role;
                switch (Convert.ToInt32(member["position"]))
                {
                    case 1:
                        role = "General Member";
                        break;
                    case 2:
                        role = "Group Leader";
                        break;
                    case 3:
                        role = "Group Creator";
                        break;
                    default:
                        role = "Unidentified";
                        break;
                }
                membersView.Rows.Add(Convert.ToInt32(userInfo["id"]), userInfo["name"].ToString(), userInfo["email"].ToString(), role, userInfo["rating"].ToString(), 0, 0);
            }
        }
        private void guna2Button2_Click(object sender, EventArgs e)
        {
            if (membersView.SelectedRows.Count < 0) return;
            DataAccess.executeQuery($"INSERT INTO notifications (nto,message,timestamp) VALUES ('{Convert.ToInt32(membersView.SelectedRows[0].Cells["idHeader"].Value)}','{DataAccess.name} has accepted your join request','{DateTime.Now.ToString("dd/MM/yyyy")}')");
            DataAccess.executeQuery($"UPDATE teamConn SET position='1' WHERE uid='{Convert.ToInt32(membersView.SelectedRows[0].Cells["idHeader"].Value)}' AND tid='{DataAccess.gid}'");
            membersView.Rows.Clear();
            loadUsers();
            membersView.Refresh();
        }

        private void removeUser(object sender, EventArgs e)
        {
            DialogResult x = MessageBox.Show($"You want remove {membersView.SelectedRows[0].Cells["nameHeader"].Value.ToString()} from your group?", "Are you sure?", MessageBoxButtons.YesNo);
            if (x == DialogResult.Yes)
            {
                DataAccess.executeQuery($"DELETE FROM teamConn WHERE uid='{Convert.ToInt32(membersView.SelectedRows[0].Cells["idHeader"].Value)}' AND tid='{DataAccess.gid}'");
                DataAccess.executeQuery($"DELETE FROM tasks WHERE assignedTo='{Convert.ToInt32(membersView.SelectedRows[0].Cells["idHeader"].Value)}' AND tid='{DataAccess.gid}'");
                DataTable posts = DataAccess.getData($"SELECT * FROM posts WHERE gid='{DataAccess.gid}'");
                if (posts.Rows.Count > 0)
                {
                    foreach (DataRow post in posts.Rows)
                    {
                        DataAccess.executeQuery($"DELETE FROM comments WHERE pid='{post["id"].ToString()}' AND cby='{Convert.ToInt32(membersView.SelectedRows[0].Cells["idHeader"].Value)}'");
                    }
                }
                membersView.Rows.Clear();
                loadUsers();
                membersView.Refresh();
            }
        }

        private void deleteGroupBtn_Click(object sender, EventArgs e)
        {
            DialogResult x = MessageBox.Show($"Are you sure you want to delete whole {groupNameLabel.Text}?", "Are you sure?", MessageBoxButtons.YesNo);
            if (x == DialogResult.Yes)
            {
                DataAccess.executeQuery($"DELETE FROM teamConn WHERE tid='{DataAccess.gid}'");
                DataAccess.executeQuery($"DELETE FROM tasks WHERE tid='{DataAccess.gid}'");

                DataTable posts = DataAccess.getData($"SELECT * FROM posts WHERE gid='{DataAccess.gid}'");
                if (posts.Rows.Count > 0)
                {
                    foreach (DataRow post in posts.Rows)
                    {
                        DataAccess.executeQuery($"DELETE FROM comments WHERE pid='{post["id"].ToString()}'");
                        DataAccess.executeQuery($"DELETE FROM posts WHERE id='{post["id"].ToString()}'");
                    }
                }
                DataAccess.executeQuery($"DELETE FROM groups WHERE id='{DataAccess.gid}'");
                this.Close();
            }
        }
        private bool isPostExists(int postID)
        {
            foreach (Control a in showPostsBox.Controls)
            {
                if(a is PostCard postcard)
                {
                    if (postcard.postID == postID)
                    {
                        return true;
                    }
                }
            }
            return false;
        } 
        private void timer1_Tick(object sender, EventArgs e)
        {
            foreach (Control x in showPostsBox.Controls)
            {
                if(x is PostCard postcard)
                {
                    if (DataAccess.getCount($"SELECT COUNT(*) FROM posts WHERE id='{postcard.postID}'") == 0) {
                        showPostsBox.Controls.Remove(x);
                        return;
                    }
                    DataRow originalPost = DataAccess.getData($"SELECT * FROM posts WHERE id='{postcard.postID}'").Rows[0];
                    if (postcard.postTitle != originalPost["subj"].ToString())
                    {
                        postcard.postTitle = originalPost["subj"].ToString();
                    }
                    if(postcard.postMessage != originalPost["text"].ToString())
                    {
                        postcard.postMessage = originalPost["text"].ToString();
                    }
                }
            }

            DataTable allPosts = DataAccess.getData($"SELECT * FROM posts WHERE gid='{DataAccess.gid}'");
            foreach (DataRow post in allPosts.Rows)
            {
                if (!isPostExists(Convert.ToInt32(post["id"])))
                {
                    int postAuthor = Convert.ToInt32(post["pby"].ToString());

                    PostCard ca = new PostCard();
                    ca.postAuthor = DataAccess.getData($"SELECT name FROM users WHERE id='{postAuthor}'").Rows[0]["name"].ToString();
                    ca.postID = Convert.ToInt32(post["id"].ToString());
                    ca.postMessage = post["text"].ToString();
                    ca.postTitle = post["subj"].ToString();
                    int pos = Convert.ToInt32(DataAccess.getData($"SELECT position FROM teamConn WHERE uid='{postAuthor}' AND tid='{DataAccess.gid}'").Rows[0]["position"]);
                    switch (pos)
                    {
                        case 1:
                            ca.authorTitle = "General Member";
                            break;
                        case 2:
                            ca.authorTitle = "Group Leader";
                            break;
                        case 3:
                            ca.authorTitle = "Group Creator";
                            break;
                        default:
                            ca.authorTitle = "Undefined";
                            break;
                    }
                    if (postAuthor == DataAccess.loggedUID)
                    {
                        ca.execute(true);
                    }
                    else
                    {
                        ca.execute();
                    }
                    showPostsBox.Controls.Add(ca);
                }
            }
        }

        private void updateGroupInfo(object sender, EventArgs e)
        {
            DataAccess.executeQuery($"UPDATE groups SET name='{groupNameField.Text}', descri='{groupDescField.Text}' WHERE id='{DataAccess.gid}'");
            MessageBox.Show("Group information updated successfully!");
        }

        private void denyUserBtn_Click(object sender, EventArgs e)
        {
            if (membersView.SelectedRows.Count < 0) return;
            if (membersView.SelectedRows[0].Cells["positionHeader"].Value.ToString() != "Pending") return;
            DataAccess.executeQuery($"INSERT INTO notifications (nto,message,timestamp) VALUES ('{Convert.ToInt32(membersView.SelectedRows[0].Cells["idHeader"].Value)}','{DataAccess.name} has declined your join request','{DateTime.Now.ToString("dd/MM/yyyy")}')");
            DataAccess.executeQuery($"DELETE FROM teamConn WHERE uid='{Convert.ToInt32(membersView.SelectedRows[0].Cells["idHeader"].Value)}' AND tid='{DataAccess.gid}'");
            membersView.Rows.Clear();
            loadUsers();
            membersView.Refresh();
        }

        private void makeLeaderBtn_Click(object sender, EventArgs e)
        {
            if (membersView.SelectedRows.Count < 0) return;
            DataAccess.executeQuery($"INSERT INTO notifications (nto,message,timestamp) VALUES ('{Convert.ToInt32(membersView.SelectedRows[0].Cells["idHeader"].Value)}','{DataAccess.name} has made you leader','{DateTime.Now.ToString("dd/MM/yyyy")}')");
            DataAccess.executeQuery($"UPDATE teamConn SET position='2' WHERE uid='{Convert.ToInt32(membersView.SelectedRows[0].Cells["idHeader"].Value)}' AND tid='{DataAccess.gid}'");
            membersView.Rows.Clear();
            loadUsers();
            membersView.Refresh();
        }
        private void loadTasks()
        {
            DataTable dt = DataAccess.getData($"SELECT * FROM tasks WHERE tid='{DataAccess.gid}'");
            allTasksView.Rows.Clear();
            foreach (DataRow task in dt.Rows)
            {
                int assignedTo = Convert.ToInt32(task["assignedTo"]);
                string assignedName = DataAccess.getData($"SELECT name FROM users WHERE id='{assignedTo}'").Rows[0]["name"].ToString();
                string status;
                string lastUpdateBy = DataAccess.getData($"SELECT name FROM users WHERE id='{task["lastUpdateBy"].ToString()}'").Rows[0]["name"].ToString();
                switch (Convert.ToInt32(task["status"]))
                {
                    case 0:
                        status = "Pending";
                        break;
                    case 1:
                        status = "In Progress";
                        break;
                    case 2:
                        status = "Completed";
                        break;
                    default:
                        status = "Unknown";
                        break;
                }
                allTasksView.Rows.Add(Convert.ToInt32(task["id"]), task["taskName"].ToString(), assignedName, status, lastUpdateBy, task["deadline"].ToString().ToString());
            }
        }
        private void updateTasks_Tick(object sender, EventArgs e)
        {
            loadTasks();
        }

        private void membersView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void showDetailedTask(object sender, EventArgs e)
        {
            taskDetails td = new taskDetails(Convert.ToInt32(allTasksView.SelectedRows[0].Cells["taskIDHead"].Value),true);
            td.ShowDialog();
        }

        private void allTasksView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
