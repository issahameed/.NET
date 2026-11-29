using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

public partial class Companies : System.Web.UI.Page
{
    private readonly string connStr =
        ConfigurationManager.ConnectionStrings["SimpleDB"].ConnectionString;

    private DataTable selectedStudents;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack) return;

        selectedStudents = GetTable(
            "SELECT P.Company, S.Name, S.RollNo, P.Role, P.Salary " +
            "FROM Placements P INNER JOIN Students S ON S.StudentId = P.StudentId " +
            "ORDER BY P.Salary DESC, S.Name");

        DataTable companies = GetTable(
            "SELECT Company, COUNT(*) AS Hired, MAX(Salary) AS TopSalary, AVG(Salary) AS AvgSalary " +
            "FROM Placements GROUP BY Company ORDER BY COUNT(*) DESC, Company");

        rptCompanies.DataSource = companies;
        rptCompanies.DataBind();

        lblCompanyCount.Text = companies.Rows.Count.ToString();
    }

    // fills the inner list of students for every company block
    protected void rptCompanies_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType != ListItemType.Item &&
            e.Item.ItemType != ListItemType.AlternatingItem)
            return;

        DataRowView row = (DataRowView)e.Item.DataItem;
        string company = Convert.ToString(row["Company"]).Replace("'", "''");

        DataView view = new DataView(selectedStudents);
        view.RowFilter = "Company = '" + company + "'";

        Repeater inner = (Repeater)e.Item.FindControl("rptSelected");
        inner.DataSource = view;
        inner.DataBind();
    }

    private DataTable GetTable(string sql)
    {
        DataTable table = new DataTable();
        using (SqlConnection con = new SqlConnection(connStr))
        using (SqlDataAdapter adapter = new SqlDataAdapter(sql, con))
        {
            adapter.Fill(table);
        }
        return table;
    }
}
