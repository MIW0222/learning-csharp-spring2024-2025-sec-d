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
    public partial class editComment : Form
    {
        private int commentUD;
        public editComment(int cid)
        {
            InitializeComponent();
            commentUD = cid; 
            DataRow dr = DataAccess.getData($"SELECT * FROM comments WHERE id={cid}").Rows[0];
            updateCommentBox.Text = dr["text"].ToString();
        }

        private void updateComment(object sender, EventArgs e)
        {
            DataAccess.executeQuery($"UPDATE comments SET text='{updateCommentBox.Text}' WHERE id={commentUD}");
            this.Close();
        }
    }
}
