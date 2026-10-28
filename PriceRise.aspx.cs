using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using AgriYard.Data;

namespace AgriYard
{
    /// <summary>
    /// Code-behind for Price Rise / Top Gainers Today (Page 12 of Figma PDF).
    /// Binds top commodities experiencing upward daily price momentum, with dynamic multi-yard filtering.
    /// </summary>
    public partial class PriceRise : Page
    {
        // Controls declared in PriceRise.aspx
        protected HyperLink lnkYardAll;
        protected Repeater rptYardPills;
        protected Repeater rptPriceRise;

        private string _activeYard = "";

        protected void Page_Load(object sender, EventArgs e)
        {
            _activeYard = (Request.QueryString["yard"] ?? "").Trim().ToLowerInvariant();

            if (!IsPostBack)
            {
                BindYardPills();
                rptPriceRise.DataSource = SampleData.GetTopGainers(_activeYard);
                rptPriceRise.DataBind();
            }
        }

        private void BindYardPills()
        {
            lnkYardAll.NavigateUrl = "~/PriceRise.aspx";
            lnkYardAll.CssClass = "yard-pill-btn" + (string.IsNullOrEmpty(_activeYard) ? " active" : "");

            rptYardPills.DataSource = SampleData.GetAllYards();
            rptYardPills.DataBind();
        }

        public string GetYardUrl(string yardId)
        {
            return ResolveUrl("~/PriceRise.aspx?yard=" + Server.UrlEncode(yardId));
        }

        public bool IsActiveYard(string yardId, string shortName)
        {
            if (string.IsNullOrEmpty(_activeYard)) return false;
            return _activeYard.Equals(yardId, StringComparison.OrdinalIgnoreCase) ||
                   _activeYard.Equals(shortName, StringComparison.OrdinalIgnoreCase) ||
                   _activeYard.Contains(yardId.ToLowerInvariant()) ||
                   _activeYard.Contains(shortName.ToLowerInvariant());
        }
    }
}
