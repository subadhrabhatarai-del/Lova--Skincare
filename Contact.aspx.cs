using System;
using System.Data.SqlClient;

public partial class ContactPage : System.Web.UI.Page
{
    protected void btnSend_Click(object sender, EventArgs e)
    {
        if (!Page.IsValid) return;
        try
        {
            Db.Run("INSERT INTO ContactMessages(FullName,Email,Subject,Message) VALUES(@n,@e,@s,@m)",
                new SqlParameter("@n", txtName.Text.Trim()),
                new SqlParameter("@e", txtEmail.Text.Trim()),
                new SqlParameter("@s", txtSubject.Text.Trim()),
                new SqlParameter("@m", txtMessage.Text.Trim()));
            pnlForm.Visible = false;
            pnlDone.Visible = true;
        }
        catch (Exception)
        {
            lblErr.Text = "Your message could not be saved. Please try again later.";
        }
    }
}
