using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using AgriYard.Data;

namespace AgriYard
{
    /// <summary>
    /// Code-behind for Price Fall / Top Losers Today (Page 13 of Figma PDF).
    /// Binds top commodities experiencing downward price movement, with dynamic multi-yard filtering.
    /// </summary>
    public partial class PriceFall : Page
    {
        // Controls declared in PriceFall.aspx
        protected HyperLink lnkYardAll;
        protected Repeater rptYardPills;
        protected Repeater rptPriceFall;

        private string _activeYard = "";

        protected void Page_Load(object sender, EventArgs e)
        {
            _activeYard = (Request.QueryString["yard"] ?? "").Trim().ToLowerInvariant();

            if (!IsPostBack)
            {
                BindYardPills();
                rptPriceFall.DataSource = SampleData.GetTopLosers(_activeYard);
                rptPriceFall.DataBind();
            }
        }

        private void BindYardPills()
        {
            lnkYardAll.NavigateUrl = "~/PriceFall.aspx";
            lnkYardAll.CssClass = "yard-pill-btn" + (string.IsNullOrEmpty(_activeYard) ? " active" : "");

            rptYardPills.DataSource = SampleData.GetAllYards();
            rptYardPills.DataBind();
        }

        public string GetYardUrl(string yardId)
        {
            return ResolveUrl("~/PriceFall.aspx?yard=" + Server.UrlEncode(yardId));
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
