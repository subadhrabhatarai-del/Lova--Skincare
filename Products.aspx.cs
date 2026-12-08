using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

public partial class ProductsPage : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack) return;
        try
        {
            ddlCat.Items.Add(new ListItem("All categories", ""));
            foreach (DataRow r in Db.Query("SELECT DISTINCT Category FROM Products ORDER BY Category").Rows)
                ddlCat.Items.Add(r["Category"].ToString());
            BindProducts();
        }
        catch (Exception)
        {
            lblErr.Text = "Products could not be loaded. Check the database connection string in Web.config.";
        }
    }

    protected void ddlCat_Changed(object sender, EventArgs e)
    {
        try { BindProducts(); }
        catch (Exception) { lblErr.Text = "Products could not be loaded."; }
    }

    protected void rptProducts_ItemCommand(object source, RepeaterCommandEventArgs e)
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

    void BindProducts()
    {
        DataTable t = ddlCat.SelectedValue == ""
            ? Db.Query("SELECT * FROM Products ORDER BY ProductId")
            : Db.Query("SELECT * FROM Products WHERE Category = @c ORDER BY ProductId", new SqlParameter("@c", ddlCat.SelectedValue));
        rptProducts.DataSource = t;
        rptProducts.DataBind();
        lblCount.Text = t.Rows.Count + " products";
    }
}
