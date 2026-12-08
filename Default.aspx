<%@ Page Title="Home" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="_Default" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

<section class="hp">
  <div class="hp-text">
    <h1><span class="line">Discover Your</span> <span class="line">Natural Glow</span></h1>
    <p class="rise d2">Enhance your skin's natural beauty with our botanical and hydrating skincare essentials.</p>
    <div class="rise d3"><a class="btn" href="Products.aspx">Shop Now</a></div>
    <div class="chips rise d4"><span>&#127811; Botanical</span><span>&#128167; Hydrating</span><span>&#10048; Radiance</span></div>
  </div>
  <div class="hp-photo"><img src="Images/hero.jpg" alt="Woman with glowing skin" /><div class="sparkles" id="sparkles"></div></div>
  <div class="caps2">
    <asp:Repeater ID="rptHero" runat="server">
      <ItemTemplate>
        <a class="cap2 c<%# Container.ItemIndex %>" href="Products.aspx"><img class="capimg" src="<%# ProductPresentation.ImageUrl(Eval("ImageUrl")) %>" alt="<%# System.Web.HttpUtility.HtmlAttributeEncode(Convert.ToString(Eval("Name"))) %>" /><span class="code tagp"><%# Server.HtmlEncode(Convert.ToString(Eval("Tag"))) %></span><div class="capinfo"><h3><%# Server.HtmlEncode(Convert.ToString(Eval("Name"))) %></h3><span class="code pill">&#8377;<%# Eval("Price","{0:#,##0}") %></span></div></a>
      </ItemTemplate>
    </asp:Repeater>
  </div>
</section>

<asp:Label ID="lblErr" runat="server" CssClass="err wide" />

<section class="catrow reveal">
  <a class="catc" href="Products.aspx"><svg viewBox="0 0 24 24" width="30" height="30" fill="none" stroke="currentColor" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round"><path d="M12 3C8 8.5 6 11.5 6 15a6 6 0 0 0 12 0c0-3.500-2-6.500-6-12z"/><path d="M9.500 15.500a2.500 2.500 0 0 0 2 2"/></svg><span>Hydration<br>Serums</span></a>
  <a class="catc" href="Products.aspx"><svg viewBox="0 0 24 24" width="30" height="30" fill="none" stroke="currentColor" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round"><path d="M5 8c0-3 3-5 7-5s7 2 7 5v3c0 5-3 9-7 9s-7-4-7-9z"/><path d="M8.500 10.500h2M13.500 10.500h2M9.500 15c1.500 1 3.500 1 5 0"/></svg><span>Revitalizing<br>Masks</span></a>
  <a class="catc" href="Products.aspx"><svg viewBox="0 0 24 24" width="30" height="30" fill="none" stroke="currentColor" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round"><path d="M12 21C5 17 3 10 8 3c1 6 6 6 12 5-1 8-4 12-8 14z"/><path d="M8 16c3-3 6-5 9-7"/></svg><span>Gentle<br>Peels</span></a>
  <a class="catc" href="Products.aspx"><svg viewBox="0 0 24 24" width="30" height="30" fill="none" stroke="currentColor" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round"><path d="M9 4l1.500 4.500L15 10l-4.500 1.500L9 16l-1.500-4.500L3 10l4.500-1.500zM18 13l.8 2.200L21 16l-2.200.8L18 19l-.8-2.200L15 16l2.200-.8z"/></svg><span>Radiant<br>Glow</span></a>
</section>

<section class="block" id="about">
  <div class="head reveal"><h2>Skincare that respects your skin</h2><p>A short list of proven ingredients in every formula, reviewed by dermatologists.</p></div>
  <div class="feats">
    <div class="feat reveal"><i class="ic">&#127807;</i><h3>Botanical actives</h3><p>Aloe, green tea and chamomile sourced responsibly.</p></div>
    <div class="feat reveal"><i class="ic">&#128167;</i><h3>Deep hydration</h3><p>Hyaluronic acid and ceramides lock moisture in all day.</p></div>
    <div class="feat reveal"><i class="ic">&#10024;</i><h3>Visible radiance</h3><p>Vitamin C brightens tone and fades dark spots.</p></div>
  </div>
</section>

<section class="block">
  <div class="head reveal"><h2>Featured products</h2><p>Our most loved essentials.</p></div>
  <div class="grid">
    <asp:Repeater ID="rptFeatured" runat="server" OnItemCommand="rptFeatured_ItemCommand">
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

<section class="block">
  <div class="head reveal"><h2>Your routine in three steps</h2></div>
  <div class="steps">
    <div class="step reveal"><b>1</b><h3>Cleanse</h3><p>Remove the day without stripping your skin.</p></div>
    <div class="step reveal"><b>2</b><h3>Treat</h3><p>Apply a serum matched to your goals.</p></div>
    <div class="step reveal"><b>3</b><h3>Protect</h3><p>Seal in moisture and use sunscreen in the morning.</p></div>
  </div>
</section>

<section class="block advisers">
  <div class="head reveal"><h2>Meet our skin advisers</h2><p>Friendly guidance for your everyday skin concerns.</p></div>
  <div class="advgrid"><article class="adv reveal"><img class="avatar" src="Images/advisers/a1.jpg" alt="Dr. Ananya Sharma"><h3>Dr. Ananya Sharma</h3><span class="role">Skin adviser</span><a class="btn ask" href="Contact.aspx">Ask a question <i>&rsaquo;</i></a></article><article class="adv reveal"><img class="avatar" src="Images/advisers/a2.jpg" alt="Dr. Riya Mehta"><h3>Dr. Riya Mehta</h3><span class="role">Skin adviser</span><a class="btn ask" href="Contact.aspx">Ask a question <i>&rsaquo;</i></a></article><article class="adv reveal"><img class="avatar" src="Images/advisers/a3.jpg" alt="Dr. Priya Lama"><h3>Dr. Priya Lama</h3><span class="role">Skin adviser</span><a class="btn ask" href="Contact.aspx">Ask a question <i>&rsaquo;</i></a></article></div>
</section>

<section class="cta reveal"><h2>Not sure where to start?</h2><p>Tell us about your skin and we will suggest a routine.</p><a class="btn light" href="Contact.aspx">Talk to us</a></section>
</asp:Content>
