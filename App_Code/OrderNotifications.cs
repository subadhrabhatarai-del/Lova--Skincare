using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Web;

public sealed class OrderNotificationResult
{
    public bool EmailConfigured;
    public bool EmailAccepted;

    public string CustomerMessage()
    {
        if (EmailAccepted) return "Your COD order is confirmed and the receipt was emailed to your account address.";
        if (!EmailConfigured) return "Your order is saved. Email confirmation is not configured yet.";
        return "Your order is saved, but the email confirmation could not be sent. Please keep your order number.";
    }
}

public static class OrderNotifications
{
    sealed class OrderLine
    {
        public string Name;
        public int Quantity;
        public decimal Total;
    }

    sealed class OrderDetails
    {
        public int Id;
        public string Name;
        public string Email;
        public string Phone;
        public string Address;
        public string City;
        public string State;
        public string PostalCode;
        public decimal Total;
        public List<OrderLine> Items = new List<OrderLine>();
    }

    public static OrderNotificationResult SendCustomerConfirmation(int orderId)
    {
        OrderNotificationResult result = new OrderNotificationResult();
        try
        {
            OrderDetails order = LoadOrder(orderId);
            if (order != null) SendEmail(order, result);
        }
        catch (Exception)
        {
            // Notification failures never undo a COD order already saved in the database.
        }
        return result;
    }

    static OrderDetails LoadOrder(int orderId)
    {
        DataTable orders = Db.Query("SELECT OrderId,CustomerName,Email,Phone,AddressLine,City,State,PostalCode,TotalAmount " +
            "FROM dbo.Orders WHERE OrderId=@i", new SqlParameter("@i", orderId));
        if (orders.Rows.Count != 1) return null;

        DataRow row = orders.Rows[0];
        OrderDetails order = new OrderDetails
        {
            Id = Convert.ToInt32(row["OrderId"]),
            Name = Convert.ToString(row["CustomerName"]),
            Email = Convert.ToString(row["Email"]),
            Phone = Convert.ToString(row["Phone"]),
            Address = Convert.ToString(row["AddressLine"]),
            City = Convert.ToString(row["City"]),
            State = Convert.ToString(row["State"]),
            PostalCode = Convert.ToString(row["PostalCode"]),
            Total = Convert.ToDecimal(row["TotalAmount"])
        };

        DataTable items = Db.Query("SELECT ProductName,Quantity,LineTotal FROM dbo.OrderItems " +
            "WHERE OrderId=@i ORDER BY OrderItemId", new SqlParameter("@i", orderId));
        foreach (DataRow item in items.Rows)
        {
            order.Items.Add(new OrderLine
            {
                Name = Convert.ToString(item["ProductName"]),
                Quantity = Convert.ToInt32(item["Quantity"]),
                Total = Convert.ToDecimal(item["LineTotal"])
            });
        }
        return order;
    }

    static void SendEmail(OrderDetails order, OrderNotificationResult result)
    {
        string username = Environment.GetEnvironmentVariable("LOVA_SMTP_USERNAME");
        string password = Environment.GetEnvironmentVariable("LOVA_SMTP_APP_PASSWORD");
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password)) return;
        result.EmailConfigured = true;
        if (string.IsNullOrWhiteSpace(order.Email)) return;

        string host = ConfigurationManager.AppSettings["OrderSmtpHost"] ?? "smtp.gmail.com";
        int port;
        if (!int.TryParse(ConfigurationManager.AppSettings["OrderSmtpPort"], out port)) port = 587;
        try
        {
            using (MailMessage mail = new MailMessage())
            {
                mail.From = new MailAddress(username, "LOVA Skincare");
                mail.To.Add(new MailAddress(order.Email));
                mail.Subject = "Your LOVA order #" + order.Id + " is confirmed";
                mail.SubjectEncoding = Encoding.UTF8;
                mail.BodyEncoding = Encoding.UTF8;
                mail.HeadersEncoding = Encoding.UTF8;
                mail.IsBodyHtml = true;
                mail.Body = BuildEmail(order);
                using (SmtpClient client = new SmtpClient(host, port))
                {
                    client.EnableSsl = true;
                    client.UseDefaultCredentials = false;
                    client.Credentials = new NetworkCredential(username, password);
                    client.Timeout = 8000;
                    client.Send(mail);
                }
            }
            result.EmailAccepted = true;
        }
        catch (Exception) { }
    }

    static string BuildEmail(OrderDetails order)
    {
        StringBuilder body = new StringBuilder();
        body.Append("<!doctype html><html lang='en'><head><meta charset='utf-8'><meta name='viewport' content='width=device-width,initial-scale=1'><title>LOVA order confirmation</title></head>");
        body.Append("<body style='margin:0;padding:0;background-color:#d7eab4;color:#2c3b28;font-family:Inter,Arial,sans-serif;'>");
        body.Append("<table role='presentation' width='100%' cellpadding='0' cellspacing='0' border='0' bgcolor='#d7eab4' style='width:100%;background-color:#d7eab4;'><tr><td align='center' style='padding:32px 16px;'>");
        body.Append("<table role='presentation' width='600' cellpadding='0' cellspacing='0' border='0' bgcolor='#f3f9e6' style='width:100%;max-width:600px;background-color:#f3f9e6;border-radius:28px;'>");

        body.Append("<tr><td style='padding:26px 28px 18px;'><table role='presentation' width='100%' cellpadding='0' cellspacing='0' border='0'><tr>");
        body.Append("<td valign='middle' style='font-family:Fraunces,Georgia,serif;font-size:29px;font-weight:600;letter-spacing:2px;color:#35542f;'>LOVA</td>");
        body.Append("<td align='right' valign='middle'><span style='display:inline-block;padding:9px 16px;background-color:#ffffff;border-radius:30px;font-size:13px;font-weight:600;color:#35542f;'>Order #")
            .Append(order.Id.ToString(CultureInfo.InvariantCulture)).Append("</span></td></tr></table></td></tr>");

        body.Append("<tr><td style='padding:0 24px 20px;'><table role='presentation' width='100%' cellpadding='0' cellspacing='0' border='0' bgcolor='#fdfef9' style='background-color:#fdfef9;border-radius:24px;'><tr><td style='padding:28px;'>");
        body.Append("<span style='display:inline-block;padding:8px 14px;background-color:#e8f2d3;border-radius:24px;font-size:13px;font-weight:600;color:#35542f;'>Order confirmed</span>");
        body.Append("<h1 style='margin:17px 0 12px;font-family:Fraunces,Georgia,serif;font-size:38px;line-height:1.14;font-weight:600;color:#35542f;'>Thank you,<br>")
            .Append(HttpUtility.HtmlEncode(order.Name)).Append("!</h1>");
        body.Append("<p style='margin:0;font-size:16px;line-height:1.6;color:#4c5c46;'>Your natural glow is on its way. Payment is <strong>Cash on Delivery</strong>.</p>");
        body.Append("</td></tr></table></td></tr>");

        body.Append("<tr><td style='padding:0 24px 9px;'><h2 style='margin:0 0 12px 2px;font-family:Fraunces,Georgia,serif;font-size:24px;font-weight:600;color:#35542f;'>Order details</h2>");
        foreach (OrderLine item in order.Items) AppendItemRow(body, item);
        body.Append("</td></tr>");

        body.Append("<tr><td style='padding:14px 24px 18px;'><table role='presentation' width='100%' cellpadding='0' cellspacing='0' border='0' bgcolor='#35542f' style='background-color:#35542f;border-radius:18px;'><tr>");
        body.Append("<td style='padding:17px 20px;font-size:16px;color:#ffffff;'>Total</td><td align='right' style='padding:13px 20px;font-size:25px;font-weight:700;color:#ffffff;'>&#8377;")
            .Append(FormatRupees(order.Total)).Append("</td></tr></table></td></tr>");

        body.Append("<tr><td style='padding:0 24px 14px;'><table role='presentation' width='100%' cellpadding='0' cellspacing='0' border='0' bgcolor='#fdfef9' style='background-color:#fdfef9;border-radius:18px;'><tr><td style='padding:19px 22px;font-size:15px;line-height:1.65;color:#2c3b28;'>");
        body.Append("<h2 style='margin:0 0 5px;font-family:Fraunces,Georgia,serif;font-size:20px;font-weight:600;color:#35542f;'>Delivering to</h2>");
        body.Append(HttpUtility.HtmlEncode(order.Name)).Append("<br>")
            .Append(HttpUtility.HtmlEncode(order.Address)).Append("<br>")
            .Append(HttpUtility.HtmlEncode(order.City + ", " + order.State + " " + order.PostalCode)).Append("<br>")
            .Append(HttpUtility.HtmlEncode(order.Phone));
        body.Append("</td></tr></table></td></tr>");

        body.Append("<tr><td style='padding:0 24px 18px;'><table role='presentation' width='100%' cellpadding='0' cellspacing='0' border='0' bgcolor='#dceef0' style='background-color:#dceef0;border-radius:16px;'><tr><td style='padding:15px 18px;font-size:14px;line-height:1.6;color:#2c3b28;'>Please pay <strong>&#8377;")
            .Append(FormatRupees(order.Total)).Append("</strong> in cash to the delivery partner when your LOVA order arrives.</td></tr></table></td></tr>");

        string shopUrl = ResolveShopUrl();
        if (!string.IsNullOrWhiteSpace(shopUrl))
        {
            body.Append("<tr><td align='center' style='padding:0 24px 19px;'><a href='")
                .Append(HttpUtility.HtmlAttributeEncode(shopUrl))
                .Append("' style='display:inline-block;padding:15px 34px;background-color:#4f7a3f;border-radius:28px;color:#ffffff;text-decoration:none;font-size:15px;font-weight:700;'>Continue Shopping</a></td></tr>");
        }
        body.Append("<tr><td align='center' style='padding:0 20px 25px;font-size:12px;letter-spacing:.4px;color:#56664f;'>Botanical &middot; Hydrating &middot; Radiance</td></tr>");
        body.Append("</table></td></tr></table></body></html>");
        return body.ToString();
    }

    static void AppendItemRow(StringBuilder body, OrderLine item)
    {
        body.Append("<table role='presentation' width='100%' cellpadding='0' cellspacing='0' border='0' bgcolor='#fbfdf6' style='margin-bottom:10px;background-color:#fbfdf6;border:1px solid #e0ebcc;border-radius:18px;'><tr>");
        body.Append("<td width='72' style='padding:12px 0 12px 12px;'><table role='presentation' width='52' height='68' cellpadding='0' cellspacing='0' border='0' bgcolor='#dcebc0' style='width:52px;height:68px;background-color:#dcebc0;border-radius:18px;'><tr><td align='center' valign='middle'><table role='presentation' width='20' height='39' cellpadding='0' cellspacing='0' border='0' bgcolor='#6f9255' style='width:20px;height:39px;background-color:#6f9255;border-radius:5px;'><tr><td height='7' bgcolor='#35542f' style='height:7px;background-color:#35542f;'></td></tr></table></td></tr></table></td>");
        body.Append("<td style='padding:12px 8px 12px 0;font-size:15px;line-height:1.45;color:#2c3b28;'><strong>")
            .Append(HttpUtility.HtmlEncode(item.Name)).Append("</strong><br><span style='font-size:13px;color:#56664f;'>Qty ")
            .Append(item.Quantity.ToString(CultureInfo.InvariantCulture)).Append("</span></td>");
        body.Append("<td align='right' valign='middle' style='padding:12px 16px 12px 8px;white-space:nowrap;font-size:16px;font-weight:700;color:#35542f;'>&#8377;")
            .Append(FormatRupees(item.Total)).Append("</td></tr></table>");
    }

    static string ResolveShopUrl()
    {
        string configured = ConfigurationManager.AppSettings["OrderShopUrl"];
        Uri shop;
        if (string.IsNullOrWhiteSpace(configured) || !Uri.TryCreate(configured.Trim(), UriKind.Absolute, out shop) ||
            shop.Scheme != Uri.UriSchemeHttps || !string.IsNullOrEmpty(shop.UserInfo)) return null;
        string path = shop.AbsolutePath.TrimEnd('/');
        if (!path.EndsWith("Products.aspx", StringComparison.OrdinalIgnoreCase)) path += "/Products.aspx";
        UriBuilder safe = new UriBuilder(shop) { Path = path, Query = "", Fragment = "" };
        return safe.Uri.AbsoluteUri;
    }

    static string FormatRupees(decimal amount)
    {
        return amount.ToString("N0", CultureInfo.GetCultureInfo("en-IN"));
    }
}
