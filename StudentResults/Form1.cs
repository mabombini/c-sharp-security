/*
    File name:  Form1.cs (ICTPRG537 Assessment Task #2 Part 1 --- Basic authorisation for app security)
    Purpose:    Provide basic security to allow login for a student/teacher with the correct user id and password strings
                to access a specific view of the classlist database
                Students can access only their own exam and project marks
                Teachers can access all student marks in a data grid view

                You must ensure the following:
                1. Ensure the user id and password text boxes are not empty
                2. Ensure the password contains 12 characters, of which:
                    --- at least one character is an UPPER CASE alphabetic character
                    --- at least one character is a LOWER CASE alphabetic character
                    --- at least one character is a number 0-9
                    --- at least one character is non-alphabetic or non-numeric (e.g. $#@!&*)

    Author:     Original application code for assignment provided by Hans Telford using Visual Studio (C# .NET)
                Security code provide by <student name>
    Date:       
    Version:    1.0
    License:    Not applicable

    NOTES:

    Acceptable inputs to database:
    students:
    userID              password
    ------              --------
    dtennant10          Tardis1971##   
    msmith11            82NorthDOC$h
    pcapaldi12          Scot58Galli$

    teacher:
    userID              password
    ------              --------
    bteacher            TEACHerBri4$
*/


using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using Org.BouncyCastle.Asn1.Cmp;


namespace StudentResults
{
    public partial class Form1 : Form
    {
        // constant values used in this application
        public const int TOTAL_ROWS = 3;
        public const int TOTAL_COLS = 3;

        // Form constructor method
        public Form1()
        {
            InitializeComponent();

            // make login panel visible and other panels invisible
            login_Panel.Visible = true;
            studentAccess_Panel.Visible = false;
            teacherAccess_Panel.Visible = false;

            // resize form to 500 pixels width and 400 pixels height
            // to accommodate the login panel only
            this.Size = new System.Drawing.Size(500, 400);

            // add columns to data grid view
            studentMarks_DataGridView.Columns.Add("StudentName", "Student Name");
            studentMarks_DataGridView.Columns.Add("ExamMark", "Exam Mark");
            studentMarks_DataGridView.Columns.Add("ProjectMark", "Project Mark");

            // loop through columns to resize widths
            for (int i = 0; i < studentMarks_DataGridView.Columns.Count; i++)
            {
                studentMarks_DataGridView.Columns[i].Width = 145;
            }

            // set font for cells to Arial and size to 10
            studentMarks_DataGridView.DefaultCellStyle.Font = new Font("Arial", 10);
            // set row header visibility to false
            studentMarks_DataGridView.RowHeadersVisible = false;
            //password_TextBox.Text = ComputeSha256Hash("Scot58Galli$");

        } // end constructor method

        /*************************************************************************************
        Method:     login_Button_Click()
        Purpose:    Event handler method for when the login button is clicked by the user
                    Provide a level of adequate security to check the user inputs
                    and make a connection to the database
        Inputs:     object sender (reference to the GUI control instance --- i.e. button)
                    EventArgs e (the EventArgs object --- named 'e' --- can access basic public methods)
        Outputs:    void (no return)
        **************************************************************************************/
        private void login_Button_Click(object sender, EventArgs e)
        {
            // get user id and password values
            string usrID = userID_TextBox.Text;
            string pwd = password_TextBox.Text;


            /******************** TO DO *******************/
            // check/sanitise input strings
            // ensure the strings are not blank



            string errMsg = "ERROR(s) encountered\n\n";
            bool isInputOk = true;

            //Check if username checkbox is blank 

            if (string.IsNullOrEmpty(usrID))
            {
                errMsg += "- username is required\n";
                isInputOk = false;
            }

            if (string.IsNullOrEmpty(pwd))
            {
                errMsg += "- password is required\n";
                isInputOk = false;
            }
            else
            {

                // ensure the password contains 12 characters:
                if (pwd.Length != 12)
                {
                    errMsg += "- password does not have 12 characters";
                    isInputOk = false;
                }
                else
                {
                    int upperCaseCount = 0;
                    int lowerCaseCount = 0;
                    int numericCount = 0;
                    int symbolCount = 0;
                    char[] specialChars = { '@', '#', '$', '%', '&', '*', '?' };
                    

                    for (int i = 0; i < pwd.Length; i++)
                    {
                        if (Char.IsUpper(pwd[i]))
                        {
                            upperCaseCount++;
                        }
                        else if (Char.IsLower(pwd[i]))
                        {
                            lowerCaseCount++;
                        }
                        else if (Char.IsNumber(pwd[i]))
                        {
                            numericCount++;
                        }
                        else if (specialChars.Contains(pwd[i]))
                        {
                            symbolCount++;
                        }
                    } //end for loop

                    if(upperCaseCount == 0)
                    {
                        errMsg += "- At least one UPPER-CASE character is required\n";
                        isInputOk = false;
                    }
                    if (lowerCaseCount == 0)
                    {
                        errMsg += "- At least one LOWER-CASE character is required\n";
                        isInputOk = false;
                    }
                    if (numericCount == 0)
                    {
                        errMsg += "- At least one NUMERIC character is required\n";
                        isInputOk = false;
                    }
                    if (symbolCount == 0)
                    {
                        errMsg += "- At least one SYMBOL character is required ('@', '#', '$', '%', '&', '*', '?')\n";
                        isInputOk = false;
                    }

                    // --- at least one character is an UPPER CASE alphabetic character
                    // --- at least one character is an UPPER CASE alphabetic character
                    // --- at least one character is a LOWER CASE alphabetic character
                    // --- at least one character is a number 0-9
                    // --- at least one character is a symbol (non-alphabetic, non-numeric)

                }

                // --- at least one character is an UPPER CASE alphabetic character
                // --- at least one character is a LOWER CASE alphabetic character
                // --- at least one character is a number 0-9
                // --- at least one character is a symbol (non-alphabetic, non-numeric)

            }

            // ensure the password contains 12 characters:
            // --- at least one character is an UPPER CASE alphabetic character
            // --- at least one character is a LOWER CASE alphabetic character
            // --- at least one character is a number 0-9
            // --- at least one character is a symbol (non-alphabetic, non-numeric)

            if (!isInputOk)
            {
                MessageBox.Show(errMsg, "ERROR!");
            }

            /**********************************************/

            // Create database connection string
            // NOTE: reference to MySql.Data must be added (download via TOOLS > NUGET PACKAGE MANAGER)
            //string connStr = "server=lamp2.tafe.mst;user=elan;database=classlist;port=3306;password=Elan759GC";
            string connStr = "server=localhost;user=root;database=classlist;port=3306";
            // set up connection
            MySqlConnection conn = new MySqlConnection(connStr);
            // access level
            string accessLevel = "";

            try
            {
                // open connection to database
                conn.Open();

                // SQL SELECT Query to execute
                string sql = "SELECT name, userID, password, exam, project, access FROM classlist.class;";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                MySqlDataReader rdr = cmd.ExecuteReader();

                Boolean loginSuccess = false;

                // read the data
                while (rdr.Read())
                {
                    // authentication
                    if (usrID.Equals(rdr[1]) && ComputeSha256Hash(pwd).Equals(rdr[2]))
                    {
                        // authorisation
                        loginSuccess= true;

                        accessLevel = rdr[5].ToString();
                        if (accessLevel.Equals("student"))
                        {
                            studentName_TextBox.Text = rdr[0].ToString();
                            examMark_TextBox.Text = rdr[3].ToString();
                            projectMark_TextBox.Text = rdr[4].ToString();
                            login_Panel.Visible = false;
                            studentAccess_Panel.Visible = true;
                            studentAccess_Panel.Location = new Point(0, 0);
                            teacherAccess_Panel.Visible = false;
                            break;
                        }

                        else if (accessLevel.Equals("teacher"))
                        {
                            login_Panel.Visible = false;
                            studentAccess_Panel.Visible = false;
                            teacherAccess_Panel.Visible = true;
                            teacherAccess_Panel.Location = new Point(0, 0);
                            break;
                        }
                    }
                    
                } // end while loop

                rdr.Close();

                // teacher access only
                if (accessLevel.Equals("teacher"))
                {
                    /******************** TO DO *******************/

                    //studentMarks_DataGridView
                    //student name, exam mark and project mark
                    try
                    {
                        rdr = cmd.ExecuteReader();
                        while (rdr.Read())
                        {
                            studentMarks_DataGridView.Rows.Add(rdr[0], rdr[3], rdr[4]);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message, "ERROR - Database access problem");
                    }
                    /**********************************************/
                }

                // login and password are not a match
                if (! loginSuccess)
                {
                    MessageBox.Show("ERROR: Login not successful", "ERROR - Login Problem");
                }
            }

            // catch any exceptions generated and display appropriate error message
            // NOTE: This can be set up as several catch blocks that catch specific exceptions
            //       for more accurate and detailed error messages to the user
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "ERROR - Database access problem");
            }

        }

        /*************************************************************************************
        Method:     ComputeSha256Hash()
        Purpose:    Microsoft provided conversion method from string to SHA256 hash value
        Inputs:     string strToHash --- string value to convert
        Outputs:    void (no return)
        **************************************************************************************/
            private string ComputeSha256Hash(string strToHash)
        {
            // Create a SHA256 hash value from the input strToHash string
            using (SHA256 sha256Hash = SHA256.Create())
            {
                // ComputeHash - returns byte array  
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(strToHash));

                // Convert byte array to a string   
                StringBuilder builder = new StringBuilder();
                // loop through each byte in the bytes array to append to builder variable
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                // return hash string
                return builder.ToString();
            }

        } // end ComputeSha256Hash() method

        /*************************************************************************************
        Method:     LogOff_Student_Button_Click()
        Purpose:    Event handler method for when the logoff button is clicked by the student user
        Inputs:     object sender (reference to the GUI control instance --- i.e. button)
                    EventArgs e (the EventArgs object --- named 'e' --- can access basic public methods)
        Outputs:    void (no return)
        **************************************************************************************/
        private void LogOff_Student_Button_Click(object sender, EventArgs e)
        {
            // clear text boxes in student view
            studentName_TextBox.Text = string.Empty;
            examMark_TextBox.Text = string.Empty;
            projectMark_TextBox.Text = string.Empty;

            // make student access panel invisible
            studentAccess_Panel.Visible = false;

            // reset login panel and associated clear text boxes
            login_Panel.Location = new Point(0, 0);
            userID_TextBox.Text = string.Empty;
            password_TextBox.Text= string.Empty;
            login_Panel.Visible = true;

        } // end LogOff_Student_Button_Click() event handler method


        /*************************************************************************************
        Method:     LogOff_Teacher_Button_Click()
        Purpose:    Event handler method for when the logoff button is clicked by the teacher user
        Inputs:     object sender (reference to the GUI control instance --- i.e. button)
                    EventArgs e (the EventArgs object --- named 'e' --- can access basic public methods)
        Outputs:    void (no return)
        **************************************************************************************/
        private void LogOff_Teacher_Button_Click(object sender, EventArgs e)
        {
            // clear all rows from studentMarks_DataGridView
            if (studentMarks_DataGridView.Rows.Count > 0)
            {
                studentMarks_DataGridView.Rows.Clear();
            }

            // make teacher access panel invisible
            teacherAccess_Panel.Visible = false;

            // reset login panel and associated clear text boxes
            login_Panel.Location = new Point(0, 0);
            userID_TextBox.Text = string.Empty;
            password_TextBox.Text = string.Empty;
            login_Panel.Visible = true;

        } // end LogOff_Teacher_Button_Click() event handler method

    } // end class Form1

} // end namespace
