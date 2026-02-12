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
    public partial class login : Form
    {
        public login()
        {
            InitializeComponent();
            
        }

        private void guna2GradientButton2_Click(object sender, EventArgs e)
        {
            Form register = new register();
            //this.Hide();
            register.ShowDialog();
        }

        private void loginUser(object sender, EventArgs e)
        {
            if (usernameField.Text.Length==0 || passwordField.Text.Length==0)
            {
                MessageBox.Show("Please fill in all fields!");
                return;
            }

            int isUserExist = DataAccess.getCount($"SELECT COUNT(*) FROM users WHERE username='{usernameField.Text}' AND password='{passwordField.Text}'");
            if (isUserExist == 0)
            {
                MessageBox.Show("Invalid username or password!");
                return;
            }
            try
            {
                DataTable dt = DataAccess.getData($"SELECT * FROM users WHERE username='{usernameField.Text}' AND password='{passwordField.Text}'");
                if (dt.Rows.Count > 0)
                {
                    DataRow userRow = dt.Rows[0];
                    int userID = Convert.ToInt32(userRow["id"]);
                    string name = userRow["name"].ToString();
                    string username = userRow["username"].ToString();
                    int isSupervisor = Convert.ToInt32(userRow["isSupervisor"]);
                    double rating = Convert.ToDouble(userRow["rating"]);
                    string email = userRow["email"].ToString();
                    DataAccess.loggedUID = userID;
                    DataAccess.name = name;
                    DataAccess.username = username;
                    DataAccess.isSupervisor = isSupervisor;
                    DataAccess.rating = rating;
                    DataAccess.ttp = 0;
                    DataAccess.tjg = DataAccess.getCount($"SELECT COUNT(*) FROM teamConn WHERE uid={userID} AND position>0");
                    DataAccess.email = email;
                    dashboard dashboard = new dashboard(userID,name, username, isSupervisor, rating,DataAccess.tjg,0);
                    this.Hide();
                    dashboard.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                //MessageBox.Show(ex.Message);
                MessageBox.Show("Unexpected error occurred while logging in.");
            }
        }

        private void login_Load(object sender, EventArgs e)
        {

        }
    }
}
