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
    public partial class editPostView : Form
    {
        private int postID;
        public editPostView(int pid, string title, string body)
        {
            InitializeComponent();
            messageTitleField.Text = title;
            messageContentField.Text = body;
            postID = pid;
        }

        private void editPostView_Load(object sender, EventArgs e)
        {

        }

        private void checkCount(object sender, EventArgs e)
        {
            int l = availabelChar.Text.Length;
            if (l >= 650)
            {
                availabelChar.Text = "0 characters remaining";
                return;
            }
            else
            {
                availabelChar.Text = $"{650 - l} characters remaining";
            }
        }

        private void editDone_Click(object sender, EventArgs e)
        {
            DataAccess.executeQuery($"UPDATE posts SET subj='{messageTitleField.Text}', text='{messageContentField.Text}'");
            this.Close();
        }
    }
}
