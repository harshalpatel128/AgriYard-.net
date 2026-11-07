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
    /// Code-behind for Admin Dashboard.
    /// Comprehensive multi-yard crop rate, shop, and pricing control with real-time database updates.
    /// </summary>
    public partial class AdminDashboard : Page
    {
        // Metric controls
        protected Literal litTotalUsers;
        protected Literal litActiveYards;

        // Yard-specific crop rate controls
        protected DropDownList ddlYardFilterRates;
        protected Panel pnlYardRatesFeedback;
        protected Literal litYardRatesFeedback;
        protected Repeater rptYardCropRates;
        protected Button btnToggleAddCropToYard;
        protected Panel pnlAddCropToYard;
        protected Literal litAddCropYardName;
        protected TextBox txtNewCropName;
        protected TextBox txtNewCropGuj;
        protected DropDownList ddlNewCropCategory;
        protected TextBox txtNewArrival;
        protected TextBox txtNewMinPrice;
        protected TextBox txtNewAvgPrice;
        protected TextBox txtNewMaxPrice;
        protected Button btnSaveCropToYard;
        protected Button btnCancelAddCropToYard;

        // Quick Rate update controls
        protected Panel pnlUpdateFeedback;
        protected Literal litUpdateFeedback;
        protected DropDownList ddlSelectYard;
        protected DropDownList ddlSelectCrop;
        protected TextBox txtDateDisplay;
        protected Literal litCropSubhead;
        protected TextBox txtArrival;
        protected TextBox txtMinPrice;
        protected TextBox txtAvgPrice;
        protected TextBox txtMaxPrice;
        protected LinkButton btnSubmitPriceUpdate;

        // Shop management controls
        protected DropDownList ddlFilterShopsYard;
        protected Panel pnlShopAdminFeedback;
        protected Literal litShopAdminFeedback;
        protected DropDownList ddlNewShopYard;
        protected TextBox txtNewShopNum;
        protected TextBox txtNewShopName;
        protected TextBox txtNewShopOwner;
        protected TextBox txtNewShopPhone;
        protected Button btnAddShop;
        protected Literal litShopsCount;
        protected Repeater rptAdminShops;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindMetrics();
                BindDropdowns();
                BindYardCropRates();
                LoadSelectedRate();
                BindAdminShops();
            }
        }

        private void BindMetrics()
        {
            litTotalUsers.Text = DbHelper.GetTotalUsersCount().ToString("N0");
            litActiveYards.Text = DbHelper.GetActiveYardsCount().ToString("N0");
        }

        private void BindDropdowns()
        {
            var yards = SampleData.GetAllYards();

            // Yard Filter for Crop Rates
            string prevYardRates = ddlYardFilterRates.SelectedValue;
            ddlYardFilterRates.Items.Clear();
            foreach (var y in yards)
            {
                ddlYardFilterRates.Items.Add(new ListItem(y.YardName, y.YardId));
            }
            if (!string.IsNullOrEmpty(prevYardRates) && ddlYardFilterRates.Items.FindByValue(prevYardRates) != null)
            {
                ddlYardFilterRates.SelectedValue = prevYardRates;
            }

            // Quick Update Yard & Crops
            string prevSelectYard = ddlSelectYard.SelectedValue;
            ddlSelectYard.Items.Clear();
            foreach (var y in yards)
            {
                ddlSelectYard.Items.Add(new ListItem(y.YardName, y.YardId));
            }
            if (!string.IsNullOrEmpty(prevSelectYard) && ddlSelectYard.Items.FindByValue(prevSelectYard) != null)
            {
                ddlSelectYard.SelectedValue = prevSelectYard;
            }

            string prevCrop = ddlSelectCrop.SelectedValue;
            var crops = SampleData.GetAllCrops();
            ddlSelectCrop.Items.Clear();
            foreach (var c in crops)
            {
                ddlSelectCrop.Items.Add(new ListItem(c.FullDisplayName, c.CropId));
            }
            if (!string.IsNullOrEmpty(prevCrop) && ddlSelectCrop.Items.FindByValue(prevCrop) != null)
            {
                ddlSelectCrop.SelectedValue = prevCrop;
            }

            // New Shop Yard
            ddlNewShopYard.Items.Clear();
            foreach (var y in yards)
            {
                ddlNewShopYard.Items.Add(new ListItem(y.YardName, y.YardName));
            }

            // Shop Filter by Yard
            string prevShopFilter = ddlFilterShopsYard.SelectedValue;
            ddlFilterShopsYard.Items.Clear();
            ddlFilterShopsYard.Items.Add(new ListItem("All Marketing Yards", "all"));
            foreach (var y in yards)
            {
                ddlFilterShopsYard.Items.Add(new ListItem(y.YardName, y.YardId));
            }
            if (!string.IsNullOrEmpty(prevShopFilter) && ddlFilterShopsYard.Items.FindByValue(prevShopFilter) != null)
            {
                ddlFilterShopsYard.SelectedValue = prevShopFilter;
            }
        }

        private void BindYardCropRates()
        {
            string selectedYard = ddlYardFilterRates.SelectedValue;
            if (string.IsNullOrEmpty(selectedYard) && ddlYardFilterRates.Items.Count > 0)
            {
                selectedYard = ddlYardFilterRates.Items[0].Value;
                ddlYardFilterRates.SelectedValue = selectedYard;
            }

            litAddCropYardName.Text = ddlYardFilterRates.SelectedItem != null ? ddlYardFilterRates.SelectedItem.Text : selectedYard;

            var rates = SampleData.GetDailyMarketRates(selectedYard);
            rptYardCropRates.DataSource = rates;
            rptYardCropRates.DataBind();
        }

        protected void ddlYardFilterRates_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindYardCropRates();

            // Also synchronize quick price update yard
            if (ddlSelectYard.Items.FindByValue(ddlYardFilterRates.SelectedValue) != null)
            {
                ddlSelectYard.SelectedValue = ddlYardFilterRates.SelectedValue;
                LoadSelectedRate();
            }
        }

        protected void rptYardCropRates_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "EditCropRate")
            {
                string cropId = e.CommandArgument.ToString();
                string yardId = ddlYardFilterRates.SelectedValue;

                if (ddlSelectYard.Items.FindByValue(yardId) != null)
                {
                    ddlSelectYard.SelectedValue = yardId;
                }

                if (ddlSelectCrop.Items.FindByValue(cropId) != null)
                {
                    ddlSelectCrop.SelectedValue = cropId;
                }

                LoadSelectedRate();

                pnlUpdateFeedback.Visible = true;
                litUpdateFeedback.Text = string.Format("&#8505; Loaded rates for <strong>{0}</strong> at <strong>{1}</strong> into edit form below. Modify prices and click green button to save.",
                    ddlSelectCrop.SelectedItem != null ? ddlSelectCrop.SelectedItem.Text : cropId,
                    ddlSelectYard.SelectedItem != null ? ddlSelectYard.SelectedItem.Text : yardId);
            }
        }

        protected void btnToggleAddCropToYard_Click(object sender, EventArgs e)
        {
            pnlAddCropToYard.Visible = !pnlAddCropToYard.Visible;
            litAddCropYardName.Text = ddlYardFilterRates.SelectedItem != null ? ddlYardFilterRates.SelectedItem.Text : "Selected Yard";
        }

        protected void btnCancelAddCropToYard_Click(object sender, EventArgs e)
        {
            pnlAddCropToYard.Visible = false;
        }

        protected void btnSaveCropToYard_Click(object sender, EventArgs e)
        {
            string cropName = txtNewCropName.Text.Trim();
            string cropGuj = txtNewCropGuj.Text.Trim();
            string category = ddlNewCropCategory.SelectedValue;
            string yardId = ddlYardFilterRates.SelectedValue;

            int arrival;
            decimal min, avg, max;

            if (string.IsNullOrEmpty(cropName))
            {
                pnlYardRatesFeedback.Visible = true;
                litYardRatesFeedback.Text = "Please enter crop name.";
                return;
            }

            if (!int.TryParse(txtNewArrival.Text.Trim(), out arrival) || arrival <= 0) arrival = 500;
            if (!decimal.TryParse(txtNewMinPrice.Text.Trim(), out min) || min <= 0) min = 1000;
            if (!decimal.TryParse(txtNewAvgPrice.Text.Trim(), out avg) || avg <= 0) avg = 1150;
            if (!decimal.TryParse(txtNewMaxPrice.Text.Trim(), out max) || max <= 0) max = 1300;

            string cropCode = cropName.ToLowerInvariant().Replace(" ", "_");

            // Register crop in master list if not already present
            var existingCrop = SampleData.GetAllCrops().FirstOrDefault(c => c.CropId.Equals(cropCode, StringComparison.OrdinalIgnoreCase));
            if (existingCrop == null)
            {
                var newCrop = new CropModel(cropCode, cropName, cropGuj, category, "/Images/garlic_icon.svg");
                SampleData.AddCrop(newCrop);
            }

            // Save rate for this yard
            SampleData.UpdateMarketRate(cropCode, yardId, arrival, min, avg, max);

            // Clear inputs
            txtNewCropName.Text = "";
            txtNewCropGuj.Text = "";
            txtNewArrival.Text = "";
            txtNewMinPrice.Text = "";
            txtNewAvgPrice.Text = "";
            txtNewMaxPrice.Text = "";
            pnlAddCropToYard.Visible = false;

            // Refresh UI
            BindDropdowns();
            BindYardCropRates();
            LoadSelectedRate();

            pnlYardRatesFeedback.Visible = true;
            litYardRatesFeedback.Text = string.Format("&#10003; Successfully added/updated crop <strong>{0} ({1})</strong> for <strong>{2}</strong>! (Arrival: {3} Bags, Min: &#8377;{4}, Avg: &#8377;{5}, Max: &#8377;{6})",
                cropName, cropGuj, ddlYardFilterRates.SelectedItem.Text, arrival, min, avg, max);
        }

        protected void ddlCropOrYard_Changed(object sender, EventArgs e)
        {
            LoadSelectedRate();
        }

        private void LoadSelectedRate()
        {
            if (ddlSelectCrop.Items.Count == 0 || ddlSelectYard.Items.Count == 0) return;

            string cropId = ddlSelectCrop.SelectedValue;
            string yardId = ddlSelectYard.SelectedValue;

            litCropSubhead.Text = ddlSelectCrop.SelectedItem.Text + " — " + ddlSelectYard.SelectedItem.Text;

            var rate = SampleData.GetRate(cropId, yardId);
            if (rate != null)
            {
                txtArrival.Text = rate.ArrivalBags.ToString();
                txtMinPrice.Text = rate.MinPrice.ToString("F0");
                txtAvgPrice.Text = rate.AvgPrice.ToString("F0");
                txtMaxPrice.Text = rate.MaxPrice.ToString("F0");
            }
        }

        protected void cvPriceHierarchy_ServerValidate(object source, ServerValidateEventArgs args)
        {
            decimal minVal, avgVal, maxVal;

            bool isMinParsed = decimal.TryParse(txtMinPrice.Text.Trim(), out minVal);
            bool isAvgParsed = decimal.TryParse(txtAvgPrice.Text.Trim(), out avgVal);
            bool isMaxParsed = decimal.TryParse(txtMaxPrice.Text.Trim(), out maxVal);

            if (isMinParsed && isAvgParsed && isMaxParsed)
            {
                args.IsValid = (minVal <= avgVal) && (avgVal <= maxVal);
            }
            else
            {
                args.IsValid = true;
            }
        }

        protected void btnSubmitPriceUpdate_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                int arrival = int.Parse(txtArrival.Text.Trim());
                decimal min = decimal.Parse(txtMinPrice.Text.Trim());
                decimal avg = decimal.Parse(txtAvgPrice.Text.Trim());
                decimal max = decimal.Parse(txtMaxPrice.Text.Trim());
                string cropId = ddlSelectCrop.SelectedValue;
                string yardId = ddlSelectYard.SelectedValue;

                SampleData.UpdateMarketRate(cropId, yardId, arrival, min, avg, max);

                pnlUpdateFeedback.Visible = true;
                litUpdateFeedback.Text = string.Format("&#10003; Success: Live rates for <strong>{0}</strong> at <strong>{1}</strong> updated in database! (Arrival: {2:N0} Bags, Min: &#8377;{3:N0}, Avg: &#8377;{4:N0}, Max: &#8377;{5:N0}). Applied across entire site!",
                    ddlSelectCrop.SelectedItem.Text, ddlSelectYard.SelectedItem.Text, arrival, min, avg, max);

                // Rebind the table so it immediately reflects the updated prices
                BindYardCropRates();
            }
        }

        // --- SHOP MANAGEMENT ---
        private void BindAdminShops()
        {
            string selectedYard = ddlFilterShopsYard.SelectedValue;
            var allShops = SampleData.GetAllShops();

            if (!string.IsNullOrEmpty(selectedYard) && !selectedYard.Equals("all", StringComparison.OrdinalIgnoreCase))
            {
                allShops = allShops.Where(s => s.AssociatedYard.IndexOf(selectedYard, StringComparison.OrdinalIgnoreCase) >= 0 ||
                                              (ddlFilterShopsYard.SelectedItem != null && s.AssociatedYard.IndexOf(ddlFilterShopsYard.SelectedItem.Text, StringComparison.OrdinalIgnoreCase) >= 0)).ToList();
            }

            litShopsCount.Text = allShops.Count.ToString();
            rptAdminShops.DataSource = allShops;
            rptAdminShops.DataBind();
        }

        protected void ddlFilterShopsYard_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindAdminShops();
        }

        protected void btnAddShop_Click(object sender, EventArgs e)
        {
            string shopNum = txtNewShopNum.Text.Trim();
            string shopName = txtNewShopName.Text.Trim();
            string owner = txtNewShopOwner.Text.Trim();
            string phone = txtNewShopPhone.Text.Trim();
            string yard = ddlNewShopYard.SelectedItem != null ? ddlNewShopYard.SelectedItem.Text : "Rajkot Marketing Yard";

            if (string.IsNullOrEmpty(shopName) || string.IsNullOrEmpty(phone))
            {
                pnlShopAdminFeedback.Visible = true;
                litShopAdminFeedback.Text = "Please enter both Shop Name and Mobile Phone.";
                return;
            }

            var shop = new ShopModel(0, shopName, phone, yard, owner, shopNum);
            SampleData.AddShop(shop);

            txtNewShopNum.Text = "";
            txtNewShopName.Text = "";
            txtNewShopOwner.Text = "";
            txtNewShopPhone.Text = "";

            pnlShopAdminFeedback.Visible = true;
            litShopAdminFeedback.Text = string.Format("&#10003; Merchant Shop <strong>{0}</strong> added to <strong>{1}</strong> successfully!", shopName, yard);

            BindAdminShops();
        }

        protected void rptAdminShops_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int shopId = Convert.ToInt32(e.CommandArgument);
            if (e.CommandName == "DeleteShop")
            {
                SampleData.DeleteShop(shopId);
                pnlShopAdminFeedback.Visible = true;
                litShopAdminFeedback.Text = "&#10003; Shop deleted successfully.";
                BindAdminShops();
            }
            else if (e.CommandName == "ToggleStatus")
            {
                DbHelper.ToggleShopStatus(shopId);
                pnlShopAdminFeedback.Visible = true;
                litShopAdminFeedback.Text = "&#10003; Shop status toggled successfully.";
                BindAdminShops();
            }
        }
    }
}
