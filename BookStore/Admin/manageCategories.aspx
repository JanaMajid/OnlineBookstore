<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="manageCategories.aspx.cs" Inherits="BookStore.Admin.manageCategories" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <webopt:BundleReference runat="server" Path="~/Content/manageCategoriesStlyePage.css" />

    <div>
        <asp:Label ID="lblOutput" runat="server"></asp:Label>
    </div>

    <fieldset class="field">
        <legend class="fieldTitle">Please enter new category data!</legend>
        <div class="categoryName">
            <label>Title</label>
            <asp:TextBox ID="txtCategoryName" runat="server"></asp:TextBox>
            <br />
        </div>

        <br />

       <%-- <div class="categoryImg">
            <label>Image</label>
            <asp:FileUpload ID="fileCategoryImage" runat="server" />
            <br />
        </div>--%>
        <!-- Hidden field to store the Category Image URL -->
    <%--<asp:HiddenField ID="HiddenFieldCategoryImageURL" runat="server" />--%>

    <!-- Optional: Image control to display the category image -->
    <%--<asp:Image ID="imgCategory" runat="server" ImageUrl='<%# HiddenFieldCategoryImageURL.Value %>' Visible="false" />--%>
         <asp:HiddenField ID="HiddenFieldCategoryId" runat="server" />
        <br />

        <label class="checkbox">
            <asp:CheckBox ID="chkIsActive" runat="server" Checked="true" />
            <span>Active</span>
        </label>

        <br />
        <br />

        <div class="createdDate">
            <label>Created date</label>
            <asp:TextBox ID="txtCreateDate" runat="server" TextMode="Date"></asp:TextBox>
            <br />
        </div>
    </fieldset>

    <div class="buttonDiv">

        <div class="divBtn1">
            <asp:Button ID="btnInsert" runat="server" Text="Insert" OnClick="btnInsert_Click" CssClass="btnStyle"/>
        </div>

        <div class="divBtn2">
            <asp:Button ID="btnUpdate" runat="server" Text="Update" OnClick="btnUpdate_Click" CssClass="btnStyle"/>
        </div>

        <div class="divBtn3">
            <asp:Button ID="btnDelete" runat="server" Text="Delete" OnClick="btnDelete_Click" CssClass="btnStyle"/>
        </div>

    </div>

    <div class="gvContiner">

        <asp:GridView ID="gvCategory" runat="server" AutoGenerateColumns="False" DataKeyNames="categoryId" CssClass="gridStyle">
            <Columns>
                <asp:TemplateField HeaderText="Category Id">
            <ItemTemplate>
                <asp:LinkButton ID="lnkUpdateCategory" runat="server" CssClass="linkeButton"
                    CommandArgument='<%# Bind("categoryId") %>' OnClick="populateCategoryForm_Click"
                    Text='<%# Eval("categoryId") %>'></asp:LinkButton>
            </ItemTemplate>
        </asp:TemplateField>
                <asp:BoundField DataField="categoryID" HeaderText="ID" Visible="false" />
                <asp:BoundField DataField="categoryName" HeaderText="Category Name" />
                
                <asp:BoundField DataField="isActive" HeaderText="Active" />
                <asp:BoundField DataField="createDate" HeaderText="Created Date" />
            </Columns>
        </asp:GridView>

    </div>

</asp:Content>
