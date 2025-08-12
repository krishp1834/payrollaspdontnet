using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace payrollweb.Admin
{
    public partial class adminhome : System.Web.UI.Page
    {
        // Properties to hold dashboard data
        public int TotalEmployeesPaid { get; set; }
        public decimal TotalPayrollCost { get; set; }
        public decimal TotalDeductions { get; set; }
        public decimal NetPayroll { get; set; }

        public int ActiveEmployees { get; set; }
        public int EmployeesOnLeaveToday { get; set; }
        public int PendingLoans { get; set; }

        public int PresentToday { get; set; }
        public int AbsentToday { get; set; }
        public int LeaveToday { get; set; }

        public List<LeaveRequest> PendingLeavesList { get; set; } = new List<LeaveRequest>();
        public List<string> AIAlertsList { get; set; } = new List<string>();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadDashboardData();

                // Bind literals with formatted data
                litTotalEmployeesPaid.Text = TotalEmployeesPaid.ToString();
                litTotalPayrollCost.Text = "₹" + TotalPayrollCost.ToString("N2");
                litTotalDeductions.Text = "₹" + TotalDeductions.ToString("N2");
                litNetPayroll.Text = "₹" + NetPayroll.ToString("N2");

                litActiveEmployees.Text = ActiveEmployees.ToString();
                litEmployeesOnLeaveToday.Text = EmployeesOnLeaveToday.ToString();
                litPendingLoans.Text = PendingLoans.ToString();

                litPresentToday.Text = PresentToday.ToString();
                litAbsentToday.Text = AbsentToday.ToString();
                litLeaveToday.Text = LeaveToday.ToString();

                // Bind Pending Leaves Repeater
                litPendingLeavesCount.Text = PendingLeavesList.Count.ToString();
                rptPendingLeaves.DataSource = PendingLeavesList;
                rptPendingLeaves.DataBind();

                // Bind AI Alerts Repeater
                litAIAlertsCount.Text = AIAlertsList.Count.ToString();
                var alertsWithUrls = AIAlertsList.ConvertAll(alert => new
                {
                    AlertMessage = alert,
                    Url = "Alerts.aspx" // or customize URLs as needed
                });
                rptAIAlerts.DataSource = alertsWithUrls;
                rptAIAlerts.DataBind();
            }
        }

        // Load dashboard data from database
        private void LoadDashboardData()
        {
            string conStr = ConfigurationManager.ConnectionStrings["PayrollSystemDB"].ConnectionString;

            using (SqlConnection con = new SqlConnection(conStr))
            {
                con.Open();

                // Example: Total Employees Paid & Payroll overview
                using (SqlCommand cmd = new SqlCommand(@"
                    SELECT 
                        COUNT(DISTINCT EmployeeID) AS TotalEmployeesPaid,
                        SUM(GrossSalary) AS TotalPayrollCost,
                        SUM(TotalDeductions) AS TotalDeductions,
                        SUM(NetSalary) AS NetPayroll
                    FROM Payrolls
                    WHERE PayrollYear = YEAR(GETDATE()) AND PayrollMonth = MONTH(GETDATE())", con))
                {
                    using (SqlDataReader rdr = cmd.ExecuteReader())
                    {
                        if (rdr.Read())
                        {
                            TotalEmployeesPaid = rdr["TotalEmployeesPaid"] != DBNull.Value ? Convert.ToInt32(rdr["TotalEmployeesPaid"]) : 0;
                            TotalPayrollCost = rdr["TotalPayrollCost"] != DBNull.Value ? Convert.ToDecimal(rdr["TotalPayrollCost"]) : 0m;
                            TotalDeductions = rdr["TotalDeductions"] != DBNull.Value ? Convert.ToDecimal(rdr["TotalDeductions"]) : 0m;
                            NetPayroll = rdr["NetPayroll"] != DBNull.Value ? Convert.ToDecimal(rdr["NetPayroll"]) : 0m;
                        }
                    }
                }

                // Employee status (Active, On Leave, Pending Loans)
                using (SqlCommand cmd = new SqlCommand(@"
                    SELECT 
                        (SELECT COUNT(*) FROM Employees) AS ActiveEmployees,
                        (SELECT COUNT(*) FROM Attendance WHERE AttendanceDate = CAST(GETDATE() AS DATE) AND Status = 'Leave') AS OnLeaveToday,
                        (SELECT COUNT(*) FROM Loans WHERE Balance > 0) AS PendingLoans", con))
                {
                    using (SqlDataReader rdr = cmd.ExecuteReader())
                    {
                        if (rdr.Read())
                        {
                            ActiveEmployees = rdr["ActiveEmployees"] != DBNull.Value ? Convert.ToInt32(rdr["ActiveEmployees"]) : 0;
                            EmployeesOnLeaveToday = rdr["OnLeaveToday"] != DBNull.Value ? Convert.ToInt32(rdr["OnLeaveToday"]) : 0;
                            PendingLoans = rdr["PendingLoans"] != DBNull.Value ? Convert.ToInt32(rdr["PendingLoans"]) : 0;
                        }
                    }
                }

                // Attendance snapshot (Present, Absent, Leave)
                using (SqlCommand cmd = new SqlCommand(@"
                    SELECT 
                        SUM(CASE WHEN Status = 'Present' THEN 1 ELSE 0 END) AS PresentCount,
                        SUM(CASE WHEN Status = 'Absent' THEN 1 ELSE 0 END) AS AbsentCount,
                        SUM(CASE WHEN Status = 'Leave' THEN 1 ELSE 0 END) AS LeaveCount
                    FROM Attendance
                    WHERE AttendanceDate = CAST(GETDATE() AS DATE)", con))
                {
                    using (SqlDataReader rdr = cmd.ExecuteReader())
                    {
                        if (rdr.Read())
                        {
                            PresentToday = rdr["PresentCount"] != DBNull.Value ? Convert.ToInt32(rdr["PresentCount"]) : 0;
                            AbsentToday = rdr["AbsentCount"] != DBNull.Value ? Convert.ToInt32(rdr["AbsentCount"]) : 0;
                            LeaveToday = rdr["LeaveCount"] != DBNull.Value ? Convert.ToInt32(rdr["LeaveCount"]) : 0;
                        }
                    }
                }

                // Pending leave requests list
                using (SqlCommand cmd = new SqlCommand(@"
                    SELECT L.LeaveID, E.FirstName + ' ' + E.LastName AS EmployeeName, L.FromDate, L.ToDate, L.LeaveType 
                    FROM Leaves L
                    INNER JOIN Employees E ON L.EmployeeID = E.EmployeeID
                    WHERE L.Status = 'Pending'
                    ORDER BY L.FromDate DESC", con))
                {
                    using (SqlDataReader rdr = cmd.ExecuteReader())
                    {
                        PendingLeavesList.Clear();
                        while (rdr.Read())
                        {
                            PendingLeavesList.Add(new LeaveRequest
                            {
                                LeaveID = Convert.ToInt32(rdr["LeaveID"]),
                                EmployeeName = rdr["EmployeeName"].ToString(),
                                FromDate = Convert.ToDateTime(rdr["FromDate"]),
                                ToDate = Convert.ToDateTime(rdr["ToDate"]),
                                LeaveType = rdr["LeaveType"].ToString()
                            });
                        }
                    }
                }

                // AI Alerts (hardcoded or from DB)
                AIAlertsList.Clear();
                AIAlertsList.Add("Payroll anomaly detected for Employee ID #45");
                AIAlertsList.Add("Document expiry alert: Tax form expired for Employee #89");
                AIAlertsList.Add("Multiple failed login attempts detected");
            }
        }

        // Calculate days of leave for UI display
        public int GetLeaveDays(object fromDateObj, object toDateObj)
        {
            DateTime fromDate = Convert.ToDateTime(fromDateObj);
            DateTime toDate = Convert.ToDateTime(toDateObj);
            return (toDate - fromDate).Days + 1;
        }

        // Handle Approve/Reject leave requests commands
        protected void LeaveRequest_Command(object sender, CommandEventArgs e)
        {
            int leaveID = Convert.ToInt32(e.CommandArgument);
            string newStatus = e.CommandName == "Approve" ? "Approved" : "Rejected";

            string conStr = ConfigurationManager.ConnectionStrings["PayrollSystemDB"].ConnectionString;
            using (SqlConnection con = new SqlConnection(conStr))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("UPDATE Leaves SET Status = @Status WHERE LeaveID = @LeaveID", con))
                {
                    cmd.Parameters.AddWithValue("@Status", newStatus);
                    cmd.Parameters.AddWithValue("@LeaveID", leaveID);
                    cmd.ExecuteNonQuery();
                }
            }

            // Reload data and rebind after update
            LoadDashboardData();

            litPendingLeavesCount.Text = PendingLeavesList.Count.ToString();
            rptPendingLeaves.DataSource = PendingLeavesList;
            rptPendingLeaves.DataBind();
        }

        // Quick Actions Handlers (just example redirect)
        protected void AddEmployee_Click(object sender, EventArgs e) => Response.Redirect("AddEmploye.aspx");
        protected void RunPayroll_Click(object sender, EventArgs e) => Response.Redirect("Payroll.aspx");
        protected void CreateReport_Click(object sender, EventArgs e) => Response.Redirect("Reports.aspx");
        protected void ManageUsers_Click(object sender, EventArgs e) => Response.Redirect("ManageUsers.aspx");
        protected void OpenReports_Click(object sender, EventArgs e) => Response.Redirect("Reports.aspx");
        protected void OpenSettings_Click(object sender, EventArgs e) => Response.Redirect("Settings.aspx");
    }

    // Helper class for leave requests
    public class LeaveRequest
    {
        public int LeaveID { get; set; }
        public string EmployeeName { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public string LeaveType { get; set; }
    }
}
