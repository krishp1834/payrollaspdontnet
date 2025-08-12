<%@ Page Title="View Employee" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ViewEmployee.aspx.cs" Inherits="payrollweb.Admin.ViewEmployee" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <style>
        /* Container panel styling */
        #<%= pnlEmployee.ClientID %> {
            max-width: 600px;
            margin: 30px auto;
            background: #f9f9f9;
            border-radius: 10px;
            box-shadow: 0 4px 12px rgba(0,0,0,0.1);
            padding: 25px 30px;
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
            color: #333;
        }

        /* Form table layout */
        table {
            width: 100%;
            border-collapse: separate;
            border-spacing: 0 12px;
        }

        /* Label cells */
        td:first-child {
            font-weight: 600;
            padding-right: 15px;
            vertical-align: middle;
            width: 40%;
            color: #444;
        }

        /* Input cells */
        td:last-child {
            width: 60%;
        }

        /* Inputs styling */
        input[type="text"], select, asp\\:TextBox {
            width: 100%;
            padding: 10px 12px;
            border: 1.8px solid #ccc;
            border-radius: 6px;
            font-size: 15px;
            transition: border-color 0.3s ease;
        }

        input[type="text"]:focus, select:focus, asp\\:TextBox:focus {
            border-color: #007bff;
            outline: none;
            box-shadow: 0 0 8px rgba(0,123,255,0.3);
        }

        /* Update button */
        #<%= btnUpdate.ClientID %> {
            background-color: #007bff;
            border: none;
            color: white;
            font-weight: 600;
            padding: 12px 24px;
            font-size: 16px;
            border-radius: 8px;
            cursor: pointer;
            transition: background-color 0.3s ease;
            width: 100%;
            box-sizing: border-box;
        }

        #<%= btnUpdate.ClientID %>:hover {
            background-color: #0056b3;
        }

        /* Page heading */
        h2 {
            text-align: center;
            font-weight: 700;
            color: #007bff;
            margin-bottom: 25px;
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
        }

        /* Message label styling */
        #<%= lblMessage.ClientID %> {
            display: block;
            text-align: center;
            margin-bottom: 15px;
            font-size: 14px;
            font-weight: 600;
        }

        /* Responsive tweaks */
        @media (max-width: 650px) {
            #<%= pnlEmployee.ClientID %> {
                padding: 20px 15px;
            }

            td:first-child {
                width: 100%;
                padding-bottom: 6px;
            }

            td:last-child {
                width: 100%;
            }

            table, tr, td {
                display: block;
                width: 100%;
            }

            #<%= btnUpdate.ClientID %> {
                font-size: 14px;
                padding: 10px;
            }
        }
    </style>

    <h2>View / Edit Employee</h2>
    <asp:Label ID="lblMessage" runat="server" ForeColor="Red"></asp:Label>

    <asp:Panel ID="pnlEmployee" runat="server" Visible="false">
        <table>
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
                    <asp:Button ID="btnUpdate" runat="server" Text="Update" OnClick="btnUpdate_Click" />
                </td>
            </tr>
        </table>
    </asp:Panel>

</asp:Content>
