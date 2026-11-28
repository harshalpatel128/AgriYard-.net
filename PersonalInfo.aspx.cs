using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using AgriYard.Data;

namespace AgriYard
{
    /// <summary>
    /// Code-behind for user profile personal information editing.
    /// Matches Image 2 layout with two-column responsive form.
    /// </summary>
    public partial class PersonalInfo : Page
    {
        // Controls declared in PersonalInfo.aspx
        protected Panel pnlProfileUpdated;
        protected Literal litProfileUpdated;
        protected Literal litCardFullName;
        protected TextBox txtFullName;
        protected TextBox txtMobileNumber;
        protected TextBox txtEmailAddress;
        protected DropDownList ddlUserCategory;
        protected TextBox txtCityLocation;
        protected Button btnSaveProfile;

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
                    txtFullName.Text = user.FullName;
                    txtMobileNumber.Text = user.MobileNumber;
                    txtEmailAddress.Text = string.IsNullOrEmpty(user.Email) ? "hdobariya343@rku.ac.in" : user.Email;
                    litCardFullName.Text = Server.HtmlEncode(user.FullName);
                    txtCityLocation.Text = string.IsNullOrEmpty(user.CityLocation) ? "Junagadh, Gujarat" : user.CityLocation;

                    // If user is Admin, add Admin option to dropdown
                    if (string.Equals(user.Role, "Admin", StringComparison.OrdinalIgnoreCase))
                    {
                        if (ddlUserCategory.Items.FindByValue("Admin") == null)
                        {
                            ddlUserCategory.Items.Insert(0, new ListItem("🛡️ Master Admin (એડમિન)", "Admin"));
                        }
                    }

                    if (ddlUserCategory.Items.FindByValue(user.Role) != null)
                    {
                        ddlUserCategory.SelectedValue = user.Role;
                    }
                }
                else
                {
                    txtFullName.Text = "Harshal Dobariya";
                    txtMobileNumber.Text = "+91 98765 43210";
                    txtEmailAddress.Text = "hdobariya343@rku.ac.in";
                    litCardFullName.Text = "Harshal Dobariya";
                    txtCityLocation.Text = "Junagadh, Gujarat";
                }
            }
        }

        protected void btnSaveProfile_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                string name = txtFullName.Text.Trim();
                string phone = txtMobileNumber.Text.Trim();
                string email = txtEmailAddress.Text.Trim();
                string location = txtCityLocation.Text.Trim();
                string role = ddlUserCategory != null ? ddlUserCategory.SelectedValue : "Farmer";

                int userId = Session["UserId"] != null ? Convert.ToInt32(Session["UserId"]) : 1;
                bool updated = DbHelper.UpdateUserProfile(userId, name, phone, email, location, role);
                SampleData.UpdateCurrentUser(name, phone, email, location, role);

                Session["UserFullName"] = name;
                Session["UserEmail"] = email;
                Session["UserPhone"] = phone;
                Session["UserRole"] = role;

                litCardFullName.Text = Server.HtmlEncode(name);

                pnlProfileUpdated.Visible = true;
                litProfileUpdated.Text = updated
                    ? string.Format("&#10003; Profile and Role ({0}) updated and saved successfully for <strong>{1}</strong>!", Server.HtmlEncode(role), Server.HtmlEncode(name))
                    : string.Format("&#10003; Profile updated for <strong>{0}</strong>!", Server.HtmlEncode(name));
            }
        }
    }
}
