using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

public partial class _Default : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack) return;
        try
        {
            rptHero.DataSource = Db.Query("SELECT TOP 2 * FROM Products WHERE IsFeatured = 1 ORDER BY ProductId");
            rptHero.DataBind();
            rptFeatured.DataSource = Db.Query("SELECT TOP 4 * FROM Products WHERE IsFeatured = 1 ORDER BY ProductId");
            rptFeatured.DataBind();
        }
        catch (Exception)
        {
            lblErr.Text = "Products could not be loaded. Check the database connection string in Web.config.";
        }
    }

    protected void rptFeatured_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        int productId;
        if (e.CommandName != "add" || !int.TryParse(Convert.ToString(e.CommandArgument), out productId)) return;
        try
        {
            DataTable product = Db.Query("SELECT ProductId FROM Products WHERE ProductId=@i",
                new SqlParameter("@i", productId));
            if (product.Rows.Count != 1) return;
            CartService.Add(Session, productId);
            Response.Redirect("~/Cart.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }
        catch (Exception)
        {
            lblErr.Text = "We could not add this item to your cart right now. Please try again.";
        }
    }
}
