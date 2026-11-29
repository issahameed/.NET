using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

public partial class _Default : System.Web.UI.Page
{
    private readonly string connStr =
        ConfigurationManager.ConnectionStrings["SimpleDB"].ConnectionString;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack) return;

        LoadStatistics();
        rptBranches.DataSource = GetTable(
            "SELECT Branch, " +
            "       COUNT(*) AS TotalStudents, " +
            "       SUM(CASE WHEN IsPlaced = 1 THEN 1 ELSE 0 END) AS PlacedStudents, " +
            "       SUM(CASE WHEN IsPlaced = 1 THEN 1 ELSE 0 END) * 100.0 / COUNT(*) AS PlacedPercent " +
            "FROM Students GROUP BY Branch ORDER BY Branch");
        rptBranches.DataBind();

        rptStudents.DataSource = GetTable(
            "SELECT S.Name, S.RollNo, S.Branch, P.Company, P.Salary, " +
            "       CASE WHEN P.Company IS NULL THEN 'Waiting' ELSE 'Placed' END AS Status " +
            "FROM Students S LEFT JOIN Placements P ON P.StudentId = S.StudentId " +
            "ORDER BY S.Name");
        rptStudents.DataBind();
    }

    // reads all the dashboard numbers in one round trip
    private void LoadStatistics()
    {
        string sql =
            "SELECT (SELECT COUNT(*) FROM Students), " +
            "       (SELECT COUNT(*) FROM Students WHERE IsPlaced = 1), " +
            "       (SELECT ISNULL(MAX(Salary), 0) FROM Placements), " +
            "       (SELECT ISNULL(AVG(Salary), 0) FROM Placements)";

        using (SqlConnection con = new SqlConnection(connStr))
        using (SqlCommand cmd = new SqlCommand(sql, con))
        {
            con.Open();
            using (SqlDataReader rd = cmd.ExecuteReader())
            {
                if (!rd.Read()) return;

                int registered = rd.GetInt32(0);
                int placed = rd.GetInt32(1);
                decimal top = Convert.ToDecimal(rd[2]);
                decimal avg = Convert.ToDecimal(rd[3]);

                lblStudentCount.Text = registered.ToString();
                lblPlacedCount.Text = placed.ToString();
                lblWaitingCount.Text = (registered - placed).ToString();
                lblRate.Text = (registered == 0 ? 0.0 : placed * 100.0 / registered).ToString("F1") + "%";
                lblTopPackage.Text = top.ToString("F2") + " LPA";
                lblAvgPackage.Text = avg.ToString("F2") + " LPA";
            }
        }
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
