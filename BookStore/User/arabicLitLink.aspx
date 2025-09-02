<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="arabicLitLink.aspx.cs" Inherits="BookStore.User.arabicLitLink" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

     <webopt:bundlereference runat="server" path="~/Content/productPageStyle.css" />

    <asp:Label ID="lblAddToCart" runat="server" CssClass="messageLabel" ForeColor="Green"></asp:Label>

    <div class="cateHeaderDiv">
        <img src="/Images/cateHeader.png" alt="cateHeader" class="cateHeader" />
        <h3>Arabic Literature</h3>
    </div>
    
    <asp:Repeater ID="Repeater1" runat="server" OnItemCommand="repFiction_ItemCommand">
        <ItemTemplate>
            <div class="product">
                <img src='<%# Eval("bookImageURL") %>' alt='<%# Eval("bookName") %>' class="product-image" />
                <h3><%# Eval("bookName") %></h3>
                <p>Price: <%# Eval("price") %> $</p>
                <p>
                    <%# Convert.ToInt32(Eval("Quantity")) > 0 ? "" : "Out of Stock" %>
                </p>
                <!-- Conditionally render the Add to Cart button -->
                <asp:Button ID="btnCart" runat="server"
                    Text=""
                    CommandName='<%# Convert.ToInt32(Eval("Quantity")) > 0 ? "AddToCart" : string.Empty %>'
                    CommandArgument='<%# Convert.ToInt32(Eval("Quantity")) > 0 ? Eval("bookId") : string.Empty %>'
                    CssClass='<%# Convert.ToInt32(Eval("Quantity")) > 0 ? "btnCart" : "btnCart out-of-stock" %>'
                    Enabled='<%# Convert.ToInt32(Eval("Quantity")) > 0 %>' />

                <!-- Wishlist button -->
                <asp:Button ID="btnWishlist" runat="server" Text=""
                    CommandName="AddToWishlist" CommandArgument='<%# Eval("bookId") %>' CssClass="btnWishlist" />

                <a href="ProductDetails.aspx?bookId=<%# Eval("bookId") %>">View Details</a>
            </div>
        </ItemTemplate>
    </asp:Repeater>


      
</asp:Content>
