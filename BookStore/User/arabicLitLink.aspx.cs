using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace BookStore.User
{
    public partial class arabicLitLink : System.Web.UI.Page
    {
        SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["BookStoreDBConStr"].ConnectionString);

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                getBookData();
            }
        }

        protected void getBookData()
        {
            Admin.CRUD myCrud = new Admin.CRUD();
            string mySql = @"SELECT *, quantity FROM Books WHERE categoryId=11";


            // Get the SqlDataReader
            SqlDataReader books = myCrud.getDrPassSql(mySql);

            DataTable dt = new DataTable();

            // Load data from SqlDataReader into DataTable
            dt.Load(books);

            // Bind the DataTable to the Repeater
            Repeater1.DataSource = dt;
            Repeater1.DataBind();

            // Close the SqlDataReader
            books.Close();
        }

        // Handle Repeater commands (e.g., Add to Cart)
        protected void repFiction_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "AddToCart")
            {
                Guid userId = GetUserId(); // Fetch logged-in user ID from session
                if (userId != Guid.Empty)
                {
                    int productId = Convert.ToInt32(e.CommandArgument);
                    AddToCart(userId, productId, 1); // Add default quantity of 1
                }
                else
                {
                    lblAddToCart.Text = "Please log in to add items to your cart.";
                }
            }
            else if (e.CommandName == "AddToWishlist")
            {
                Guid userId = GetUserId();
                if (userId != Guid.Empty)
                {
                    int bookId = Convert.ToInt32(e.CommandArgument);
                    AddToWishlist(userId, bookId);
                }
                else
                {
                    lblAddToCart.Text = "Please log in to add items to your wishlist.";
                }
            }
        }


        // Method to add item to cart
        public void AddToCart(Guid userId, int bookId, int quantity)
        {
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["BookStoreDBConStr"].ConnectionString))
            {
                // Check if the item already exists in the cart
                string checkQuery = "SELECT Quantity FROM Cart WHERE UserId = @UserId AND bookId = @bookId";
                SqlCommand checkCmd = new SqlCommand(checkQuery, con);
                checkCmd.Parameters.AddWithValue("@UserId", userId);
                checkCmd.Parameters.AddWithValue("@bookId", bookId);

                con.Open();
                object result = checkCmd.ExecuteScalar();

                // If the product is already in the cart, update its quantity
                if (result != null)
                {
                    int existingQty = Convert.ToInt32(result);
                    int newQty = existingQty + quantity;

                    string updateQuery = "UPDATE Cart SET Quantity = @Quantity WHERE UserId = @UserId AND bookId = @bookId";
                    SqlCommand updateCmd = new SqlCommand(updateQuery, con);
                    updateCmd.Parameters.AddWithValue("@Quantity", newQty);
                    updateCmd.Parameters.AddWithValue("@UserId", userId);
                    updateCmd.Parameters.AddWithValue("@bookId", bookId);

                    updateCmd.ExecuteNonQuery();
                    lblAddToCart.Text = $"product is updated to your cart.";
                }
                else
                {
                    // If the product is not in the cart, insert a new row
                    string insertQuery = "INSERT INTO Cart (UserId, bookId, Quantity, createdDate) VALUES (@UserId, @bookId, @Quantity, @createdDate)";
                    SqlCommand insertCmd = new SqlCommand(insertQuery, con);
                    insertCmd.Parameters.AddWithValue("@UserId", userId);
                    insertCmd.Parameters.AddWithValue("@bookId", bookId);
                    insertCmd.Parameters.AddWithValue("@Quantity", quantity);
                    insertCmd.Parameters.AddWithValue("@createdDate", DateTime.Now);

                    insertCmd.ExecuteNonQuery();
                    lblAddToCart.Text = $"product is added to your cart.";
                }

                con.Close();
            }
        }

        public void AddToWishlist(Guid userId, int bookId)
        {
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["BookStoreDBConStr"].ConnectionString))
            {
                // Check if the item is already in the wishlist
                string checkQuery = "SELECT COUNT(*) FROM Wishlist WHERE UserId = @UserId AND bookId = @bookId";
                SqlCommand checkCmd = new SqlCommand(checkQuery, con);
                checkCmd.Parameters.AddWithValue("@UserId", userId);
                checkCmd.Parameters.AddWithValue("@bookId", bookId);

                con.Open();
                int count = Convert.ToInt32(checkCmd.ExecuteScalar());

                if (count == 0)
                {
                    // Insert into wishlist
                    string insertQuery = "INSERT INTO Wishlist (UserId, bookId, createdDate) VALUES (@UserId, @bookId, @createdDate)";
                    SqlCommand insertCmd = new SqlCommand(insertQuery, con);
                    insertCmd.Parameters.AddWithValue("@UserId", userId);
                    insertCmd.Parameters.AddWithValue("@bookId", bookId);
                    insertCmd.Parameters.AddWithValue("@createdDate", DateTime.Now);

                    insertCmd.ExecuteNonQuery();
                    lblAddToCart.Text = "Book added to your wishlist!";
                }
                else
                {
                    lblAddToCart.Text = "This book is already in your wishlist.";
                }

                con.Close();
            }
        }


        // Get the user ID (this can be fetched from session or login)
        public Guid GetUserId()
        {
            if (Session["UserId"] == null)
            {
                // User is not logged in
                return Guid.Empty; // Return a default value if needed
            }

            return Guid.Parse(Session["UserId"].ToString());
        }
    }
}
