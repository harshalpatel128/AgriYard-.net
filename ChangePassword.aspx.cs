using System;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace AgriYard
{
    /// <summary>
    /// Code-behind for Change Password (Page 16 of Figma PDF).
    /// Implements custom password validation rules in OnServerValidate.
    /// </summary>
    public partial class ChangePassword : Page
    {
        // Controls declared in ChangePassword.aspx
        protected Panel pnlChangeSuccess;
        protected Literal litChangeSuccess;
        protected TextBox txtCurrentPassword;
        protected TextBox txtNewPassword;
        protected TextBox txtConfirmNewPassword;
        protected Button btnSaveChanges;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserId"] == null)
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                txtCurrentPassword.Focus();
            }
        }

        /// <summary>
        /// CustomValidator event handler:
        /// Ensures the newly chosen password is not the same as the existing current password.
        /// </summary>
        protected void cvDifferentPassword_ServerValidate(object source, ServerValidateEventArgs args)
        {
            string currentPassword = txtCurrentPassword.Text.Trim();
            string newPassword = txtNewPassword.Text.Trim();

            // Fail validation if new password matches old password
            if (!string.IsNullOrEmpty(currentPassword) && !string.IsNullOrEmpty(newPassword))
            {
                args.IsValid = !string.Equals(currentPassword, newPassword, StringComparison.Ordinal);
            }
            else
            {
                args.IsValid = true;
            }
        }

        protected void btnSaveChanges_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                int userId = Session["UserId"] != null ? Convert.ToInt32(Session["UserId"]) : 1;
                string currentPassword = txtCurrentPassword.Text.Trim();
                string newPassword = txtNewPassword.Text.Trim();

                bool success = AgriYard.Data.DbHelper.ChangeUserPassword(userId, currentPassword, newPassword);
                pnlChangeSuccess.Visible = true;

                if (success)
                {
                    pnlChangeSuccess.CssClass = "demo-success-banner";
                    litChangeSuccess.Text = "&#10003; Password updated successfully in database! Your new credentials are active.";
                    txtCurrentPassword.Text = string.Empty;
                    txtNewPassword.Text = string.Empty;
                    txtConfirmNewPassword.Text = string.Empty;
                }
                else
                {
                    pnlChangeSuccess.CssClass = "validation-summary";
                    litChangeSuccess.Text = "Current password is incorrect. Please verify your current password and try again.";
                }
            }
        }
    }
}

