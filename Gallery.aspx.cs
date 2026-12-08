using System;

public partial class GalleryPage : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack) return;
        try
        {
            rptCats.DataSource = Db.Query("SELECT DISTINCT Category FROM Products ORDER BY Category");
            rptCats.DataBind();
            rptGallery.DataSource = Db.Query("SELECT Name, Category, ImageUrl FROM Products WHERE ImageUrl IS NOT NULL ORDER BY ProductId");
            rptGallery.DataBind();
        }
        catch (Exception)
        {
            lblErr.Text = "The gallery could not be loaded. Check the database connection string in Web.config.";
        }
    }
}
