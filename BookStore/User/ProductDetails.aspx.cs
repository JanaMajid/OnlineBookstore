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
    public partial class ProductDetails : System.Web.UI.Page
    {
        SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["BookStoreDBConStr"].ConnectionString);

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string bookId = Request.QueryString["bookId"];
                if (!string.IsNullOrEmpty(bookId))
                {
                    getBookDetails(bookId);
                }
            }
        }

        protected void getBookDetails(string bookId)
        {
            Admin.CRUD myCrud = new Admin.CRUD();
            string mySql = "SELECT *, quantity FROM Books WHERE bookId = @bookId";
            var myParams = new Dictionary<string, object>
            {
                { "@bookId", bookId }
            };

            SqlDataReader bookDetails = myCrud.getDrPassSql(mySql, myParams);
            DataTable dt = new DataTable();
            dt.Load(bookDetails);

            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];

                imgBook.ImageUrl = row["bookImageURL"].ToString();
                litBookName.Text = row["bookName"].ToString();
                litAuthorName.Text = row["authorName"].ToString();
                litPrice.Text = row["price"].ToString();
                litDescription.Text = row["bookDescription"].ToString();

                btnCart.CommandArgument = row["bookId"].ToString();
                btnWishlist.CommandArgument = row["bookId"].ToString();


            }

            bookDetails.Close();
        }

        protected void btnCart_Command(object sender, CommandEventArgs e)
        {
            if (e.CommandName == "AddToCart")
            {
                string commandArgument = e.CommandArgument?.ToString();
                lblAddToCart.Text = $"CommandArgument: {commandArgument}"; // Debugging line

                // Check if user is logged in
                Guid userId = GetUserId();
                if (userId == Guid.Empty)
                {
                    lblAddToCart.Text = "You must be logged in to add books to your cart.";
                    return;
                }

                if (!string.IsNullOrEmpty(commandArgument))
                {
                    int bookId;
                    if (int.TryParse(commandArgument, out bookId))
                    {
                        // Check the product's quantity before adding to cart
                        int productQuantity = GetProductQuantity(bookId);
                        if (productQuantity <= 0)
                        {
                            lblAddToCart.Text = "This product is currently out of stock.";
                            return;
                        }

                        AddToCart(userId, bookId, 1); // Change quantity as necessary
                    }
                    else
                    {
                        lblAddToCart.Text = "Invalid book ID format.";
                    }
                }
                else
                {
                    lblAddToCart.Text = "Book ID cannot be empty.";
                }
            }
        }

        private int GetProductQuantity(int bookId)
        {
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["BookStoreDBConStr"].ConnectionString))
            {
                string query = "SELECT quantity FROM Books WHERE bookId = @bookId";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@bookId", bookId);

                con.Open();
                object result = cmd.ExecuteScalar();
                con.Close();

                return result != null ? Convert.ToInt32(result) : 0;
            }
        }


        protected void btnWishlist_Command(object sender, CommandEventArgs e)
        {
            if (e.CommandName == "AddToWishlist")
            {
                // Get book ID from the command argument
                string commandArgument = e.CommandArgument?.ToString();

                // Check if user is logged in
                Guid userId = GetUserId();
                if (userId == Guid.Empty)
                {
                    lblAddToCart.Text = "You must be logged in to add books to your wishlist.";
                    return;
                }

                if (!string.IsNullOrEmpty(commandArgument)) 
                {
                    int bookId;
                    if (int.TryParse(commandArgument, out bookId)) //this was added for debbuging puposes, no need for it
                    {
                        AddToWishlist(userId, bookId);
                    }
                    else
                    {
                        lblAddToCart.Text = "Invalid book ID format.";
                    }
                }
                else
                {
                    lblAddToCart.Text = "Book ID cannot be empty.";
                }
            }
        }



        public void AddToCart(Guid userId, int bookId, int quantity)
        {
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["BookStoreDBConStr"].ConnectionString))
            {
                string checkQuery = "SELECT Quantity FROM Cart WHERE UserId = @UserId AND bookId = @bookId"; //to see if you already have it
                SqlCommand checkCmd = new SqlCommand(checkQuery, con);
                checkCmd.Parameters.AddWithValue("@UserId", userId);
                checkCmd.Parameters.AddWithValue("@bookId", bookId);

                con.Open();
                object result = checkCmd.ExecuteScalar();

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
                    lblAddToCart.Text = $"Product updated in your cart.";
                }
                else
                {
                    string insertQuery = "INSERT INTO Cart (UserId, bookId, Quantity, createdDate) VALUES (@UserId, @bookId, @Quantity, @createdDate)";
                    SqlCommand insertCmd = new SqlCommand(insertQuery, con);
                    insertCmd.Parameters.AddWithValue("@UserId", userId);
                    insertCmd.Parameters.AddWithValue("@bookId", bookId);
                    insertCmd.Parameters.AddWithValue("@Quantity", quantity);
                    insertCmd.Parameters.AddWithValue("@createdDate", DateTime.Now);

                    insertCmd.ExecuteNonQuery();
                    lblAddToCart.Text = $"Product added to your cart.";
                }

                con.Close();
            }
        }

        public void AddToWishlist(Guid userId, int bookId)
        {
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["BookStoreDBConStr"].ConnectionString))
            {
                // Check if the book is already in the wishlist for this user
                string checkQuery = "SELECT COUNT(*) FROM Wishlist WHERE UserId = @UserId AND bookId = @bookId";
                SqlCommand checkCmd = new SqlCommand(checkQuery, con);
                checkCmd.Parameters.AddWithValue("@UserId", userId);
                checkCmd.Parameters.AddWithValue("@BookId", bookId);

                con.Open();
                int count = (int)checkCmd.ExecuteScalar();

                if (count > 0)
                {
                    lblAddToCart.Text = "This book is already in your wishlist.";
                }
                else
                {
                    // Insert the new wishlist entry
                    string insertQuery = "INSERT INTO Wishlist (UserId, bookId, createdDate) VALUES (@UserId, @bookId, @createdDate)";
                    SqlCommand insertCmd = new SqlCommand(insertQuery, con);
                    insertCmd.Parameters.AddWithValue("@UserId", userId);
                    insertCmd.Parameters.AddWithValue("@bookId", bookId);
                    insertCmd.Parameters.AddWithValue("@createdDate", DateTime.Now);

                    insertCmd.ExecuteNonQuery();
                    lblAddToCart.Text = "Book added to your wishlist.";
                }

                con.Close();
            }
        }


        public Guid GetUserId()
        {
            if (Session["UserId"] == null)
            {
                return Guid.Empty;
            }

            return Guid.Parse(Session["UserId"].ToString());
        }
    }
}
