using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

public partial class AdminPage : SecurePage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        // Web.config already restricts this page to the Admin role; this is a second check.
        if (!Request.IsAuthenticated || !User.IsInRole("Admin"))
        {
            Response.Redirect(Request.IsAuthenticated ? "~/Default.aspx" : "~/Login.aspx");
            return;
        }
        if (!IsPostBack) BindAll();
    }

    protected bool IsSelf(object email)
    {
        return string.Equals(Convert.ToString(email), User.Identity.Name, StringComparison.OrdinalIgnoreCase);
    }

    void BindAll()
    {
        try
        {
            DataTable s = Db.Query(
                "SELECT (SELECT COUNT(*) FROM Users) AS U, " +
                "(SELECT COUNT(*) FROM Users WHERE [Role] = 'Admin') AS A, " +
                "(SELECT COUNT(*) FROM Products) AS P, " +
                "(SELECT COUNT(*) FROM ContactMessages) AS M, " +
                "(SELECT COUNT(*) FROM Subscribers) AS S, " +
                "(SELECT COUNT(*) FROM Orders) AS O");
            lblUsers.Text = s.Rows[0]["U"].ToString();
            lblAdmins.Text = s.Rows[0]["A"].ToString();
            lblProducts.Text = s.Rows[0]["P"].ToString();
            lblMessages.Text = s.Rows[0]["M"].ToString();
            lblSubs.Text = s.Rows[0]["S"].ToString();
            lblOrders.Text = s.Rows[0]["O"].ToString();

            DataTable orders = Db.Query("SELECT TOP 20 OrderId,CustomerName,Email,Phone,AddressLine,City,State,PostalCode,PaymentMethod,OrderStatus,TotalAmount,CreatedAt " +
                "FROM Orders ORDER BY CreatedAt DESC");
            orders.Columns.Add("ItemsSummary", typeof(string));
            Dictionary<int, List<string>> orderLines = new Dictionary<int, List<string>>();
            DataTable items = Db.Query("SELECT OrderId,ProductName,Quantity FROM OrderItems WHERE OrderId IN " +
                "(SELECT TOP 20 OrderId FROM Orders ORDER BY CreatedAt DESC) ORDER BY OrderId DESC,ProductName");
            foreach (DataRow item in items.Rows)
            {
                int id = Convert.ToInt32(item["OrderId"]);
                if (!orderLines.ContainsKey(id)) orderLines[id] = new List<string>();
                orderLines[id].Add(Convert.ToString(item["ProductName"]) + " x" + Convert.ToString(item["Quantity"]));
            }
            foreach (DataRow order in orders.Rows)
            {
                int id = Convert.ToInt32(order["OrderId"]);
                List<string> lines;
                order["ItemsSummary"] = orderLines.TryGetValue(id, out lines) ? string.Join(", ", lines.ToArray()) : "Order items";
            }
            rptOrders.DataSource = orders;
            rptOrders.DataBind();
            lblNoOrders.Visible = orders.Rows.Count == 0;

            rptUsers.DataSource = Db.Query("SELECT UserId, FullName, Email, [Role], CreatedAt FROM Users ORDER BY CreatedAt DESC");
            rptUsers.DataBind();

            DataTable m = Db.Query("SELECT TOP 20 FullName, Email, Subject, Message, CreatedAt FROM ContactMessages ORDER BY CreatedAt DESC");
            rptMsgs.DataSource = m; rptMsgs.DataBind();
            lblNoMsgs.Visible = m.Rows.Count == 0;

            DataTable b = Db.Query("SELECT TOP 20 Email, CreatedAt FROM Subscribers ORDER BY CreatedAt DESC");
            rptSubs.DataSource = b; rptSubs.DataBind();
            lblNoSubs.Visible = b.Rows.Count == 0;
        }
        catch (Exception)
        {
            lblMsg.Text = "Could not load data. Check the database connection string in Web.config.";
        }
    }

    protected void rptUsers_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        int id;
        if (!int.TryParse(Convert.ToString(e.CommandArgument), out id)) return;
        try
        {
            DataTable t = Db.Query("SELECT Email, [Role] FROM Users WHERE UserId = @i", new SqlParameter("@i", id));
            if (t.Rows.Count == 0) return;
            string email = t.Rows[0]["Email"].ToString();
            string role = t.Rows[0]["Role"].ToString();
            if (IsSelf(email))
            {
                lblMsg.Text = "You cannot change or delete your own account.";
                return;
            }
            if (e.CommandName == "toggle")
            {
                if (role == "Admin" && AdminCount() <= 1)
                {
                    lblMsg.Text = "At least one administrator must remain active.";
                    return;
                }
                string newRole = role == "Admin" ? "Customer" : "Admin";
                Db.Run("UPDATE Users SET [Role] = @r WHERE UserId = @i", new SqlParameter("@r", newRole), new SqlParameter("@i", id));
                lblMsg.Text = Server.HtmlEncode(email) + " is now " + Server.HtmlEncode(newRole) + ". Their access updates immediately.";
            }
            else if (e.CommandName == "remove")
            {
                if (role == "Admin" && AdminCount() <= 1)
                {
                    lblMsg.Text = "You cannot delete the last administrator.";
                    return;
                }
                Db.Run("DELETE FROM Users WHERE UserId = @i", new SqlParameter("@i", id));
                lblMsg.Text = Server.HtmlEncode(email) + " was deleted.";
            }
        }
        catch (Exception)
        {
            lblMsg.Text = "That action could not be completed.";
        }
        BindAll();
    }

    static int AdminCount()
    {
        DataTable count = Db.Query("SELECT COUNT(*) FROM dbo.Users WHERE [Role]='Admin'");
        return Convert.ToInt32(count.Rows[0][0]);
    }
}
