using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Net;
using System.Net.Mail;

namespace BookStore.User
{
    public partial class checkoutPage : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadCartSummary();
            }
        }

        private void LoadCartSummary()
        {
            Guid userId = GetUserId();
            decimal totalAmount = 0;

            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["BookStoreDBConStr"].ConnectionString))
            {
                string query = "SELECT b.bookName, b.price, c.Quantity FROM Cart c JOIN Books b ON c.bookId = b.bookId WHERE c.UserId = @UserId";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@UserId", userId);

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(reader);

                foreach (DataRow row in dt.Rows)
                {
                    totalAmount += (decimal)row["price"] * (int)row["Quantity"];
                }

                gvCartItems.DataSource = dt; // You may need a GridView for item summary
                gvCartItems.DataBind();
                lblTotalAmount.Text = $"Total Amount: {totalAmount:C}";
            }
        }

        protected void btnConfirmOrder_Click(object sender, EventArgs e)
        {
            Guid userId = GetUserId();
            decimal totalAmount = Convert.ToDecimal(lblTotalAmount.Text.Replace("Total Amount: ", "").Replace("$", ""));

            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["BookStoreDBConStr"].ConnectionString))
            {
                con.Open();

                // 1. Insert the order into the Orders table with Status = 'In Progress'
                string insertOrderQuery = "INSERT INTO Orders (UserId, totalAmount, orderDate, Name, Address, phone, email, paymentMethod, status)" +
                    " VALUES (@UserId, @TotalAmount, @OrderDate, @Name, @Address, @phone, @email, @paymentMethod, @status); SELECT SCOPE_IDENTITY();";
                SqlCommand insertOrderCmd = new SqlCommand(insertOrderQuery, con);
                insertOrderCmd.Parameters.AddWithValue("@UserId", userId);
                insertOrderCmd.Parameters.AddWithValue("@totalAmount", totalAmount);
                insertOrderCmd.Parameters.AddWithValue("@orderDate", DateTime.Now);
                insertOrderCmd.Parameters.AddWithValue("@Name", txtName.Text);
                insertOrderCmd.Parameters.AddWithValue("@Address", txtAddress.Text);
                insertOrderCmd.Parameters.AddWithValue("@phone", txtPhone.Text);
                insertOrderCmd.Parameters.AddWithValue("@email", txtEmail.Text);
                insertOrderCmd.Parameters.AddWithValue("@paymentMethod", ddlPaymentMethod.SelectedValue);
                insertOrderCmd.Parameters.AddWithValue("@status", "In Progress");

                // Retrieve the Order ID for later use
                int orderId = Convert.ToInt32(insertOrderCmd.ExecuteScalar());

                // 2. Insert order items into OrderDetails table
                string insertOrderDetailsQuery = "INSERT INTO OrderDetails (OrderId, bookId, quantity) VALUES (@OrderId, @bookId, @quantity)";

                // Get cart items
                string getCartItemsQuery = "SELECT bookId, quantity FROM Cart WHERE UserId = @UserId";
                SqlCommand getCartItemsCmd = new SqlCommand(getCartItemsQuery, con);
                getCartItemsCmd.Parameters.AddWithValue("@UserId", userId);

                SqlDataReader reader = getCartItemsCmd.ExecuteReader();

                // List to hold the cart items temporarily
                List<Tuple<int, int>> cartItems = new List<Tuple<int, int>>();

                while (reader.Read())
                {
                    int bookId = (int)reader["bookId"];
                    int quantity = (int)reader["quantity"];
                    cartItems.Add(new Tuple<int, int>(bookId, quantity));
                }

                reader.Close(); // Close the reader before executing other commands

                // Now insert the cart items into OrderDetails and update the book quantity
                foreach (var item in cartItems)
                {
                    SqlCommand insertOrderDetailsCmd = new SqlCommand(insertOrderDetailsQuery, con);
                    insertOrderDetailsCmd.Parameters.AddWithValue("@orderId", orderId);
                    insertOrderDetailsCmd.Parameters.AddWithValue("@bookId", item.Item1); // bookId
                    insertOrderDetailsCmd.Parameters.AddWithValue("@quantity", item.Item2); // quantity
                    insertOrderDetailsCmd.ExecuteNonQuery();

                    // 3. Update the book quantity in the Book table
                    string updateBookQuantityQuery = "UPDATE Books SET quantity = quantity - @quantity WHERE bookId = @bookId";
                    SqlCommand updateBookQuantityCmd = new SqlCommand(updateBookQuantityQuery, con);
                    updateBookQuantityCmd.Parameters.AddWithValue("@quantity", item.Item2); // quantity ordered
                    updateBookQuantityCmd.Parameters.AddWithValue("@bookId", item.Item1); // bookId
                    updateBookQuantityCmd.ExecuteNonQuery();
                }

                // 4. Clear the cart after the order is placed
                string clearCartQuery = "DELETE FROM Cart WHERE UserId = @UserId";
                SqlCommand clearCartCmd = new SqlCommand(clearCartQuery, con);
                clearCartCmd.Parameters.AddWithValue("@UserId", userId);
                clearCartCmd.ExecuteNonQuery();

                con.Close();

                SendConfirmationEmail(txtEmail.Text, orderId, totalAmount, txtName.Text);

                // Redirect to a confirmation page or display a success message
                Response.Redirect("/User/confirmationPage.aspx?orderId=" + orderId);
            }
        }

        private void SendConfirmationEmail(string toEmail, int orderId, decimal totalAmount, string customerName)
        {
            try
            {
                string subject = "Order Confirmation - BookStore";
                string body = $"Dear {customerName},\n\nThank you for your order!\nYour order number is {orderId}.\nTotal amount: {totalAmount:C}.\nWe will notify you when your order is shipped.\n\nBest regards,\nBookStore Team";

                MailMessage mail = new MailMessage();
                mail.From = new MailAddress("janamajid6@gmail.com");
                mail.To.Add(toEmail);
                mail.Subject = subject;
                mail.Body = body;

                // SMTP Client Configuration for Gmail
                SmtpClient smtpClient = new SmtpClient("smtp.gmail.com");
                smtpClient.Port = 587; // Use Port 587 for TLS
                smtpClient.Credentials = new NetworkCredential("janamajid6@gmail.com", "rgwq soku aoiu ydvn"); // Use the app password here
                smtpClient.EnableSsl = true; // Enable SSL for security

                smtpClient.Send(mail);
            }
            catch (SmtpException smtpEx)
            {
                // Log the error or handle it
                Response.Write($"Error sending email: {smtpEx.Message}");
            }
            catch (Exception ex)
            {
                // Log any other general errors
                Response.Write($"General error: {ex.Message}");
            }
        }



        // Get the user ID (you can fetch from session or login)
        public Guid GetUserId()
        {
            if (Session["UserId"] == null)
            {
                Response.Redirect("~/Account/login.aspx");
                return Guid.Empty;
            }
            return Guid.Parse(Session["UserId"].ToString());
        }



    }
}