using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using AgriYard.Data;
using AgriYard.Models;

namespace AgriYard
{
    /// <summary>
    /// Code-behind for Today's Market Rates table (Page 9 of Figma PDF).
    /// Binds daily rates and responds to sorting, search, and dynamic yard filter parameters.
    /// </summary>
    public partial class Rates : Page
    {
        // Controls declared in Rates.aspx
        protected Literal litRatesTodayDate;
        protected HyperLink lnkYardAll;
        protected Repeater rptYardPills;
        protected TextBox txtRatesSearch;
        protected HyperLink lnkFilterSort;
        protected Panel pnlFilterNotice;
        protected Literal litFilterNotice;
        protected Repeater rptMarketRates;

        private string _activeYard = "";

        protected void Page_Load(object sender, EventArgs e)
        {
            _activeYard = (Request.QueryString["yard"] ?? Request.QueryString["yards"] ?? "").Trim().ToLowerInvariant();

            if (!IsPostBack)
            {
                if (litRatesTodayDate != null)
                {
                    litRatesTodayDate.Text = DateTime.Today.ToString("dd MMM yyyy");
                }

                BindYardPills();
                BindMarketRates();
            }
        }

        private void BindYardPills()
        {
            string sortParam = Request.QueryString["sort"];
            string qParam = Request.QueryString["q"];
            string baseQuery = "";
            if (!string.IsNullOrEmpty(sortParam)) baseQuery += "&sort=" + Server.UrlEncode(sortParam);
            if (!string.IsNullOrEmpty(qParam)) baseQuery += "&q=" + Server.UrlEncode(qParam);

            lnkYardAll.NavigateUrl = "~/Rates.aspx" + (string.IsNullOrEmpty(baseQuery) ? "" : "?" + baseQuery.TrimStart('&'));
            lnkYardAll.CssClass = "yard-pill-btn" + (string.IsNullOrEmpty(_activeYard) ? " active" : "");

            rptYardPills.DataSource = SampleData.GetAllYards();
            rptYardPills.DataBind();
        }

        public string GetYardUrl(string yardId)
        {
            string sortParam = Request.QueryString["sort"];
            string qParam = Request.QueryString["q"];
            string url = "~/Rates.aspx?yard=" + Server.UrlEncode(yardId);
            if (!string.IsNullOrEmpty(sortParam)) url += "&sort=" + Server.UrlEncode(sortParam);
            if (!string.IsNullOrEmpty(qParam)) url += "&q=" + Server.UrlEncode(qParam);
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

        protected void txtRatesSearch_TextChanged(object sender, EventArgs e)
        {
            string query = txtRatesSearch.Text.Trim();
            string sortParam = Request.QueryString["sort"];
            string yardParam = Request.QueryString["yard"] ?? Request.QueryString["yards"];

            string url = "~/Rates.aspx?";
            List<string> qParams = new List<string>();
            if (!string.IsNullOrEmpty(query)) qParams.Add("q=" + Server.UrlEncode(query));
            if (!string.IsNullOrEmpty(yardParam)) qParams.Add("yard=" + Server.UrlEncode(yardParam));
            if (!string.IsNullOrEmpty(sortParam)) qParams.Add("sort=" + Server.UrlEncode(sortParam));

            Response.Redirect(url + string.Join("&", qParams));
        }

        private void BindMarketRates()
        {
            string sortParam = Request.QueryString["sort"];
            string yardParam = Request.QueryString["yard"] ?? Request.QueryString["yards"];
            string queryParam = Request.QueryString["q"];

            if (!string.IsNullOrEmpty(queryParam))
            {
                txtRatesSearch.Text = queryParam;
            }

            if (!string.IsNullOrEmpty(sortParam) || !string.IsNullOrEmpty(yardParam))
            {
                lnkFilterSort.NavigateUrl = string.Format("~/FilterSort.aspx?sort={0}&yards={1}",
                    Server.UrlEncode(sortParam ?? ""), Server.UrlEncode(yardParam ?? ""));
            }

            // Load rates by selected yard or all
            List<MarketRateModel> rates = SampleData.GetDailyMarketRates(yardParam);

            bool isFiltered = false;
            List<string> filterDescriptions = new List<string>();

            if (!string.IsNullOrEmpty(yardParam))
            {
                isFiltered = true;
                filterDescriptions.Add("Yard: " + yardParam.ToUpperInvariant());
            }

            if (!string.IsNullOrEmpty(sortParam))
            {
                isFiltered = true;
                filterDescriptions.Add("Sorted: " + sortParam);
                if (sortParam == "HighToLow") rates = rates.OrderByDescending(r => r.AvgPrice).ToList();
                else if (sortParam == "LowToHigh") rates = rates.OrderBy(r => r.AvgPrice).ToList();
                else rates = rates.OrderByDescending(r => r.ArrivalBags).ToList();
            }

            if (!string.IsNullOrEmpty(queryParam))
            {
                isFiltered = true;
                filterDescriptions.Add("Search: \"" + queryParam + "\"");
                rates = rates.Where(r =>
                    (r.CropDisplayName != null && r.CropDisplayName.IndexOf(queryParam, StringComparison.OrdinalIgnoreCase) >= 0) ||
                    (r.YardName != null && r.YardName.IndexOf(queryParam, StringComparison.OrdinalIgnoreCase) >= 0)
                ).ToList();
            }

            if (isFiltered)
            {
                pnlFilterNotice.Visible = true;
                litFilterNotice.Text = "Active Filter: " + string.Join(" | ", filterDescriptions) + ".";
            }
            else
            {
                pnlFilterNotice.Visible = false;
            }

            rptMarketRates.DataSource = rates;
            rptMarketRates.DataBind();
        }
    }
}
