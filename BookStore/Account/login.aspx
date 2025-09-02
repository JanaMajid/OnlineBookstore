<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="login.aspx.cs" 
    Inherits="BookStore.Account.login" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
      <webopt:bundlereference runat="server" path="~/Content/loginStyle.css" />

    <div class="parentDiv">

        <div class="div1">
            <img src="/Images/flyingBook.png" alt="flyingBook" class="flyingBook" />
        </div>

        <div class="div2">
            <fieldset>
                <legend class="fielsLabel">Welcome Back!</legend>
                <br />
                <label>User Name</label>  <asp:TextBox ID="txtUserName" runat="server" CssClass="textBox"></asp:TextBox>
                <br /><br />
                <label>Password</label>  <asp:TextBox ID="txtPassword" runat="server" CssClass="textBox" TextMode="Password"></asp:TextBox>
            </fieldset>
            
            <asp:Button ID="Button1" runat="server" Text="Login" CssClass="btnLogin"  onclick="btnLogin_Click"/>

        </div>

    </div>
     <asp:Label ID="lblOutput" runat="server"></asp:Label>
    
</asp:Content>
