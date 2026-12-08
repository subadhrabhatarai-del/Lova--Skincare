<%@ Page Title="Contact" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="Contact.aspx.cs" Inherits="ContactPage" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
<section class="block page">
  <div class="head"><h2>Contact us</h2><p>Questions about a product or your skin? We reply within two working days.</p></div>
  <asp:Panel ID="pnlForm" runat="server" CssClass="form">
    <label>Full name</label>
    <asp:TextBox ID="txtName" runat="server" MaxLength="100" ValidationGroup="contact" />
    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtName" ErrorMessage="Enter your name." CssClass="err" Display="Dynamic" ValidationGroup="contact" />
    <label>Email</label>
    <asp:TextBox ID="txtEmail" runat="server" MaxLength="150" ValidationGroup="contact" />
    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtEmail" ErrorMessage="Enter your email." CssClass="err" Display="Dynamic" ValidationGroup="contact" />
    <asp:RegularExpressionValidator runat="server" ControlToValidate="txtEmail" ErrorMessage="Enter a valid email." ValidationExpression="^[^@\s]+@[^@\s]+\.[^@\s]+$" CssClass="err" Display="Dynamic" ValidationGroup="contact" />
    <label>Subject</label>
    <asp:TextBox ID="txtSubject" runat="server" MaxLength="150" ValidationGroup="contact" />
    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtSubject" ErrorMessage="Enter a subject." CssClass="err" Display="Dynamic" ValidationGroup="contact" />
    <label>Message</label>
    <asp:TextBox ID="txtMessage" runat="server" TextMode="MultiLine" Rows="5" MaxLength="1000" ValidationGroup="contact" />
    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtMessage" ErrorMessage="Enter a message." CssClass="err" Display="Dynamic" ValidationGroup="contact" />
    <asp:Button ID="btnSend" runat="server" Text="Send message" CssClass="btn" ValidationGroup="contact" OnClick="btnSend_Click" />
    <asp:Label ID="lblErr" runat="server" CssClass="err" />
  </asp:Panel>
  <asp:Panel ID="pnlDone" runat="server" Visible="false" CssClass="form done"><h3>Thank you!</h3><p>Your message was sent. We will be in touch soon.</p></asp:Panel>
</section>
</asp:Content>
