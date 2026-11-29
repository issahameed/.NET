<%@ Application Language="C#" %>
<script runat="server">
    void Application_Start(object sender, EventArgs e)
    {
        // creates database + sample data on first run
        try { DbSetup.Run(); }
        catch (Exception ex) { Application["DbError"] = ex.Message; }
    }
</script>
