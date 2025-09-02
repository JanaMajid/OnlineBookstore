<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="manageBooks.aspx.cs" Inherits="BookStore.Admin.manageBooks" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
   
    <webopt:BundleReference runat="server" Path="~/Content/manageBooksStyle.css" />

    <div>
        <asp:Label ID="lblOutput" runat="server"></asp:Label>
    </div>

    <fieldset class="field">
        <legend class="fieldTitle">Please enter new book data!</legend>

        <div class="bookName">
            <label>Book Name</label>
            <asp:TextBox ID="txtBookName" runat="server"></asp:TextBox>
            <br />
        </div>
        <br />
        <div class="bookImageURL">
            <label>Image</label>
            <asp:FileUpload ID="filebookImageURL" runat="server" />
            <br />
        </div>
        <br />
        <!-- Hidden field to store the Book Image URL -->
        <asp:HiddenField ID="HiddenFieldCategoryImageURL" runat="server" />
        <!-- Optional: Image control to display the Book image -->
        <asp:Image ID="imgCategory" runat="server" ImageUrl='<%# HiddenFieldCategoryImageURL.Value %>' Visible="true" />
        <asp:HiddenField ID="HiddenFieldBookId" runat="server" />
        <br />
        <div class="bookDescription">
            <label>Book Description</label>
            <asp:TextBox ID="txtBookDescription" runat="server"></asp:TextBox>
            <br />
        </div>
        <br />
        <div class="Price">
            <label>price</label>
            <asp:TextBox ID="txtPrice" runat="server"></asp:TextBox>
            <br />
        </div>
        <br />
        <div class="quantity">
            <label>Quantity</label>
            <asp:TextBox ID="txtQuantity" runat="server"></asp:TextBox>
            <br />
        </div>
        <br />
        <div class="authorName">
            <label>Author Name</label>
            <asp:TextBox ID="txtAuthorName" runat="server"></asp:TextBox>
            <br />
        </div>
        <br />
        <div class="categoryName">
            <label>Category</label>
            <asp:DropDownList ID="ddlCategoryName" runat="server">
            </asp:DropDownList>
        </div>
        <br />
        <label class="checkbox">
            <asp:CheckBox ID="chkIsActive" runat="server" Checked="true" />
            <span>Active</span>
        </label>
        <br /><br />
        <div class="createdDate">
            <label>Created date</label>
            <asp:TextBox ID="txtCreateDate" runat="server" TextMode="Date"></asp:TextBox>
            <br />
        </div>
    </fieldset>

    <div class="buttonDiv">

        <div class="divBtn1">
            <asp:Button ID="btnInsert" runat="server" Text="Insert" OnClick="btnInsert_Click1" CssClass="styledButton"/>
        </div>

        <div class="divBtn2">
            <asp:Button ID="btnUpdate" runat="server" Text="Update" OnClick="btnUpdate_Click"  CssClass="styledButton"/>
        </div>

        <div class="divBtn3">
            <asp:Button ID="btnDelete" runat="server" Text="Delete" OnClick="btnDelete_Click" CssClass="styledButton"/>
        </div>

    </div>

    <div class="gridview-container">

         <asp:GridView ID="gvBook" runat="server" AutoGenerateColumns="false" DataKeyNames="bookId" CssClass="gridStyle">
            <Columns>
               <asp:TemplateField HeaderText="Book Id">
            <ItemTemplate>
                <asp:LinkButton ID="lnkUpdateBook" runat="server" CssClass="linkeButton"
                    CommandArgument='<%# Bind("bookId") %>' OnClick="populateBookForm_Click"
                    Text='<%# Eval("bookId") %>'></asp:LinkButton>
            </ItemTemplate>
        </asp:TemplateField>
                <asp:BoundField DataField="bookId" HeaderText="ID" Visible="false" />
                <asp:BoundField DataField="bookName" HeaderText="Book Name" />
                <asp:BoundField DataField="bookImageURL" HeaderText="Image URL" />
                <asp:BoundField DataField="bookImageURL" HeaderText="Image URL" />
                <asp:BoundField DataField="bookDescription" HeaderText="Book Description" />
                <asp:BoundField DataField="price" HeaderText="Price" />
                <asp:BoundField DataField="quantity" HeaderText="Quantity" />
                 <asp:BoundField DataField="authorName" HeaderText="Author Name" />
                 <asp:BoundField DataField="categoryId" HeaderText="Category Id" />
                <asp:BoundField DataField="isActive" HeaderText="Active" />
                <asp:BoundField DataField="createdDate" HeaderText="Created Date" />
            </Columns>
        </asp:GridView>

    </div>

</asp:Content>
