using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Web.UI.WebControls;

public partial class CartPage : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            int placedOrderId;
            if (int.TryParse(Request.QueryString["placed"], out placedOrderId) && ShowConfirmation(placedOrderId))
                return;

            string name = Session["UserName"] as string;
            if (!string.IsNullOrEmpty(name)) txtName.Text = name;
            BindCart();
        }
    }

    protected void rptItems_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        int productId;
        if (!int.TryParse(Convert.ToString(e.CommandArgument), out productId)) return;
        Dictionary<int, int> items = CartService.GetItems(Session);
        int quantity;
        items.TryGetValue(productId, out quantity);

        if (e.CommandName == "increase") CartService.ChangeQuantity(Session, productId, quantity + 1);
        else if (e.CommandName == "decrease") CartService.ChangeQuantity(Session, productId, quantity - 1);
        else if (e.CommandName == "remove") CartService.Remove(Session, productId);
        BindCart();
    }

    protected void btnPlaceOrder_Click(object sender, EventArgs e)
    {
        if (!Page.IsValid || !Request.IsAuthenticated || User.IsInRole("Admin")) return;
        try
        {
            int orderId = OrderService.PlaceCodOrder(User.Identity.Name, txtName.Text, txtPhone.Text,
                txtAddress.Text, txtCity.Text, txtState.Text, txtPostal.Text,
                new Dictionary<int, int>(CartService.GetItems(Session)));
            OrderNotificationResult notification = OrderNotifications.SendCustomerConfirmation(orderId);
            Session["OrderNotificationOrderId"] = orderId;
            Session["OrderNotificationMessage"] = notification.CustomerMessage();
            CartService.Clear(Session);
            Response.Redirect("~/Cart.aspx?placed=" + orderId, false);
            Context.ApplicationInstance.CompleteRequest();
        }
        catch (ArgumentException ex)
        {
            ShowCheckoutError(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            ShowCheckoutError(ex.Message);
        }
        catch (Exception)
        {
            ShowCheckoutError("We could not place your order right now. Your cart is still saved; please try again.");
        }
    }

    void ShowCheckoutError(string message)
    {
        string safe = Server.HtmlEncode(message);
        lblCartError.Text = safe;
        lblCheckoutError.Text = safe;
    }

    void BindCart()
    {
        lblCartError.Text = "";
        Dictionary<int, int> items = CartService.GetItems(Session);
        pnlThankYou.Visible = false;
        pnlEmpty.Visible = items.Count == 0;
        pnlCart.Visible = items.Count > 0;
        if (items.Count == 0) return;

        bool signedIn = Request.IsAuthenticated;
        bool admin = signedIn && User.IsInRole("Admin");
        pnlSignIn.Visible = !signedIn;
        pnlAdminNotice.Visible = admin;
        pnlCheckout.Visible = signedIn && !admin;
        int itemCount = CartService.GetItemCount(Session);
        lblItemCount.Text = itemCount + (itemCount == 1 ? " item" : " items");

        List<string> parameters = new List<string>();
        List<SqlParameter> values = new List<SqlParameter>();
        int index = 0;
        foreach (int productId in items.Keys)
        {
            string parameter = "@p" + index++;
            parameters.Add(parameter);
            values.Add(new SqlParameter(parameter, SqlDbType.Int) { Value = productId });
        }

        DataTable products;
        try
        {
            products = Db.Query("SELECT ProductId,Name,Price,ImageUrl FROM dbo.Products WHERE ProductId IN (" +
                string.Join(",", parameters.ToArray()) + ") ORDER BY ProductId", values.ToArray());
        }
        catch (Exception)
        {
            pnlCheckout.Visible = false;
            pnlSignIn.Visible = false;
            pnlAdminNotice.Visible = false;
            lblCartError.Text = "We could not load current product prices. Your cart is saved; please try again shortly.";
            return;
        }
        DataTable rows = new DataTable();
        rows.Columns.Add("ProductId", typeof(int));
        rows.Columns.Add("Name", typeof(string));
        rows.Columns.Add("Price", typeof(decimal));
        rows.Columns.Add("ImageUrl", typeof(string));
        rows.Columns.Add("Quantity", typeof(int));
        rows.Columns.Add("LineTotal", typeof(decimal));

        decimal total = 0m;
        foreach (DataRow product in products.Rows)
        {
            int productId = Convert.ToInt32(product["ProductId"]);
            int quantity;
            if (!items.TryGetValue(productId, out quantity)) continue;
            decimal price = Convert.ToDecimal(product["Price"]);
            DataRow row = rows.NewRow();
            row["ProductId"] = productId;
            row["Name"] = product["Name"];
            row["Price"] = price;
            row["ImageUrl"] = product["ImageUrl"] == DBNull.Value ? "" : product["ImageUrl"];
            row["Quantity"] = quantity;
            row["LineTotal"] = price * quantity;
            rows.Rows.Add(row);
            total += price * quantity;
        }

        if (rows.Rows.Count == 0)
        {
            CartService.Clear(Session);
            pnlCart.Visible = false;
            pnlEmpty.Visible = true;
            return;
        }

        rptItems.DataSource = rows;
        rptItems.DataBind();
        lblSubtotal.Text = total.ToString("N0", CultureInfo.GetCultureInfo("en-IN"));
        lblTotal.Text = lblSubtotal.Text;
    }

    bool ShowConfirmation(int orderId)
    {
        if (!Request.IsAuthenticated || User.IsInRole("Admin")) return false;
        try
        {
            DataTable t = Db.Query("SELECT OrderId,TotalAmount FROM dbo.Orders WHERE OrderId=@i AND Email=@e",
                new SqlParameter("@i", orderId), new SqlParameter("@e", User.Identity.Name));
            if (t.Rows.Count != 1) return false;
            pnlThankYou.Visible = true;
            pnlCart.Visible = false;
            pnlEmpty.Visible = false;
            lblOrderId.Text = Convert.ToInt32(t.Rows[0]["OrderId"]).ToString(CultureInfo.InvariantCulture);
            lblOrderTotal.Text = Convert.ToDecimal(t.Rows[0]["TotalAmount"]).ToString("N0", CultureInfo.GetCultureInfo("en-IN"));
            int notifiedOrderId;
            if (int.TryParse(Convert.ToString(Session["OrderNotificationOrderId"]), out notifiedOrderId) && notifiedOrderId == orderId)
                lblNotificationStatus.Text = Server.HtmlEncode(Convert.ToString(Session["OrderNotificationMessage"]));
            else
                lblNotificationStatus.Text = "Your order is saved. Keep your order number for reference.";
            return true;
        }
        catch (Exception)
        {
            lblCartError.Text = "Your order was placed, but we could not load its confirmation details.";
            return false;
        }
    }
}
