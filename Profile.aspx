<%@ Page Title="My profile" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="Profile.aspx.cs" Inherits="ProfilePage" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
<section class="block page">
  <div class="head"><h2><asp:Label ID="lblPageTitle" runat="server" /></h2><p><asp:Label ID="lblPageIntro" runat="server" /></p></div>
  <div class="pf-wrap">
    <asp:Label ID="lblMsg" runat="server" CssClass="adm-msg" />

    <div class="pf-card">
      <div class="pf-av"><asp:Label ID="lblAv" runat="server" /></div>
      <h3><asp:Label ID="lblName" runat="server" /></h3>
      <p class="pf-email"><asp:Label ID="lblEmail" runat="server" /></p>
      <div class="pf-meta">
        <span class="role r-cust" id="spRole" runat="server"><asp:Label ID="lblRole" runat="server" /></span>
        <span class="pf-since">Member since <asp:Label ID="lblSince" runat="server" /></span>
      </div>
      <a id="lnkAdminDash" runat="server" class="btn small" href="Admin.aspx" visible="false">Open admin dashboard</a>
    </div>

    <asp:Panel ID="pnlCustomerStart" runat="server" CssClass="pf-next">
      <span class="auth-card-kicker">Your next step</span>
      <h3>Build a routine that feels like you.</h3>
      <p>Explore botanical care and find the products that fit your skin goals.</p>
      <a class="btn small" href="Products.aspx">Explore the collection</a>
    </asp:Panel>

    <asp:Panel ID="pnlName" runat="server" CssClass="form" DefaultButton="btnSave">
      <h3 class="pf-h">Edit details</h3>
      <label for="<%= txtName.ClientID %>">Full name</label>
      <asp:TextBox ID="txtName" runat="server" MaxLength="100" ValidationGroup="pf" />
      <asp:RequiredFieldValidator runat="server" ControlToValidate="txtName" ErrorMessage="Enter your name." CssClass="err" Display="Dynamic" ValidationGroup="pf" />
      <label>Email</label>
      <asp:TextBox ID="txtEmailRo" runat="server" ReadOnly="true" />
      <asp:Button ID="btnSave" runat="server" Text="Save changes" CssClass="btn" ValidationGroup="pf" OnClick="btnSave_Click" />
    </asp:Panel>

    <asp:Panel ID="pnlPwd" runat="server" CssClass="form" DefaultButton="btnPwd">
      <h3 class="pf-h">Change password</h3>
      <label for="<%= txtCur.ClientID %>">Current password</label>
      <asp:TextBox ID="txtCur" runat="server" TextMode="Password" MaxLength="128" ValidationGroup="pw" autocomplete="current-password" />
      <asp:RequiredFieldValidator runat="server" ControlToValidate="txtCur" ErrorMessage="Enter your current password." CssClass="err" Display="Dynamic" ValidationGroup="pw" />
      <label for="<%= txtNew.ClientID %>">New password</label>
      <asp:TextBox ID="txtNew" runat="server" TextMode="Password" MaxLength="128" ValidationGroup="pw" autocomplete="new-password" />
      <small class="hint">Use a password between 12 and 128 characters.</small>
      <asp:RegularExpressionValidator runat="server" ControlToValidate="txtNew" ErrorMessage="Use a password between 12 and 128 characters." ValidationExpression="^.{12,128}$" CssClass="err" Display="Dynamic" ValidationGroup="pw" />
      <asp:RequiredFieldValidator runat="server" ControlToValidate="txtNew" ErrorMessage="Enter a new password." CssClass="err" Display="Dynamic" ValidationGroup="pw" />
      <label for="<%= txtNew2.ClientID %>">Confirm new password</label>
      <asp:TextBox ID="txtNew2" runat="server" TextMode="Password" MaxLength="128" ValidationGroup="pw" autocomplete="new-password" />
      <asp:CompareValidator runat="server" ControlToValidate="txtNew2" ControlToCompare="txtNew" ErrorMessage="Passwords do not match." CssClass="err" Display="Dynamic" ValidationGroup="pw" />
      <asp:Button ID="btnPwd" runat="server" Text="Update password" CssClass="btn" ValidationGroup="pw" OnClick="btnPwd_Click" />
    </asp:Panel>
  </div>
</section>
</asp:Content>
