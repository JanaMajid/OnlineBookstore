using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace BookStore.Admin
{
    public partial class manageBooks : System.Web.UI.Page
    {

        SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["BookStoreDBConStr"].ConnectionString);

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                populateCategory();
            }
            getBookData();
        }

        protected void getBookData()
        {
            CRUD myCrud = new CRUD();
            string mySql = @"select * from Books";
            SqlDataReader books = myCrud.getDrPassSql(mySql);
            gvBook.DataSource = books;
            gvBook.DataBind();
        }

        protected void populateCategory()
        {
            CRUD myCrud = new CRUD();
            string mySql = @"select categoryId, categoryName from Category";
            SqlDataReader cate = myCrud.getDrPassSql(mySql);
            ddlCategoryName.DataValueField = "categoryId";
            ddlCategoryName.DataTextField = "categoryName";
            ddlCategoryName.DataSource = cate;
            ddlCategoryName.DataBind();
        }
        protected void btnInsert_Click1(object sender, EventArgs e)
        {
            CRUD myCrud = new CRUD();
            string mySql = @"INSERT INTO BOOKS(bookName,bookImageURL,bookDescription, price, quantity,authorName, categoryId, isActive,createdDate) 
            VALUES(@bookName,@bookImageURL,@bookDescription,@price,@quantity,@authorName,@categoryId,@isActive,@createdDate)";

            Dictionary<string, object> myPara = new Dictionary<string, object>();

            myPara.Add("@bookName", txtBookName.Text);
            if (filebookImageURL.HasFile)
            {
                string imagePath = "/Images/" + filebookImageURL.FileName;
                filebookImageURL.SaveAs(Server.MapPath(imagePath));
                myPara.Add("@bookImageURL", imagePath);
            }
            else
            {
                myPara.Add("@bookImageURL", DBNull.Value);
            }
            myPara.Add("@bookDescription", txtBookDescription.Text);
            myPara.Add("@price", txtPrice.Text);
            myPara.Add("@quantity", txtQuantity.Text);
            myPara.Add("@authorName", txtAuthorName.Text);
            myPara.Add("@categoryId", ddlCategoryName.SelectedValue);
            myPara.Add("@isActive", chkIsActive.Checked);
            myPara.Add("@createdDate", txtCreateDate.Text);
            int rtn = myCrud.InsertUpdateDelete(mySql, myPara);

            if (rtn >= 1)
            {
                lblOutput.Text = "Operation Success!";
                clear();
            }
            else
            {
                lblOutput.Text = "Operation Failed!";
            }
            getBookData();
        }
        protected void populateBookForm_Click(object sender, EventArgs e)
        {
            // Get the Book ID (Primary Key) from the CommandArgument of the clicked LinkButton
            int bookId = int.Parse((sender as LinkButton).CommandArgument);

            // SQL query to fetch the book details based on the bookId
            string mySql = @"SELECT bookId, bookName, bookImageURL, bookDescription, price, quantity, authorName, categoryId, isActive, createdDate 
                     FROM Books WHERE bookId = @bookId";

            // Dictionary to store the parameter for the SQL query
            Dictionary<string, object> myPara = new Dictionary<string, object>();
            myPara.Add("@bookId", bookId);

            // Using your existing CRUD class to execute the query
            CRUD myCrud = new CRUD();

            using (SqlDataReader bookReader = myCrud.getDrPassSql(mySql, myPara))
            {
                // Check if the reader has rows (i.e., if a book was found)
                if (bookReader.HasRows)
                {
                    // Read the first record
                    while (bookReader.Read())
                    {
                        // Populate the form fields with the book data
                        txtBookName.Text = bookReader["bookName"].ToString();

                        // Update the image URL
                        HiddenFieldCategoryImageURL.Value = bookReader["bookImageURL"].ToString();
                        imgCategory.ImageUrl = HiddenFieldCategoryImageURL.Value;
                        imgCategory.Visible = !string.IsNullOrEmpty(HiddenFieldCategoryImageURL.Value); // Show the image only if URL is not empty

                        txtBookDescription.Text = bookReader["bookDescription"].ToString();
                        txtPrice.Text = bookReader["price"].ToString();
                        txtQuantity.Text = bookReader["quantity"].ToString();
                        txtAuthorName.Text = bookReader["authorName"].ToString();
                        ddlCategoryName.SelectedValue = bookReader["categoryId"].ToString(); // Select the category

                        chkIsActive.Checked = bookReader["isActive"].ToString() == "True";

                        // Check for DBNull before converting createdDate
                        if (bookReader["createdDate"] != DBNull.Value)
                        {
                            DateTime createdDate = Convert.ToDateTime(bookReader["createdDate"]);
                            txtCreateDate.Text = createdDate.ToString("yyyy-MM-dd");
                        }
                        else
                        {
                            txtCreateDate.Text = string.Empty; // Or set a default value if desired
                        }

                        // Store the bookId in the hidden field for updating
                        HiddenFieldBookId.Value = bookReader["bookId"].ToString();
                    }
                }
            }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            // Ensure the bookId is available
            if (string.IsNullOrEmpty(HiddenFieldBookId.Value))
            {
                lblOutput.Text = "Please select a book to update.";
                return;
            }

            CRUD myCrud = new CRUD();
            string mySql = @"UPDATE Books
                     SET bookName = @bookName, 
                         bookImageURL = @bookImageURL, 
                         bookDescription = @bookDescription,
                         price = @price,
                         quantity = @quantity,
                         authorName = @authorName,
                         categoryId = @categoryId,
                         isActive = @isActive,
                         createdDate = @createdDate
                     WHERE bookId = @bookId";

            Dictionary<string, object> myPara = new Dictionary<string, object>();
            myPara.Add("@bookName", txtBookName.Text);

            // Handle image upload and save path
            if (filebookImageURL.HasFile)
            {
                // Save new file and update the image URL
                string imagePath = "/Images/" + filebookImageURL.FileName;
                filebookImageURL.SaveAs(Server.MapPath(imagePath));
                myPara.Add("@bookImageURL", imagePath);
            }
            else
            {
                // Use the existing image URL stored in the HiddenField or set to DBNull
                if (!string.IsNullOrEmpty(HiddenFieldCategoryImageURL.Value))
                {
                    myPara.Add("@bookImageURL", HiddenFieldCategoryImageURL.Value);
                }
                else
                {
                    myPara.Add("@bookImageURL", DBNull.Value);
                }
            }

            // Update other book details
            myPara.Add("@bookDescription", txtBookDescription.Text);
            myPara.Add("@price", decimal.Parse(txtPrice.Text)); // Assuming price is a decimal
            myPara.Add("@quantity", int.Parse(txtQuantity.Text)); // Assuming quantity is an integer
            myPara.Add("@authorName", txtAuthorName.Text);
            myPara.Add("@categoryId", ddlCategoryName.SelectedValue); // Category selected from dropdown
            myPara.Add("@isActive", chkIsActive.Checked); // No need for conditional, already a boolean

            // Handle the createdDate field
            if (string.IsNullOrEmpty(txtCreateDate.Text))
            {
                myPara.Add("@createdDate", DBNull.Value); // Set to NULL if the text box is empty
            }
            else
            {
                myPara.Add("@createdDate", DateTime.Parse(txtCreateDate.Text)); // Parse the date
            }

            // Add the bookId to the parameters
            myPara.Add("@bookId", HiddenFieldBookId.Value);

            int rtn = myCrud.InsertUpdateDelete(mySql, myPara);

            if (rtn >= 1)
            {
                lblOutput.Text = "Book updated successfully!";
                clear();
            }
            else
            {
                lblOutput.Text = "Update failed!";
            }

            // Refresh the book data in the GridView
            getBookData();
        }

        protected void clear()
        {
            // Clear all form fields
            txtBookName.Text = "";
            txtAuthorName.Text = "";
            txtBookDescription.Text = "";
            txtCreateDate.Text = "";
            txtPrice.Text = "";
            txtQuantity.Text = "";
            ddlCategoryName.ClearSelection(); // Reset the category dropdown
            chkIsActive.Checked = false; // Uncheck the checkbox
            imgCategory.ImageUrl = ""; // Clear the image URL
            imgCategory.Visible = false; // Hide the image
            HiddenFieldBookId.Value = ""; // Clear the hidden field
            HiddenFieldCategoryImageURL.Value = ""; // Clear the hidden image URL
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
           
                // Create an instance of your CRUD class
                CRUD myCrud = new CRUD();

                // Ensure the hidden field for book ID is not empty
                if (!string.IsNullOrEmpty(HiddenFieldBookId.Value))
                {
                    // Get the book ID from the hidden field
                    int bookId = int.Parse(HiddenFieldBookId.Value);

                    // Prepare the SQL command for deletion
                    string mySql = @"DELETE FROM Books WHERE bookId = @bookId";

                    // Prepare the parameter for the SQL command
                    Dictionary<string, object> myPara = new Dictionary<string, object>();
                    myPara.Add("@bookId", bookId);

                    try
                    {
                        // Execute the delete command
                        int rtn = myCrud.InsertUpdateDelete(mySql, myPara);

                        // Check the result of the delete operation
                        if (rtn >= 1)
                        {
                            lblOutput.Text = "Book deleted successfully!";
                        clear();
                        }
                        else
                        {
                            lblOutput.Text = "Deletion failed. Please try again.";
                        }
                    }
                    catch (Exception ex)
                    {
                        // Handle any exceptions that may occur
                        lblOutput.Text = "An error occurred: " + ex.Message;
                    }
                }
                else
                {
                    lblOutput.Text = "No book selected for deletion.";
                }

                // Refresh the book list
                getBookData();
            }

        }
    }
