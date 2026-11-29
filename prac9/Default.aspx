<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="_Default" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Training &amp; Placement Dashboard</title>
</head>
<body>
<form id="frmDashboard" runat="server">

    <h1>Training &amp; Placement Cell - Dashboard</h1>
    <hr />

    <fieldset>
        <legend><b>Placement Statistics</b></legend>
        <ul>
            <li>Registered students : <b><asp:Label ID="lblStudentCount" runat="server" /></b></li>
            <li>Students placed : <b><asp:Label ID="lblPlacedCount" runat="server" /></b></li>
            <li>Students waiting : <b><asp:Label ID="lblWaitingCount" runat="server" /></b></li>
            <li>Placement rate : <b><asp:Label ID="lblRate" runat="server" /></b></li>
            <li>Top package : <b><asp:Label ID="lblTopPackage" runat="server" /></b></li>
            <li>Average package : <b><asp:Label ID="lblAvgPackage" runat="server" /></b></li>
        </ul>
    </fieldset>

    <br />

    <fieldset>
        <legend><b>Branch-wise Report</b></legend>
        <asp:Repeater ID="rptBranches" runat="server">
            <HeaderTemplate>
                <table border="2" cellpadding="6" cellspacing="0">
                    <tr>
                        <th>Sr.</th>
                        <th>Branch</th>
                        <th>Students</th>
                        <th>Placed</th>
                        <th>Placed (%)</th>
                    </tr>
            </HeaderTemplate>
            <ItemTemplate>
                    <tr>
                        <td><%# Container.ItemIndex + 1 %></td>
                        <td><%# Eval("Branch") %></td>
                        <td align="center"><%# Eval("TotalStudents") %></td>
                        <td align="center"><%# Eval("PlacedStudents") %></td>
                        <td align="right"><%# Eval("PlacedPercent", "{0:F1}") %> %</td>
                    </tr>
            </ItemTemplate>
            <FooterTemplate>
                </table>
            </FooterTemplate>
        </asp:Repeater>
    </fieldset>

    <br />

    <fieldset>
        <legend><b>Student Directory (A to Z)</b></legend>
        <asp:Repeater ID="rptStudents" runat="server">
            <HeaderTemplate>
                <table border="2" cellpadding="6" cellspacing="0">
                    <tr>
                        <th>Sr.</th>
                        <th>Student</th>
                        <th>Roll No</th>
                        <th>Branch</th>
                        <th>Status</th>
                        <th>Recruiter</th>
                        <th>Package</th>
                    </tr>
            </HeaderTemplate>
            <ItemTemplate>
                    <tr>
                        <td><%# Container.ItemIndex + 1 %></td>
                        <td><%# Eval("Name") %></td>
                        <td><%# Eval("RollNo") %></td>
                        <td><%# Eval("Branch") %></td>
                        <td><%# Eval("Status") %></td>
                        <td><%# Eval("Company") == DBNull.Value ? "--" : Eval("Company") %></td>
                        <td align="right"><%# Eval("Salary") == DBNull.Value ? "--" : string.Format("{0:F2} LPA", Eval("Salary")) %></td>
                    </tr>
            </ItemTemplate>
            <FooterTemplate>
                </table>
            </FooterTemplate>
        </asp:Repeater>
    </fieldset>

    <hr />
    <h4><a href="Companies.aspx">&raquo; View Recruiter-wise Details</a></h4>

</form>
</body>
</html>
