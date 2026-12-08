<%@ Application Language="C#" %>
<script runat="server">
    void Application_Start(object sender, EventArgs e)
    {
        DbSetup.Run();
    }

    // Resolve the current role from the account record on each request so role changes
    // and deleted accounts take effect immediately, even when a remember-me cookie exists.
    void Application_PostAuthenticateRequest(object sender, EventArgs e)
    {
        HttpCookie c = Request.Cookies[System.Web.Security.FormsAuthentication.FormsCookieName];
        if (c == null || string.IsNullOrEmpty(c.Value)) return;
        try
        {
            System.Web.Security.FormsAuthenticationTicket t = System.Web.Security.FormsAuthentication.Decrypt(c.Value);
            if (t == null || t.Expired) return;

            System.Data.DataTable account = Db.Query("SELECT [Role] FROM Users WHERE Email = @e",
                new System.Data.SqlClient.SqlParameter("@e", t.Name));
            if (account.Rows.Count != 1)
            {
                System.Web.Security.FormsAuthentication.SignOut();
                Context.User = new System.Security.Principal.GenericPrincipal(
                    new System.Security.Principal.GenericIdentity(String.Empty), new string[0]);
                return;
            }

            string role = String.Equals(Convert.ToString(account.Rows[0]["Role"]), "Admin", StringComparison.OrdinalIgnoreCase)
                ? "Admin" : "Customer";
            Context.User = new System.Security.Principal.GenericPrincipal(
                new System.Web.Security.FormsIdentity(t), new string[] { role });
        }
        catch (Exception)
        {
            // Database trouble must never preserve stale administrator privileges.
            try
            {
                System.Web.Security.FormsAuthenticationTicket t = System.Web.Security.FormsAuthentication.Decrypt(c.Value);
                if (t != null && !t.Expired)
                    Context.User = new System.Security.Principal.GenericPrincipal(
                        new System.Web.Security.FormsIdentity(t), new string[0]);
            }
            catch (Exception) { }
        }
    }
</script>
