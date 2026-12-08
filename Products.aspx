<%@ Page Title="Products" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="Products.aspx.cs" Inherits="ProductsPage" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
<section class="block page">
  <div class="head"><h2>Our products</h2><p>Botanical formulas for every step of your routine.</p></div>
  <div class="filter"><label for="<%= ddlCat.ClientID %>">Category</label>
    <asp:DropDownList ID="ddlCat" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlCat_Changed" /></div>
  <asp:Label ID="lblCount" runat="server" CssClass="count" />
  <asp:Label ID="lblErr" runat="server" CssClass="err wide" />
  <div class="grid">
    <asp:Repeater ID="rptProducts" runat="server" OnItemCommand="rptProducts_ItemCommand">
      <ItemTemplate>
        <article class="card reveal"><span class="tag"><%# Server.HtmlEncode(Convert.ToString(Eval("Tag"))) %></span>
          <div class="pimg"><img src="<%# ProductPresentation.ImageUrl(Eval("ImageUrl")) %>" alt="<%# System.Web.HttpUtility.HtmlAttributeEncode(Convert.ToString(Eval("Name"))) %>" loading="lazy" /></div>
          <h3><%# Server.HtmlEncode(Convert.ToString(Eval("Name"))) %></h3><p><%# Server.HtmlEncode(Convert.ToString(Eval("Description"))) %></p>
          <div class="price"><b>&#8377;<%# Eval("Price","{0:#,##0}") %></b><asp:LinkButton runat="server" CssClass="btn small add-cart" Text="Add to cart" CommandName="add" CommandArgument='<%# Eval("ProductId") %>' CausesValidation="false" /></div>
        </article>
      </ItemTemplate>
    </asp:Repeater>
  </div>
</section>
</asp:Content>
