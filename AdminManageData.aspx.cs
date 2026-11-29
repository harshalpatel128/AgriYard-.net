using System;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using AgriYard.Data;
using AgriYard.Models;

namespace AgriYard
{
    /// <summary>
    /// Code-behind for Admin Manage Data (Page 18 of Figma PDF).
    /// Supports tab switching and in-memory Add, Edit, Delete operations for Yards, Crops, and Shops.
    /// </summary>
    public partial class AdminManageData : Page
    {
        // Controls declared in ManageData.aspx
        protected Literal litManageTotalUsers;
        protected Literal litActiveYardsCount;
        protected Panel pnlManageNotice;
        protected Literal litManageNotice;
        protected LinkButton tabYards;
        protected LinkButton tabCrops;
        protected LinkButton tabShops;
        protected Panel pnlYardsTab;
        protected Panel pnlCropsTab;
        protected Panel pnlShopsTab;

        // Yards controls
        protected Button btnToggleAddYard;
        protected Panel pnlAddYardForm;
        protected TextBox txtYardName;
        protected TextBox txtLocation;
        protected TextBox txtTotalShopsInput;
        protected TextBox txtEstYear;
        protected FileUpload fuYardImage;
        protected Literal litCurrentImgPath;
        protected TextBox txtYardImageUrl;
        protected HiddenField hfEditYardId;
        protected Button btnSaveNewYard;
        protected Button btnCancelNewYard;
        protected Repeater rptYardsList;

        // Crops controls
        protected Button btnToggleAddCrop;
        protected Panel pnlAddCropForm;
        protected TextBox txtNewCropName;
        protected TextBox txtNewCropGuj;
        protected DropDownList ddlNewCropCategory;
        protected Button btnSaveNewCrop;
        protected Button btnCancelNewCrop;
        protected Repeater rptCropsList;

        // Shops controls
        protected DropDownList ddlManageShopsYardFilter;
        protected Button btnToggleAddShop;
        protected Panel pnlAddShopForm;
        protected DropDownList ddlNewShopYard;
        protected TextBox txtNewShopNum;
        protected TextBox txtNewShopName;
        protected TextBox txtNewShopOwner;
        protected TextBox txtNewShopPhone;
        protected Button btnSaveNewShop;
        protected Button btnCancelNewShop;
        protected Repeater rptAdminShopsList;

        // Edit shop controls
        protected Panel pnlEditManageShopForm;
        protected LinkButton btnCloseEditManageShop;
        protected HiddenField hfManageEditShopId;
        protected DropDownList ddlManageEditShopYard;
        protected TextBox txtManageEditShopNum;
        protected TextBox txtManageEditShopName;
        protected TextBox txtManageEditShopOwner;
        protected TextBox txtManageEditShopPhone;
        protected DropDownList ddlManageEditShopStatus;
        protected Button btnCancelEditManageShop;
        protected Button btnUpdateManageShop;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindYards();
            }
        }

        private void BindYards()
        {
            litManageTotalUsers.Text = DbHelper.GetTotalUsersCount().ToString("N0");
            var yards = SampleData.GetAllYards();
            litActiveYardsCount.Text = yards.Count.ToString();
            rptYardsList.DataSource = yards;
            rptYardsList.DataBind();
        }

        private void BindCrops()
        {
            rptCropsList.DataSource = SampleData.GetAllCrops();
            rptCropsList.DataBind();
        }

        private void BindShops()
        {
            var yards = SampleData.GetAllYards();

            // Populate yard dropdowns if empty
            if (ddlManageShopsYardFilter.Items.Count == 0)
            {
                foreach (var y in yards)
                {
                    ddlManageShopsYardFilter.Items.Add(new ListItem(y.YardName, y.YardId));
                }
                ddlManageShopsYardFilter.Items.Add(new ListItem("All Marketing Yards", "all"));
                if (ddlManageShopsYardFilter.Items.Count > 0)
                {
                    ddlManageShopsYardFilter.SelectedIndex = 0;
                }
            }

            if (ddlNewShopYard.Items.Count == 0)
            {
                foreach (var y in yards)
                {
                    ddlNewShopYard.Items.Add(new ListItem(y.YardName, y.YardName));
                    ddlManageEditShopYard.Items.Add(new ListItem(y.YardName, y.YardName));
                }
            }

            string selectedYard = ddlManageShopsYardFilter.SelectedValue;
            var allShops = SampleData.GetAllShops();

            if (!string.IsNullOrEmpty(selectedYard) && !selectedYard.Equals("all", StringComparison.OrdinalIgnoreCase))
            {
                string yardText = ddlManageShopsYardFilter.SelectedItem != null ? ddlManageShopsYardFilter.SelectedItem.Text : "";
                allShops = allShops.Where(s =>
                    s.AssociatedYard.IndexOf(selectedYard, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (!string.IsNullOrEmpty(yardText) && s.AssociatedYard.IndexOf(yardText, StringComparison.OrdinalIgnoreCase) >= 0)
                ).ToList();
            }

            allShops = allShops.OrderBy(s =>
            {
                int n;
                return int.TryParse(s.ShopNumber, out n) ? n : 9999;
            }).ThenBy(s => s.ShopName).ToList();

            rptAdminShopsList.DataSource = allShops;
            rptAdminShopsList.DataBind();
        }

        // Tab Switching Handlers
        protected void tabYards_Click(object sender, EventArgs e)
        {
            pnlYardsTab.Visible = true;
            pnlCropsTab.Visible = false;
            pnlShopsTab.Visible = false;
            tabYards.CssClass = "admin-tab-link active";
            tabCrops.CssClass = "admin-tab-link";
            tabShops.CssClass = "admin-tab-link";
            BindYards();
        }

        protected void tabCrops_Click(object sender, EventArgs e)
        {
            pnlYardsTab.Visible = false;
            pnlCropsTab.Visible = true;
            pnlShopsTab.Visible = false;
            tabYards.CssClass = "admin-tab-link";
            tabCrops.CssClass = "admin-tab-link active";
            tabShops.CssClass = "admin-tab-link";
            BindCrops();
        }

        protected void tabShops_Click(object sender, EventArgs e)
        {
            pnlYardsTab.Visible = false;
            pnlCropsTab.Visible = false;
            pnlShopsTab.Visible = true;
            tabYards.CssClass = "admin-tab-link";
            tabCrops.CssClass = "admin-tab-link";
            tabShops.CssClass = "admin-tab-link active";
            BindShops();
        }

        // --- YARDS ACTIONS ---
        protected void btnToggleAddYard_Click(object sender, EventArgs e)
        {
            hfEditYardId.Value = string.Empty;
            btnSaveNewYard.Text = "Save Yard";
            txtYardName.Text = string.Empty;
            txtLocation.Text = string.Empty;
            txtTotalShopsInput.Text = string.Empty;
            txtEstYear.Text = string.Empty;
            txtYardImageUrl.Text = "/Images/yard_rajkot.jpg";
            litCurrentImgPath.Text = "<span style='font-size:11.5px; color:#555;'>Default: /Images/yard_rajkot.jpg</span>";
            pnlAddYardForm.Visible = !pnlAddYardForm.Visible;
        }

        protected void btnCancelNewYard_Click(object sender, EventArgs e)
        {
            hfEditYardId.Value = string.Empty;
            btnSaveNewYard.Text = "Save Yard";
            pnlAddYardForm.Visible = false;
        }

        protected void btnPresetImage_Click(object sender, EventArgs e)
        {
            var btn = sender as Button;
            if (btn != null && !string.IsNullOrEmpty(btn.CommandArgument))
            {
                txtYardImageUrl.Text = btn.CommandArgument;
                litCurrentImgPath.Text = string.Format("<span style='font-size:11.5px; color:#2e7d32; font-weight:700;'>Selected Preset: {0}</span>", btn.CommandArgument);
                ClientScript.RegisterStartupScript(this.GetType(), "setPreview", "var img = document.getElementById('imgYardPreview'); if(img) img.src = '" + ResolveUrl(btn.CommandArgument) + "';", true);
            }
        }

        protected void btnSaveNewYard_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                string name = txtYardName.Text.Trim();
                string loc = txtLocation.Text.Trim();
                int shops = int.Parse(txtTotalShopsInput.Text.Trim());
                int year = int.Parse(txtEstYear.Text.Trim());
                string imgUrl = txtYardImageUrl.Text.Trim();

                // 1. Check if user selected and uploaded a file from PC / mobile
                if (fuYardImage.HasFile)
                {
                    try
                    {
                        string ext = System.IO.Path.GetExtension(fuYardImage.FileName).ToLowerInvariant();
                        if (ext == ".jpg" || ext == ".jpeg" || ext == ".png" || ext == ".webp")
                        {
                            string targetDir = Server.MapPath("~/Images/");
                            if (!System.IO.Directory.Exists(targetDir))
                            {
                                System.IO.Directory.CreateDirectory(targetDir);
                            }

                            string yardPrefix = !string.IsNullOrEmpty(hfEditYardId.Value) 
                                ? hfEditYardId.Value 
                                : name.ToLowerInvariant().Replace(" ", "_");

                            string safeFileName = string.Format("yard_{0}_{1}{2}", yardPrefix, DateTime.Now.ToString("yyyyMMdd_HHmmss"), ext);
                            string savePath = System.IO.Path.Combine(targetDir, safeFileName);
                            fuYardImage.SaveAs(savePath);

                            imgUrl = "/Images/" + safeFileName;
                        }
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine("fuYardImage save exception: " + ex.Message);
                    }
                }

                if (string.IsNullOrEmpty(imgUrl)) imgUrl = "/Images/yard_rajkot.jpg";

                if (!string.IsNullOrEmpty(hfEditYardId.Value))
                {
                    // Edit Existing Yard
                    string id = hfEditYardId.Value;
                    YardModel yard = new YardModel(
                        id, name, name.Split(' ')[0], loc, loc, "0281 2456789",
                        shops + "+ Shops", shops, year, imgUrl
                    );

                    SampleData.UpdateYard(yard);
                    pnlManageNotice.Visible = true;
                    litManageNotice.Text = string.Format("&#10003; Marketing Yard '{0}' and its image were successfully updated in database and site!", Server.HtmlEncode(name));
                    hfEditYardId.Value = string.Empty;
                    btnSaveNewYard.Text = "Save Yard";
                }
                else
                {
                    // Add New Yard
                    string id = name.ToLowerInvariant().Replace(" ", "_");
                    YardModel newYard = new YardModel(
                        id, name, name.Split(' ')[0], loc, loc, "0281 000000",
                        shops + "+ Shops", shops, year, imgUrl
                    );

                    SampleData.AddYard(newYard);
                    pnlManageNotice.Visible = true;
                    litManageNotice.Text = string.Format("&#10003; Marketing Yard '{0}' with image '{1}' was successfully added!", Server.HtmlEncode(name), Server.HtmlEncode(imgUrl));
                }

                pnlAddYardForm.Visible = false;

                // Clear fields
                txtYardName.Text = string.Empty;
                txtLocation.Text = string.Empty;
                txtTotalShopsInput.Text = string.Empty;
                txtEstYear.Text = string.Empty;
                txtYardImageUrl.Text = string.Empty;
                litCurrentImgPath.Text = string.Empty;

                BindYards();
            }
        }

        protected void rptYardsList_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            string yardId = e.CommandArgument.ToString();

            if (e.CommandName == "DeleteYard")
            {
                SampleData.DeleteYard(yardId);
                pnlManageNotice.Visible = true;
                litManageNotice.Text = string.Format("&#10003; Marketing yard '{0}' deleted.", yardId);
                BindYards();
            }
            else if (e.CommandName == "EditYard")
            {
                var yard = SampleData.GetAllYards().FirstOrDefault(y => y.YardId.Equals(yardId, StringComparison.OrdinalIgnoreCase));
                if (yard != null)
                {
                    hfEditYardId.Value = yard.YardId;
                    txtYardName.Text = yard.YardName;
                    txtLocation.Text = yard.Location;
                    txtTotalShopsInput.Text = yard.TotalShopsNumeric.ToString();
                    txtEstYear.Text = yard.EstablishedYear.ToString();
                    txtYardImageUrl.Text = !string.IsNullOrEmpty(yard.ImageUrl) ? yard.ImageUrl : "/Images/yard_rajkot.jpg";
                    litCurrentImgPath.Text = string.Format("<span style='font-size:11.5px; color:#2e7d32; font-weight:700;'>Current Image: {0}</span>", yard.ImageUrl);
                    btnSaveNewYard.Text = "Update Yard & Image";
                    pnlAddYardForm.Visible = true;
                    pnlManageNotice.Visible = true;
                    litManageNotice.Text = string.Format("&#8505; Editing Yard '{0}'. Choose a new image file from your PC/mobile or select a preset below, then click Update Yard.", Server.HtmlEncode(yard.YardName));
                    ClientScript.RegisterStartupScript(this.GetType(), "setPreview", "var img = document.getElementById('imgYardPreview'); if(img) img.src = '" + ResolveUrl(yard.ImageUrl) + "';", true);
                }
            }
        }

        // --- CROPS ACTIONS ---
        protected void btnToggleAddCrop_Click(object sender, EventArgs e)
        {
            pnlAddCropForm.Visible = !pnlAddCropForm.Visible;
        }

        protected void btnCancelNewCrop_Click(object sender, EventArgs e)
        {
            pnlAddCropForm.Visible = false;
        }

        protected void btnSaveNewCrop_Click(object sender, EventArgs e)
        {
            string name = txtNewCropName.Text.Trim();
            if (!string.IsNullOrEmpty(name))
            {
                string guj = txtNewCropGuj.Text.Trim();
                string cat = ddlNewCropCategory.SelectedValue;
                string id = name.ToLowerInvariant().Replace(" ", "_");

                CropModel newCrop = new CropModel(id, name, guj, cat, id);
                SampleData.AddCrop(newCrop);

                pnlAddCropForm.Visible = false;
                txtNewCropName.Text = string.Empty;
                txtNewCropGuj.Text = string.Empty;
                pnlManageNotice.Visible = true;
                litManageNotice.Text = string.Format("&#10003; Demo: Agricultural crop '{0}' was added in-memory and is now available across the site!", Server.HtmlEncode(name));

                BindCrops();
            }
        }

        protected void rptCropsList_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "ToggleCrop")
            {
                string cropId = e.CommandArgument.ToString();
                SampleData.ToggleCropStatus(cropId);
                pnlManageNotice.Visible = true;
                litManageNotice.Text = string.Format("&#10003; Demo: Status of crop '{0}' has been toggled.", cropId);
                BindCrops();
            }
        }

        // --- SHOPS ACTIONS ---
        protected void ddlManageShopsYardFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            pnlEditManageShopForm.Visible = false;
            pnlManageNotice.Visible = false;
            BindShops();
        }

        protected void btnToggleAddShop_Click(object sender, EventArgs e)
        {
            pnlAddShopForm.Visible = !pnlAddShopForm.Visible;
            if (pnlAddShopForm.Visible)
            {
                pnlEditManageShopForm.Visible = false;
                if (ddlManageShopsYardFilter.SelectedItem != null && !ddlManageShopsYardFilter.SelectedValue.Equals("all", StringComparison.OrdinalIgnoreCase))
                {
                    var match = ddlNewShopYard.Items.FindByText(ddlManageShopsYardFilter.SelectedItem.Text);
                    if (match != null) ddlNewShopYard.SelectedValue = match.Value;
                }
            }
        }

        protected void btnCancelNewShop_Click(object sender, EventArgs e)
        {
            pnlAddShopForm.Visible = false;
        }

        protected void btnSaveNewShop_Click(object sender, EventArgs e)
        {
            string shopName = txtNewShopName.Text.Trim();
            string phone = txtNewShopPhone.Text.Trim();
            string shopNum = txtNewShopNum.Text.Trim();
            string owner = txtNewShopOwner.Text.Trim();
            string yard = ddlNewShopYard.SelectedItem != null ? ddlNewShopYard.SelectedItem.Text : "Rajkot Marketing Yard";

            if (string.IsNullOrEmpty(shopName) || string.IsNullOrEmpty(phone))
            {
                pnlManageNotice.Visible = true;
                litManageNotice.Text = "Please enter both Shop Name and Contact Number.";
                return;
            }

            ShopModel newShop = new ShopModel(0, shopName, phone, yard, owner, shopNum);
            SampleData.AddShop(newShop);

            pnlAddShopForm.Visible = false;
            txtNewShopNum.Text = string.Empty;
            txtNewShopName.Text = string.Empty;
            txtNewShopOwner.Text = string.Empty;
            txtNewShopPhone.Text = string.Empty;
            pnlManageNotice.Visible = true;
            litManageNotice.Text = string.Format("&#10003; Commission shop '{0}' added to {1} successfully!", Server.HtmlEncode(shopName), yard);

            BindShops();
        }

        protected void btnCancelEditManageShop_Click(object sender, EventArgs e)
        {
            pnlEditManageShopForm.Visible = false;
        }

        protected void btnUpdateManageShop_Click(object sender, EventArgs e)
        {
            int shopId;
            if (!int.TryParse(hfManageEditShopId.Value, out shopId))
            {
                pnlManageNotice.Visible = true;
                litManageNotice.Text = "Invalid shop identifier for edit.";
                return;
            }

            string shopNum = txtManageEditShopNum.Text.Trim();
            string shopName = txtManageEditShopName.Text.Trim();
            string owner = txtManageEditShopOwner.Text.Trim();
            string phone = txtManageEditShopPhone.Text.Trim();
            string yard = ddlManageEditShopYard.SelectedItem != null ? ddlManageEditShopYard.SelectedItem.Text : "Rajkot Marketing Yard";
            string status = ddlManageEditShopStatus.SelectedValue;

            if (string.IsNullOrEmpty(shopName) || string.IsNullOrEmpty(phone))
            {
                pnlManageNotice.Visible = true;
                litManageNotice.Text = "Please enter both Shop Name and Contact Number.";
                return;
            }

            var updatedShop = new ShopModel(shopId, shopName, phone, yard, owner, shopNum)
            {
                Status = status,
                IsTrusted = status == "Active"
            };

            SampleData.UpdateShop(updatedShop);

            pnlEditManageShopForm.Visible = false;
            pnlManageNotice.Visible = true;
            litManageNotice.Text = string.Format("&#10003; Shop #{0} '{1}' in {2} updated successfully!", shopNum, Server.HtmlEncode(shopName), yard);

            BindShops();
        }

        protected void rptAdminShopsList_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int shopId = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "EditShop")
            {
                var shop = SampleData.GetShopById(shopId);
                if (shop != null)
                {
                    hfManageEditShopId.Value = shop.ShopId.ToString();
                    txtManageEditShopNum.Text = shop.ShopNumber;
                    txtManageEditShopName.Text = shop.ShopName;
                    txtManageEditShopOwner.Text = shop.OwnerName;
                    txtManageEditShopPhone.Text = shop.ContactNumber;

                    var yardItem = ddlManageEditShopYard.Items.FindByText(shop.AssociatedYard);
                    if (yardItem != null) ddlManageEditShopYard.SelectedValue = yardItem.Value;

                    var statusItem = ddlManageEditShopStatus.Items.FindByValue(shop.Status);
                    if (statusItem != null) ddlManageEditShopStatus.SelectedValue = statusItem.Value;

                    pnlEditManageShopForm.Visible = true;
                    pnlAddShopForm.Visible = false;
                    pnlManageNotice.Visible = false;
                }
            }
            else if (e.CommandName == "DeleteShop")
            {
                SampleData.DeleteShop(shopId);
                pnlManageNotice.Visible = true;
                litManageNotice.Text = string.Format("&#10003; Shop #{0} deleted from directory.", shopId);
                BindShops();
            }
            else if (e.CommandName == "ToggleShop")
            {
                SampleData.ToggleShopStatus(shopId);
                pnlManageNotice.Visible = true;
                litManageNotice.Text = string.Format("&#10003; Shop #{0} status toggled.", shopId);
                BindShops();
            }
        }
    }
}

