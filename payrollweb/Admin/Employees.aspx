<%@ Page Title="Employees" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Employees.aspx.cs" Inherits="payrollweb.Admin.Employees_aspx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container-fluid pt-3">

        <!-- Toolbar -->
        <div class="d-flex justify-content-between mb-3">
            <div>
                <asp:Button ID="btnAddNew" runat="server" CssClass="btn btn-success" Text="➕ Add New" OnClick="btnAddNew_Click"  />
                <asp:FileUpload ID="fileUpload" runat="server" CssClass="form-control d-inline-block" Style="width:200px" />
                <asp:Button ID="btnImport" runat="server" CssClass="btn btn-outline-info" Text="⭳ Import" OnClick="btnImport_Click" />
                <asp:Button ID="btnExport" runat="server" CssClass="btn btn-outline-success" Text="⭮ Export" OnClick="btnExport_Click" />
            </div>
            <div>
                <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control d-inline-block" Width="250" placeholder="Search by name/code"></asp:TextBox>
                <asp:Button ID="btnSearch" runat="server" CssClass="btn btn-secondary" Text="🔍" OnClick="btnSearch_Click" />
                <asp:Button ID="btnRefresh" runat="server" CssClass="btn btn-warning" Text="↻" OnClick="btnRefresh_Click" />
            </div>
        </div>

        <!-- Filters -->
        <div class="card p-3 mb-3">
            <div class="row">
                <div class="col-md-3">
                    <label>Department</label>
                    <asp:DropDownList ID="ddlDept" runat="server" CssClass="form-select"></asp:DropDownList>
                </div>
                <div class="col-md-3">
                    <label>Designation</label>
                    <asp:DropDownList ID="ddlDesig" runat="server" CssClass="form-select"></asp:DropDownList>
                </div>
                <div class="col-md-3">
                    <label>Status</label>
                    <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-select">
                        <asp:ListItem Text="-- All --" Value="" />
                        <asp:ListItem Text="Active" Value="Active" />
                        <asp:ListItem Text="Resigned" Value="Resigned" />
                        <asp:ListItem Text="On Leave" Value="On Leave" />
                    </asp:DropDownList>
                </div>
            </div>
        </div>

        <!-- Employee Grid -->
        <asp:GridView ID="gvEmployees" runat="server" CssClass="table table-striped"
            AutoGenerateColumns="False" OnRowCommand="gvEmployees_RowCommand">
            <Columns>
                <asp:BoundField DataField="EmployeeID" HeaderText="Code" />
                <asp:BoundField DataField="FullName" HeaderText="Name" />
                <asp:BoundField DataField="DeptName" HeaderText="Department"/>
                <asp:BoundField DataField="Title" HeaderText="Designation"/>
                <asp:BoundField DataField="JoiningDate" HeaderText="Join" DataFormatString="{0:dd-MM-yyyy}"/>
                <asp:BoundField DataField="Phone" HeaderText="Phone"/>
                <asp:BoundField DataField="Email" HeaderText="Email"/>
                <asp:BoundField DataField="Status" HeaderText="Status"/>
                <asp:TemplateField HeaderText="Actions">
                    <ItemTemplate>
                        <asp:LinkButton ID="lnkView" Text="View" CommandName="View" CommandArgument='<%# Eval("EmployeeID") %>' CssClass="btn btn-sm btn-outline-primary" runat="server"></asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>
