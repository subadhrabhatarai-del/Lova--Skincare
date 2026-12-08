using System;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.Security;

public partial class LoginPage : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack && Request.IsAuthenticated)
            Response.Redirect(User.IsInRole("Admin") ? "~/Admin.aspx" : "~/Profile.aspx");
    }

    protected void btnLogin_Click(object sender, EventArgs e)
    {
        if (!Page.IsValid) return;
        int retrySeconds;
        if (AuthThrottle.IsBlocked(Session, Request.UserHostAddress, out retrySeconds))
        {
            lblErr.Text = "For your security, sign-in is temporarily paused. Please try again in " +
                Math.Max(1, (int)Math.Ceiling(retrySeconds / 60.0)) + " minutes.";
            return;
        }

        string email = txtEmail.Text.Trim().ToLowerInvariant();
        if (email.Length > 150 || txtPassword.Text.Length > 128)
        {
            AuthThrottle.Failed(Session, Request.UserHostAddress);
            lblErr.Text = "Incorrect email or password.";
            if (AuthThrottle.IsBlocked(Session, Request.UserHostAddress, out retrySeconds))
                lblErr.Text = "For your security, sign-in is temporarily paused. Please try again in 10 minutes.";
            return;
        }
        bool ok = false;
        string role = "Customer";
        try
        {
            DataTable t = Db.Query("SELECT FullName, PasswordHash, Salt, [Role] FROM Users WHERE Email = @e",
                new SqlParameter("@e", email));
            string storedHash = t.Rows.Count == 1 ? t.Rows[0]["PasswordHash"].ToString() : "";
            string salt = t.Rows.Count == 1 ? t.Rows[0]["Salt"].ToString() : "";
            if (t.Rows.Count == 1 && PasswordHasher.Verify(txtPassword.Text, salt, storedHash))
            {
                if (PasswordHasher.NeedsUpgrade(storedHash))
                {
                    try
                    {
                        string upgradedSalt = PasswordHasher.NewSalt();
                        Db.Run("UPDATE Users SET PasswordHash=@h,Salt=@s WHERE Email=@e",
                            new SqlParameter("@h", PasswordHasher.Hash(txtPassword.Text, upgradedSalt)),
                            new SqlParameter("@s", upgradedSalt), new SqlParameter("@e", email));
                    }
                    catch (Exception) { }
                }
                Session["UserName"] = t.Rows[0]["FullName"].ToString();
                role = string.Equals(t.Rows[0]["Role"].ToString(), "Admin", StringComparison.OrdinalIgnoreCase)
                    ? "Admin" : "Customer";
                ok = true;
                AuthThrottle.Succeeded(Session, Request.UserHostAddress);
            }
            else
            {
                lblErr.Text = "Incorrect email or password.";
                AuthThrottle.Failed(Session, Request.UserHostAddress);
                if (AuthThrottle.IsBlocked(Session, Request.UserHostAddress, out retrySeconds))
                    lblErr.Text = "For your security, sign-in is temporarily paused. Please try again in 10 minutes.";
            }
        }
        catch (Exception)
        {
            lblErr.Text = "Could not log in right now. Check the database connection string in Web.config.";
        }
        if (!ok) return;

        bool persist = chkRemember.Checked;
        DateTime expires = DateTime.Now.AddMinutes(persist ? 60 * 24 * 7 : 30);
        FormsAuthenticationTicket ticket = new FormsAuthenticationTicket(
            1, email, DateTime.Now, expires, persist, role, FormsAuthentication.FormsCookiePath);
        HttpCookie cookie = new HttpCookie(FormsAuthentication.FormsCookieName, FormsAuthentication.Encrypt(ticket));
        cookie.HttpOnly = true;
        cookie.Secure = Request.IsSecureConnection || FormsAuthentication.RequireSSL;
        if (persist) cookie.Expires = expires;
        Response.Cookies.Add(cookie);

        string ret = Request.QueryString["ReturnUrl"];
        if (IsLocalReturnUrl(ret))
            Response.Redirect(ret);
        else
            Response.Redirect(role == "Admin" ? "~/Admin.aspx" : "~/Profile.aspx");
    }

    static bool IsLocalReturnUrl(string value)
    {
        if (string.IsNullOrEmpty(value) || !value.StartsWith("/", StringComparison.Ordinal) ||
            value.StartsWith("//", StringComparison.Ordinal) || value.StartsWith("/\\", StringComparison.Ordinal))
            return false;
        return value.IndexOf('\\') < 0 && value.IndexOf('\r') < 0 && value.IndexOf('\n') < 0;
    }
}
