<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="orderHistoryPage.aspx.cs" Inherits="BookStore.User.orderHistoryPage" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <webopt:bundlereference runat="server" path="~/Content/orderHistoryPageStyle.css" />

    <div class="parentDiv">

        <h4>Orders History</h4>

        <asp:GridView ID="GridViewOrderHistory" runat="server" AutoGenerateColumns="false" CssClass="gvOrderHistory" OnRowCommand="GridViewOrderHistory_RowCommand">
    <Columns>
        <asp:BoundField DataField="orderId" HeaderText="Order ID" />
        <asp:BoundField DataField="orderDate" HeaderText="Order Date" />
        <asp:BoundField DataField="status" HeaderText="Status" />
        <asp:BoundField DataField="paymentMethod" HeaderText="Payment Method" />
        <asp:TemplateField HeaderText="Total Quantity">
            <ItemTemplate>
                <%# Eval("TotalQuantity") %>
            </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Total Amount">
            <ItemTemplate>
                <%# Eval("TotalAmount") %>
            </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Actions">
            <ItemTemplate>
                <asp:Button ID="btnDeliver" runat="server" Text="Deliver" CommandName="DeliverOrder" CommandArgument='<%# Eval("orderId") %>' />
            </ItemTemplate>
        </asp:TemplateField>
    </Columns>
</asp:GridView>



    </div>
    

</asp:Content>
