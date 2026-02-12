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
    public partial class register : Form
    {
        public register()
        {
            InitializeComponent();
        }

        private void guna2ControlBox1_Click(object sender, EventArgs e)
        {
            Form loginForm = new login();
            this.Hide();
            loginForm.Show();
        }

        private void registerUser(object sender, EventArgs e)
        {
            if(passTextBox.Text != cpassTextBox.Text)
            {
                MessageBox.Show("Passwords do not match!");
                return;
            }
            if(passTextBox.Text.Length < 6)
            {
                MessageBox.Show("Password must be at least 6 characters long!");
                return;
            }
            if(string.IsNullOrEmpty(fullnameTextBox.Text) || string.IsNullOrEmpty(emailTextBox.Text) || string.IsNullOrEmpty(passTextBox.Text))
            {
                MessageBox.Show("Please fill in all fields!");
                return;
            }
            int isUserExist = DataAccess.getCount($"SELECT COUNT(*) FROM users WHERE username='{usernameTextBox.Text}'");
            if (isUserExist>0)
            {
                MessageBox.Show("Username already exists!");
                return;
            }
            try
            {
                DataAccess.executeQuery($"INSERT INTO users (name,email,password,isSupervisor,rating,username) VALUES ('{fullnameTextBox.Text}','{emailTextBox.Text}','{passTextBox.Text}',0,5,'{usernameTextBox.Text}')");
                MessageBox.Show("Registration Successful!");
                this.Close();
                
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unexpected error occured while registering.");
            }
        }

        private void register_Load(object sender, EventArgs e)
        {

        }
    }
}
