using System;
using System.Configuration;
using System.Data.SqlClient;

public static class DbSetup
{
    public static void Run()
    {
        string cs = ConfigurationManager.ConnectionStrings["SimpleDB"].ConnectionString;
        SqlConnectionStringBuilder b = new SqlConnectionStringBuilder(cs);
        string db = b.InitialCatalog;
        b.InitialCatalog = "master";

        using (SqlConnection con = new SqlConnection(b.ConnectionString))
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("IF DB_ID(@n) IS NULL EXEC('CREATE DATABASE [' + @n + ']')", con);
            cmd.Parameters.AddWithValue("@n", db);
            cmd.ExecuteNonQuery();
        }

        string tables = @"
IF OBJECT_ID('dbo.Students') IS NULL
CREATE TABLE dbo.Students(
    StudentId INT PRIMARY KEY,
    RollNo    VARCHAR(20)  NOT NULL,
    Name      VARCHAR(100) NOT NULL,
    Branch    VARCHAR(20)  NOT NULL,
    IsPlaced  BIT NOT NULL DEFAULT 0);

IF OBJECT_ID('dbo.Placements') IS NULL
CREATE TABLE dbo.Placements(
    PlacementId INT PRIMARY KEY,
    StudentId   INT NOT NULL UNIQUE REFERENCES dbo.Students(StudentId),
    Company     VARCHAR(100) NOT NULL,
    Role        VARCHAR(100) NOT NULL,
    Salary      DECIMAL(6,2) NOT NULL);";

        string data = @"
IF NOT EXISTS (SELECT 1 FROM dbo.Students)
BEGIN
INSERT INTO dbo.Students VALUES
(1,'MU101','Rahul Sharma','CE',1),
(2,'MU102','Priya Patel','CE',1),
(3,'MU103','Amit Joshi','CE',0),
(4,'MU104','Sneha Rathod','IT',1),
(5,'MU105','Vivek Parmar','IT',0),
(6,'MU106','Kavya Trivedi','IT',1),
(7,'MU107','Harsh Bhatt','EC',0),
(8,'MU108','Nisha Dave','EC',1),
(9,'MU109','Om Chauhan','EC',0),
(10,'MU110','Tejal Shah','CE',1);

INSERT INTO dbo.Placements VALUES
(1,1,'Zoho','Software Developer',8.50),
(2,2,'Infosys','Systems Engineer',4.50),
(3,4,'Capgemini','Analyst',4.20),
(4,6,'TCS','Digital Engineer',7.00),
(5,8,'Bosch','Embedded Engineer',5.80),
(6,10,'Infosys','Power Programmer',9.00);
END";

        using (SqlConnection con = new SqlConnection(cs))
        {
            con.Open();
            new SqlCommand(tables, con).ExecuteNonQuery();
            new SqlCommand(data, con).ExecuteNonQuery();
        }
    }
}
