<%@ Page Title="Admin" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="Admin.aspx.cs" Inherits="AdminPage" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
<section class="block page">
  <div class="head"><h2>Admin dashboard</h2><p>Manage members and see customer activity.</p></div>
  <asp:Label ID="lblMsg" runat="server" CssClass="adm-msg" />
  <div class="adm-stats">
    <div class="adm-stat"><b><asp:Label ID="lblUsers" runat="server" /></b><span>Members</span></div>
    <div class="adm-stat"><b><asp:Label ID="lblAdmins" runat="server" /></b><span>Admins</span></div>
    <div class="adm-stat"><b><asp:Label ID="lblProducts" runat="server" /></b><span>Products</span></div>
    <div class="adm-stat"><b><asp:Label ID="lblMessages" runat="server" /></b><span>Messages</span></div>
    <div class="adm-stat"><b><asp:Label ID="lblSubs" runat="server" /></b><span>Subscribers</span></div>
    <div class="adm-stat"><b><asp:Label ID="lblOrders" runat="server" /></b><span>Orders</span></div>
  </div>

  <h3 class="adm-h">Recent Cash on Delivery orders</h3>
  <div class="tbl-wrap">
    <table class="tbl">
      <thead><tr><th>Order</th><th>Customer</th><th>Items</th><th>Contact</th><th>Delivery address</th><th>Total</th><th>Payment</th><th>Status</th><th>Placed</th></tr></thead>
      <tbody>
        <asp:Repeater ID="rptOrders" runat="server">
          <ItemTemplate>
            <tr>
              <td data-label="Order">#<%# Eval("OrderId") %></td>
              <td data-label="Customer"><b><%# Server.HtmlEncode(Convert.ToString(Eval("CustomerName"))) %></b><br /><%# Server.HtmlEncode(Convert.ToString(Eval("Email"))) %></td>
              <td data-label="Items"><%# Server.HtmlEncode(Convert.ToString(Eval("ItemsSummary"))) %></td>
              <td data-label="Contact"><%# Server.HtmlEncode(Convert.ToString(Eval("Phone"))) %></td>
              <td data-label="Delivery address"><%# Server.HtmlEncode(Convert.ToString(Eval("AddressLine"))) %><br /><%# Server.HtmlEncode(Convert.ToString(Eval("City"))) %>, <%# Server.HtmlEncode(Convert.ToString(Eval("State"))) %> <%# Server.HtmlEncode(Convert.ToString(Eval("PostalCode"))) %></td>
              <td data-label="Total"><b>&#8377;<%# Eval("TotalAmount", "{0:#,##0}") %></b></td>
              <td data-label="Payment"><%# Server.HtmlEncode(Convert.ToString(Eval("PaymentMethod"))) %></td>
              <td data-label="Status"><span class="order-status"><%# Server.HtmlEncode(Convert.ToString(Eval("OrderStatus"))) %></span></td>
              <td data-label="Placed"><%# Convert.ToDateTime(Eval("CreatedAt")).ToString("dd MMM yyyy, hh:mm tt") %></td>
            </tr>
          </ItemTemplate>
        </asp:Repeater>
      </tbody>
    </table>
  </div>
  <asp:Label ID="lblNoOrders" runat="server" CssClass="adm-empty" Visible="false" Text="No orders yet." />

  <h3 class="adm-h">Members</h3>
  <div class="tbl-wrap">
    <table class="tbl">
      <thead><tr><th>Name</th><th>Email</th><th>Role</th><th>Joined</th><th>Actions</th></tr></thead>
      <tbody>
        <asp:Repeater ID="rptUsers" runat="server" OnItemCommand="rptUsers_ItemCommand">
          <ItemTemplate>
            <tr>
              <td data-label="Name"><%# Server.HtmlEncode(Convert.ToString(Eval("FullName"))) %></td>
              <td data-label="Email"><%# Server.HtmlEncode(Convert.ToString(Eval("Email"))) %></td>
              <td data-label="Role"><span class="role <%# Convert.ToString(Eval("Role")) == "Admin" ? "r-admin" : "r-cust" %>"><%# Server.HtmlEncode(Convert.ToString(Eval("Role"))) %></span></td>
              <td data-label="Joined"><%# Convert.ToDateTime(Eval("CreatedAt")).ToString("dd MMM yyyy") %></td>
              <td data-label="Actions" class="acts">
                <asp:LinkButton runat="server" CssClass="act" CommandName="toggle" CommandArgument='<%# Eval("UserId") %>' Visible='<%# !IsSelf(Eval("Email")) %>' CausesValidation="false"><%# Convert.ToString(Eval("Role")) == "Admin" ? "Make customer" : "Make admin" %></asp:LinkButton>
                <asp:LinkButton runat="server" CssClass="act danger" CommandName="remove" CommandArgument='<%# Eval("UserId") %>' Visible='<%# !IsSelf(Eval("Email")) %>' CausesValidation="false" OnClientClick="return confirm('Delete this member?');">Delete</asp:LinkButton>
                <span class="you" style='<%# IsSelf(Eval("Email")) ? "" : "display:none" %>'>You</span>
              </td>
            </tr>
          </ItemTemplate>
        </asp:Repeater>
      </tbody>
    </table>
  </div>

  <h3 class="adm-h">Latest contact messages</h3>
  <div class="tbl-wrap">
    <table class="tbl">
      <thead><tr><th>From</th><th>Email</th><th>Subject</th><th>Message</th><th>Date</th></tr></thead>
      <tbody>
        <asp:Repeater ID="rptMsgs" runat="server">
          <ItemTemplate>
            <tr>
              <td data-label="From"><%# Server.HtmlEncode(Convert.ToString(Eval("FullName"))) %></td>
              <td data-label="Email"><%# Server.HtmlEncode(Convert.ToString(Eval("Email"))) %></td>
              <td data-label="Subject"><%# Server.HtmlEncode(Convert.ToString(Eval("Subject"))) %></td>
              <td data-label="Message"><%# Server.HtmlEncode(Convert.ToString(Eval("Message"))) %></td>
              <td data-label="Date"><%# Convert.ToDateTime(Eval("CreatedAt")).ToString("dd MMM yyyy") %></td>
            </tr>
          </ItemTemplate>
        </asp:Repeater>
      </tbody>
    </table>
  </div>
  <asp:Label ID="lblNoMsgs" runat="server" CssClass="adm-empty" Visible="false" Text="No messages yet." />

  <h3 class="adm-h">Newsletter subscribers</h3>
  <div class="tbl-wrap">
    <table class="tbl">
      <thead><tr><th>Email</th><th>Subscribed</th></tr></thead>
      <tbody>
        <asp:Repeater ID="rptSubs" runat="server">
          <ItemTemplate>
            <tr>
              <td data-label="Email"><%# Server.HtmlEncode(Convert.ToString(Eval("Email"))) %></td>
              <td data-label="Subscribed"><%# Convert.ToDateTime(Eval("CreatedAt")).ToString("dd MMM yyyy") %></td>
            </tr>
          </ItemTemplate>
        </asp:Repeater>
      </tbody>
    </table>
  </div>
  <asp:Label ID="lblNoSubs" runat="server" CssClass="adm-empty" Visible="false" Text="No subscribers yet." />
</section>
</asp:Content>
