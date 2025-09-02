using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace BookStore
{
    public partial class SiteMaster : MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // this code hide admin menu from all other users
            if (!Roles.IsUserInRole("admin"))
            {
                MenuItemCollection menuItems = NavigationMenu.Items;
                MenuItem adminItem = new MenuItem();
                foreach (MenuItem menuItem in menuItems)
                {
                    if (menuItem.Text == "Admin")// to hide specific menu put  the name here ... Warning, case sensitive 
                        adminItem = menuItem;
                    if (menuItem.Text == "Manage Books")// to hide specific menu put  the name here ... Warning, case sensitive 
                        adminItem = menuItem;
                    if (menuItem.Text == "Manage Categories")// to hide specific menu put  the name here ... Warning, case sensitive 
                        adminItem = menuItem;
                }
                menuItems.Remove(adminItem);
            }

            if (!Roles.IsUserInRole("user"))
            {
                MenuItemCollection menuItems = NavigationMenu.Items;
                List<MenuItem> itemsToRemove = new List<MenuItem>();

                foreach (MenuItem menuItem in menuItems)
                {
                    if (menuItem.Text == "My Cart" ||
                        menuItem.Text == "My Wishlist" ||
                        menuItem.Text == "My Orders")
                    {
                        itemsToRemove.Add(menuItem); // Add to list of items to remove
                    }
                }

                // Now remove all the collected items
                foreach (MenuItem item in itemsToRemove)
                {
                    menuItems.Remove(item);
                }
            }

        }

    }
}