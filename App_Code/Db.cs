using System.Configuration;
using System.Data;
using System.Data.SqlClient;

public static class Db
{
    static string Cs { get { return ConfigurationManager.ConnectionStrings["LovaConn"].ConnectionString; } }

    public static DataTable Query(string sql, params SqlParameter[] p)
    {
        using (SqlConnection c = new SqlConnection(Cs))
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
        using (SqlConnection c = new SqlConnection(Cs))
        using (SqlCommand cmd = new SqlCommand(sql, c))
        {
            cmd.Parameters.AddRange(p);
            c.Open();
            return cmd.ExecuteNonQuery();
        }
    }
}
