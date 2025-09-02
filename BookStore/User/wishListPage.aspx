<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="wishListPage.aspx.cs" Inherits="BookStore.User.wishListPage" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <webopt:BundleReference runat="server" Path="~/Content/wishListStyle.css" />

    <div class="parentDiv">

        <div class="wishlistImgDiv"><img src="/Images/heart_2437924.png" alt="heartImg" class="heartImg"/></div>
        <br /><br />
        <h3>Wishlist</h3>
         <br /><br />
         <asp:GridView ID="gvWishlist" runat="server" AutoGenerateColumns="False" DataKeyNames="bookId" OnRowCommand="gvWishlist_RowCommand" OnRowDeleting="gvWishlist_RowDeleting" CssClass="gvWishlist">
    <Columns>
        <asp:BoundField DataField="bookName" HeaderText="Book Title" />
        <asp:BoundField DataField="authorName" HeaderText="Author" />
        <asp:CommandField ShowDeleteButton="True" HeaderText="Remove from wishlist" DeleteText="Remove" ItemStyle-CssClass="remove-btn"/>
    </Columns>
</asp:GridView>

    </div>
  
</asp:Content>
