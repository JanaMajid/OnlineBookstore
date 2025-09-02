<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="checkoutPage.aspx.cs" Inherits="BookStore.User.checkoutPage" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <webopt:BundleReference runat="server" Path="~/Content/checkoutPageStyle.css" />

  

    <div class="parentDiv">
        <h3>Checkout</h3>
        <fieldset>
            <asp:Label ID="lblName" runat="server" Text="Name:"></asp:Label><br />
            <asp:TextBox ID="txtName" runat="server"></asp:TextBox><br />

             <asp:Label ID="lblPhone" runat="server" Text="Phone:"></asp:Label><br />
            <asp:TextBox ID="txtPhone" runat="server"></asp:TextBox><br />

             <asp:Label ID="lbleEmail" runat="server" Text="Email:"></asp:Label><br />
            <asp:TextBox ID="txtEmail" runat="server"></asp:TextBox><br />

        <asp:Label ID="lblAddress" runat="server" Text="Address:"></asp:Label><br />
        <asp:TextBox ID="txtAddress" runat="server" TextMode="MultiLine"></asp:TextBox><br />

        <asp:Label ID="lblMethod" runat="server" Text="Payment Method:"></asp:Label><br />
        <asp:DropDownList ID="ddlPaymentMethod" runat="server">
            <asp:ListItem Text="Credit Card on delivery" Value="CreditCard"></asp:ListItem>
            <asp:ListItem Text="Cash on delivery" Value="Cash"></asp:ListItem>
        </asp:DropDownList><br />

        </fieldset>
        

       <asp:GridView ID="gvCartItems" runat="server" AutoGenerateColumns="false">
        <Columns>
            <asp:BoundField DataField="bookName" HeaderText="Book Name" />
            <asp:BoundField DataField="price" HeaderText="Price" DataFormatString="{0:c}" />
            <asp:BoundField DataField="Quantity" HeaderText="Quantity" />
            <asp:TemplateField HeaderText="Total">
                <ItemTemplate>
                    <%# Convert.ToDecimal(Eval("price")) * Convert.ToInt32(Eval("Quantity")) %>
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>

     <asp:Label ID="lblTotalAmount" runat="server" CssClass="totalAmount"></asp:Label>
        <br />
    <asp:Button ID="btnConfirmOrder" runat="server" Text="Confirm Order" CssClass="btnConfirmOrder" OnClick="btnConfirmOrder_Click" />
    </div>

</asp:Content>
