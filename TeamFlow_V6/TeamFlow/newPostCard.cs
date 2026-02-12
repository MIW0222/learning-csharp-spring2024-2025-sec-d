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
    public partial class newPostCard : UserControl
    {
        public event EventHandler CloseClicked;
        public newPostCard()
        {
            InitializeComponent();
            this.hideBox.Click += (s, e) => CloseClicked?.Invoke(this, EventArgs.Empty);
            int pos = Convert.ToInt32(DataAccess.getData($"SELECT position FROM teamConn WHERE uid='{DataAccess.loggedUID}' AND tid='{DataAccess.gid}'").Rows[0]["position"]);
            switch (pos)
            {
                case 1:
                    groupPositionLbl.Text = "General Member";
                    break;
                case 2:
                    groupPositionLbl.Text = "Group Leader";
                    break;
                case 3:
                    groupPositionLbl.Text = "Group Creator";
                    break;
                default:
                    groupPositionLbl.Text = "Undefined";
                    break;
            }
            postNewName.Text = DataAccess.name;
        }

        private void newPostCard_Load(object sender, EventArgs e)
        {

        }

        private void guna2ControlBox1_Click(object sender, EventArgs e)
        {
            return;
        }

        private void hideBox_Click(object sender, EventArgs e)
        {

        }

        private void newPost(object sender, EventArgs e)
        {
            try
            {
                DataAccess.executeQuery($"INSERT INTO posts (pby,gid,subj,text,timestamp) VALUES ('{DataAccess.loggedUID}','{DataAccess.gid}','{postSubjectField.Text}','{postMessageField.Text}','{DateTime.Now.ToString("dd/MM/yyyy hh:mm tt")}')");
                MessageBox.Show("New post has been created successfully!");
                hideBox.PerformClick();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unexpected error occured while creating a new post.");
            }
        }
    }
}
