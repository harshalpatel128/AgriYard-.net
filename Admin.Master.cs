using System;
using System.Web.UI;

namespace AgriYard
{
    /// <summary>
    /// Master page code-behind for the AgriYard administrative management console.
    /// Manages active menu styling for Dashboard, Manage Data, Users & Alerts, and Settings.
    /// </summary>
    public partial class AdminMaster : MasterPage
    {
        public string ActiveAdminKey { get; set; }

        protected global::System.Web.UI.WebControls.Literal litDynamicAdminThemeCss;

        protected void Page_Init(object sender, EventArgs e)
        {
            if (litDynamicAdminThemeCss != null)
            {
                litDynamicAdminThemeCss.Text = string.Format("<style id=\"dynamic-admin-theme-style\">{0}</style>", AgriYard.Data.ThemeHelper.GetDynamicThemeCss());
            }

            // Security check: Only authenticated Admin can access any page using Admin.Master
            bool isAdmin = Session["IsAdmin"] != null && (bool)Session["IsAdmin"];
            if (!isAdmin)
            {
                Response.Redirect("~/Login.aspx");
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (litDynamicAdminThemeCss != null && string.IsNullOrEmpty(litDynamicAdminThemeCss.Text))
            {
                litDynamicAdminThemeCss.Text = string.Format("<style id=\"dynamic-admin-theme-style\">{0}</style>", AgriYard.Data.ThemeHelper.GetDynamicThemeCss());
            }

            if (string.IsNullOrEmpty(ActiveAdminKey))
            {
                string path = Request.AppRelativeCurrentExecutionFilePath.ToLowerInvariant();
                if (path.Contains("dashboard.aspx"))
                {
                    ActiveAdminKey = "dashboard";
                }
                else if (path.Contains("managedata.aspx"))
                {
                    ActiveAdminKey = "managedata";
                }
                else if (path.Contains("usersalerts.aspx"))
                {
                    ActiveAdminKey = "usersalerts";
                }
                else if (path.Contains("settings.aspx"))
                {
                    ActiveAdminKey = "settings";
                }
                else
                {
                    ActiveAdminKey = "dashboard";
                }
            }
        }

        public string GetActiveAdminClass(string key)
        {
            return string.Equals(ActiveAdminKey, key, StringComparison.OrdinalIgnoreCase) ? "active" : string.Empty;
        }
    }
}

