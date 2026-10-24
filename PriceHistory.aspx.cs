using System;
using System.Web.UI;

namespace AgriYard
{
    /// <summary>
    /// PriceHistory is superseded by CropDetails.aspx.
    /// Cleanly redirects any incoming requests directly to CropDetails.aspx.
    /// </summary>
    public partial class PriceHistory : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            string cropId = Request.QueryString["crop"] ?? "wheat";
            string yardId = Request.QueryString["yard"];

            string target = string.IsNullOrEmpty(yardId)
                ? "~/CropDetails.aspx?crop=" + Server.UrlEncode(cropId)
                : string.Format("~/CropDetails.aspx?crop={0}&yard={1}", Server.UrlEncode(cropId), Server.UrlEncode(yardId));

            Response.Redirect(target);
        }
    }
}
