<%@ Page Title="Add Employee" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="AddEmploye.aspx.cs" Inherits="payrollweb.Admin.AddEmploye" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <h2>Add New Employee</h2>

    <asp:Label ID="lblMessage" runat="server" ForeColor="Red"></asp:Label>

    <asp:Panel ID="pnlAddEmployee" runat="server">
        <table style="max-width:600px;">
            <tr>
                <td>First Name:</td>
                <td><asp:TextBox ID="txtFirstName" runat="server" CssClass="form-control" /></td>
            </tr>
            <tr>
                <td>Last Name:</td>
                <td><asp:TextBox ID="txtLastName" runat="server" CssClass="form-control" /></td>
            </tr>
            <tr>
                <td>Date of Birth:</td>
                <td><asp:TextBox ID="txtDOB" runat="server" CssClass="form-control" placeholder="yyyy-MM-dd" /></td>
            </tr>
            <tr>
                <td>Email:</td>
                <td><asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" /></td>
            </tr>
            <tr>
                <td>Phone:</td>
                <td><asp:TextBox ID="txtPhone" runat="server" CssClass="form-control" /></td>
            </tr>
            <tr>
                <td>Department:</td>
                <td>
                    <asp:DropDownList ID="ddlDepartment" runat="server" CssClass="form-control" />
                </td>
            </tr>
            <tr>
                <td>Designation:</td>
                <td>
                    <asp:DropDownList ID="ddlDesignation" runat="server" CssClass="form-control" />
                </td>
            </tr>
            <tr>
                <td>Joining Date:</td>
                <td><asp:TextBox ID="txtJoiningDate" runat="server" CssClass="form-control" placeholder="yyyy-MM-dd" /></td>
            </tr>
            <tr>
                <td>Bank Account:</td>
                <td><asp:TextBox ID="txtBankAccount" runat="server" CssClass="form-control" /></td>
            </tr>
            <tr>
                <td colspan="2" style="padding-top:15px;">
                    <asp:Button ID="btnAddEmployee" runat="server" Text="Add Employee" OnClick="btnAddEmployee_Click" />
                </td>
            </tr>
        </table>
    </asp:Panel>

</asp:Content>
