using Academic_Tracking_SMS_;
using MySql.Data.MySqlClient;
using Mysqlx.Crud;
using Org.BouncyCastle.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Collections.Specialized.BitVector32;

namespace Academic_Tracking_SMS1_
{
    public partial class DashboardMain : Form
    {
        private int Age;
        private MySqlCommand cmd;
        private object adapter;
        private object student_id;
        private object txtStudent_id;
        private object txtStudentid;
        private int StudentId;
        private object txtSubjects;
        private object Units;
        private string txtxquiz;
        private object txtxQuizs;
        private object avg;
        private object row;
        private object db;
        private SqlConnection conn;
        private double quiz;
        private object txtAssign;

        public object Firstname { get; private set; }
        public object Lastname { get; private set; }
        public double Equivalent { get; private set; }
        public object Avg { get; private set; }

        public DashboardMain()
        {
            InitializeComponent();
        }

        private void DashboardUsers_Load(object sender, EventArgs e)
        {
            LoadDashboardUsers();

            cmbCourse.Items.AddRange(new string[] { "HM", "ACT", "BSOA" });
            cmbSection.Items.AddRange(new string[] { "A", "B", "C", "D" });

            //Optional: no selection by Default
            cmbCourse.SelectedIndex = -1;
            cmbSection.SelectedIndex = -1;
        }
        private void LoadDashboardUsers()
        {

            string search = txtSearch.Text.Trim();

            // Create a new database connection using the implified DBConnect class
            DBConnect db = new DBConnect();
            try
            {
                // Open connection to MySQL database
                db.Open();

                //SQL query to select all columns from the students_record table
                string query = @"SELECT Id, student_id, Firstname, Lastname, Course, Section, Age, Subject, Units, Quiz, Assignment, Recitation, Prelim, Midterm, Final, Avg
                              FROM students_record WHERE student_id LIKE @search
                              OR Firstname LIKE @search 
                              OR Lastname LIKE @search 
                              OR Course LIKE @search
                              OR Section LIKE @search
                              OR Age LIKE @search
                              OR Subject LIKE @search
                              OR Units LIKE @search
                              OR Quiz LIKE @search
                              OR Assignment LIKE @search
                              OR Recitation LIKE @search
                              OR Prelim LIKE @search
                              OR Midterm LIKE @search
                              OR Final LIKE @search";


                // Create a MySqlCommand object to execute the query
                MySql.Data.MySqlClient.MySqlCommand cmd = new MySql.Data.MySqlClient.MySqlCommand(query, db.Connection);

                //Add wildcards for partial search
                cmd.Parameters.AddWithValue("@search", "%" + search + "%");

                //DataAdapter is used to fill a database table with the results of the query
                MySql.Data.MySqlClient.MySqlDataAdapter adapter = new MySql.Data.MySqlClient.MySqlDataAdapter(cmd);

                //Create a DataTable to hold the query results
                System.Data.DataTable students_record = new System.Data.DataTable();

                //Fill the DataTable with the results from the database
                adapter.Fill(students_record);

                //Bind the DataTable to the DataGridView to display the data
                dgvUsers.DataSource = students_record;

                //change columns  headers to be more readable
                dgvUsers.Columns["Id"].HeaderText = "Id";
                dgvUsers.Columns["student_id"].HeaderText = "Student ID";
                dgvUsers.Columns["Firstname"].HeaderText = "Firstname";
                dgvUsers.Columns["Lastname"].HeaderText = "Lastname";
                dgvUsers.Columns["Course"].HeaderText = "Course";
                dgvUsers.Columns["Section"].HeaderText = "Section";
                dgvUsers.Columns["Age"].HeaderText = "Age";
                if (students_record.Columns.Contains("Subject"))
                {
                    dgvUsers.Columns["Subject"].HeaderText = "Subject";
                }
                if (students_record.Columns.Contains("Units"))
                {
                    dgvUsers.Columns["Units"].HeaderText = "Units";
                }
                if (students_record.Columns.Contains("Quiz"))
                {
                    dgvUsers.Columns["Quiz"].HeaderText = "Quiz";
                }
                if (students_record.Columns.Contains("Assignment"))
                {
                    dgvUsers.Columns["Assignment"].HeaderText = "Assignments";
                }
                if (students_record.Columns.Contains("Recitation"))
                {
                    dgvUsers.Columns["Recitation"].HeaderText = "Recitations";
                }
                if (students_record.Columns.Contains("Prelim"))
                {
                    dgvUsers.Columns["Prelim"].HeaderText = "Prelim";
                }
                if (students_record.Columns.Contains("Midterm"))
                {
                    dgvUsers.Columns["Midterm"].HeaderText = "Midterm";
                }
                if (students_record.Columns.Contains("Final"))
                {
                    dgvUsers.Columns["Final"].HeaderText = "Final";
                }


                //Dispose command and adapter objects to free  resources
                adapter.Dispose();
                cmd.Dispose();
            }
            catch (Exception ex)
            {
                //Show error message if there is issue
                MessageBox.Show("Error loading dashboard data: " + ex.Message);
            }
            finally
            {
                //Close the database connection 
                db.Close();
            }

        }

        private void dgvUsers_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //Prevent error when clicking header
            if (e.RowIndex < 0) return;
            {
                DataGridViewRow row = dgvUsers.Rows[e.RowIndex];

                // transer values to controls

                txtFirstname.Text = row.Cells["Firstname"].Value.ToString();
                txtLastname.Text = row.Cells["Lastname"].Value.ToString();
                cmbCourse.SelectedItem = row.Cells["Course"].Value.ToString();
                cmbSection.SelectedItem = row.Cells["Section"].Value.ToString();
                txtAge.Text = row.Cells["Age"].Value.ToString();
                txtStudentId.Text = row.Cells["student_id"].Value.ToString();
                txtUnits.Text = row.Cells["Units"].Value.ToString();
                txtQuiz.Text = row.Cells["Quiz"].Value.ToString();
                txtAssignment.Text = row.Cells["Assignment"].Value.ToString();
                txtRecitation.Text = row.Cells["Recitation"].Value.ToString();
                txtPrelim.Text = row.Cells["Prelim"].Value.ToString();
                txtMidterm.Text = row.Cells["Midterm"].Value.ToString();
                txtFinal.Text = row.Cells["Final"].Value.ToString();


            }
        }

        private void btnSaverecord_Click(object sender, EventArgs e)
        {
            //Declare inputs
            string firstname = txtFirstname.Text.Trim();
            string lastname = txtLastname.Text.Trim();
            string course = cmbCourse.SelectedItem?.ToString();
            string section = cmbSection.SelectedItem?.ToString();
            int Age;
            int StudentId;
            int Subjects;
            int Units;

            // SAFE PARSING (no crash)
            double quiz = string.IsNullOrWhiteSpace(txtQuiz.Text) ? 0 : Convert.ToDouble(txtQuiz.Text);
            double assignment = string.IsNullOrWhiteSpace(txtAssignment.Text) ? 0 : Convert.ToDouble(txtAssignment.Text);
            double recitation = string.IsNullOrWhiteSpace(txtRecitation.Text) ? 0 : Convert.ToDouble(txtRecitation.Text);

            double prelim = string.IsNullOrWhiteSpace(txtPrelim.Text) ? 0 : Convert.ToDouble(txtPrelim.Text);
            double midterm = string.IsNullOrWhiteSpace(txtMidterm.Text) ? 0 : Convert.ToDouble(txtMidterm.Text);
            double finals = string.IsNullOrWhiteSpace(txtFinal.Text) ? 0 : Convert.ToDouble(txtFinal.Text);

          
            // COMPUTE CLASS STANDING
            double classStanding = (quiz + assignment + recitation) / 3.0;

            // COMPUTE FINAL AVERAGE
            double finalAverage = (prelim + midterm + finals + classStanding) / 4.0;


            //Validate Student ID
            if (!int.TryParse(txtStudentId.Text.Trim(), out StudentId))
            {
                MessageBox.Show("Please enter a valid ID.");
                return;
            }
            //validate inputs
            if (string.IsNullOrEmpty(firstname) || string.IsNullOrEmpty(lastname) || string.IsNullOrEmpty(course) ||
            string.IsNullOrEmpty(section))
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }
            // validate age
            if (!int.TryParse(txtAge.Text.Trim(), out Age))
            {
                MessageBox.Show("Please enter a valid age.");
                return;
            }
            if (!int.TryParse(txtSubject.Text.Trim(), out Subjects))
            {
                MessageBox.Show("Please enter a valid subject.");
                return;
            }
            if (!int.TryParse(txtUnits.Text.Trim(), out Units))
            {
                MessageBox.Show("Please enter a valid unit.");
                return;
            }

            // call connection string
            DBConnect db = new DBConnect();
            try
            {
                db.Open();
                string connectionString = "academic_tracking_sms1";
                string query = @"INSERT INTO students_record
(student_id, Firstname, Lastname, Course, Section, Age,
Subject, Units, Quiz, Assignment, Recitation,
Prelim, Midterm, Final, Avg)
VALUES
(@student_id, @Firstname, @Lastname, @Course, @Section,
@Age, @Subject, @Units, @Quiz, @Assignment,
@Recitation, @Prelim, @Midterm, @Final, @Avg)";

                //Create command object with the query and connection
                using (var cmd = new MySql.Data.MySqlClient.MySqlCommand(query, db.Connection))


                {
                    // Add parameters to prevent SQL injection

                    cmd.Parameters.AddWithValue("@student_id", StudentId);
                    cmd.Parameters.AddWithValue("@Firstname", firstname);
                    cmd.Parameters.AddWithValue("@Lastname", lastname);
                    cmd.Parameters.AddWithValue("@Course", course);
                    cmd.Parameters.AddWithValue("@Section", section);

                    cmd.Parameters.AddWithValue("@Age", Age);
                    cmd.Parameters.AddWithValue("@Subject", Subjects);
                    cmd.Parameters.AddWithValue("@Units", Units);

                    cmd.Parameters.AddWithValue("@Quiz", quiz);
                    cmd.Parameters.AddWithValue("@Assignment", assignment);
                    cmd.Parameters.AddWithValue("@Recitation", recitation);

                    cmd.Parameters.AddWithValue("@Prelim", prelim);
                    cmd.Parameters.AddWithValue("@Midterm", midterm);
                    cmd.Parameters.AddWithValue("@Final", finals);

                    cmd.Parameters.AddWithValue("@Avg", finalAverage);

                    //Execute the update command
                    cmd.ExecuteNonQuery();


                }
                MessageBox.Show("Record added successfully.");

                //Clear fields after update
                txtStudentId.Clear();
                txtFirstname.Clear();
                txtLastname.Clear();
                cmbCourse.SelectedIndex = -1;
                cmbSection.SelectedIndex = -1;
                txtAge.Clear();
                txtSubject.Clear();
                txtUnits.Clear();
                txtQuiz.Clear();
                txtAssignment.Clear();
                txtRecitation.Clear();
                txtPrelim.Clear();
                txtMidterm.Clear();
                txtFinal.Clear();           

                LoadDashboardUsers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating record: " + ex.Message);
            }
            finally
            {
                db.Close();
            }

        }

        

        private void btnDelete_Click_1(object sender, EventArgs e)
        {
            //DELETE BUTTON
            int StudentId;

            //Validate student ID   
            if (!int.TryParse(txtStudentId.Text.Trim(), out StudentId))
            {
                MessageBox.Show("Please select a Student.");
                return;
            }

            DialogResult result = MessageBox.Show("Are you sure you want to delete this record?",
                                                  "Confirm Delete",
                                                  MessageBoxButtons.YesNo,
                                                  MessageBoxIcon.Warning);
            if (result == DialogResult.No)
            {
                return;
            }

            DBConnect db = new DBConnect();
            try
            {
                db.Open();

                //Sql Delete Command
                string query = "DELETE FROM students_record WHERE student_id= @student_id";

                MySql.Data.MySqlClient.MySqlCommand cmd = new MySql.Data.MySqlClient.MySqlCommand(query, db.Connection);

                //Prameter
                cmd.Parameters.AddWithValue("@student_id", txtStudentId.Text);

                //Execute Delete
                cmd.ExecuteNonQuery();

                cmd.Dispose();

                MessageBox.Show("Record deleted successfully.");

                //Refresh DataGridView and Clear fields
                txtStudentId.Clear();
                txtFirstname.Clear();
                txtLastname.Clear();
                cmbCourse.SelectedIndex = -1;
                cmbSection.SelectedIndex = -1;
                txtAge.Clear();
                txtSubject.Clear();
                txtUnits.Clear();
                txtQuiz.Clear();
                txtAssignment.Clear();
                txtRecitation.Clear();
                txtPrelim.Clear();
                txtMidterm.Clear();
                txtFinal.Clear();
                LoadDashboardUsers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting record: " + ex.Message);
            }
            finally
            {
                db.Close();
            }
        }
        private void btnSearch_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadDashboardUsers();

            //call database with the search value and display the results in the DataGridView
            DBConnect db = new DBConnect();

            try
            {
                db.Open();
                string search = txtSearch.Text.Trim();
                string connectionString = "academic_tracking_sms1";
                string query = @"SELECT * FROM students_record WHERE student_id LIKE @search
                              OR Firstname LIKE @search ,
                              OR Lastname LIKE @search";

                MySql.Data.MySqlClient.MySqlCommand cmd = new MySql.Data.MySqlClient.MySqlCommand(query, db.Connection);

            }


            catch (Exception ex)
            {
                MessageBox.Show("Error searching records: " + ex.Message);
            }
            finally
            {
                db.Close();
            }


            if (string.IsNullOrEmpty(txtSearch.Text.Trim()))
            {
                MessageBox.Show("Please enter a value");
                return;
            }
            if (dgvUsers.Rows.Count == 0)
            {
                MessageBox.Show("No records found.");

            }
            if (dgvUsers.Rows.Count >= 0)
            {
                MessageBox.Show(dgvUsers.Rows.Count + " records found.");
            }

            int StudentId;


        }

        private void txtFirstname_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtStudentId.Clear();
            txtSearch.Clear();
            txtFirstname.Clear();
            txtLastname.Clear();
            cmbCourse.SelectedIndex = -1;
            cmbSection.SelectedIndex = -1;
            txtAge.Clear();
            txtSubject.Clear();
            txtUnits.Clear();
            txtQuiz.Clear();
            txtAssignment.Clear();
            txtRecitation.Clear();
            txtPrelim.Clear();
            txtMidterm.Clear();
            txtFinal.Clear();
            LoadDashboardUsers();

        }

        private void btnUpdate_Click(object sender, EventArgs e, double v)
        {

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                using (MySqlConnection connection =
                    new MySqlConnection("server=localhost;port=3306;database=Academic_Tracking_SMS1;uid=root;password=;"))
                {
                    connection.Open();

                    foreach (DataGridViewRow row in dgvUsers.Rows)
                    {
                        if (row.IsNewRow) continue;

                       
                        // BASIC INFO
                       
                        string StudentId = row.Cells["student_id"].Value?.ToString();
                        string Firstname = row.Cells["Firstname"].Value?.ToString();
                        string Lastname = row.Cells["Lastname"].Value?.ToString();
                        string Course = row.Cells["Course"].Value?.ToString();
                        string Section = row.Cells["Section"].Value?.ToString();
                        string Age = row.Cells["Age"].Value?.ToString();

                        string Subject = row.Cells["Subject"].Value?.ToString();
                        string Units = row.Cells["Units"].Value?.ToString();

                        
                        // GRADES 
                      
                        double? quiz = string.IsNullOrWhiteSpace(row.Cells["Quiz"].Value?.ToString())
                            ? (double?)null
                            : Convert.ToDouble(row.Cells["Quiz"].Value);

                        double? assignment = string.IsNullOrWhiteSpace(row.Cells["Assignment"].Value?.ToString())
                            ? (double?)null
                            : Convert.ToDouble(row.Cells["Assignment"].Value);

                        double? recitation = string.IsNullOrWhiteSpace(row.Cells["Recitation"].Value?.ToString())
                            ? (double?)null
                            : Convert.ToDouble(row.Cells["Recitation"].Value);

                        double? prelim = string.IsNullOrWhiteSpace(row.Cells["Prelim"].Value?.ToString())
                            ? (double?)null
                            : Convert.ToDouble(row.Cells["Prelim"].Value);

                        double? midterm = string.IsNullOrWhiteSpace(row.Cells["Midterm"].Value?.ToString())
                            ? (double?)null
                            : Convert.ToDouble(row.Cells["Midterm"].Value);

                        double? finals = string.IsNullOrWhiteSpace(row.Cells["Final"].Value?.ToString())
                            ? (double?)null
                            : Convert.ToDouble(row.Cells["Final"].Value);

                      
                        // COMPUTE (treat NULL as 0 for computation only)
                       
                        double q = quiz ?? 0;
                        double a = assignment ?? 0;
                        double r = recitation ?? 0;
                        double p = prelim ?? 0;
                        double m = midterm ?? 0;
                        double f = finals ?? 0;

                        double classStanding = (q + a + r) / 3.0;
                        double finalAverage = (p + m + f + classStanding) / 4.0;

                        // SHOW IN GRID
                        row.Cells["Avg"].Value = finalAverage;

                        row.Cells["Avg"].Style.Font = new Font("Arial", 10, FontStyle.Bold);

                        if (finalAverage < 60)
                        {
                            row.Cells["Avg"].Style.ForeColor = Color.Red;
                            row.Cells["Avg"].Style.BackColor = Color.MistyRose;
                        }
                        else
                        {
                            row.Cells["Avg"].Style.ForeColor = Color.Green;
                            row.Cells["Avg"].Style.BackColor = Color.White;
                        }


                        // UPDATE QUERY

                        string query = @"UPDATE students_record
SET
Firstname = @Firstname,
Lastname = @Lastname,
Course = @Course,
Section = @Section,
Age = @Age,
Subject = @Subject,
Units = @Units,
Quiz = @Quiz,
Assignment = @Assignment,
Recitation = @Recitation,
Prelim = @Prelim,
Midterm = @Midterm,
Final = @Final,
Avg = @Avg
WHERE student_id = @student_id";

                        using (MySqlCommand cmd = new MySqlCommand(query, connection))
                        {
                            cmd.Parameters.AddWithValue("@student_id", StudentId);

                            cmd.Parameters.AddWithValue("@Firstname", Firstname);
                            cmd.Parameters.AddWithValue("@Lastname", Lastname);
                            cmd.Parameters.AddWithValue("@Course", Course);
                            cmd.Parameters.AddWithValue("@Section", Section);
                            cmd.Parameters.AddWithValue("@Age", Age);

                            cmd.Parameters.AddWithValue("@Subject", Subject);
                            cmd.Parameters.AddWithValue("@Units", Units);

                            // IMPORTANT: NULL handling for INC system
                            cmd.Parameters.AddWithValue("@Quiz", (object)quiz ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@Assignment", (object)assignment ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@Recitation", (object)recitation ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@Prelim", (object)prelim ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@Midterm", (object)midterm ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@Final", (object)finals ?? DBNull.Value);

                            cmd.Parameters.AddWithValue("@Avg", finalAverage);

                            cmd.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("All records updated successfully.");

                    LoadDashboardUsers();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating records: " + ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

       

        private void loadDashboardStudents()
        {
            throw new NotImplementedException();
        }

    }


}


