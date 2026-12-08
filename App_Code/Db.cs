using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

public static class Db
{
    public static string ConnectionString
    {
        get
        {
            string fromEnvironment = Environment.GetEnvironmentVariable("LOVA_SQL_CONNECTION_STRING");
            if (!string.IsNullOrWhiteSpace(fromEnvironment)) return fromEnvironment;
            ConnectionStringSettings setting = ConfigurationManager.ConnectionStrings["LovaConn"];
            if (setting == null || string.IsNullOrWhiteSpace(setting.ConnectionString))
                throw new ConfigurationErrorsException("The LovaConn database connection is not configured.");
            return setting.ConnectionString;
        }
    }

    public static DataTable Query(string sql, params SqlParameter[] p)
    {
        using (SqlConnection c = new SqlConnection(ConnectionString))
        using (SqlCommand cmd = new SqlCommand(sql, c))
        {
            cmd.Parameters.AddRange(p);
            DataTable t = new DataTable();
            new SqlDataAdapter(cmd).Fill(t);
            return t;
        }
    }

    public static int Run(string sql, params SqlParameter[] p)
    {
        using (SqlConnection c = new SqlConnection(ConnectionString))
        using (SqlCommand cmd = new SqlCommand(sql, c))
        {
            cmd.Parameters.AddRange(p);
            c.Open();
            return cmd.ExecuteNonQuery();
        }
    }
}
