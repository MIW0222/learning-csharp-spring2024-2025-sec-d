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
    public partial class newGroup : Form
    {
        public newGroup()
        {
            InitializeComponent();
        }

        private void checkCount(object sender, EventArgs e)
        {
            int l = descTextBox.Text.Length;
            if(l >= 340)
            {
                availabelChar.Text = "0 characters remaining";
                return;
            }
            else
            {
                availabelChar.Text = $"{340-l} characters remaining";
            }
        }

        private void registerButton_Click(object sender, EventArgs e)
        {
            DataAccess.executeQuery($"INSERT INTO groups (name,descri) VALUES ('{gNameTextBox.Text}','{descTextBox.Text}')");
            DataAccess.executeQuery($"INSERT INTO teamConn (uid,tid,position) VALUES ({DataAccess.loggedUID},(SELECT id FROM groups WHERE name='{gNameTextBox.Text}'),3)");
            MessageBox.Show("Group created successfully!");
            this.Close();
        }
    }
}
