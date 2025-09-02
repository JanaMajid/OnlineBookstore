<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="myCartPage.aspx.cs" Inherits="BookStore.User.myCartPage" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <webopt:BundleReference runat="server" Path="~/Content/cartPageSTyle.css" />

    <div class="ParentDiv">

        <div class="cartImageDiv">
            <img src="/Images/shopping-cart_2331970.png" alt="cartImg" class="cartImg" />
        </div>

        <h3>Your Shopping Cart</h3>

        <asp:GridView ID="gvCartItems" runat="server" AutoGenerateColumns="false" CssClass="cart-table" OnRowCommand="gvCartItems_RowCommand">
            <Columns>
                <asp:BoundField DataField="bookName" HeaderText="Book Name" />
                <asp:BoundField DataField="price" HeaderText="Price" DataFormatString="{0:c}" />
                <asp:BoundField DataField="Quantity" HeaderText="Quantity" />

                <asp:TemplateField HeaderText="Total">
                    <ItemTemplate>
                        <%# Convert.ToDecimal(Eval("price")) * Convert.ToInt32(Eval("Quantity")) %>
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="View Product">
                    <ItemTemplate>
                        <asp:Button ID="btnViewProduct" runat="server" Text="View" CssClass="carttableBTN" CommandName="ViewProduct" CommandArgument='<%# Eval("bookId") %>' />
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Remove">
                    <ItemTemplate>
                        <asp:Button ID="btnDeleteProduct" runat="server" Text="Remove" CssClass="carttableBTN"  CommandName="DeleteProduct" CommandArgument='<%# Eval("bookId") %>' />
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Increase Quantity">
                    <ItemTemplate>
                        <asp:Button ID="btnIncreaseQuantity" runat="server" CssClass="carttableBTN"  Text="+" CommandName="IncreaseQuantity" CommandArgument='<%# Eval("bookId") %>' />
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Decrease Quantity">
            <ItemTemplate>
                <asp:Button ID="btnDecreaseQuantity" runat="server" CssClass="carttableBTN"  Text="-" CommandName="DecreaseQuantity" CommandArgument='<%# Eval("bookId") %>' />
            </ItemTemplate>
        </asp:TemplateField>

            </Columns>
        </asp:GridView>

        <asp:Label ID="lblTotalAmount" runat="server" CssClass="totalAmount"></asp:Label>
        <asp:Button ID="btnChkOut" runat="server" Text="Check Out!" CssClass="btnChkOut" OnClick="btnChkOut_Click" />

    </div>



</asp:Content>
