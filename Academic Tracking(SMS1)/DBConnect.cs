using Academic_Tracking_SMS1_;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Academic_Tracking_SMS_
{
    public class  DBConnect
    {
        private MySqlConnection connection = new MySqlConnection("server=localhost;port=3306;database=Academic_Tracking_SMS1;uid=root;password=;");
        internal object connnection;

        public MySqlConnection Connection => connection;

        public StudentAcademic DBConnection { get; internal set; }

        public void Open()
        {
            try
            { if (connection.State != System.Data.ConnectionState.Open) connection.Open();
            }
            catch (System.Exception ex) { MessageBox.Show("Connection Error: " + ex.Message);
            }
        }
        
        public void Close()
        {
            try
            {
                if (connection.State != System.Data.ConnectionState.Closed) connection.Close();
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("Connection Error: " + ex.Message);
            }
        }

        internal void OpenConnection()
        {
            throw new NotImplementedException();
        }

        internal void CloseConnection()
        {
            throw new NotImplementedException();
        }

        internal MySqlCommand GetConnection()
        {
            throw new NotImplementedException();
        }
    }
}
