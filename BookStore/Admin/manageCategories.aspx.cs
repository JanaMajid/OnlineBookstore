using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;

namespace BookStore.Admin
{
    public partial class manageCategories : System.Web.UI.Page
    {
        SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["BookStoreDBConStr"].ConnectionString);
        protected void Page_Load(object sender, EventArgs e)
        {
            getCategoryData();
        }

        

        protected void getCategoryData()
        {
            CRUD myCrud = new CRUD();
            string mySql = @"select * from Category";
            SqlDataReader cate = myCrud.getDrPassSql(mySql);
            gvCategory.DataSource = cate;
            gvCategory.DataBind();
        }

        protected void btnInsert_Click(object sender, EventArgs e)
        {
            CRUD myCrud = new CRUD();
            string mySql = @"INSERT INTO Category (categoryName,  isActive, createDate) 
                     VALUES (@categoryName, @isActive, @createDate)";

            Dictionary<string, object> myPara = new Dictionary<string, object>();

            myPara.Add("@categoryName", txtCategoryName.Text);

            

            myPara.Add("@isActive", chkIsActive.Checked);
            myPara.Add("@createDate", txtCreateDate.Text);
            int rtn = myCrud.InsertUpdateDelete(mySql, myPara);

            
            if (rtn >= 1)
            {
                lblOutput.Text = "Operation Success!";
            }
            else
            {
                lblOutput.Text = "Operation Failed!";
            }
            getCategoryData();
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            // Ensure the categoryId is available
            if (string.IsNullOrEmpty(HiddenFieldCategoryId.Value))
            {
                lblOutput.Text = "Please select a category to update.";
                return;
            }

            CRUD myCrud = new CRUD();
            string mySql = @"UPDATE Category
                     SET categoryName = @categoryName, 
                         
                         isActive = @isActive,
                         createDate = @createDate
                     WHERE categoryId = @categoryId";

            Dictionary<string, object> myPara = new Dictionary<string, object>();
            myPara.Add("@categoryName", txtCategoryName.Text);

            

            // Handle the isActive checkbox
            myPara.Add("@isActive", chkIsActive.Checked ? (object)true : (object)DBNull.Value);

            // Handle the createDate field
            if (string.IsNullOrEmpty(txtCreateDate.Text))
            {
                myPara.Add("@createDate", DBNull.Value); // Set to NULL if the text box is empty
            }
            else
            {
                myPara.Add("@createDate", DateTime.Parse(txtCreateDate.Text)); // Parse the date
            }

            // Add the categoryId to the parameters
            myPara.Add("@categoryId", HiddenFieldCategoryId.Value);

            int rtn = myCrud.InsertUpdateDelete(mySql, myPara);

            if (rtn >= 1)
            {
                lblOutput.Text = "Category updated successfully!";
            }
            else
            {
                lblOutput.Text = "Update failed!";
            }

            getCategoryData();
        }

        protected void populateCategoryForm_Click(object sender, EventArgs e)
        {
            // Get the Category ID (Primary Key) from the CommandArgument of the clicked LinkButton
            int categoryId = int.Parse((sender as LinkButton).CommandArgument);

            // SQL query to fetch the category details based on the categoryId
            string mySql = @"SELECT categoryId, categoryName,  isActive, createDate 
                     FROM Category WHERE categoryId = @categoryId";

            // Dictionary to store the parameter for the SQL query
            Dictionary<string, object> myPara = new Dictionary<string, object>();
            myPara.Add("@categoryId", categoryId);

            // Using your existing CRUD class to execute the query
            CRUD myCrud = new CRUD();

            using (SqlDataReader cate = myCrud.getDrPassSql(mySql, myPara))
            {
                // Check if the reader has rows (i.e., if a category was found)
                if (cate.HasRows)
                {
                    // Read the first record
                    while (cate.Read())
                    {
                        // Populate the form fields with the category data
                        txtCategoryName.Text = cate["categoryName"].ToString();


                        chkIsActive.Checked = cate["isActive"].ToString() == "True";

                        // Check for DBNull before converting createDate
                        if (cate["createDate"] != DBNull.Value)
                        {
                            DateTime createDate = Convert.ToDateTime(cate["createDate"]);
                            txtCreateDate.Text = createDate.ToString("yyyy-MM-dd");
                        }
                        else
                        {
                            txtCreateDate.Text = string.Empty; // Or set a default value if desired
                        }

                        // Store the categoryId in the hidden field for updating
                        HiddenFieldCategoryId.Value = cate["categoryId"].ToString();
                    }
                }
            }
        }

        protected void clear()
        {
            // Clear textboxes
            txtCategoryName.Text = "";
            txtCreateDate.Text = "";

            
            // Uncheck checkboxes
            chkIsActive.Checked = false;

            // Clear hidden field for category ID
            HiddenFieldCategoryId.Value = string.Empty;

        }


        protected void btnDelete_Click(object sender, EventArgs e)
        {
            // Create an instance of your CRUD class
            CRUD myCrud = new CRUD();

            // Ensure the hidden field for category ID is not empty
            if (!string.IsNullOrEmpty(HiddenFieldCategoryId.Value))
            {
                // Get the category ID from the hidden field
                int categoryId = int.Parse(HiddenFieldCategoryId.Value);

                // Prepare the SQL command for deletion
                string mySql = @"DELETE FROM Category WHERE categoryId = @categoryId";

                // Prepare the parameter for the SQL command
                Dictionary<string, object> myPara = new Dictionary<string, object>();
                myPara.Add("@categoryId", categoryId);

                try
                {
                    // Execute the delete command
                    int rtn = myCrud.InsertUpdateDelete(mySql, myPara);

                    // Check the result of the delete operation
                    if (rtn >= 1)
                    {
                        lblOutput.Text = "Category deleted successfully!";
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
                lblOutput.Text = "No category selected for deletion.";
            }

            // Refresh the category list
            getCategoryData();
        }

    }
}