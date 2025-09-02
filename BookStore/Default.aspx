<%@ Page Title="Home Page" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="BookStore._Default" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

   <webopt:bundlereference runat="server" path="~/Content/defultStyle.css" />

    <img src="/Images/home1.png" alt="backgroundImage" class="backgroundImg">
    <br /> <br /> <br /> <br /> <br /> <br /> <br /> <br />

    <div >
        <h1 >The Amazing</h1>
        <h2 >Book Store</h2>
        <p >Welcome to our online book store</p>
        <asp:Button ID="btnRegister" runat="server" Text="Register Now!" PostBackUrl="~/Account/Register.aspx" CssClass="btnRegister"/>

    </div>

    <div class="littleBtnDiv">
        <asp:Button ID="btnChatbot" runat="server" Text="" CssClass="btnChatbot"
    OnClientClick="window.open('https://landbot.online/v3/H-2630064-EAZXGJBTMKOLB9BV/index.html', '_blank'); return false;" />

        <asp:Button ID="btnCart" runat="server" Text="" CssClass="btnCart" PostBackUrl="~/User/myCartPage.aspx"/>
        <asp:Button ID="btnWishlist" runat="server" Text="" CssClass="btnWishlist" PostBackUrl="~/User/wishListPage.aspx"/>
    </div>


</asp:Content>
    