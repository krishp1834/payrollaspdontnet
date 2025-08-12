<%@ Page Title="Admin Dashboard" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="adminhome.aspx.cs" Inherits="payrollweb.Admin.adminhome" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container-fluid mt-4">
        <h2 class="mb-4 text-primary fw-bold">Welcome, <strong>Administrator</strong></h2>

        <!-- Quick Actions -->
        <div class="mb-5">
            <h5 class="mb-3">Quick Actions</h5>
            <div class="d-flex flex-wrap gap-3">
                <asp:LinkButton runat="server" CssClass="btn btn-success btn-lg shadow-sm d-flex align-items-center gap-2 px-4" OnClick="AddEmployee_Click">
                    <i class="bi bi-person-plus-fill fs-4"></i> Add Employee
                </asp:LinkButton>
                <asp:LinkButton runat="server" CssClass="btn btn-primary btn-lg shadow-sm d-flex align-items-center gap-2 px-4" OnClick="RunPayroll_Click">
                    <i class="bi bi-cash-stack fs-4"></i> Run Payroll
                </asp:LinkButton>
                <asp:LinkButton runat="server" CssClass="btn btn-info btn-lg shadow-sm d-flex align-items-center gap-2 px-4" OnClick="CreateReport_Click">
                    <i class="bi bi-file-earmark-bar-graph-fill fs-4"></i> Create Report
                </asp:LinkButton>
                <asp:LinkButton runat="server" CssClass="btn btn-warning btn-lg shadow-sm d-flex align-items-center gap-2 px-4 text-dark" OnClick="ManageUsers_Click">
                    <i class="bi bi-people-fill fs-4"></i> Manage Users
                </asp:LinkButton>
            </div>
        </div>

        <!-- Dashboard Cards -->
        <div class="row g-4">
            <!-- Payroll Overview -->
            <div class="col-md-4">
                <div class="card shadow border-primary h-100 rounded-4" style="background: linear-gradient(145deg, #e3f2fd, #bbdefb);">
                    <div class="card-header bg-primary text-white rounded-top-4 d-flex align-items-center justify-content-between">
                        <h5 class="card-title mb-0"><i class="bi bi-wallet2 me-2"></i> Payroll Overview</h5>
                        <span class="badge bg-light text-primary fs-6 fw-semibold">Summary</span>
                    </div>
                    <div class="card-body">
                        <p class="mb-2"><strong>Total Employees Paid:</strong> 
                            <asp:Label ID="litTotalEmployeesPaid" runat="server" CssClass="badge bg-primary fs-6" />
                        </p>
                        <p class="mb-2"><strong>Total Payroll Cost:</strong> 
                            <asp:Label ID="litTotalPayrollCost" runat="server" CssClass="text-success fw-semibold" />
                        </p>
                        <p class="mb-2"><strong>Total Deductions:</strong> 
                            <asp:Label ID="litTotalDeductions" runat="server" CssClass="text-danger fw-semibold" />
                        </p>
                        <p class="mb-3"><strong>Net Payroll:</strong> 
                            <asp:Label ID="litNetPayroll" runat="server" CssClass="text-success fw-semibold" />
                        </p>
                        <a href="Payroll.aspx" class="btn btn-sm btn-outline-primary shadow-sm fw-semibold rounded-pill px-3">
                            View Details <i class="bi bi-arrow-right ms-1"></i>
                        </a>
                    </div>
                </div>
            </div>

            <!-- Employee Status -->
            <div class="col-md-4">
                <div class="card shadow border-success h-100 rounded-4" style="background: linear-gradient(145deg, #e6f4ea, #c8e6c9);">
                    <div class="card-header bg-success text-white rounded-top-4 d-flex align-items-center justify-content-between">
                        <h5 class="card-title mb-0"><i class="bi bi-people-fill me-2"></i> Employee Status</h5>
                        <span class="badge bg-light text-success fs-6 fw-semibold">Current</span>
                    </div>
                    <div class="card-body">
                        <p class="mb-2"><strong>Active Employees:</strong> 
                            <asp:Label ID="litActiveEmployees" runat="server" CssClass="badge bg-success fs-6" />
                        </p>
                        <p class="mb-2"><strong>On Leave Today:</strong> 
                            <asp:Label ID="litEmployeesOnLeaveToday" runat="server" CssClass="badge bg-warning text-dark fs-6" />
                        </p>
                        <p class="mb-3"><strong>Pending Loans:</strong> 
                            <asp:Label ID="litPendingLoans" runat="server" CssClass="badge bg-danger fs-6" />
                        </p>
                        <a href="Employees.aspx" class="btn btn-sm btn-outline-success shadow-sm fw-semibold rounded-pill px-3">
                            Manage Employees <i class="bi bi-arrow-right ms-1"></i>
                        </a>
                    </div>
                </div>
            </div>

            <!-- Attendance Snapshot -->
            <div class="col-md-4">
                <div class="card shadow border-info h-100 rounded-4" style="background: linear-gradient(145deg, #e0f7fa, #b2ebf2);">
                    <div class="card-header bg-info text-white rounded-top-4 d-flex align-items-center justify-content-between">
                        <h5 class="card-title mb-0"><i class="bi bi-calendar-check-fill me-2"></i> Attendance Snapshot</h5>
                        <span class="badge bg-light text-info fs-6 fw-semibold">Today</span>
                    </div>
                    <div class="card-body">
                        <p class="mb-2"><strong>Present Today:</strong> 
                            <asp:Label ID="litPresentToday" runat="server" CssClass="badge bg-info fs-6" />
                        </p>
                        <p class="mb-2"><strong>Absent:</strong> 
                            <asp:Label ID="litAbsentToday" runat="server" CssClass="badge bg-secondary fs-6" />
                        </p>
                        <p class="mb-3"><strong>On Leave:</strong> 
                            <asp:Label ID="litLeaveToday" runat="server" CssClass="badge bg-warning text-dark fs-6" />
                        </p>
                        <a href="Attendance.aspx" class="btn btn-sm btn-outline-info shadow-sm fw-semibold rounded-pill px-3">
                            View Attendance <i class="bi bi-arrow-right ms-1"></i>
                        </a>
                    </div>
                </div>
            </div>
        </div>

        <!-- Second Row -->
        <div class="row g-4 mt-4">
            <!-- Leave Requests -->
            <div class="col-md-6">
                <div class="card shadow border-warning h-100 rounded-4" style="background: linear-gradient(145deg, #fff8e1, #ffecb3);">
                    <div class="card-header bg-warning text-dark rounded-top-4 d-flex align-items-center justify-content-between">
                        <h5 class="card-title mb-0"><i class="bi bi-calendar-x-fill me-2"></i> Pending Leave Requests</h5>
                        <span class="badge bg-dark text-warning fs-6 fw-semibold">
                            <asp:Label ID="litPendingLeavesCount" runat="server" Text="0" />
                            New
                        </span>
                    </div>
                    <div class="card-body" style="max-height: 270px; overflow-y: auto;">
                        <ul class="list-group list-group-flush">
                            <asp:Repeater ID="rptPendingLeaves" runat="server">
                                <ItemTemplate>
                                    <li class="list-group-item d-flex justify-content-between align-items-center">
                                        <%# Eval("EmployeeName") %> - <%# GetLeaveDays(Eval("FromDate"), Eval("ToDate")) %> days (<%# Eval("LeaveType") %>)
                                        <span>
                                            <asp:Button CssClass="btn btn-sm btn-success me-2 rounded-pill shadow-sm" CommandName="Approve" CommandArgument='<%# Eval("LeaveID") %>' Text="Approve" OnCommand="LeaveRequest_Command" />
                                            <asp:Button CssClass="btn btn-sm btn-danger rounded-pill shadow-sm" CommandName="Reject" CommandArgument='<%# Eval("LeaveID") %>' Text="Reject" OnCommand="LeaveRequest_Command" />
                                        </span>
                                    </li>
                                </ItemTemplate>
                            </asp:Repeater>
                        </ul>
                    </div>
                </div>
            </div>

            <!-- AI Alerts -->
            <div class="col-md-6">
                <div class="card shadow border-danger h-100 rounded-4" style="background: linear-gradient(145deg, #ffebee, #ffcdd2);">
                    <div class="card-header bg-danger text-white rounded-top-4 d-flex align-items-center justify-content-between">
                        <h5 class="card-title mb-0"><i class="bi bi-bell-fill me-2"></i> AI Alerts & Notifications</h5>
                        <span class="badge bg-light text-danger fs-6 fw-semibold">
                            <asp:Label ID="litAIAlertsCount" runat="server" Text="0" />
                            New
                        </span>
                    </div>
                    <div class="card-body" style="max-height: 270px; overflow-y: auto;">
                        <ul class="list-group list-group-flush">
                            <asp:Repeater ID="rptAIAlerts" runat="server">
                                <ItemTemplate>
                                    <li class="list-group-item d-flex justify-content-between align-items-center">
                                        <%# Eval("AlertMessage") %>
                                        <asp:HyperLink CssClass="btn btn-sm btn-outline-danger rounded-pill ms-2" NavigateUrl='<%# Eval("Url") %>'>
                                            Review <i class="bi bi-arrow-right"></i>
                                        </asp:HyperLink>
                                    </li>
                                </ItemTemplate>
                            </asp:Repeater>
                        </ul>
                    </div>
                </div>
            </div>
        </div>

        <!-- Footer quick links -->
        <div class="mt-5 d-flex justify-content-end gap-3">
            <asp:LinkButton runat="server" CssClass="btn btn-outline-primary shadow-sm fw-semibold rounded-pill px-4" OnClick="OpenReports_Click">
                <i class="bi bi-bar-chart-line-fill me-2"></i> Reports & Analytics
            </asp:LinkButton>
            <asp:LinkButton runat="server" CssClass="btn btn-outline-secondary shadow-sm fw-semibold rounded-pill px-4" OnClick="OpenSettings_Click">
                <i class="bi bi-gear-fill me-2"></i> Settings & Config
            </asp:LinkButton>
        </div>
    </div>
</asp:Content>
