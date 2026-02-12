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
    public partial class superadmin : Form
    {
        public superadmin()
        {
            InitializeComponent();
        }

        private void fetchFromDB(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            switch (showTableSelection.SelectedIndex)
            {
                case 0:
                    dt = DataAccess.getData("SELECT * FROM users");
                    break;
                case 1:
                    dt = DataAccess.getData("SELECT * FROM groups");
                    break;
                case 2:
                    dt = DataAccess.getData("SELECT * FROM posts");
                    break;
            }
            dataView.DataSource = dt;


        }
    }
}
