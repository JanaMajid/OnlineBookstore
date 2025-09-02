<%@ Page Title="About" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="About.aspx.cs" Inherits="BookStore.About" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <webopt:bundlereference runat="server" path="~/Content/aboutUsPageStyle.css" />

    <div class="containerDiv">

        <div class="Div2">
            <img src="/Images/aboutUs.png" alt="bookStackImg" class="bookStackImg" />
        </div>

         <div class="Div1">

            <h1>About Us</h1>
            <p>Welcome to our Online Book Store, your one-stop destination for all things books!
            We are passionate about connecting readers with the stories, knowledge, and inspiration they seek. 
            Whether you're a fan of timeless classics, cutting-edge fiction, or specialized genres, we have something 
            for everyone. Our carefully curated collection spans across a wide range of categories, ensuring that no matter 
            your interests, you'll find the perfect book.
            <br />
            At our Online Book Store, we believe in the power of reading to expand horizons and enrich lives. 
            Our mission is to provide an easy and enjoyable shopping experience, offering not only a 
            diverse catalog but also excellent customer service. We are committed to delivering your books with 
            the utmost care and ensuring your satisfaction at every step.
            <br />
            Join us in celebrating the world of literature. Happy reading!
            <br />
            This website was developed by Jana, 
            a software engineering student and academic researcher at
            Al-Zaytoonah University of Jordan. I hope you like it! :)
            </p>
        </div>

       
    </div>

     <div class="littleBtnDiv">
         <asp:Button ID="btnChatbot" runat="server" Text="" CssClass="btnChatbot"
    OnClientClick="window.open('https://landbot.online/v3/H-2630064-EAZXGJBTMKOLB9BV/index.html', '_blank'); return false;" />
        <asp:Button ID="btnCart" runat="server" Text="" CssClass="btnCart" PostBackUrl="~/User/myCartPage.aspx"/>
        <asp:Button ID="btnWishlist" runat="server" Text="" CssClass="btnWishlist" PostBackUrl="~/User/wishListPage.aspx"/>
    </div>


</asp:Content>
