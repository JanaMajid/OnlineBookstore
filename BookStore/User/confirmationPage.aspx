<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="confirmationPage.aspx.cs" Inherits="BookStore.User.confirmationPage" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

     <webopt:bundlereference runat="server" path="~/Content/confirmationPage.css" />

    <div class="parentDiv">
        <div class="div1"><img src="/Images/flyingBook.png" alt="flyingBook" class="flyingBook" /></div>
         <h1>Your order is confermed</h1>
    <p>Thank You for shopping with us, see you soon :)</p>
    </div>
   
</asp:Content>
