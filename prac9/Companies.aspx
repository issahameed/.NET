<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Companies.aspx.cs" Inherits="Companies" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Recruiter-wise Placements</title>
</head>
<body>
<form id="frmCompanies" runat="server">

    <h1>Recruiters &amp; Selected Students</h1>
    <p><a href="Default.aspx">&laquo; Return to Dashboard</a></p>
    <hr />

    <asp:Repeater ID="rptCompanies" runat="server" OnItemDataBound="rptCompanies_ItemDataBound">
        <ItemTemplate>
            <h2><%# Container.ItemIndex + 1 %>. <u><%# Eval("Company") %></u></h2>
            <p>
                Students hired : <b><%# Eval("Hired") %></b> |
                Highest package : <b><%# Eval("TopSalary", "{0:F2}") %> LPA</b> |
                Average package : <b><%# Eval("AvgSalary", "{0:F2}") %> LPA</b>
            </p>
            <ol>
                <asp:Repeater ID="rptSelected" runat="server">
                    <ItemTemplate>
                        <li>
                            <b><%# Eval("Name") %></b> (<%# Eval("RollNo") %>)
                            - <i><%# Eval("Role") %></i>
                            - <%# Eval("Salary", "{0:F2}") %> LPA
                        </li>
                    </ItemTemplate>
                </asp:Repeater>
            </ol>
            <hr />
        </ItemTemplate>
    </asp:Repeater>

    <h3>Total recruiters : <asp:Label ID="lblCompanyCount" runat="server" /></h3>

</form>
</body>
</html>
