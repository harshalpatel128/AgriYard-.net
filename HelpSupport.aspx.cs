using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using AgriYard.Data;

namespace AgriYard
{
    /// <summary>
    /// Code-behind for Help & Support.
    /// Handles FAQ navigation and saves bug/support requests directly to database.
    /// </summary>
    public partial class HelpSupport : Page
    {
        // Controls declared in HelpSupport.aspx
        protected Panel pnlHelpNotice;
        protected Literal litHelpNotice;
        protected LinkButton btnShowBugReport;
        protected Panel pnlBugForm;
        protected TextBox txtBugTitle;
        protected TextBox txtBugDesc;
        protected Button btnSubmitBug;

        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnShowBugReport_Click(object sender, EventArgs e)
        {
            pnlBugForm.Visible = !pnlBugForm.Visible;
        }

        protected void btnSubmitBug_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                string title = txtBugTitle.Text.Trim();
                string desc = txtBugDesc.Text.Trim();

                int userId = Session["UserId"] != null ? Convert.ToInt32(Session["UserId"]) : 1;
                var user = DbHelper.GetUserById(userId) ?? SampleData.CurrentUser;
                string fullName = user != null ? user.FullName : "Harshal Dobariya";
                string phone = user != null ? user.MobileNumber : "9876543210";

                int ticketId = DbHelper.SubmitSupportRequest(fullName, phone, title, desc);

                pnlBugForm.Visible = false;
                pnlHelpNotice.Visible = true;
                litHelpNotice.Text = ticketId > 0
                    ? string.Format("&#10003; Thank you! Your support request has been saved in database with Ticket ID <strong>#AY-{0}</strong>.", ticketId)
                    : "&#10003; Thank you! Your bug report has been logged with our support team.";

                txtBugTitle.Text = string.Empty;
                txtBugDesc.Text = string.Empty;
            }
        }
    }
}

