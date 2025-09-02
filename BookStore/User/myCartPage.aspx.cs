using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web.UI.WebControls;

namespace BookStore.User
{
    public partial class myCartPage : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadCartItems();  // Load cart items on first visit
            }
        }

        // Load cart items from the database
        protected void LoadCartItems()
        {
            Guid userId = GetUserId(); // Get the logged-in user ID
            decimal totalAmount = 0; // Initialize total amount

            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["BookStoreDBConStr"].ConnectionString))
            {
                string query = "SELECT b.bookId, b.bookName, b.price, c.Quantity FROM Cart c JOIN Books b ON c.bookId = b.bookId WHERE c.UserId = @UserId";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@UserId", userId);

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(reader);

                // Calculate the total amount directly from the DataTable
                totalAmount = dt.AsEnumerable().Sum(row => row.Field<decimal>("price") * row.Field<int>("Quantity"));

                gvCartItems.DataSource = dt;
                gvCartItems.DataBind();

                reader.Close();
            }

            // Display the calculated total amount
            lblTotalAmount.Text = $"Total Amount: {totalAmount:C}"; // Display formatted total amount
        }


        // Calculate total amount from GridView
        // Calculate total amount from GridView
        // Calculate total amount from GridView
        // Calculate total amount from GridView
        //protected void CalculateTotalAmount()
        //{
        //    decimal totalAmount = 0;

        //    // Log the number of rows in the GridView for debugging
        //    System.Diagnostics.Debug.WriteLine($"Total Rows in GridView: {gvCartItems.Rows.Count}");

        //    foreach (GridViewRow row in gvCartItems.Rows)
        //    {
        //        try
        //        {
        //            // Log the current row number being processed
        //            System.Diagnostics.Debug.WriteLine($"Processing Row: {row.RowIndex}");

        //            // Ensure you are accessing the right index for price and quantity
        //            string priceText = row.Cells[1].Text; // Price is in index 1
        //            string quantityText = row.Cells[2].Text; // Quantity is in index 2

        //            // Log the values for debugging
        //            System.Diagnostics.Debug.WriteLine($"Price Text: '{priceText}', Quantity Text: '{quantityText}'");

        //            // Clean up the price string if it includes currency symbols
        //            priceText = priceText.Replace("ر.س", "").Trim(); // Remove currency symbols if present

        //            // Convert values safely
        //            if (!decimal.TryParse(priceText, out decimal parsedPrice))
        //            {
        //                System.Diagnostics.Debug.WriteLine($"Failed to parse price: '{priceText}'");
        //                parsedPrice = 0; // Fallback to zero if parsing fails
        //            }

        //            if (!int.TryParse(quantityText, out int parsedQuantity))
        //            {
        //                System.Diagnostics.Debug.WriteLine($"Failed to parse quantity: '{quantityText}'");
        //                parsedQuantity = 0; // Fallback to zero if parsing fails
        //            }

        //            // Log the parsed values
        //            System.Diagnostics.Debug.WriteLine($"Parsed Price: {parsedPrice}, Parsed Quantity: {parsedQuantity}");

        //            totalAmount += parsedPrice * parsedQuantity; // Calculate total
        //        }
        //        catch (Exception ex)
        //        {
        //            // Catch other exceptions for debugging
        //            lblTotalAmount.Text = "An unexpected error occurred: " + ex.Message;
        //            return;
        //        }
        //    }

        //    // Display the calculated total amount
        //    lblTotalAmount.Text = $"Total Amount: {totalAmount:C}"; // Display formatted total amount
        //}


        // Get the user ID (this can be fetched from session or login)
        public Guid GetUserId()
        {
            if (Session["UserId"] == null)
            {
                // User is not logged in
                Response.Redirect("~/Account/login.aspx");
                return Guid.Empty; // Return a default value if needed
            }

            return Guid.Parse(Session["UserId"].ToString());
        }



        // Handle button commands (e.g., View, Remove, Increase Quantity)

        // Method to remove product from cart
        private void RemoveProductFromCart(Guid userId, int bookId)
        {
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["BookStoreDBConStr"].ConnectionString))
            {
                string deleteQuery = "DELETE FROM Cart WHERE UserId = @UserId AND bookId = @bookId";
                SqlCommand cmd = new SqlCommand(deleteQuery, con);
                cmd.Parameters.AddWithValue("@UserId", userId);
                cmd.Parameters.AddWithValue("@bookId", bookId);

                con.Open();
                cmd.ExecuteNonQuery(); //excute transcat query or DDL
                con.Close();
            }
        }

        // Method to increase product quantity in cart
        private void IncreaseProductQuantity(Guid userId, int bookId)
        {
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["BookStoreDBConStr"].ConnectionString))
            {
                // Increase quantity by 1
                string updateQuery = "UPDATE Cart SET Quantity = Quantity + 1 WHERE UserId = @UserId AND bookId = @bookId";
                SqlCommand cmd = new SqlCommand(updateQuery, con);
                cmd.Parameters.AddWithValue("@UserId", userId);
                cmd.Parameters.AddWithValue("@bookId", bookId);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }
        }

        // Method to decrease product quantity in cart
        private void DecreaseProductQuantity(Guid userId, int bookId)
        {
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["BookStoreDBConStr"].ConnectionString))
            {
                // Decrease quantity by 1 (but only if the quantity is greater than 1)
                string updateQuery = "UPDATE Cart SET Quantity = CASE WHEN Quantity > 1 THEN Quantity - 1 ELSE 1 END WHERE UserId = @UserId AND bookId = @bookId";
                SqlCommand cmd = new SqlCommand(updateQuery, con);
                cmd.Parameters.AddWithValue("@UserId", userId);
                cmd.Parameters.AddWithValue("@bookId", bookId);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }
        }

        protected void btnChkOut_Click(object sender, EventArgs e)
        {
            // Redirect to the checkout page
            Response.Redirect("~/User/checkoutPage.aspx");
        }


        protected void gvCartItems_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "ViewProduct")
            {
                int bookId = Convert.ToInt32(e.CommandArgument);
                Response.Redirect($"~/User/ProductDetails.aspx?bookId={bookId}");
            }
            else if (e.CommandName == "DeleteProduct")
            {
                int bookId = Convert.ToInt32(e.CommandArgument);
                Guid userId = Guid.Parse(Session["UserId"].ToString());
                RemoveProductFromCart(userId, bookId);
                LoadCartItems(); // Reload cart after deletion
            }
            else if (e.CommandName == "IncreaseQuantity")
            {
                int bookId = Convert.ToInt32(e.CommandArgument);
                Guid userId = Guid.Parse(Session["UserId"].ToString());
                IncreaseProductQuantity(userId, bookId);
                LoadCartItems(); // Reload cart after increasing quantity
            }
            else if (e.CommandName == "DecreaseQuantity")
            {
                int bookId = Convert.ToInt32(e.CommandArgument);
                Guid userId = Guid.Parse(Session["UserId"].ToString());
                DecreaseProductQuantity(userId, bookId);
                LoadCartItems(); // Reload cart after decreasing quantity
            }
        }

    }
}
