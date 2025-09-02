using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace BookStore.User
{
    public partial class wishListPage : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["BookStoreDBConStr"].ConnectionString);
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                loadWishlist();
            }

        }

        private void loadWishlist()
        {
            Guid userId = GetUserId();
            string query = @"SELECT B.bookId, B.bookName, B.authorName FROM Wishlist W JOIN 
                            Books B ON W.bookId = B.bookId WHERE W.UserId = @UserId
                            ";
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["BookStoreDBConStr"].ConnectionString))
            using (SqlCommand cmd = new SqlCommand(query, con)) // Use 'con' here
            {
                cmd.Parameters.AddWithValue("@UserId", userId);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                gvWishlist.DataSource = reader;
                gvWishlist.DataBind();
            }
        }

        protected void gvWishlist_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Delete")
            {
                // Get the bookId from the DataKey
                int rowIndex = Convert.ToInt32(e.CommandArgument);
                int bookId = Convert.ToInt32(gvWishlist.DataKeys[rowIndex].Value);

                // Get the logged-in user ID
                Guid userId = GetUserId();

                if (userId != Guid.Empty)
                {
                    // Call the method to remove the item from the wishlist
                    RemoveFromWishlist(userId, bookId);
                    loadWishlist(); // Refresh the GridView after removal
                }
            }
        }

        protected void gvWishlist_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            // Empty event handler to prevent the error
        }

        private void RemoveFromWishlist(Guid userId, int bookId)
        {
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["BookStoreDBConStr"].ConnectionString))
            {
                string query = "DELETE FROM Wishlist WHERE UserId = @UserId AND bookId = @bookId";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@UserId", userId);
                cmd.Parameters.AddWithValue("@bookId", bookId);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }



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