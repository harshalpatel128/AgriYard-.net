using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using AgriYard.Data;

namespace AgriYard
{
    /// <summary>
    /// Code-behind for Trusted Shop Directory (Page 14 of Figma PDF).
    /// Binds certified APMC yard merchants and provides dynamic multi-yard and text search filtering.
    /// </summary>
    public partial class ShopDirectory : Page
    {
        // Controls declared in ShopDirectory.aspx
        protected HyperLink lnkYardAll;
        protected Repeater rptYardPills;
        protected TextBox txtShopSearch;
        protected Panel pnlShopFilterNotice;
        protected Literal litShopFilterNotice;
        protected Repeater rptShops;

        private string _activeYard = "";

        protected void Page_Load(object sender, EventArgs e)
        {
            _activeYard = (Request.QueryString["yard"] ?? "").Trim().ToLowerInvariant();

            if (!IsPostBack)
            {
                BindYardPills();
                BindShops();
            }
        }

        private void BindYardPills()
        {
            string q = txtShopSearch != null ? txtShopSearch.Text.Trim() : "";
            string baseQuery = string.IsNullOrEmpty(q) ? "" : "&q=" + Server.UrlEncode(q);

            lnkYardAll.NavigateUrl = "~/ShopDirectory.aspx" + (string.IsNullOrEmpty(baseQuery) ? "" : "?" + baseQuery.TrimStart('&'));
            lnkYardAll.CssClass = "yard-pill-btn" + (string.IsNullOrEmpty(_activeYard) ? " active" : "");

            rptYardPills.DataSource = SampleData.GetAllYards();
            rptYardPills.DataBind();
        }

        public string GetYardUrl(string yardId)
        {
            string q = txtShopSearch != null ? txtShopSearch.Text.Trim() : "";
            string url = "~/ShopDirectory.aspx?yard=" + Server.UrlEncode(yardId);
            if (!string.IsNullOrEmpty(q)) url += "&q=" + Server.UrlEncode(q);
            return ResolveUrl(url);
        }

        public bool IsActiveYard(string yardId, string shortName)
        {
            if (string.IsNullOrEmpty(_activeYard)) return false;
            return _activeYard.Equals(yardId, StringComparison.OrdinalIgnoreCase) ||
                   _activeYard.Equals(shortName, StringComparison.OrdinalIgnoreCase) ||
                   _activeYard.Contains(yardId.ToLowerInvariant()) ||
                   _activeYard.Contains(shortName.ToLowerInvariant());
        }

        private void BindShops()
        {
            string yardParam = (Request.QueryString["yard"] ?? "").Trim();
            string query = txtShopSearch.Text.Trim();

            var shops = SampleData.GetAllShops(yardParam, query);

            if (!string.IsNullOrEmpty(yardParam) || !string.IsNullOrEmpty(query))
            {
                pnlShopFilterNotice.Visible = true;
                string notice = "Showing " + shops.Count + " shops";
                if (!string.IsNullOrEmpty(yardParam)) notice += " in " + yardParam.ToUpperInvariant() + " Marketing Yard";
                if (!string.IsNullOrEmpty(query)) notice += " matching \"" + query + "\"";
                litShopFilterNotice.Text = notice + ".";
            }
            else
            {
                pnlShopFilterNotice.Visible = false;
            }

            rptShops.DataSource = shops;
            rptShops.DataBind();
        }

        protected void txtShopSearch_TextChanged(object sender, EventArgs e)
        {
            BindShops();
        }
    }
}
