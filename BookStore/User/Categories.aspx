<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Categories.aspx.cs" Inherits="BookStore.demo.Categories" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <webopt:bundlereference runat="server" path="~/Content/allCategStyle.css" />

    <div class="littleBtnDiv">
        <asp:Button ID="btnChatbot" runat="server" Text="" CssClass="btnChatbot"
    OnClientClick="window.open('https://landbot.online/v3/H-2630064-EAZXGJBTMKOLB9BV/index.html', '_blank'); return false;" />

        <asp:Button ID="btnCart" runat="server" Text="" CssClass="btnCart" PostBackUrl="~/User/myCartPage.aspx"/>
        <asp:Button ID="btnWishlist" runat="server" Text="" CssClass="btnWishlist" PostBackUrl="~/User/wishListPage.aspx"/>
    </div>

    <div class="bgImgDiv">
        <img src="/Images/world-book-day-background.png" alt="cateImg" class="cateImg" />
    </div>

    <a href="non-FictionLink" class="non-FictionLink">Non-Fiction</a>
    <a href="fictionLink" class="fictionLink">Fiction</a>
    <a href="childBooksLink" class="childBooksLinke">Children's Books</a>
    <a href="academicProfLink" class="academicProfLink">Academic & Professional</a>
    <a href="religionLink" class="religionLink">Religion</a>
    <a href="graphComLink" class="graphicComicsLink">Graphic Novels & Comics</a>
    <a href="poetryLink" class="poetryLink">Poetry</a>
    <a href="arabicLitLink" class="arabicLiteratureLink">Arabic Literature</a>



</asp:Content>
