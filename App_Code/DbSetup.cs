using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Text.RegularExpressions;
using System.Web.Hosting;

// Creates the database tables and inserts sample data only into an empty product table.
public static class DbSetup
{
    public static void Run()
    {
        try
        {
            string path = HostingEnvironment.MapPath("~/App_Data/Lova.sql");
            if (path == null || !File.Exists(path)) return;

            SqlConnectionStringBuilder b = new SqlConnectionStringBuilder(
                ConfigurationManager.ConnectionStrings["LovaConn"].ConnectionString);
            b.InitialCatalog = "master";
            b.ConnectTimeout = 30;

            string script = File.ReadAllText(path);
            string[] batches = Regex.Split(script, @"^\s*GO\s*$", RegexOptions.Multiline | RegexOptions.IgnoreCase);

            using (SqlConnection c = new SqlConnection(b.ConnectionString))
            {
                c.Open();
                foreach (string batch in batches)
                {
                    if (string.IsNullOrWhiteSpace(batch)) continue;
                    using (SqlCommand cmd = new SqlCommand(batch, c))
                    {
                        cmd.CommandTimeout = 60;
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            DisablePublishedDefaultAdmin();
        }
        catch (Exception)
        {
            // The pages show a friendly message if the database is unreachable.
        }
    }

    // Older installs received a publicly documented admin password. Disable only that
    // exact credential, preserving the user row and all historical order references.
    static void DisablePublishedDefaultAdmin()
    {
        DataTable account = Db.Query("SELECT UserId,PasswordHash,Salt FROM dbo.Users " +
            "WHERE Email=@e AND [Role]='Admin'", new SqlParameter("@e", "admin@lova.com"));
        if (account.Rows.Count != 1) return;
        DataRow row = account.Rows[0];
        if (!PasswordHasher.Verify("Admin@123", Convert.ToString(row["Salt"]), Convert.ToString(row["PasswordHash"]))) return;

        string salt = PasswordHasher.NewSalt();
        string unusablePassword = Guid.NewGuid().ToString("N") + "X9!";
        Db.Run("UPDATE dbo.Users SET [Role]='Customer',PasswordHash=@h,Salt=@s WHERE UserId=@i",
            new SqlParameter("@h", PasswordHasher.Hash(unusablePassword, salt)),
            new SqlParameter("@s", salt), new SqlParameter("@i", Convert.ToInt32(row["UserId"])));
    }
}
