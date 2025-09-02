<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ordersManagment.aspx.cs" Inherits="BookStore.Admin.ordersManagment" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <webopt:bundlereference runat="server" path="~/Content/orderManagmentStyle.css" />


    <div class="parentDiv">

        <fieldset>
             <asp:Label ID="lblId" runat="server" Text="Order Id" CssClass="label"></asp:Label><br />
            <asp:TextBox ID="txtOrderId" runat="server" CssClass="txtBox"></asp:TextBox><br />
            <asp:Label ID="lblStatus" runat="server" Text="Enter Status" CssClass="label"></asp:Label><br />
            <asp:TextBox ID="txtStatus" runat="server" CssClass="txtBox"></asp:TextBox><br />
           <asp:Button ID="btnStatus" runat="server" Text="Save" CssClass="btnStatus" OnClick="btnStatus_Click"/>
        </fieldset>
        <br /><br />
         <asp:GridView ID="gvOrders" runat="server" AutoGenerateColumns="true" CssClass="gvOrder"></asp:GridView>
        <br /><br />
         <asp:GridView ID="gvOrdersDetailes" runat="server" AutoGenerateColumns="true" CssClass="gvOrder"></asp:GridView>

    </div>

   

</asp:Content>
