using System;
using System.Data.SqlClient;
using System.Web.Security;

public partial class SiteMaster : System.Web.UI.MasterPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        int cartCount = CartService.GetItemCount(Session);
        lblCartCount.Text = cartCount.ToString(System.Globalization.CultureInfo.InvariantCulture);
        lblCartCountM.Text = lblCartCount.Text;
        lblCartCount.Visible = cartCount > 0;
        lblCartCountM.Visible = cartCount > 0;

        bool auth = Request.IsAuthenticated;
        phAnon.Visible = !auth;
        phAnonM.Visible = !auth;
        phUser.Visible = auth;
        phUserM.Visible = auth;
        bool admin = auth && Page.User.IsInRole("Admin");
        lnkAdmin.Visible = admin;
        lnkAdminM.Visible = admin;
        if (auth)
        {
            string full = FullName();
            string email = Server.HtmlEncode(Page.User.Identity.Name);
            lblAv.Text = Server.HtmlEncode(full.Length > 0 ? full.Substring(0, 1).ToUpperInvariant() : "?");
            lblEmail.Text = Server.HtmlEncode(full);
            lblEmailM.Text = email;
        }
    }

    string FullName()
    {
        string full = Session["UserName"] as string;
        if (full == null)
        {
            full = Page.User.Identity.Name;
            try
            {
                System.Data.DataTable t = Db.Query("SELECT FullName FROM Users WHERE Email=@e",
                    new SqlParameter("@e", Page.User.Identity.Name));
                if (t.Rows.Count > 0) full = t.Rows[0][0].ToString();
            }
            catch (Exception) { }
            Session["UserName"] = full;
        }
        return full;
    }

    protected void lnkLogout_Click(object sender, EventArgs e)
    {
        FormsAuthentication.SignOut();
        Session.Abandon();
        Response.Redirect("~/Default.aspx");
    }

    protected void btnSub_Click(object sender, EventArgs e)
    {
        if (!Page.IsValid) return;
        try
        {
            Db.Run("INSERT INTO Subscribers(Email) VALUES(@e)", new SqlParameter("@e", txtSub.Text.Trim()));
            lblSub.Text = "Thank you for joining!";
            txtSub.Text = "";
        }
        catch (SqlException ex)
        {
            lblSub.Text = ex.Number == 2627 || ex.Number == 2601 ? "You are already subscribed." : "Could not subscribe right now.";
        }
    }
}
