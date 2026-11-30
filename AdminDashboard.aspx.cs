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
        protected Literal litAdminTodayDate;
        protected Literal litTotalUsers;
        protected Literal litActiveYards;

        // Master Yard Command Center controls
        protected DropDownList ddlMasterYardSelector;
        protected Panel pnlMasterYardNotice;
        protected Literal litMasterYardNotice;
        protected Literal litSelectedYardTitle;
        protected Literal litSelectedYardMeta;
        protected Literal litSelectedYardAddress;
        protected Literal litSelectedYardContact;
        protected Literal litSelectedYardEst;
        protected Literal litSelectedYardShopsCount;
        protected Image imgSelectedYardPreview;
        protected Button btnToggleEditYardInfo;
        protected HyperLink lnkLiveYardPage;

        // Master Yard Edit Form controls
        protected Panel pnlMasterYardEditForm;
        protected TextBox txtMasterYardName;
        protected TextBox txtMasterYardShortName;
        protected TextBox txtMasterYardCity;
        protected TextBox txtMasterYardAddress;
        protected TextBox txtMasterYardPhone;
        protected TextBox txtMasterYardYear;
        protected TextBox txtMasterYardShops;
        protected TextBox txtMasterYardImageUrl;
        protected Button btnSaveMasterYardInfo;
        protected Button btnCancelEditYardInfo;
        protected Button btnCloseEditYardTop;

        // Yard-specific crop rate controls
        protected DropDownList ddlYardFilterRates;
        protected Literal litRatesActiveYard;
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
        protected Button btnToggleAddShopForm;
        protected Panel pnlAddShopForm;
        protected Button btnCancelAddShop;
        protected LinkButton btnCloseAddShop;
        protected DropDownList ddlNewShopYard;
        protected TextBox txtNewShopNum;
        protected TextBox txtNewShopName;
        protected TextBox txtNewShopOwner;
        protected TextBox txtNewShopPhone;
        protected Button btnAddShop;
        protected Literal litShopsCount;
        protected Repeater rptAdminShops;

        // Edit shop controls
        protected Panel pnlEditShopForm;
        protected HiddenField hfEditShopId;
        protected DropDownList ddlEditShopYard;
        protected TextBox txtEditShopNum;
        protected TextBox txtEditShopName;
        protected TextBox txtEditShopOwner;
        protected TextBox txtEditShopPhone;
        protected DropDownList ddlEditShopStatus;
        protected Button btnUpdateShop;
        protected Button btnCancelEditShop;
        protected LinkButton btnCloseEditShop;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (litAdminTodayDate != null)
                {
                    litAdminTodayDate.Text = DateTime.Today.ToString("dd MMM yyyy");
                }
                if (txtDateDisplay != null)
                {
                    txtDateDisplay.Text = DateTime.Today.ToString("dd MMM yyyy") + " (Today)";
                }

                BindMetrics();
                BindDropdowns();
                LoadMasterYardDetails();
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

            // Master Yard Selector
            string prevMaster = ddlMasterYardSelector.SelectedValue;
            ddlMasterYardSelector.Items.Clear();
            foreach (var y in yards)
            {
                ddlMasterYardSelector.Items.Add(new ListItem(y.YardName, y.YardId));
            }
            if (!string.IsNullOrEmpty(prevMaster) && ddlMasterYardSelector.Items.FindByValue(prevMaster) != null)
            {
                ddlMasterYardSelector.SelectedValue = prevMaster;
            }
            else if (ddlMasterYardSelector.Items.Count > 0)
            {
                ddlMasterYardSelector.SelectedIndex = 0;
            }

            string currentMasterYard = ddlMasterYardSelector.SelectedValue;

            // Yard Filter for Crop Rates
            string prevYardRates = ddlYardFilterRates.SelectedValue;
            ddlYardFilterRates.Items.Clear();
            foreach (var y in yards)
            {
                ddlYardFilterRates.Items.Add(new ListItem(y.YardName, y.YardId));
            }
            if (!string.IsNullOrEmpty(currentMasterYard) && ddlYardFilterRates.Items.FindByValue(currentMasterYard) != null)
            {
                ddlYardFilterRates.SelectedValue = currentMasterYard;
            }
            else if (!string.IsNullOrEmpty(prevYardRates) && ddlYardFilterRates.Items.FindByValue(prevYardRates) != null)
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
            if (!string.IsNullOrEmpty(currentMasterYard) && ddlSelectYard.Items.FindByValue(currentMasterYard) != null)
            {
                ddlSelectYard.SelectedValue = currentMasterYard;
            }
            else if (!string.IsNullOrEmpty(prevSelectYard) && ddlSelectYard.Items.FindByValue(prevSelectYard) != null)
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

            // New Shop Yard & Edit Shop Yard
            ddlNewShopYard.Items.Clear();
            ddlEditShopYard.Items.Clear();
            foreach (var y in yards)
            {
                ddlNewShopYard.Items.Add(new ListItem(y.YardName, y.YardName));
                ddlEditShopYard.Items.Add(new ListItem(y.YardName, y.YardName));
            }

            // Shop Filter by Yard (Listing individual yards first, then All Yards)
            string prevShopFilter = ddlFilterShopsYard.SelectedValue;
            ddlFilterShopsYard.Items.Clear();
            foreach (var y in yards)
            {
                ddlFilterShopsYard.Items.Add(new ListItem(y.YardName, y.YardId));
            }
            ddlFilterShopsYard.Items.Add(new ListItem("All Marketing Yards", "all"));
            if (!string.IsNullOrEmpty(currentMasterYard) && ddlFilterShopsYard.Items.FindByValue(currentMasterYard) != null)
            {
                ddlFilterShopsYard.SelectedValue = currentMasterYard;
            }
            else if (!string.IsNullOrEmpty(prevShopFilter) && ddlFilterShopsYard.Items.FindByValue(prevShopFilter) != null)
            {
                ddlFilterShopsYard.SelectedValue = prevShopFilter;
            }
            else if (ddlFilterShopsYard.Items.Count > 0)
            {
                ddlFilterShopsYard.SelectedIndex = 0;
            }
        }

        public void LoadMasterYardDetails()
        {
            string yardId = ddlMasterYardSelector.SelectedValue;
            if (string.IsNullOrEmpty(yardId) && ddlMasterYardSelector.Items.Count > 0)
            {
                yardId = ddlMasterYardSelector.Items[0].Value;
            }

            var yard = SampleData.GetYardById(yardId);
            if (yard != null)
            {
                litSelectedYardTitle.Text = yard.YardName;
                litSelectedYardMeta.Text = string.Format("{0} &bull; Est. {1} &bull; Code: {2}", yard.Location, yard.EstablishedYear, yard.YardId.ToUpper());
                litSelectedYardAddress.Text = yard.Address;
                litSelectedYardContact.Text = yard.ContactNumber;
                litSelectedYardEst.Text = yard.EstablishedYear.ToString();
                litSelectedYardShopsCount.Text = yard.TotalShops;
                imgSelectedYardPreview.ImageUrl = !string.IsNullOrEmpty(yard.ImageUrl) ? yard.ImageUrl : "/Images/yard_rajkot.jpg";
                imgSelectedYardPreview.AlternateText = yard.YardName;
                lnkLiveYardPage.NavigateUrl = "~/YardDetails.aspx?yard=" + Server.UrlEncode(yard.YardId);

                // Pre-fill master edit form
                txtMasterYardName.Text = yard.YardName;
                txtMasterYardShortName.Text = yard.ShortName ?? yard.YardId;
                txtMasterYardCity.Text = yard.Location;
                txtMasterYardAddress.Text = yard.Address;
                txtMasterYardPhone.Text = yard.ContactNumber;
                txtMasterYardYear.Text = yard.EstablishedYear.ToString();
                txtMasterYardShops.Text = yard.TotalShopsNumeric.ToString();
                txtMasterYardImageUrl.Text = yard.ImageUrl;
            }
        }

        protected void ddlMasterYardSelector_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedYardId = ddlMasterYardSelector.SelectedValue;

            // Synchronize all sub-sections to this chosen yard
            if (ddlYardFilterRates.Items.FindByValue(selectedYardId) != null)
                ddlYardFilterRates.SelectedValue = selectedYardId;

            if (ddlSelectYard.Items.FindByValue(selectedYardId) != null)
                ddlSelectYard.SelectedValue = selectedYardId;

            if (ddlFilterShopsYard.Items.FindByValue(selectedYardId) != null)
                ddlFilterShopsYard.SelectedValue = selectedYardId;

            pnlMasterYardNotice.Visible = false;
            pnlMasterYardEditForm.Visible = false;
            pnlYardRatesFeedback.Visible = false;
            pnlUpdateFeedback.Visible = false;
            pnlShopAdminFeedback.Visible = false;
            pnlEditShopForm.Visible = false;

            LoadMasterYardDetails();
            BindYardCropRates();
            LoadSelectedRate();
            BindAdminShops();
        }

        protected void btnToggleEditYardInfo_Click(object sender, EventArgs e)
        {
            pnlMasterYardEditForm.Visible = !pnlMasterYardEditForm.Visible;
            if (pnlMasterYardEditForm.Visible)
            {
                LoadMasterYardDetails();
            }
        }

        protected void btnCancelEditYardInfo_Click(object sender, EventArgs e)
        {
            pnlMasterYardEditForm.Visible = false;
        }

        protected void btnSaveMasterYardInfo_Click(object sender, EventArgs e)
        {
            string yardId = ddlMasterYardSelector.SelectedValue;
            var yard = SampleData.GetYardById(yardId);
            if (yard == null) return;

            string name = txtMasterYardName.Text.Trim();
            string shortName = txtMasterYardShortName.Text.Trim();
            string city = txtMasterYardCity.Text.Trim();
            string address = txtMasterYardAddress.Text.Trim();
            string phone = txtMasterYardPhone.Text.Trim();
            int year;
            if (!int.TryParse(txtMasterYardYear.Text.Trim(), out year)) year = yard.EstablishedYear;
            int shops;
            if (!int.TryParse(txtMasterYardShops.Text.Trim(), out shops)) shops = yard.TotalShopsNumeric;
            string imageUrl = txtMasterYardImageUrl.Text.Trim();
            if (string.IsNullOrEmpty(imageUrl)) imageUrl = yard.ImageUrl;

            if (string.IsNullOrEmpty(name))
            {
                pnlMasterYardNotice.Visible = true;
                litMasterYardNotice.Text = "Please enter a valid Yard Name.";
                return;
            }

            var updatedYard = new YardModel(
                yard.YardId,
                name,
                string.IsNullOrEmpty(shortName) ? yard.ShortName : shortName,
                city,
                address,
                phone,
                shops + "+ Shops",
                shops,
                year,
                imageUrl
            );

            SampleData.UpdateYard(updatedYard);

            pnlMasterYardEditForm.Visible = false;
            pnlMasterYardNotice.Visible = true;
            litMasterYardNotice.Text = string.Format("&#10003; <strong>{0}</strong> details updated successfully! Live in database and visible immediately on user website (Yard Details & Directory)!", Server.HtmlEncode(name));

            BindDropdowns();
            if (ddlMasterYardSelector.Items.FindByValue(yardId) != null)
                ddlMasterYardSelector.SelectedValue = yardId;

            LoadMasterYardDetails();
            BindYardCropRates();
            BindAdminShops();
        }

        private void BindYardCropRates()
        {
            string selectedYard = ddlMasterYardSelector.SelectedValue;
            if (string.IsNullOrEmpty(selectedYard) && ddlMasterYardSelector.Items.Count > 0)
            {
                selectedYard = ddlMasterYardSelector.Items[0].Value;
            }

            if (ddlYardFilterRates.Items.FindByValue(selectedYard) != null)
                ddlYardFilterRates.SelectedValue = selectedYard;

            string yardName = ddlMasterYardSelector.SelectedItem != null ? ddlMasterYardSelector.SelectedItem.Text : "Rajkot Marketing Yard";
            litRatesActiveYard.Text = yardName;
            litAddCropYardName.Text = yardName;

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
                litUpdateFeedback.Text = string.Format("&#8505; Loaded rates for <strong>{0}</strong> at <strong>{1}</strong> into edit form. Modify prices and click save button.",
                    ddlSelectCrop.SelectedItem != null ? ddlSelectCrop.SelectedItem.Text : cropId,
                    ddlMasterYardSelector.SelectedItem != null ? ddlMasterYardSelector.SelectedItem.Text : yardId);

                pnlYardRatesFeedback.Visible = true;
                litYardRatesFeedback.Text = string.Format("&#8505; Selected <strong>{0}</strong> at <strong>{1}</strong> for editing.",
                    ddlSelectCrop.SelectedItem != null ? ddlSelectCrop.SelectedItem.Text : cropId,
                    ddlMasterYardSelector.SelectedItem != null ? ddlMasterYardSelector.SelectedItem.Text : yardId);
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
            litYardRatesFeedback.Text = string.Format("&#10003; Successfully added/updated crop <strong>{0}</strong> for <strong>{1}</strong>! (Arrival: {2} Bags, Min: &#8377;{3}, Avg: &#8377;{4}, Max: &#8377;{5})",
                cropName, ddlYardFilterRates.SelectedItem.Text, arrival, min, avg, max);
        }

        protected void ddlCropOrYard_Changed(object sender, EventArgs e)
        {
            LoadSelectedRate();
        }

        private void LoadSelectedRate()
        {
            if (txtDateDisplay != null)
            {
                txtDateDisplay.Text = DateTime.Today.ToString("dd MMM yyyy") + " (Today)";
            }
            if (litAdminTodayDate != null)
            {
                litAdminTodayDate.Text = DateTime.Today.ToString("dd MMM yyyy");
            }

            if (ddlSelectCrop.Items.Count == 0) return;

            string masterYard = ddlMasterYardSelector.SelectedValue;
            if (!string.IsNullOrEmpty(masterYard) && ddlSelectYard.Items.FindByValue(masterYard) != null)
            {
                ddlSelectYard.SelectedValue = masterYard;
            }

            string cropId = ddlSelectCrop.SelectedValue;
            string yardId = ddlSelectYard.SelectedValue;

            string yardName = ddlMasterYardSelector.SelectedItem != null ? ddlMasterYardSelector.SelectedItem.Text : (ddlSelectYard.SelectedItem != null ? ddlSelectYard.SelectedItem.Text : "Rajkot Marketing Yard");
            litCropSubhead.Text = ddlSelectCrop.SelectedItem.Text + " — " + yardName;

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
            string selectedYard = ddlMasterYardSelector.SelectedValue;
            var allShops = SampleData.GetAllShops();

            if (!string.IsNullOrEmpty(selectedYard))
            {
                string yardText = ddlMasterYardSelector.SelectedItem != null ? ddlMasterYardSelector.SelectedItem.Text : "";
                allShops = allShops.Where(s =>
                    s.AssociatedYard.IndexOf(selectedYard, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (!string.IsNullOrEmpty(yardText) && s.AssociatedYard.IndexOf(yardText, StringComparison.OrdinalIgnoreCase) >= 0)
                ).ToList();
            }

            // Clean numerical sort by ShopNumber
            allShops = allShops.OrderBy(s =>
            {
                int n;
                return int.TryParse(s.ShopNumber, out n) ? n : 9999;
            }).ThenBy(s => s.ShopName).ToList();

            litShopsCount.Text = allShops.Count.ToString();
            rptAdminShops.DataSource = allShops;
            rptAdminShops.DataBind();

            // Auto-sync Add Shop Yard dropdown
            if (ddlMasterYardSelector.SelectedItem != null)
            {
                var match = ddlNewShopYard.Items.FindByText(ddlMasterYardSelector.SelectedItem.Text);
                if (match != null) ddlNewShopYard.SelectedValue = match.Value;
            }
        }

        protected void ddlFilterShopsYard_SelectedIndexChanged(object sender, EventArgs e)
        {
            pnlShopAdminFeedback.Visible = false;
            pnlEditShopForm.Visible = false;
            BindAdminShops();
        }

        protected void btnToggleAddShopForm_Click(object sender, EventArgs e)
        {
            pnlAddShopForm.Visible = !pnlAddShopForm.Visible;
            if (pnlAddShopForm.Visible)
            {
                pnlEditShopForm.Visible = false;
                if (ddlMasterYardSelector.SelectedItem != null)
                {
                    var match = ddlNewShopYard.Items.FindByText(ddlMasterYardSelector.SelectedItem.Text);
                    if (match != null) ddlNewShopYard.SelectedValue = match.Value;
                }
            }
        }

        protected void btnAddShop_Click(object sender, EventArgs e)
        {
            string shopNum = txtNewShopNum.Text.Trim();
            string shopName = txtNewShopName.Text.Trim();
            string owner = txtNewShopOwner.Text.Trim();
            string phone = txtNewShopPhone.Text.Trim();
            string yard = ddlMasterYardSelector.SelectedItem != null ? ddlMasterYardSelector.SelectedItem.Text : "Rajkot Marketing Yard";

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
            pnlAddShopForm.Visible = false;

            pnlShopAdminFeedback.Visible = true;
            litShopAdminFeedback.Text = string.Format("&#10003; Merchant Shop <strong>{0}</strong> added to <strong>{1}</strong> successfully!", shopName, yard);

            BindAdminShops();
        }

        protected void btnCancelEditShop_Click(object sender, EventArgs e)
        {
            pnlEditShopForm.Visible = false;
        }

        protected void btnUpdateShop_Click(object sender, EventArgs e)
        {
            int shopId;
            if (!int.TryParse(hfEditShopId.Value, out shopId))
            {
                pnlShopAdminFeedback.Visible = true;
                litShopAdminFeedback.Text = "Invalid shop identifier for update.";
                return;
            }

            string shopNum = txtEditShopNum.Text.Trim();
            string shopName = txtEditShopName.Text.Trim();
            string owner = txtEditShopOwner.Text.Trim();
            string phone = txtEditShopPhone.Text.Trim();
            string yard = ddlEditShopYard.SelectedItem != null ? ddlEditShopYard.SelectedItem.Text : "Rajkot Marketing Yard";
            string status = ddlEditShopStatus.SelectedValue;

            if (string.IsNullOrEmpty(shopName) || string.IsNullOrEmpty(phone))
            {
                pnlShopAdminFeedback.Visible = true;
                litShopAdminFeedback.Text = "Please enter both Shop Name and Mobile Phone for the update.";
                return;
            }

            var updatedShop = new ShopModel(shopId, shopName, phone, yard, owner, shopNum)
            {
                Status = status,
                IsTrusted = status == "Active"
            };

            SampleData.UpdateShop(updatedShop);

            pnlEditShopForm.Visible = false;
            pnlShopAdminFeedback.Visible = true;
            litShopAdminFeedback.Text = string.Format("&#10003; Shop #{0} <strong>{1}</strong> in <strong>{2}</strong> updated successfully!", shopNum, shopName, yard);

            BindAdminShops();
        }

        protected void rptAdminShops_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int shopId = Convert.ToInt32(e.CommandArgument);
            if (e.CommandName == "EditShop")
            {
                var shop = SampleData.GetShopById(shopId);
                if (shop != null)
                {
                    hfEditShopId.Value = shop.ShopId.ToString();
                    txtEditShopNum.Text = shop.ShopNumber;
                    txtEditShopName.Text = shop.ShopName;
                    txtEditShopOwner.Text = shop.OwnerName;
                    txtEditShopPhone.Text = shop.ContactNumber;

                    var yardItem = ddlEditShopYard.Items.FindByText(shop.AssociatedYard);
                    if (yardItem != null) ddlEditShopYard.SelectedValue = yardItem.Value;

                    var statusItem = ddlEditShopStatus.Items.FindByValue(shop.Status);
                    if (statusItem != null) ddlEditShopStatus.SelectedValue = statusItem.Value;

                    pnlEditShopForm.Visible = true;
                    pnlAddShopForm.Visible = false;
                    pnlShopAdminFeedback.Visible = false;
                }
            }
            else if (e.CommandName == "DeleteShop")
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
