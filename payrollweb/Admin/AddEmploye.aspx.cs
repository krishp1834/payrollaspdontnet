using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Globalization;
using System.Web.UI;

namespace payrollweb.Admin
{
    public partial class AddEmploye : Page
    {
        string conStr = ConfigurationManager.ConnectionStrings["PayrollSystemDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadDepartments();
                LoadDesignations();
            }
        }

        private void LoadDepartments()
        {
            using (SqlConnection con = new SqlConnection(conStr))
            {
                string query = "SELECT DeptID, DeptName FROM Departments";
                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();
                var reader = cmd.ExecuteReader();

                ddlDepartment.DataSource = reader;
                ddlDepartment.DataTextField = "DeptName";
                ddlDepartment.DataValueField = "DeptID";
                ddlDepartment.DataBind();

                ddlDepartment.Items.Insert(0, new System.Web.UI.WebControls.ListItem("--Select Department--", "0"));
            }
        }

        private void LoadDesignations()
        {
            using (SqlConnection con = new SqlConnection(conStr))
            {
                string query = "SELECT DesignationID, Title FROM Designations";
                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();
                var reader = cmd.ExecuteReader();

                ddlDesignation.DataSource = reader;
                ddlDesignation.DataTextField = "Title";
                ddlDesignation.DataValueField = "DesignationID";
                ddlDesignation.DataBind();

                ddlDesignation.Items.Insert(0, new System.Web.UI.WebControls.ListItem("--Select Designation--", "0"));
            }
        }

        protected void btnAddEmployee_Click(object sender, EventArgs e)
        {
            // Basic validation
            if (string.IsNullOrWhiteSpace(txtFirstName.Text) || string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                lblMessage.Text = "First Name and Last Name are required.";
                return;
            }
            if (ddlDepartment.SelectedValue == "0" || ddlDesignation.SelectedValue == "0")
            {
                lblMessage.Text = "Please select a Department and Designation.";
                return;
            }

            DateTime dob, joiningDate;
            if (!DateTime.TryParseExact(txtDOB.Text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out dob))
            {
                lblMessage.Text = "Invalid Date of Birth format. Use yyyy-MM-dd.";
                return;
            }
            if (!DateTime.TryParseExact(txtJoiningDate.Text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out joiningDate))
            {
                lblMessage.Text = "Invalid Joining Date format. Use yyyy-MM-dd.";
                return;
            }

            using (SqlConnection con = new SqlConnection(conStr))
            {
                string insertQuery = @"INSERT INTO Employees 
                    (FirstName, LastName, DOB, Email, Phone, DeptID, DesignationID, JoiningDate, BankAccount)
                    VALUES (@FirstName, @LastName, @DOB, @Email, @Phone, @DeptID, @DesignationID, @JoiningDate, @BankAccount)";

                SqlCommand cmd = new SqlCommand(insertQuery, con);
                cmd.Parameters.AddWithValue("@FirstName", txtFirstName.Text.Trim());
                cmd.Parameters.AddWithValue("@LastName", txtLastName.Text.Trim());
                cmd.Parameters.AddWithValue("@DOB", dob);
                cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
                cmd.Parameters.AddWithValue("@Phone", txtPhone.Text.Trim());
                cmd.Parameters.AddWithValue("@DeptID", Convert.ToInt32(ddlDepartment.SelectedValue));
                cmd.Parameters.AddWithValue("@DesignationID", Convert.ToInt32(ddlDesignation.SelectedValue));
                cmd.Parameters.AddWithValue("@JoiningDate", joiningDate);
                cmd.Parameters.AddWithValue("@BankAccount", txtBankAccount.Text.Trim());

                con.Open();
                int rows = cmd.ExecuteNonQuery();

                if (rows > 0)
                {
                    lblMessage.ForeColor = System.Drawing.Color.Green;
                    lblMessage.Text = "Employee added successfully.";

                    // Optionally clear fields for new entry
                    ClearFields();
                }
                else
                {
                    lblMessage.ForeColor = System.Drawing.Color.Red;
                    lblMessage.Text = "Failed to add employee. Try again.";
                }
            }
        }

        private void ClearFields()
        {
            txtFirstName.Text = "";
            txtLastName.Text = "";
            txtDOB.Text = "";
            txtEmail.Text = "";
            txtPhone.Text = "";
            ddlDepartment.SelectedIndex = 0;
            ddlDesignation.SelectedIndex = 0;
            txtJoiningDate.Text = "";
            txtBankAccount.Text = "";
        }
    }
}
