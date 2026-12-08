<%@ Page Title="Your cart" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="Cart.aspx.cs" Inherits="CartPage" MaintainScrollPositionOnPostBack="true" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
<section class="block page cart-page">
  <div class="head"><span class="auth-card-kicker">A little care, on its way</span><h2>Your cart</h2><p>Review your picks and choose cash on delivery at checkout.</p></div>
  <asp:Label ID="lblCartError" runat="server" CssClass="cart-error" role="alert" />

  <asp:Panel ID="pnlThankYou" runat="server" CssClass="order-thanks" Visible="false">
    <div class="thanks-mark" aria-hidden="true">&#10003;</div>
    <span class="auth-card-kicker">Order placed</span>
    <h2>Thank you for your order!</h2>
    <p>Your LOVA order <b>#<asp:Label ID="lblOrderId" runat="server" /></b> is confirmed.</p>
    <div class="thanks-total"><span>Order total</span><b>&#8377;<asp:Label ID="lblOrderTotal" runat="server" /></b></div>
    <div class="cod-note"><b>Cash on Delivery</b><span>Please pay the delivery partner when your order arrives.</span></div>
    <asp:Label ID="lblNotificationStatus" runat="server" CssClass="order-notice" role="status" />
    <a class="btn" href="Products.aspx">Continue shopping</a>
  </asp:Panel>

  <asp:Panel ID="pnlEmpty" runat="server" CssClass="cart-empty" Visible="false">
    <div class="empty-leaf" aria-hidden="true"><span class="leaf"></span></div>
    <h3>Your cart is ready for a little care.</h3>
    <p>Explore the LOVA collection and add your favourites here.</p>
    <a class="btn" href="Products.aspx">Explore products</a>
  </asp:Panel>

  <asp:Panel ID="pnlCart" runat="server" Visible="false">
    <div class="cart-layout">
      <div class="cart-items-panel">
        <div class="cart-items-head"><h3>Your picks</h3><span><asp:Label ID="lblItemCount" runat="server" /></span></div>
        <asp:Repeater ID="rptItems" runat="server" OnItemCommand="rptItems_ItemCommand">
          <ItemTemplate>
            <article class="cart-item">
              <img src="<%# ProductPresentation.ImageUrl(Eval("ImageUrl")) %>" alt="<%# System.Web.HttpUtility.HtmlAttributeEncode(Convert.ToString(Eval("Name"))) %>" />
              <div class="cart-item-info">
                <h4><%# Server.HtmlEncode(Convert.ToString(Eval("Name"))) %></h4>
                <span class="cart-unit">&#8377;<%# Eval("Price", "{0:#,##0}") %> each</span>
                <div class="cart-item-bottom">
                  <div class="qty-control" aria-label="Change quantity">
                    <asp:LinkButton runat="server" CssClass="qty-btn" Text="&#8722;" CommandName="decrease" CommandArgument='<%# Eval("ProductId") %>' CausesValidation="false" aria-label="Decrease quantity" />
                    <span><%# Eval("Quantity") %></span>
                    <asp:LinkButton runat="server" CssClass="qty-btn" Text="+" CommandName="increase" CommandArgument='<%# Eval("ProductId") %>' CausesValidation="false" aria-label="Increase quantity" />
                  </div>
                  <b class="cart-line-total">&#8377;<%# Eval("LineTotal", "{0:#,##0}") %></b>
                </div>
                <asp:LinkButton runat="server" CssClass="cart-remove" Text="Remove" CommandName="remove" CommandArgument='<%# Eval("ProductId") %>' CausesValidation="false" />
              </div>
            </article>
          </ItemTemplate>
        </asp:Repeater>
        <a class="cart-back" href="Products.aspx">&#8592; Continue shopping</a>
      </div>

      <aside class="cart-summary">
        <h3>Order summary</h3>
        <div class="summary-row"><span>Subtotal</span><b>&#8377;<asp:Label ID="lblSubtotal" runat="server" /></b></div>
        <div class="summary-row"><span>Delivery</span><b class="free-delivery">FREE</b></div>
        <div class="summary-total"><span>Total to pay</span><b>&#8377;<asp:Label ID="lblTotal" runat="server" /></b></div>
        <p class="summary-safe">Your total is confirmed before you place the order.</p>

        <asp:Panel ID="pnlSignIn" runat="server" CssClass="cart-access" Visible="false">
          <h4>One quick step</h4><p>Sign in to place your order and keep it connected to your LOVA account.</p>
          <a class="btn small" href="Login.aspx?ReturnUrl=%2fCart.aspx">Sign in to continue</a>
          <a class="cart-create" href="Register.aspx?ReturnUrl=%2fCart.aspx">Create a customer account</a>
        </asp:Panel>
        <asp:Panel ID="pnlAdminNotice" runat="server" CssClass="cart-access" Visible="false">
          <h4>Customer checkout</h4><p>Cash on Delivery checkout is available with a customer account.</p>
          <a class="btn small" href="Products.aspx">Continue shopping</a>
        </asp:Panel>

        <asp:Panel ID="pnlCheckout" runat="server" CssClass="checkout-form" Visible="false" DefaultButton="btnPlaceOrder">
          <h4>Delivery details</h4>
          <label for="<%= txtName.ClientID %>">Recipient name</label>
          <asp:TextBox ID="txtName" runat="server" MaxLength="100" placeholder="Full name" ValidationGroup="order" autocomplete="name" />
          <asp:RequiredFieldValidator runat="server" ControlToValidate="txtName" ErrorMessage="Enter the recipient's name." CssClass="err" Display="Dynamic" ValidationGroup="order" />
          <label for="<%= txtPhone.ClientID %>">Mobile number</label>
          <asp:TextBox ID="txtPhone" runat="server" MaxLength="14" placeholder="10-digit mobile number" ValidationGroup="order" autocomplete="tel" />
          <asp:RequiredFieldValidator runat="server" ControlToValidate="txtPhone" ErrorMessage="Enter a mobile number." CssClass="err" Display="Dynamic" ValidationGroup="order" />
          <asp:RegularExpressionValidator runat="server" ControlToValidate="txtPhone" ErrorMessage="Enter a valid Indian mobile number." ValidationExpression="^(?:\+91[- ]?)?[6-9]\d{9}$" CssClass="err" Display="Dynamic" ValidationGroup="order" />
          <label for="<%= txtAddress.ClientID %>">Delivery address</label>
          <asp:TextBox ID="txtAddress" runat="server" TextMode="MultiLine" Rows="3" MaxLength="500" placeholder="House / flat, street, area" ValidationGroup="order" autocomplete="street-address" />
          <asp:RequiredFieldValidator runat="server" ControlToValidate="txtAddress" ErrorMessage="Enter your delivery address." CssClass="err" Display="Dynamic" ValidationGroup="order" />
          <label for="<%= txtCity.ClientID %>">City</label>
          <asp:TextBox ID="txtCity" runat="server" MaxLength="100" placeholder="City" ValidationGroup="order" autocomplete="address-level2" />
          <asp:RequiredFieldValidator runat="server" ControlToValidate="txtCity" ErrorMessage="Enter your city." CssClass="err" Display="Dynamic" ValidationGroup="order" />
          <div class="checkout-pair">
            <div><label for="<%= txtState.ClientID %>">State</label><asp:TextBox ID="txtState" runat="server" MaxLength="100" placeholder="State" ValidationGroup="order" autocomplete="address-level1" /><asp:RequiredFieldValidator runat="server" ControlToValidate="txtState" ErrorMessage="Enter your state." CssClass="err" Display="Dynamic" ValidationGroup="order" /></div>
            <div><label for="<%= txtPostal.ClientID %>">PIN code</label><asp:TextBox ID="txtPostal" runat="server" MaxLength="6" placeholder="6 digits" ValidationGroup="order" autocomplete="postal-code" /><asp:RequiredFieldValidator runat="server" ControlToValidate="txtPostal" ErrorMessage="Enter your PIN code." CssClass="err" Display="Dynamic" ValidationGroup="order" /><asp:RegularExpressionValidator runat="server" ControlToValidate="txtPostal" ErrorMessage="Use a 6-digit PIN code." ValidationExpression="^\d{6}$" CssClass="err" Display="Dynamic" ValidationGroup="order" /></div>
          </div>
          <div class="cod-choice"><span class="cod-icon" aria-hidden="true">&#8377;</span><span><b>Cash on Delivery</b><small>Pay in cash when your order arrives.</small></span><span class="cod-selected">Selected</span></div>
          <asp:Label ID="lblCheckoutError" runat="server" CssClass="checkout-error" role="alert" />
          <asp:Button ID="btnPlaceOrder" runat="server" Text="Place COD order" CssClass="btn cart-place" ValidationGroup="order" OnClick="btnPlaceOrder_Click" />
          <p class="checkout-terms">By placing your order, you confirm that your delivery details are correct.</p>
        </asp:Panel>
      </aside>
    </div>
  </asp:Panel>
</section>
</asp:Content>
