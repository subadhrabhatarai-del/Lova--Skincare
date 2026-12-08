<%@ Page Title="Log in" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="Login.aspx.cs" Inherits="LoginPage" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
<section class="block page auth-page">
  <div class="auth-layout">
    <aside class="auth-story">
      <span class="auth-kicker">A little care, every day</span>
      <div class="auth-mark" aria-hidden="true"><span class="leaf"></span></div>
      <h1>Your LOVA, your way.</h1>
      <p>Sign in to continue to your personal skincare space, or securely manage the LOVA experience.</p>
      <div class="auth-roles" aria-label="Available account areas">
        <div class="auth-role"><span class="auth-role-icon" aria-hidden="true">&#10022;</span><span><b>Customer</b><small>Your account and skincare profile</small></span></div>
        <div class="auth-role"><span class="auth-role-icon" aria-hidden="true">&#10023;</span><span><b>Administrator</b><small>LOVA management dashboard</small></span></div>
      </div>
      <p class="auth-note">Your account permissions choose the right space after sign-in.</p>
    </aside>

    <asp:Panel ID="pnlForm" runat="server" CssClass="auth-card" DefaultButton="btnLogin">
      <span class="auth-card-kicker">Welcome back</span>
      <h2>Sign in to LOVA</h2>
      <p class="auth-card-copy">Use the email and password linked to your account.</p>

      <div class="auth-field">
        <label for="<%= txtEmail.ClientID %>">Email address</label>
        <asp:TextBox ID="txtEmail" runat="server" CssClass="auth-input" TextMode="Email" MaxLength="150" ValidationGroup="login" autocomplete="username" placeholder="you@example.com" />
        <asp:RequiredFieldValidator runat="server" ControlToValidate="txtEmail" ErrorMessage="Enter your email address." CssClass="err" Display="Dynamic" ValidationGroup="login" />
        <asp:RegularExpressionValidator runat="server" ControlToValidate="txtEmail" ErrorMessage="Enter a valid email address." ValidationExpression="^[^@\s]+@[^@\s]+\.[^@\s]+$" CssClass="err" Display="Dynamic" ValidationGroup="login" />
      </div>

      <div class="auth-field">
        <label for="<%= txtPassword.ClientID %>">Password</label>
        <div class="auth-password">
    <asp:TextBox ID="txtPassword" runat="server" CssClass="auth-input" TextMode="Password" MaxLength="128" ValidationGroup="login" autocomplete="current-password" placeholder="Your password" />
          <button type="button" class="auth-reveal" id="authReveal" aria-label="Show password" aria-pressed="false">Show</button>
        </div>
        <asp:RequiredFieldValidator runat="server" ControlToValidate="txtPassword" ErrorMessage="Enter your password." CssClass="err" Display="Dynamic" ValidationGroup="login" />
      </div>

      <div class="auth-options">
        <asp:CheckBox ID="chkRemember" runat="server" Text="Keep me signed in" CssClass="remember" />
        <a href="Contact.aspx">Need help?</a>
      </div>
      <asp:Button ID="btnLogin" runat="server" Text="Sign in" CssClass="btn auth-submit" ValidationGroup="login" OnClick="btnLogin_Click" />
      <asp:Label ID="lblErr" runat="server" CssClass="auth-error" role="alert" />
      <p class="auth-switch">New to LOVA? <a href="Register.aspx">Create a customer account</a></p>
      <p class="auth-privacy"><span aria-hidden="true">&#9827;</span> Your password is protected with secure, salted hashing.</p>
    </asp:Panel>
  </div>
</section>
<script>
(function () {
  var password = document.getElementById('<%= txtPassword.ClientID %>');
  var reveal = document.getElementById('authReveal');
  if (!password || !reveal) return;
  reveal.addEventListener('click', function () {
    var show = password.type === 'password';
    password.type = show ? 'text' : 'password';
    reveal.textContent = show ? 'Hide' : 'Show';
    reveal.setAttribute('aria-label', show ? 'Hide password' : 'Show password');
    reveal.setAttribute('aria-pressed', show ? 'true' : 'false');
  });
})();
</script>
</asp:Content>
