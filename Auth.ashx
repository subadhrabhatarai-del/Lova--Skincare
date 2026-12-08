<%@ WebHandler Language="C#" Class="AuthHandler" %>
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.Security;
using System.Web.SessionState;

// Sign-in for the welcome screen: email + password (login / sign up) and Google.
// Uses the same Users table, password hashing and forms-auth cookie as Login.aspx.
public class AuthHandler : IHttpHandler, IRequiresSessionState
{
    public bool IsReusable { get { return false; } }

    public void ProcessRequest(HttpContext ctx)
    {
        ctx.Response.ContentType = "application/json";
        ctx.Response.Cache.SetCacheability(HttpCacheability.NoCache);
        // Only our own page can call this (a cross-site form cannot set this header).
        if (ctx.Request.HttpMethod != "POST" || ctx.Request.Headers["X-Requested-With"] != "lova") { Out(ctx, 403, false, "Not allowed."); return; }
        int retrySeconds;
        string clientIp = ctx.Request.UserHostAddress;
        if (AuthThrottle.IsBlocked(ctx.Session, clientIp, out retrySeconds))
        {
            Out(ctx, 429, false, "For your security, sign-in is temporarily paused. Please try again in " +
                Math.Max(1, (int)Math.Ceiling(retrySeconds / 60.0)) + " minutes.");
            return;
        }
        try
        {
            if (ctx.Request.ContentLength > 6000) { Out(ctx, 413, false, "Request too large."); return; }
            string body; using (var r = new StreamReader(ctx.Request.InputStream, Encoding.UTF8)) body = r.ReadToEnd();
            if (body.Length > 6000) { Out(ctx, 413, false, "Request too large."); return; }
            var d = new JavaScriptSerializer().DeserializeObject(body) as Dictionary<string, object>;
            if (d == null) { Out(ctx, 400, false, "Bad request."); return; }
            string act = S(d, "action");
            if (act == "login") Login(ctx, d);
            else if (act == "register") Register(ctx, d);
            else if (act == "google") Google(ctx, d);
            else Out(ctx, 400, false, "Unknown action.");
        }
        catch (Exception) { Out(ctx, 500, false, "Something went wrong. Please try again."); }
    }

    void Login(HttpContext ctx, Dictionary<string, object> d)
    {
        string email = S(d, "email").Trim().ToLowerInvariant(), pwd = S(d, "password");
        if (email.Length > 150 || pwd.Length > 128)
        {
            AuthThrottle.Failed(ctx.Session, ctx.Request.UserHostAddress);
            Out(ctx, 401, false, "Incorrect email or password.");
            return;
        }
        DataTable t = Db.Query("SELECT FullName, PasswordHash, Salt, [Role] FROM Users WHERE Email = @e", new SqlParameter("@e", email));
        string storedHash = t.Rows.Count == 1 ? t.Rows[0]["PasswordHash"].ToString() : "";
        string salt = t.Rows.Count == 1 ? t.Rows[0]["Salt"].ToString() : "";
        if (t.Rows.Count == 1 && PasswordHasher.Verify(pwd, salt, storedHash))
        {
            if (PasswordHasher.NeedsUpgrade(storedHash))
            {
                try
                {
                    string upgradedSalt = PasswordHasher.NewSalt();
                    Db.Run("UPDATE Users SET PasswordHash=@h,Salt=@s WHERE Email=@e",
                        new SqlParameter("@h", PasswordHasher.Hash(pwd, upgradedSalt)),
                        new SqlParameter("@s", upgradedSalt), new SqlParameter("@e", email));
                }
                catch (Exception) { }
            }
            SignIn(ctx, email, t.Rows[0]["FullName"].ToString(), t.Rows[0]["Role"].ToString(), B(d, "remember"));
        }
        else { AuthThrottle.Failed(ctx.Session, ctx.Request.UserHostAddress); Out(ctx, 401, false, "Incorrect email or password."); }
    }

    void Register(HttpContext ctx, Dictionary<string, object> d)
    {
        string name = S(d, "name").Trim(), email = S(d, "email").Trim().ToLowerInvariant(), pwd = S(d, "password");
        if (name.Length < 2 || name.Length > 100) { Out(ctx, 400, false, "Please enter your name."); return; }
        if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$") || email.Length > 150) { Out(ctx, 400, false, "Please enter a valid email."); return; }
        if (pwd.Length < 12 || pwd.Length > 128) { Out(ctx, 400, false, "Use a password between 12 and 128 characters."); return; }
        try
        {
            string salt = PasswordHasher.NewSalt();
            Db.Run("INSERT INTO Users(FullName,Email,PasswordHash,Salt,[Role]) VALUES(@n,@e,@h,@s,'Customer')",
                new SqlParameter("@n", name), new SqlParameter("@e", email),
                new SqlParameter("@h", PasswordHasher.Hash(pwd, salt)), new SqlParameter("@s", salt));
        }
        catch (SqlException ex)
        {
            if (ex.Number == 2627 || ex.Number == 2601) { Out(ctx, 409, false, "An account with this email already exists. Please log in."); return; }
            throw;
        }
        SignIn(ctx, email, name, "Customer", true);
    }

    void Google(HttpContext ctx, Dictionary<string, object> d)
    {
        string clientId = ConfigurationManager.AppSettings["GoogleClientId"];
        if (string.IsNullOrWhiteSpace(clientId)) { Out(ctx, 503, false, "Google sign-in is not set up yet."); return; }
        string cred = S(d, "credential");
        if (cred.Length < 20 || cred.Length > 4000) { Out(ctx, 400, false, "Bad token."); return; }
        ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;
        var web = (HttpWebRequest)WebRequest.Create("https://oauth2.googleapis.com/tokeninfo?id_token=" + Uri.EscapeDataString(cred));
        web.Timeout = 15000;
        string json;
        try { using (var res = (HttpWebResponse)web.GetResponse()) using (var rr = new StreamReader(res.GetResponseStream())) json = rr.ReadToEnd(); }
        catch (WebException) { AuthThrottle.Failed(ctx.Session, ctx.Request.UserHostAddress); Out(ctx, 401, false, "Google sign-in could not be verified."); return; }
        var g = new JavaScriptSerializer().DeserializeObject(json) as Dictionary<string, object>;
        string iss = S(g, "iss");
        if (S(g, "aud") != clientId.Trim() || (iss != "accounts.google.com" && iss != "https://accounts.google.com") || S(g, "email_verified").ToLowerInvariant() != "true")
        { AuthThrottle.Failed(ctx.Session, ctx.Request.UserHostAddress); Out(ctx, 401, false, "Google sign-in could not be verified."); return; }
        string email = S(g, "email").Trim().ToLowerInvariant(), name = S(g, "name").Trim();
        if (name.Length == 0) name = email.Split('@')[0];
        if (name.Length > 100) name = name.Substring(0, 100);
        DataTable t = Db.Query("SELECT FullName, [Role] FROM Users WHERE Email = @e", new SqlParameter("@e", email));
        string role = "Customer";
        if (t.Rows.Count == 1) { name = t.Rows[0]["FullName"].ToString(); role = t.Rows[0]["Role"].ToString(); }
        else
        {
            string salt = PasswordHasher.NewSalt();
            Db.Run("INSERT INTO Users(FullName,Email,PasswordHash,Salt,[Role]) VALUES(@n,@e,@h,@s,'Customer')",
                new SqlParameter("@n", name), new SqlParameter("@e", email),
                new SqlParameter("@h", PasswordHasher.Hash(Guid.NewGuid().ToString("N") + "Aa1", salt)), new SqlParameter("@s", salt));
        }
        SignIn(ctx, email, name, role, true);
    }

    void SignIn(HttpContext ctx, string email, string name, string role, bool persist)
    {
        role = string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase) ? "Admin" : "Customer";
        ctx.Session["UserName"] = name;
        AuthThrottle.Succeeded(ctx.Session, ctx.Request.UserHostAddress);
        DateTime expires = DateTime.Now.AddMinutes(persist ? 60 * 24 * 7 : 30);
        var ticket = new FormsAuthenticationTicket(1, email, DateTime.Now, expires, persist, role, FormsAuthentication.FormsCookiePath);
        var cookie = new HttpCookie(FormsAuthentication.FormsCookieName, FormsAuthentication.Encrypt(ticket));
        cookie.HttpOnly = true;
        cookie.Secure = ctx.Request.IsSecureConnection || FormsAuthentication.RequireSSL;
        if (persist) cookie.Expires = expires;
        ctx.Response.Cookies.Add(cookie);
        ctx.Items["lovaRedirect"] = VirtualPathUtility.ToAbsolute(role == "Admin" ? "~/Admin.aspx" : "~/Profile.aspx");
        Out(ctx, 200, true, null);
    }

    static string S(Dictionary<string, object> d, string k) { object v; return d != null && d.TryGetValue(k, out v) && v != null ? Convert.ToString(v) : ""; }
    static bool B(Dictionary<string, object> d, string k) { object v; return d.TryGetValue(k, out v) && v is bool && (bool)v; }
    static void Out(HttpContext ctx, int code, bool ok, string error)
    {
        ctx.Response.StatusCode = code;
        var o = new Dictionary<string, object> { { "ok", ok } };
        if (error != null) o["error"] = error;
        if (ctx.Items["lovaRedirect"] != null) o["redirect"] = ctx.Items["lovaRedirect"].ToString();
        ctx.Response.Write(new JavaScriptSerializer().Serialize(o));
    }
}
