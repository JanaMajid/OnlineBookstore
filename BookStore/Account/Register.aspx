<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="BookStore.demo.Register" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <webopt:bundlereference runat="server" path="~/Content/registerStyle.css" />

    <div class="parentDiv">

        <div class="div0">
            <img src="/Images/flyingBook.png" alt="flyingBook" class="flyingBook" />
        </div>

        <div class="div1">
            <fieldset>
                <legend class="fielsLabel">Welcome, Please enter all of your data!</legend>
                <br />
                <label>User Name</label> <br /> <asp:TextBox ID="txtUserName" runat="server" CssClass="textBox"></asp:TextBox>
                <br /><br />
                <label>Password</label> <br /> <asp:TextBox ID="txtPassword" runat="server" CssClass="textBox" TextMode="Password"></asp:TextBox>
                <br /><br />
                <label>Email</label> <br /> <asp:TextBox ID="txtEmail" runat="server" CssClass="textBox"></asp:TextBox>
                <br />
            </fieldset>
            <br />
            <asp:Button ID="btnRegister" runat="server" Text="Register" CssClass="btnRegister" OnClick="btnRegister_Click"/>
            <br />
        </div>
    <asp:Label ID="lblMessage" runat="server" ></asp:Label>
    </div>

</asp:Content>
