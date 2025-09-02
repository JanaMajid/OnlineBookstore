<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ChangePassword.aspx.cs"
    Inherits="BookStore.admin.WebForm1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <webopt:bundlereference runat="server" path="~/Content/changePassPage.css" />

    <p>
        <br />
    </p>
    <p>
        <asp:ChangePassword ID="ChangePassword1" runat="server" CssClass="ChangePassword"> 
        </asp:ChangePassword>
    </p>
    <p>
    </p>
</asp:Content>
