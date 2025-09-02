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
    public partial class ordersManagment : System.Web.UI.Page
    {
        SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["BookStoreDBConStr"].ConnectionString);
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                getOrdersData();
                getOrdersDetailsData();
            }
        }

        protected void getOrdersData()
        {
            CRUD myCrud = new CRUD();
            string mySql = @"select * from orders";
            SqlDataReader books = myCrud.getDrPassSql(mySql);
            gvOrders.DataSource = books;
            gvOrders.DataBind();
        }

        protected void getOrdersDetailsData()
        {
            CRUD myCrud = new CRUD();
            string mySql = @"select * from OrderDetails";
            SqlDataReader books = myCrud.getDrPassSql(mySql);
            gvOrdersDetailes.DataSource = books;
            gvOrdersDetailes.DataBind();
        }

        // Method to handle the button click event
        protected void btnStatus_Click(object sender, EventArgs e)
        {
            string orderId = txtOrderId.Text;
            string status = txtStatus.Text;

            if (!string.IsNullOrEmpty(orderId) && !string.IsNullOrEmpty(status))
            {
                UpdateOrderStatus(orderId, status);
                getOrdersData(); // Refresh the orders list
            }
        }

        // Method to update order status in the database
        protected void UpdateOrderStatus(string orderId, string status)
        {
            CRUD myCrud = new CRUD();
            string mySql = @"UPDATE orders SET status = @status WHERE orderId = @orderId";
            SqlCommand cmd = new SqlCommand(mySql, conn);
            cmd.Parameters.AddWithValue("@orderId", orderId);
            cmd.Parameters.AddWithValue("@status", status);

            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
        }

    }
}