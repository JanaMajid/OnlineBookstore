using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace BookStore.demo
{
    public partial class Register : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            string username = txtUserName.Text.Trim();  //trim remove white space from string
            string password = txtPassword.Text.Trim();
            string email = txtEmail.Text.Trim();

            // Check if the user already exists
            if (Membership.GetUser(username) == null)
            {
                try
                {
                    // Create new user
                    MembershipCreateStatus status;
                    MembershipUser newUser = Membership.CreateUser(username, password, email, null, null, true, out status);

                    if (status == MembershipCreateStatus.Success)
                    {
                        // Assign the user to the 'User' role
                        if (!Roles.IsUserInRole(username, "user"))
                        {
                            Roles.AddUserToRole(username, "user");
                        }
                        lblMessage.ForeColor = System.Drawing.Color.Green;
                        lblMessage.Text = "Registration successful!";
                    }
                    else
                    {
                        lblMessage.Text = GetErrorMessage(status);
                    }
                }
                catch (Exception ex)
                {
                    lblMessage.Text = "Error: " + ex.Message;
                }
            }
            else
            {
                lblMessage.Text = "Username already exists!";
            }
        }

        private string GetErrorMessage(MembershipCreateStatus status)
        {
            switch (status)
            {
                case MembershipCreateStatus.DuplicateUserName:
                    return "Username already exists. Please try a different username.";
                case MembershipCreateStatus.InvalidPassword:
                    return "The password provided is invalid. Please enter a valid password.";
                case MembershipCreateStatus.InvalidEmail:
                    return "The email address provided is invalid. Please check the value and try again.";
                default:
                    return "An unknown error occurred. Please try again.";
            }
        }
    }
}
