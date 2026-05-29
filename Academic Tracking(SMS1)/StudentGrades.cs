using Academic_Tracking_SMS_;
using Google.Protobuf.WellKnownTypes;
using MySql.Data.MySqlClient;
using Mysqlx.Crud;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Academic_Tracking_SMS1_
{
    public partial class StudentGrades : Form
    {
        private object dataGridView1;
        private object txtstudentid;
        private object db;
        private object row;
        private object currentStudentId;
        private object label1;
        private string search;
        private object lblFirstname;
        private object lblLastname;
        private object lblCourse;
        private object redaer;
        private object lblSection;
        private object lblAge;
        private SqlConnection conn;
        private object txtIdd;
        private object txtAvg;
        private object txtStudentId;
        private int Studentid;
        private object adapter;
        private MySqlCommand cmd;
        private object ex;
        private object txtFirstname;
        private object txtLastname;
        private object txtAge;
        private object someObject;
        private object dgvinfo;
        private object dgvINCgrade;

        public StudentGrades()
        {
            InitializeComponent();
        }

        public DataGridViewTextBoxColumn Midterm { get; private set; }
        public object[] Gradesemster { get; private set; }
        public object SqlConection { get; private set; }
        public object StudentId { get; private set; }


        private void btnSubmit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtStudentid.Text.Trim()))
            {
                MessageBox.Show("Please enter Student ID");
                return;
            }

            DBConnect db = new DBConnect();

            try
            {
                db.Open();

                string studentId = txtStudentid.Text.Trim();


                // LOAD STUDENT RECORDS

                string queryGrades = @"SELECT * FROM students_record
                               WHERE student_id = @student_id";

                MySqlCommand cmdGrades = new MySqlCommand(queryGrades, db.Connection);
                cmdGrades.Parameters.AddWithValue("@student_id", studentId);

                MySqlDataAdapter adapterGrades = new MySqlDataAdapter(cmdGrades);
                DataTable tableGrades = new DataTable();
                adapterGrades.Fill(tableGrades);

                dgvsemester.DataSource = tableGrades;

                if (dgvsemester.Columns.Contains("Average"))
                {
                    dgvsemester.Columns.Remove("Average");
                }


                // LOAD AVG + STATUS

                string queryAverage = @"
SELECT 
    Avg,
    CASE 
        WHEN Avg >= 60 THEN 'PASSED'
        ELSE 'FAILED'
    END AS Status
FROM students_record
WHERE student_id = @student_id";

                MySqlCommand cmdAverage = new MySqlCommand(queryAverage, db.Connection);
                cmdAverage.Parameters.AddWithValue("@student_id", studentId);

                MySqlDataAdapter adapterAverage = new MySqlDataAdapter(cmdAverage);
                DataTable tableAverage = new DataTable();
                adapterAverage.Fill(tableAverage);

                dgvprogress.DataSource = tableAverage;
                foreach (DataGridViewRow row in dgvprogress.Rows)
                {
                    if (row.Cells["Status"].Value != null &&
                        row.Cells["Status"].Value.ToString() == "PASSED")
                    {
                        row.DefaultCellStyle.ForeColor = Color.Green;
                        row.DefaultCellStyle.Font = new Font("Arial", 12, FontStyle.Bold);
                    }

                    if (row.Cells["Status"].Value != null &&
                        row.Cells["Status"].Value.ToString() == "FAILED")
                    {
                        row.DefaultCellStyle.ForeColor = Color.Red;
                    }
                }


                // LOAD INC ONLY

                string queryInc = @"
SELECT Quiz, Assignment, Recitation, Prelim, Midterm, Final
FROM students_record
WHERE student_id = @student_id";

                MySqlCommand cmdINC = new MySqlCommand(queryInc, db.Connection);
                cmdINC.Parameters.AddWithValue("@student_id", studentId);

                MySqlDataAdapter adapterINC = new MySqlDataAdapter(cmdINC);
                DataTable tableINC = new DataTable();
                adapterINC.Fill(tableINC);

                // BAGONG TABLE PARA SA INC LANG
                DataTable incOnlyTable = new DataTable();

                if (tableINC.Rows.Count > 0)
                {
                    DataRow sourceRow = tableINC.Rows[0];
                    DataRow newRow;

                    // CHECK QUIZ
                    if (sourceRow["Quiz"] == DBNull.Value ||
                        sourceRow["Quiz"].ToString() == "0" ||
                        sourceRow["Quiz"].ToString() == "")
                    {
                        incOnlyTable.Columns.Add("Quiz");
                    }

                    // CHECK ASSIGNMENT
                    if (sourceRow["Assignment"] == DBNull.Value ||
                        sourceRow["Assignment"].ToString() == "0" ||
                        sourceRow["Assignment"].ToString() == "")
                    {
                        incOnlyTable.Columns.Add("Assignment");
                    }

                    // CHECK RECITATION
                    if (sourceRow["Recitation"] == DBNull.Value ||
                        sourceRow["Recitation"].ToString() == "0" ||
                        sourceRow["Recitation"].ToString() == "")
                    {
                        incOnlyTable.Columns.Add("Recitation");
                    }

                    // CHECK PRELIM
                    if (sourceRow["Prelim"] == DBNull.Value ||
                        sourceRow["Prelim"].ToString() == "0" ||
                        sourceRow["Prelim"].ToString() == "")
                    {
                        incOnlyTable.Columns.Add("Prelim");
                    }

                    // CHECK MIDTERM
                    if (sourceRow["Midterm"] == DBNull.Value ||
                        sourceRow["Midterm"].ToString() == "0" ||
                        sourceRow["Midterm"].ToString() == "")
                    {
                        incOnlyTable.Columns.Add("Midterm");
                    }

                    // CHECK FINAL
                    if (sourceRow["Final"] == DBNull.Value ||
                        sourceRow["Final"].ToString() == "0" ||
                        sourceRow["Final"].ToString() == "")
                    {
                        incOnlyTable.Columns.Add("Final");
                    }

                    // LAGYAN NG ROW
                    if (incOnlyTable.Columns.Count > 0)
                    {
                        newRow = incOnlyTable.NewRow();

                        foreach (DataColumn col in incOnlyTable.Columns)
                        {
                            newRow[col.ColumnName] = "INC";
                        }

                        incOnlyTable.Rows.Add(newRow);
                    }
                    // IF WALANG INC → SHOW "NO INC"
                    if (incOnlyTable.Rows.Count == 0)
                    {
                        DataTable noIncTable = new DataTable();
                        noIncTable.Columns.Add("Status");

                        noIncTable.Rows.Add("COMPLETE");

                        dgvInc.DataSource = noIncTable;

                        dgvInc.DefaultCellStyle.ForeColor = Color.Green;
                        dgvInc.DefaultCellStyle.Font = new Font("Arial", 11, FontStyle.Bold);
                        dgvInc.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                        return;
                    }
                }

                dgvInc.DataSource = incOnlyTable;

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                db.Close();
            }

        }

        private object cmbSection()
        {
            return someObject;
        }

        private object cmbCourse()
        {
            return someObject;
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
        }

                






        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
  
        }

        private void dgvScore_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgvInfo_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void StudentGrades_Load(object sender, EventArgs e)
        {
           

        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtStudentid.Clear();
                dgvsemester.DataSource = null;
                dgvprogress.DataSource = null;
                dgvInc.DataSource = null;

        }

        private void dgcINC_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }

    internal class constring
    {
    }
}
