using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using AgriYard.Data;

namespace AgriYard
{
    /// <summary>
    /// Code-behind for User Profile.
    /// Loads authenticated user details dynamically from database.
    /// </summary>
    public partial class Profile : Page
    {
        // Controls declared in Profile.aspx
        protected Literal litProfileName;
        protected Literal litProfilePhone;
        protected Literal litProfileEmail;
        protected Literal litRoleBadge;
        protected LinkButton btnLogout;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserId"] == null)
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                int userId = Convert.ToInt32(Session["UserId"]);
                var user = DbHelper.GetUserById(userId) ?? SampleData.CurrentUser;
                if (user != null)
                {
                    litProfileName.Text = Server.HtmlEncode(user.FullName);
                    litProfilePhone.Text = Server.HtmlEncode(user.MobileNumber);
                    litProfileEmail.Text = Server.HtmlEncode(user.Email);

                    string roleBadge = "&#127793; Farmer (ખેડૂત)";
                    if (string.Equals(user.Role, "Admin", StringComparison.OrdinalIgnoreCase))
                    {
                        roleBadge = "&#128737;&#65039; Master Admin (એડમિન)";
                    }
                    else if (string.Equals(user.Role, "Trader", StringComparison.OrdinalIgnoreCase))
                    {
                        roleBadge = "&#128188; Trader (વેપારી)";
                    }
                    else if (string.Equals(user.Role, "Shop Owner", StringComparison.OrdinalIgnoreCase) ||
                             string.Equals(user.Role, "ShopOwner", StringComparison.OrdinalIgnoreCase))
                    {
                        roleBadge = "&#127978; Shop Owner (દુકાનદાર)";
                    }
                    litRoleBadge.Text = roleBadge;
                }
            }
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("~/Login.aspx");
        }
    }
}

