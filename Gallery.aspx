<%@ Page Title="Gallery" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="Gallery.aspx.cs" Inherits="GalleryPage" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
<section class="block page">
  <div class="head"><h2>Gallery</h2><p>A closer look at the formulas, textures and packaging behind LOVA.</p></div>
  <asp:Label ID="lblErr" runat="server" CssClass="err wide" />
  <div class="gfilters" id="galFilters" role="group" aria-label="Filter gallery">
    <button type="button" class="gchip on" data-filter="">All</button>
    <asp:Repeater ID="rptCats" runat="server">
      <ItemTemplate><button type="button" class="gchip" data-filter="<%# Server.HtmlEncode(Convert.ToString(Eval("Category"))) %>"><%# Server.HtmlEncode(Convert.ToString(Eval("Category"))) %></button></ItemTemplate>
    </asp:Repeater>
  </div>
  <div class="gallery" id="gallery">
    <asp:Repeater ID="rptGallery" runat="server">
      <ItemTemplate>
        <figure class="gitem reveal" data-cat="<%# Server.HtmlEncode(Convert.ToString(Eval("Category"))) %>" tabindex="0" role="button" aria-label="View <%# Server.HtmlEncode(Convert.ToString(Eval("Name"))) %>">
          <img src="<%# ProductPresentation.ImageUrl(Eval("ImageUrl")) %>" alt="<%# System.Web.HttpUtility.HtmlAttributeEncode(Convert.ToString(Eval("Name"))) %>" loading="lazy" />
          <figcaption><b><%# Server.HtmlEncode(Convert.ToString(Eval("Name"))) %></b><small><%# Server.HtmlEncode(Convert.ToString(Eval("Category"))) %></small></figcaption>
        </figure>
      </ItemTemplate>
    </asp:Repeater>
  </div>
</section>
</asp:Content>
