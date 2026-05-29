using Academic_Tracking_SMS_;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Academic_Tracking_SMS1_
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void btnlogin_Click(object sender, EventArgs e)
        {
            // Get the username and password from the text boxes and remove extra spaces
            string Username = txtusername.Text.Trim();
            string Password = txtpassword.Text.Trim();

 

                // Check if the username or password fields are empty
                if (Username == "" || Password   == "")
            {
                MessageBox.Show("Please enter both username and password.");
                return; // stop the login process if their field is empty
            }

            // Create database connection object
            DBConnect db = new DBConnect();
            try

            {
                db.Open(); // open the database connection
                // Prepare the SQL query to check for matching username and password
                string query = "SELECT role FROM users WHERE username = @username AND password = @password";

                // Create a MySqlCommand 
                MySql.Data.MySqlClient.MySqlCommand cmd = new MySql.Data.MySqlClient.MySqlCommand(query, db.Connection);

                // Add parameters to prevent SQL injection
                cmd.Parameters.AddWithValue("@username", Username);
                cmd.Parameters.AddWithValue("@password", Password);

                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    {
                        //  if matching record is found
                        if (reader.Read())
                        {
                            // identify the user's role(admin or user)
                            string AdminRole = reader.GetString("role");
                            MessageBox.Show("Login successful!");

                            // Open the main dashboard based on their role
                            this.Hide();
                            if (AdminRole.ToLower() == "admin")
                            {
                                DashboardMain adminDashboard = new DashboardMain();
                                adminDashboard.ShowDialog();
                            }
                            // this handles the user role or any other role that is not admin
                            else
                            {
                               StudentGrades studentGrades = new StudentGrades();
                                studentGrades.ShowDialog();
                            }
                        }
                        else
                        {
                            // no match found, show an error message
                            MessageBox.Show("Invalid username or password. Please try again.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //log the error if database connection fails
                MessageBox.Show("Database connection error: " + ex.Message);
            }
            finally
            {
                db.Close(); // close the database connection
            }
        }
    }

}

