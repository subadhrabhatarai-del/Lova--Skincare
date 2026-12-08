using System;
using System.Data.SqlClient;
using System.Text.RegularExpressions;

public partial class ContactPage : SecurePage
{
    protected void btnSend_Click(object sender, EventArgs e)
    {
        if (!Page.IsValid) return;
        string name = txtName.Text.Trim();
        string email = txtEmail.Text.Trim();
        string subject = txtSubject.Text.Trim();
        string message = txtMessage.Text.Trim();
        if (name.Length < 2 || name.Length > 100 || email.Length > 150 ||
            !Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$") ||
            subject.Length == 0 || subject.Length > 150 || message.Length == 0 || message.Length > 1000)
        {
            lblErr.Text = "Please check the form details and try again.";
            return;
        }
        try
        {
            Db.Run("INSERT INTO ContactMessages(FullName,Email,Subject,Message) VALUES(@n,@e,@s,@m)",
                new SqlParameter("@n", name),
                new SqlParameter("@e", email),
                new SqlParameter("@s", subject),
                new SqlParameter("@m", message));
            pnlForm.Visible = false;
            pnlDone.Visible = true;
        }
        catch (Exception)
        {
            lblErr.Text = "Your message could not be saved. Please try again later.";
        }
    }
}
