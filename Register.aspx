<%@ Page Title="Register" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="Register.aspx.cs" Inherits="RegisterPage" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
<section class="block page">
  <div class="head"><h2>Create your account</h2><p>Join LOVA for skincare tips and news.</p></div>
  <asp:Panel ID="pnlForm" runat="server" CssClass="form" DefaultButton="btnRegister">
    <label for="<%= txtName.ClientID %>">Full name</label>
    <asp:TextBox ID="txtName" runat="server" MaxLength="100" ValidationGroup="reg" autocomplete="name" />
    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtName" ErrorMessage="Enter your name." CssClass="err" Display="Dynamic" ValidationGroup="reg" />
    <label for="<%= txtEmail.ClientID %>">Email</label>
    <asp:TextBox ID="txtEmail" runat="server" TextMode="Email" MaxLength="150" ValidationGroup="reg" autocomplete="email" />
    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtEmail" ErrorMessage="Enter your email." CssClass="err" Display="Dynamic" ValidationGroup="reg" />
    <asp:RegularExpressionValidator runat="server" ControlToValidate="txtEmail" ErrorMessage="Enter a valid email." ValidationExpression="^[^@\s]+@[^@\s]+\.[^@\s]+$" CssClass="err" Display="Dynamic" ValidationGroup="reg" />
    <label for="<%= txtPassword.ClientID %>">Password</label>
    <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" MaxLength="128" ValidationGroup="reg" autocomplete="new-password" />
    <small class="hint">Use a password between 12 and 128 characters.</small>
    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtPassword" ErrorMessage="Enter a password." CssClass="err" Display="Dynamic" ValidationGroup="reg" />
    <asp:RegularExpressionValidator runat="server" ControlToValidate="txtPassword" ErrorMessage="Use a password between 12 and 128 characters." ValidationExpression="^.{12,128}$" CssClass="err" Display="Dynamic" ValidationGroup="reg" />
    <label for="<%= txtConfirm.ClientID %>">Confirm password</label>
    <asp:TextBox ID="txtConfirm" runat="server" TextMode="Password" MaxLength="128" ValidationGroup="reg" autocomplete="new-password" />
    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtConfirm" ErrorMessage="Confirm your password." CssClass="err" Display="Dynamic" ValidationGroup="reg" />
    <asp:CompareValidator runat="server" ControlToValidate="txtConfirm" ControlToCompare="txtPassword" ErrorMessage="Passwords do not match." CssClass="err" Display="Dynamic" ValidationGroup="reg" />
    <asp:Button ID="btnRegister" runat="server" Text="Create account" CssClass="btn" ValidationGroup="reg" OnClick="btnRegister_Click" />
    <asp:Label ID="lblErr" runat="server" CssClass="err" />
    <p class="alt">Already have an account? <a href="Login.aspx">Log in</a></p>
  </asp:Panel>
</section>
</asp:Content>
