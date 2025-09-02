<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ProductDetails.aspx.cs" Inherits="BookStore.User.ProductDetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <webopt:BundleReference runat="server" Path="~/Content/productDetailsStyle.css" />

    <div class="productDetails">
        <div class="bookImgDiv">
            <asp:Image ID="imgBook" runat="server" CssClass="productImage" />
        </div>
        <div class="bookInforDiv">
            <h2>
                <asp:Literal ID="litBookName" runat="server" /></h2>
            <p>
                <strong>By</strong>
                <asp:Literal ID="litAuthorName" runat="server" />
            </p>
            <p>
                <strong>Price </strong>
                <asp:Literal ID="litPrice" runat="server" />
                $
            </p>
            <p>
                <asp:Literal ID="litDescription" runat="server" />
            </p>
            <!-- Add to Cart button -->
            <asp:Button ID="btnCart" runat="server" Text=""
                CommandName="AddToCart"
                CommandArgument='<%# Eval("bookId") %>'
                CssClass="btnCart"
                OnCommand="btnCart_Command" />
            <!-- Wishlist button -->
            <asp:Button ID="btnWishlist" runat="server" Text=""
                CommandName="AddToWishlist"
                CommandArgument='<%# Eval("bookId") %>'
                CssClass="btnWishlist"
                OnCommand="btnWishlist_Command" />

        </div>
    </div>
    <asp:Label ID="lblAddToCart" runat="server" CssClass="messageLabel" ForeColor="Green"></asp:Label>


</asp:Content>
