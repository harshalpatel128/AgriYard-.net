using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using AgriYard.Data;

namespace AgriYard
{
    /// <summary>
    /// Code-behind for Crop Price Details (Page 11 of Figma PDF).
    /// Displays commodity summary, high/low/avg cards, and 7-day historical prices.
    /// </summary>
    public partial class CropDetails : Page
    {
        // Controls declared in CropDetails.aspx
        protected Literal litCropTitle;
        protected Literal litLastUpdated;
        protected Literal litArrival;
        protected Literal litTotalQty;
        protected Literal litMinPrice;
        protected Literal litAvgPrice;
        protected Literal litMaxPrice;
        protected Repeater rptSevenDayHistory;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string cropId = Request.QueryString["crop"] ?? "wheat";
                string yardId = Request.QueryString["yard"];
                LoadCropDetails(cropId, yardId);
            }
        }

        private void LoadCropDetails(string cropId, string yardId)
        {
            var rate = !string.IsNullOrEmpty(yardId)
                ? SampleData.GetRate(cropId, yardId)
                : SampleData.GetRateByCrop(cropId);
            if (rate != null)
            {
                litCropTitle.Text = Server.HtmlEncode(rate.CropDisplayName + " — " + rate.YardName);
                litLastUpdated.Text = (!string.IsNullOrEmpty(rate.LastUpdatedText) && !rate.LastUpdatedText.Contains("2025"))
                    ? rate.LastUpdatedText
                    : DateTime.Now.ToString("dd MMM yyyy, 08:30 AM");
                litArrival.Text = rate.ArrivalDisplay;
                litTotalQty.Text = string.Format("{0:N0} Kg", rate.TotalQuantityKg);
                litMinPrice.Text = rate.MinPriceFormatted;
                litAvgPrice.Text = rate.AvgPriceFormatted;
                litMaxPrice.Text = rate.MaxPriceFormatted;
            }

            // Bind 7-day history table specifically for this crop and this yard
            string activeCrop = rate != null ? rate.CropId : (cropId ?? "wheat");
            string activeYard = rate != null ? rate.YardId : (yardId ?? "rajkot");
            rptSevenDayHistory.DataSource = SampleData.Get7DayHistory(activeCrop, activeYard);
            rptSevenDayHistory.DataBind();
        }
    }
}
