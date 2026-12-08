using System;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Web.Security;

public partial class ProfilePage : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Request.IsAuthenticated)
        {
            Response.Redirect("~/Login.aspx");
            return;
        }
        if (!IsPostBack) LoadProfile();
    }

    void LoadProfile()
    {
        DataTable t = null;
        try
        {
            t = Db.Query("SELECT FullName, Email, [Role], CreatedAt FROM Users WHERE Email = @e",
                new SqlParameter("@e", User.Identity.Name));
        }
        catch (Exception)
        {
            lblMsg.Text = "Could not load your profile. Check the database connection string in Web.config.";
            return;
        }
        if (t.Rows.Count == 0)
        {
            // the account no longer exists
            FormsAuthentication.SignOut();
            Session.Abandon();
            Response.Redirect("~/Login.aspx");
            return;
        }
        string name = t.Rows[0]["FullName"].ToString();
        string role = t.Rows[0]["Role"].ToString();
        bool isAdmin = string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase);
        string[] nameParts = name.Trim().Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
        string firstName = nameParts.Length > 0 ? nameParts[0] : "there";
        lblPageTitle.Text = isAdmin ? "Administrator profile" : "Welcome back, " + Server.HtmlEncode(firstName) + ".";
        lblPageIntro.Text = isAdmin
            ? "Your account details and a quick route to the LOVA management dashboard."
            : "Your personal LOVA account and skincare space.";
        lblName.Text = Server.HtmlEncode(name);
        lblAv.Text = Server.HtmlEncode(name.Length > 0 ? name.Substring(0, 1).ToUpperInvariant() : "?");
        lblEmail.Text = Server.HtmlEncode(t.Rows[0]["Email"].ToString());
        lblRole.Text = Server.HtmlEncode(role);
        lblSince.Text = Convert.ToDateTime(t.Rows[0]["CreatedAt"]).ToString("dd MMM yyyy");
        spRole.Attributes["class"] = isAdmin ? "role r-admin" : "role r-cust";
        lnkAdminDash.Visible = isAdmin;
        pnlCustomerStart.Visible = !isAdmin;
        txtName.Text = name;
        txtEmailRo.Text = t.Rows[0]["Email"].ToString();
        Session["UserName"] = name;
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        if (!Page.IsValid) return;
        try
        {
            Db.Run("UPDATE Users SET FullName = @n WHERE Email = @e",
                new SqlParameter("@n", txtName.Text.Trim()),
                new SqlParameter("@e", User.Identity.Name));
            lblMsg.Text = "Your details were saved.";
        }
        catch (Exception)
        {
            lblMsg.Text = "Could not save your details right now.";
        }
        LoadProfile();
    }

    protected void btnPwd_Click(object sender, EventArgs e)
    {
        if (!Page.IsValid) return;
        string newPwd = txtNew.Text;
        if (newPwd.Length < 12 || newPwd.Length > 128)
        {
            lblMsg.Text = "Use a password between 12 and 128 characters.";
            return;
        }
        try
        {
            DataTable t = Db.Query("SELECT PasswordHash, Salt FROM Users WHERE Email = @e",
                new SqlParameter("@e", User.Identity.Name));
            if (t.Rows.Count != 1 ||
                !PasswordHasher.Verify(txtCur.Text, t.Rows[0]["Salt"].ToString(), t.Rows[0]["PasswordHash"].ToString()))
            {
                lblMsg.Text = "Your current password is not correct.";
                return;
            }
            string salt = PasswordHasher.NewSalt();
            Db.Run("UPDATE Users SET PasswordHash = @h, Salt = @s WHERE Email = @e",
                new SqlParameter("@h", PasswordHasher.Hash(newPwd, salt)),
                new SqlParameter("@s", salt),
                new SqlParameter("@e", User.Identity.Name));
            lblMsg.Text = "Your password was updated.";
        }
        catch (Exception)
        {
            lblMsg.Text = "Could not update your password right now.";
        }
    }
}
