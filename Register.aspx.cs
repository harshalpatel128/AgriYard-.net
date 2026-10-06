using System;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace AgriYard
{
    /// <summary>
    /// Handles user registration demonstration.
    /// Uses ASP.NET model validation controls and Page.IsValid without database persistence.
    /// </summary>
    public partial class Register : Page
    {
        // Controls declared in Register.aspx
        protected Panel pnlRegisterSuccess;
        protected Literal litRegisterSuccess;
        protected TextBox txtFullName;
        protected TextBox txtMobileNumber;
        protected TextBox txtEmail;
        protected DropDownList ddlRole;
        protected TextBox txtPassword;
        protected TextBox txtConfirmPassword;
        protected Button btnCreateAccount;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                txtFullName.Focus();
            }
        }

        protected void btnCreateAccount_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                string name = txtFullName.Text.Trim();
                string mobile = txtMobileNumber.Text.Trim();
                string email = txtEmail.Text.Trim();
                string password = txtPassword.Text.Trim();
                string role = ddlRole != null ? ddlRole.SelectedValue : "Farmer";

                int result = AgriYard.Data.DbHelper.RegisterUser(name, mobile, email, password, role);

                if (result == -1)
                {
                    pnlRegisterSuccess.CssClass = "validation-summary";
                    pnlRegisterSuccess.Visible = true;
                    litRegisterSuccess.Text = "An account with this Mobile Number or Email already exists. Please login instead.";
                    return;
                }

                // Also add to in-memory SampleData so user can immediately log in
                var newUser = new AgriYard.Models.UserModel(result > 0 ? result : 0, name, email, mobile, role, "Active", "Junagadh, Gujarat", password);
                AgriYard.Data.SampleData.AddUser(newUser);

                pnlRegisterSuccess.CssClass = "demo-success-banner";
                pnlRegisterSuccess.Visible = true;
                litRegisterSuccess.Text = string.Format("&#10003; Account created successfully as <strong>{0}</strong> for <strong>{1}</strong>! You can now <a href='Login.aspx' style='font-weight:700; color:#1b5e20;'>Login</a>.",
                    Server.HtmlEncode(role), Server.HtmlEncode(name));

                txtFullName.Text = string.Empty;
                txtMobileNumber.Text = string.Empty;
                txtEmail.Text = string.Empty;
                txtPassword.Text = string.Empty;
                txtConfirmPassword.Text = string.Empty;
                if (ddlRole != null) ddlRole.SelectedIndex = 0;
            }
        }
    }
}

