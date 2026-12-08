using System;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Security;

public partial class RegisterPage : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack && Request.IsAuthenticated) Response.Redirect("~/Profile.aspx");
    }

    protected void btnRegister_Click(object sender, EventArgs e)
    {
        if (!Page.IsValid) return;
        string name = txtName.Text.Trim();
        string email = txtEmail.Text.Trim().ToLowerInvariant();
        string pwd = txtPassword.Text;
        if (name.Length < 2 || name.Length > 100 || email.Length > 150 ||
            !Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
        {
            lblErr.Text = "Enter a valid name and email address.";
            return;
        }
        // server-side re-check of the password rule
        if (pwd.Length < 12 || pwd.Length > 128 || pwd != txtConfirm.Text)
        {
            lblErr.Text = "Please use 12 to 128 characters and enter the password twice.";
            return;
        }
        try
        {
            string salt = PasswordHasher.NewSalt();
            string hash = PasswordHasher.Hash(pwd, salt);
            Db.Run("INSERT INTO Users(FullName,Email,PasswordHash,Salt,[Role]) VALUES(@n,@e,@h,@s,'Customer')",
                new SqlParameter("@n", name),
                new SqlParameter("@e", email),
                new SqlParameter("@h", hash),
                new SqlParameter("@s", salt));
        }
        catch (SqlException ex)
        {
            lblErr.Text = (ex.Number == 2627 || ex.Number == 2601)
                ? "An account with this email already exists."
                : "Could not create your account right now.";
            return;
        }
        catch (Exception)
        {
            lblErr.Text = "Could not create your account right now. Check the database connection string in Web.config.";
            return;
        }

        Session["UserName"] = name;
        AuthThrottle.Succeeded(Session, Request.UserHostAddress);
        DateTime expires = DateTime.Now.AddDays(7);
        FormsAuthenticationTicket ticket = new FormsAuthenticationTicket(
            1, email, DateTime.Now, expires, true, "Customer", FormsAuthentication.FormsCookiePath);
        HttpCookie cookie = new HttpCookie(FormsAuthentication.FormsCookieName, FormsAuthentication.Encrypt(ticket));
        cookie.HttpOnly = true;
        cookie.Secure = Request.IsSecureConnection || FormsAuthentication.RequireSSL;
        cookie.Expires = expires;
        Response.Cookies.Add(cookie);
        string returnUrl = Request.QueryString["ReturnUrl"];
        string destination = IsLocalReturnUrl(returnUrl) ? returnUrl : "~/Profile.aspx";
        Response.Redirect(destination, false);
        Context.ApplicationInstance.CompleteRequest();
    }

    static bool IsLocalReturnUrl(string value)
    {
        if (string.IsNullOrEmpty(value) || !value.StartsWith("/", StringComparison.Ordinal) ||
            value.StartsWith("//", StringComparison.Ordinal) || value.StartsWith("/\\", StringComparison.Ordinal))
            return false;
        return value.IndexOf('\\') < 0 && value.IndexOf('\r') < 0 && value.IndexOf('\n') < 0;
    }
}
