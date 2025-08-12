using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace payrollweb.Admin
{
    public partial class Employees_aspx : System.Web.UI.Page
    {
        string conStr = ConfigurationManager.ConnectionStrings["PayrollSystemDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindDDLs();
                BindGrid();
            }
        }

        // Bind Department & Designation dropdowns
        private void BindDDLs()
        {
            using (SqlConnection con = new SqlConnection(conStr))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT DeptID, DeptName FROM Departments", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                ddlDept.DataSource = dt;
                ddlDept.DataTextField = "DeptName";
                ddlDept.DataValueField = "DeptID";
                ddlDept.DataBind();
                ddlDept.Items.Insert(0, new ListItem("-- All --", ""));
            }

            using (SqlConnection con = new SqlConnection(conStr))
            {
                SqlDataAdapter da2 = new SqlDataAdapter("SELECT DesignationID, Title FROM Designations", con);
                DataTable dt2 = new DataTable();
                da2.Fill(dt2);
                ddlDesig.DataSource = dt2;
                ddlDesig.DataTextField = "Title";
                ddlDesig.DataValueField = "DesignationID";
                ddlDesig.DataBind();
                ddlDesig.Items.Insert(0, new ListItem("-- All --", ""));
            }
        }

        // Bind Employee Grid with filters
        private void BindGrid()
        {
            using (SqlConnection con = new SqlConnection(conStr))
            {
                string sql = @"SELECT e.EmployeeID,
                                      (e.FirstName + ' ' + e.LastName) AS FullName,
                                      d.DeptName,
                                      dg.Title,
                                      e.JoiningDate,
                                      e.Email,
                                      e.Phone,
                                      'Active' as Status
                               FROM Employees e
                               LEFT JOIN Departments d ON e.DeptID = d.DeptID
                               LEFT JOIN Designations dg ON e.DesignationID = dg.DesignationID
                               WHERE 1 = 1";

                // Search text
                if (!string.IsNullOrWhiteSpace(txtSearch.Text))
                {
                    sql += " AND (e.FirstName + ' ' + e.LastName LIKE @search OR CAST(e.EmployeeID AS VARCHAR) LIKE @search)";
                }
                // Department filter
                if (!string.IsNullOrEmpty(ddlDept.SelectedValue))
                {
                    sql += " AND e.DeptID = @dept";
                }
                // Designation
                if (!string.IsNullOrEmpty(ddlDesig.SelectedValue))
                {
                    sql += " AND e.DesignationID = @desig";
                }

                SqlDataAdapter da = new SqlDataAdapter(sql, con);

                if (!string.IsNullOrWhiteSpace(txtSearch.Text))
                    da.SelectCommand.Parameters.AddWithValue("@search", "%" + txtSearch.Text + "%");

                if (!string.IsNullOrEmpty(ddlDept.SelectedValue))
                    da.SelectCommand.Parameters.AddWithValue("@dept", ddlDept.SelectedValue);

                if (!string.IsNullOrEmpty(ddlDesig.SelectedValue))
                    da.SelectCommand.Parameters.AddWithValue("@desig", ddlDesig.SelectedValue);

                DataTable dt = new DataTable();
                da.Fill(dt);
                gvEmployees.DataSource = dt;
                gvEmployees.DataBind();
            }
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            ddlDept.ClearSelection();
            ddlDesig.ClearSelection();
            BindGrid();
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            BindGrid();
        }

        protected void btnAddNew_Click(object sender, EventArgs e)
        {
            Response.Redirect("AddEmployee.aspx");
        }

        protected void gvEmployees_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "View")
            {
                int id = Convert.ToInt32(e.CommandArgument);
                Response.Redirect("ViewEmployee.aspx?id=" + id);
            }
        }

        // IMPORT
        protected void btnImport_Click(object sender, EventArgs e)
        {
            if (fileUpload.HasFile)
            {
                try
                {
                    string uploadFolder = Server.MapPath("~/Uploads/");
                    if (!Directory.Exists(uploadFolder))
                        Directory.CreateDirectory(uploadFolder);

                    string filePath = Path.Combine(uploadFolder, Path.GetFileName(fileUpload.FileName));
                    fileUpload.SaveAs(filePath);

                    var lines = System.IO.File.ReadAllLines(filePath);

                    using (SqlConnection con = new SqlConnection(conStr))
                    {
                        con.Open();

                        // Skip header row - start at 1
                        for (int i = 1; i < lines.Length; i++)
                        {
                            // Handle simple CSV split - can be improved for quoted commas if needed
                            var columns = lines[i].Split(',');

                            if (columns.Length < 7)
                                continue; // skip invalid lines

                            using (SqlCommand cmd = new SqlCommand(@"INSERT INTO Employees 
                        (FirstName, LastName, Email, Phone, DeptID, DesignationID, JoiningDate, DOB)
                        VALUES (@FirstName,@LastName,@Email,@Phone,@Dept,@Desig,@Join,@DOB)", con))
                            {
                                cmd.Parameters.AddWithValue("@FirstName", columns[0].Trim());
                                cmd.Parameters.AddWithValue("@LastName", columns[1].Trim());
                                cmd.Parameters.AddWithValue("@Email", columns[2].Trim());
                                cmd.Parameters.AddWithValue("@Phone", columns[3].Trim());

                                int deptId = 0, desigId = 0;
                                DateTime joiningDate;

                                int.TryParse(columns[4].Trim(), out deptId);
                                int.TryParse(columns[5].Trim(), out desigId);
                                DateTime.TryParse(columns[6].Trim(), out joiningDate);

                                cmd.Parameters.AddWithValue("@Dept", deptId);
                                cmd.Parameters.AddWithValue("@Desig", desigId);
                                cmd.Parameters.AddWithValue("@Join", joiningDate == DateTime.MinValue ? DBNull.Value : (object)joiningDate);
                                cmd.Parameters.AddWithValue("@DOB", DateTime.Now); // Dummy DOB

                                cmd.ExecuteNonQuery();
                            }
                        }

                        con.Close();
                    }

                    // Delete file after import
                    if (File.Exists(filePath))
                        File.Delete(filePath);

                    BindGrid();

                    
                }
                catch (Exception ex)
                {
                    
                }
            }
            else
            {
                
            }
        }



        // EXPORT
        protected void btnExport_Click(object sender, EventArgs e)
        {
            Response.Clear();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", "attachment;filename=Employees.csv");
            Response.Charset = "";
            Response.ContentType = "text/csv";

            StringBuilder sb = new StringBuilder();

            // Add header row
            for (int k = 0; k < gvEmployees.HeaderRow.Cells.Count; k++)
            {
                sb.Append(gvEmployees.HeaderRow.Cells[k].Text);
                if (k < gvEmployees.HeaderRow.Cells.Count - 1)
                    sb.Append(",");
            }
            sb.Append("\r\n");

            // Add data rows
            foreach (GridViewRow row in gvEmployees.Rows)
            {
                for (int i = 0; i < row.Cells.Count; i++)
                {
                    string cellText = row.Cells[i].Text;

                    // Remove commas in data to avoid column break in CSV
                    cellText = cellText.Replace(",", " ");

                    sb.Append(cellText);

                    if (i < row.Cells.Count - 1)
                        sb.Append(",");
                }
                sb.Append("\r\n");
            }

            Response.Output.Write(sb.ToString());
            Response.Flush();
            Response.End();
        }

    }
}
