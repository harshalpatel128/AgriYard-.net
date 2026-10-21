using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using AgriYard.Data;

namespace AgriYard
{
    /// <summary>
    /// Code-behind for Advanced Filter & Sort (Matching Page 6 of Figma PDF).
    /// Dynamically loads active yards from database and passes filters to Today's Market Rates.
    /// </summary>
    public partial class FilterSort : Page
    {
        // Controls declared in FilterSort.aspx
        protected RadioButton rbHighToLow;
        protected RadioButton rbLowToHigh;
        protected RadioButton rbLatestUpdated;
        protected Repeater rptYardsFilter;
        protected Button btnClearAll;
        protected Button btnApplyFilters;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindYards();
            }
        }

        private void BindYards()
        {
            var yards = SampleData.GetAllYards();
            rptYardsFilter.DataSource = yards;
            rptYardsFilter.DataBind();

            string sortParam = Request.QueryString["sort"];
            string yardsParam = Request.QueryString["yards"];

            if (!string.IsNullOrEmpty(sortParam))
            {
                rbHighToLow.Checked = (sortParam.Equals("HighToLow", StringComparison.OrdinalIgnoreCase));
                rbLowToHigh.Checked = (sortParam.Equals("LowToHigh", StringComparison.OrdinalIgnoreCase));
                rbLatestUpdated.Checked = (sortParam.Equals("Latest", StringComparison.OrdinalIgnoreCase));
            }
            else
            {
                rbHighToLow.Checked = true;
                rbLowToHigh.Checked = false;
                rbLatestUpdated.Checked = false;
            }

            // If specific yards were passed in query string, check those
            if (!string.IsNullOrEmpty(yardsParam))
            {
                var selectedList = yardsParam.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                                             .Select(s => s.Trim().ToLowerInvariant())
                                             .ToList();

                foreach (RepeaterItem item in rptYardsFilter.Items)
                {
                    var chk = item.FindControl("chkYard") as CheckBox;
                    var hf = item.FindControl("hfYardShortName") as HiddenField;
                    if (chk != null && hf != null)
                    {
                        chk.Checked = selectedList.Contains(hf.Value.ToLowerInvariant());
                    }
                }
            }
            else
            {
                // Default matching Figma screenshot: Rajkot (item 0) and Junagadh (item 1) checked
                for (int i = 0; i < rptYardsFilter.Items.Count; i++)
                {
                    var chk = rptYardsFilter.Items[i].FindControl("chkYard") as CheckBox;
                    if (chk != null)
                    {
                        chk.Checked = (i < 2);
                    }
                }
            }
        }

        protected void btnClearAll_Click(object sender, EventArgs e)
        {
            rbHighToLow.Checked = true;
            rbLowToHigh.Checked = false;
            rbLatestUpdated.Checked = false;

            foreach (RepeaterItem item in rptYardsFilter.Items)
            {
                var chk = item.FindControl("chkYard") as CheckBox;
                if (chk != null)
                {
                    chk.Checked = false;
                }
            }
        }

        protected void btnApplyFilters_Click(object sender, EventArgs e)
        {
            string sort = "HighToLow";
            if (rbLowToHigh.Checked) sort = "LowToHigh";
            if (rbLatestUpdated.Checked) sort = "Latest";

            List<string> yards = new List<string>();
            foreach (RepeaterItem item in rptYardsFilter.Items)
            {
                var chk = item.FindControl("chkYard") as CheckBox;
                var hf = item.FindControl("hfYardShortName") as HiddenField;
                if (chk != null && chk.Checked && hf != null && !string.IsNullOrEmpty(hf.Value))
                {
                    yards.Add(hf.Value);
                }
            }

            string yardQuery = string.Join(",", yards);
            Response.Redirect(string.Format("~/Rates.aspx?sort={0}&yards={1}", sort, Server.UrlEncode(yardQuery)));
        }
    }
}
