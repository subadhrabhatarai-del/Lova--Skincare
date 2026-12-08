using System;
using System.Web.UI;

// Bind WebForms' signed view state to the current session to mitigate cross-site
// request forgery on postback actions such as profile edits and admin changes.
public abstract class SecurePage : Page
{
    protected override void OnPreInit(EventArgs e)
    {
        if (Session != null) ViewStateUserKey = Session.SessionID;
        Response.Cache.SetCacheability(System.Web.HttpCacheability.NoCache);
        Response.Cache.SetNoStore();
        base.OnPreInit(e);
    }
}
