using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TeamFlow
{
    public class DataAccess
    {
        public static int loggedUID;
        public static string name;
        public static string username;
        public static int isSupervisor = 0;
        public static double rating = 0.0;
        public static int ttp = 0;
        public static int tjg = 0;
        public static int gid;
        public static string email;

        static string _connectionString = "Data Source=DESKTOP-HRU59TM;Initial Catalog=TeamFlow;Integrated Security=True;Encrypt=False";

        public static int getCount(string query)
        {
            int n = 0;
            try
            {
                SqlConnection con = new SqlConnection();
                con.ConnectionString = _connectionString;
                con.Open();

                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandText = query;
                var result = cmd.ExecuteScalar();
                n = (result != null) ? Convert.ToInt32(result) : 0;
                con.Close();
                return n;
            }
            catch (Exception)
            {
                return 0;
            }
        }
        public static bool executeQuery(string query)
        {
            try
            {
                SqlConnection con = new SqlConnection();
                con.ConnectionString = _connectionString;
                con.Open();

                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandText = query;
                cmd.ExecuteNonQuery();
                con.Close();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            return false;
        }
        public static DataTable getData(string query)
        {
            try
            {
                SqlConnection con = new SqlConnection();
                con.ConnectionString = _connectionString;
                con.Open();

                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandText = query;

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                adapter.Fill(ds);
                DataTable dt = ds.Tables[0];

                return dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return null;
            }
        }
    }
}
