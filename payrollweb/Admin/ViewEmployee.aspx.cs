using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Web.UI;

namespace payrollweb.Admin
{
    public partial class ViewEmployee : Page
    {
        string conStr = ConfigurationManager.ConnectionStrings["PayrollSystemDB"].ConnectionString;
        int employeeId = 0;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!int.TryParse(Request.QueryString["id"], out employeeId))
            {
                lblMessage.Text = "Invalid employee ID.";
                pnlEmployee.Visible = false;
                return;
            }

            if (!IsPostBack)
            {
                LoadDepartments();
                LoadDesignations();
                LoadEmployeeData();
            }
        }

        private void LoadDepartments()
        {
            using (SqlConnection con = new SqlConnection(conStr))
            {
                string query = "SELECT DeptID, DeptName FROM Departments";
                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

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
                SqlDataReader reader = cmd.ExecuteReader();

                ddlDesignation.DataSource = reader;
                ddlDesignation.DataTextField = "Title";
                ddlDesignation.DataValueField = "DesignationID";
                ddlDesignation.DataBind();

                ddlDesignation.Items.Insert(0, new System.Web.UI.WebControls.ListItem("--Select Designation--", "0"));
            }
        }

        private void LoadEmployeeData()
        {
            using (SqlConnection con = new SqlConnection(conStr))
            {
                string query = @"SELECT FirstName, LastName, DOB, Email, Phone, DeptID, DesignationID, JoiningDate, BankAccount
                                 FROM Employees WHERE EmployeeID = @EmployeeID";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@EmployeeID", employeeId);

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    txtFirstName.Text = reader["FirstName"].ToString();
                    txtLastName.Text = reader["LastName"].ToString();

                    DateTime dob;
                    if (DateTime.TryParse(reader["DOB"].ToString(), out dob))
                        txtDOB.Text = dob.ToString("yyyy-MM-dd");

                    txtEmail.Text = reader["Email"].ToString();
                    txtPhone.Text = reader["Phone"].ToString();

                    ddlDepartment.SelectedValue = reader["DeptID"].ToString();
                    ddlDesignation.SelectedValue = reader["DesignationID"].ToString();

                    DateTime joiningDate;
                    if (DateTime.TryParse(reader["JoiningDate"].ToString(), out joiningDate))
                        txtJoiningDate.Text = joiningDate.ToString("yyyy-MM-dd");

                    txtBankAccount.Text = reader["BankAccount"].ToString();

                    pnlEmployee.Visible = true;
                    lblMessage.Text = "";
                }
                else
                {
                    lblMessage.Text = "Employee not found.";
                    pnlEmployee.Visible = false;
                }
            }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            // Validation (basic example)
            if (string.IsNullOrWhiteSpace(txtFirstName.Text) || string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                lblMessage.Text = "First name and Last name are required.";
                return;
            }

            if (ddlDepartment.SelectedValue == "0" || ddlDesignation.SelectedValue == "0")
            {
                lblMessage.Text = "Please select Department and Designation.";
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
                string updateQuery = @"UPDATE Employees SET 
                                       FirstName=@FirstName, LastName=@LastName, DOB=@DOB, Email=@Email, Phone=@Phone, 
                                       DeptID=@DeptID, DesignationID=@DesignationID, JoiningDate=@JoiningDate, BankAccount=@BankAccount
                                       WHERE EmployeeID=@EmployeeID";

                SqlCommand cmd = new SqlCommand(updateQuery, con);
                cmd.Parameters.AddWithValue("@FirstName", txtFirstName.Text.Trim());
                cmd.Parameters.AddWithValue("@LastName", txtLastName.Text.Trim());
                cmd.Parameters.AddWithValue("@DOB", dob);
                cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
                cmd.Parameters.AddWithValue("@Phone", txtPhone.Text.Trim());
                cmd.Parameters.AddWithValue("@DeptID", Convert.ToInt32(ddlDepartment.SelectedValue));
                cmd.Parameters.AddWithValue("@DesignationID", Convert.ToInt32(ddlDesignation.SelectedValue));
                cmd.Parameters.AddWithValue("@JoiningDate", joiningDate);
                cmd.Parameters.AddWithValue("@BankAccount", txtBankAccount.Text.Trim());
                cmd.Parameters.AddWithValue("@EmployeeID", employeeId);

                con.Open();
                int rowsAffected = cmd.ExecuteNonQuery();

                if (rowsAffected > 0)
                {
                    lblMessage.ForeColor = System.Drawing.Color.Green;
                    lblMessage.Text = "Employee details updated successfully.";
                }
                else
                {
                    lblMessage.ForeColor = System.Drawing.Color.Red;
                    lblMessage.Text = "Update failed. Please try again.";
                }
            }
        }
    }
}
