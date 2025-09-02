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
    public partial class orderHistoryPage : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["BookStoreDBConStr"].ConnectionString);
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadOrderHistory();
            }
        }
        private void LoadOrderHistory()
        {
            Guid userId = GetUserId();
            string query = @"SELECT 
       o.orderId, 
       o.orderDate, 
       o.status, 
       o.paymentMethod, 
       SUM(od.Quantity) AS TotalQuantity, 
       SUM(o.totalAmount) AS TotalAmount
    FROM 
       orders o 
    INNER JOIN 
       OrderDetails od 
       ON o.orderId = od.orderId
    WHERE 
       o.UserId = @UserId
    GROUP BY 
       o.orderId, 
       o.orderDate, 
       o.status, 
       o.paymentMethod
    ORDER BY 
       o.orderDate DESC";

            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["BookStoreDBConStr"].ConnectionString))
            using (SqlCommand cmd = new SqlCommand(query, con)) // Use 'con' here
            {
                cmd.Parameters.AddWithValue("@UserId", userId);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                GridViewOrderHistory.DataSource = reader;
                GridViewOrderHistory.DataBind();
            }
        }
        protected void GridViewOrderHistory_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "DeliverOrder")
            {
                int orderId = int.Parse(e.CommandArgument.ToString());
                UpdateOrderStatus(orderId, "Delivered","Payed");
                LoadOrderHistory(); // Refresh the GridView
            }
        }

        private void UpdateOrderStatus(int orderId, string status, string payed)
        {
            string updateQuery = @"UPDATE orders SET status = @Status, Payed = @Payed  WHERE orderId = @OrderId";

            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["BookStoreDBConStr"].ConnectionString))
            using (SqlCommand cmd = new SqlCommand(updateQuery, con))
            {
                cmd.Parameters.AddWithValue("@Status", status);
                cmd.Parameters.AddWithValue("@Payed", payed);
                cmd.Parameters.AddWithValue("@OrderId", orderId);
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