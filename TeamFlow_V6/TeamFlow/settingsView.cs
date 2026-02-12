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
    public partial class settingsView: Form
    {
        public settingsView()
        {
            InitializeComponent();
        }

        private void settingsView_Load(object sender, EventArgs e)
        {
            fullnameTextBox.Text = DataAccess.name;
            usernameTextBox.Text = DataAccess.username;
            passTextBox.Text = "";
            emailTextBox.Text = DataAccess.email;
        }

        private void registerButton_Click(object sender, EventArgs e)
        {
            DataAccess.name = fullnameTextBox.Text;
            DataAccess.username = usernameTextBox.Text;
            DataAccess.email = emailTextBox.Text;
            if (passTextBox.Text.Length == 0)
            {
                DataAccess.executeQuery($"UPDATE users SET name='{fullnameTextBox.Text}', username='{usernameTextBox.Text}', email='{emailTextBox.Text}' WHERE id='{DataAccess.loggedUID}'");
            }
            else
            {
                DataAccess.executeQuery($"UPDATE users SET name='{fullnameTextBox.Text}', username='{usernameTextBox.Text}', email='{emailTextBox.Text}', password='{passTextBox.Text}' WHERE id='{DataAccess.loggedUID}'");
            }
            MessageBox.Show("User changes saved.");
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            dashboard ds = new dashboard();
            ds.Show();
            this.Close();

        }

        private void deleteProfile_Click(object sender, EventArgs e)
        {
            DialogResult ds = MessageBox.Show("Are you sure you want to delete your account?","Confirmation",MessageBoxButtons.YesNo);
            if(ds == DialogResult.Yes)
            {
                DataAccess.executeQuery($"DELETE FROM comments WHERE cby='{DataAccess.loggedUID}'");
                DataTable da = DataAccess.getData($"SELECT tid FROM teamConn WHERE uid='{DataAccess.loggedUID}' AND position=3");
                if (da.Rows.Count > 0)
                {
                    foreach (DataRow dr in da.Rows)
                    {
                        DataAccess.executeQuery($"DELETE FROM groups WHERE id='{dr["tid"]}'");
                    }
                }
                DataAccess.executeQuery($"DELETE FROM teamConn WHERE uid='{DataAccess.loggedUID}'");
                DataTable dt = DataAccess.getData($"SELECT * FROM posts WHERE pby='{DataAccess.loggedUID}'");
                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        DataAccess.executeQuery($"DELETE FROM comments WHERE pid='{Convert.ToInt32(dr["id"])}'");
                        DataAccess.executeQuery($"DELETE FROM posts WHERE id='{Convert.ToInt32(dr["id"])}'");
                    }
                }
                DataAccess.executeQuery($"DELETE FROM users WHERE id='{DataAccess.loggedUID}'");
                login nLogin = new login();
                nLogin.Show();
                MessageBox.Show("Account deleted successfully!");
                this.Close();
            }
        }
    }
}
