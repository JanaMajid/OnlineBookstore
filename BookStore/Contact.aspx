<%@ Page Title="Contact" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Contact.aspx.cs" Inherits="BookStore.Contact" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <webopt:bundlereference runat="server" path="~/Content/contactPageStyle.css" />

    <div class="containerDiv">

        <div class="div1">
            <img src="/Images/contact.png" alt="contactImg" class="contactImg" />
        </div>
         <div class="div2">
             <h1>Contact Me!</h1>
             <a href="mailto: janamajid6@gmail.com" class="emailLink">Via my <strong>Email</strong></a>
             <asp:Button ID="chatBotBtn" runat="server" Text="Ask our ChatBot!" CssClass="chatBotBtn"
                 OnClientClick="window.open('https://landbot.online/v3/H-2630064-EAZXGJBTMKOLB9BV/index.html', '_blank'); return false;"/>
         </div>

    </div>
</asp:Content>
