<%@ Page Title="Manage Data" Language="C#" MasterPageFile="~/Admin.Master" AutoEventWireup="true" CodeBehind="AdminManageData.aspx.cs" Inherits="AgriYard.AdminManageData" MaintainScrollPositionOnPostback="true" %>

<asp:Content ID="AdminHead1" ContentPlaceHolderID="AdminHeadContent" runat="server">
</asp:Content>

<asp:Content ID="AdminMain1" ContentPlaceHolderID="AdminMainContent" runat="server">
    <h1 class="admin-page-title">Manage Data</h1>

    <%-- Metric Cards --%>
    <div class="admin-metrics-row">
        <div class="admin-stat-card">
            <div class="admin-stat-label">Total Users</div>
            <div class="admin-stat-number"><asp:Literal ID="litManageTotalUsers" runat="server">20</asp:Literal></div>
        </div>
        <div class="admin-stat-card">
            <div class="admin-stat-label">Active Yards</div>
            <div class="admin-stat-number"><asp:Literal ID="litActiveYardsCount" runat="server">4</asp:Literal></div>
        </div>
    </div>

    <%-- Main Data Management Card Container --%>
    <div class="admin-form-card">
        <%-- Notification Banner --%>
        <asp:Panel ID="pnlManageNotice" runat="server" Visible="false" CssClass="demo-success-banner">
            <asp:Literal ID="litManageNotice" runat="server" />
        </asp:Panel>

        <%-- Sub-Navigation Tabs: Yards, Crops, Shops (Matching Page 18) --%>
        <div class="admin-tabs-nav">
            <asp:LinkButton ID="tabYards" runat="server" CssClass="admin-tab-link active" OnClick="tabYards_Click">
                Yards
            </asp:LinkButton>
            <asp:LinkButton ID="tabCrops" runat="server" CssClass="admin-tab-link" OnClick="tabCrops_Click">
                Crops
            </asp:LinkButton>
            <asp:LinkButton ID="tabShops" runat="server" CssClass="admin-tab-link" OnClick="tabShops_Click">
                Shops
            </asp:LinkButton>
        </div>

        <%-- 1. TAB CONTENT: YARDS --%>
        <asp:Panel ID="pnlYardsTab" runat="server">
            <%-- Top Action Bar: + Add New Yard --%>
            <div class="admin-top-action-bar">
                <asp:Button 
                    ID="btnToggleAddYard" 
                    runat="server" 
                    Text="+ Add New Yard" 
                    CssClass="btn btn-primary" 
                    OnClick="btnToggleAddYard_Click" />
            </div>

            <%-- Expandable Add Yard Form with Validators --%>
            <asp:Panel ID="pnlAddYardForm" runat="server" Visible="false" Style="background-color: #f7faf7; border: 1px solid #dbe6db; border-radius: 12px; padding: 20px; margin-bottom: 24px;">
                <h4 style="font-size: 16px; font-weight: 700; color: var(--primary-green-dark); margin-bottom: 14px;">Add New APMC Yard</h4>

                <asp:ValidationSummary 
                    ID="valSummaryNewYard" 
                    runat="server" 
                    ValidationGroup="NewYardGroup" 
                    CssClass="validation-summary" 
                    HeaderText="Please fix the following:" />

                <div class="admin-fields-row">
                    <div class="form-group">
                        <asp:Label ID="lblYardName" runat="server" AssociatedControlID="txtYardName" CssClass="form-label">Yard Name</asp:Label>
                        <asp:TextBox ID="txtYardName" runat="server" CssClass="form-control" placeholder="e.g. Morbi Marketing Yard" />
                        <asp:RequiredFieldValidator 
                            ID="rfvYardName" 
                            runat="server" 
                            ControlToValidate="txtYardName" 
                            ErrorMessage="Yard name is required." 
                            CssClass="validation-error" 
                            Display="Dynamic" 
                            ValidationGroup="NewYardGroup" />
                    </div>

                    <div class="form-group">
                        <asp:Label ID="lblLocation" runat="server" AssociatedControlID="txtLocation" CssClass="form-label">Location (City, State)</asp:Label>
                        <asp:TextBox ID="txtLocation" runat="server" CssClass="form-control" placeholder="e.g. Morbi, Gujarat" />
                        <asp:RequiredFieldValidator 
                            ID="rfvLocation" 
                            runat="server" 
                            ControlToValidate="txtLocation" 
                            ErrorMessage="Location is required." 
                            CssClass="validation-error" 
                            Display="Dynamic" 
                            ValidationGroup="NewYardGroup" />
                    </div>
                </div>

                <div class="admin-fields-row">
                    <div class="form-group">
                        <asp:Label ID="lblTotalShopsInput" runat="server" AssociatedControlID="txtTotalShopsInput" CssClass="form-label">Total Shops Count</asp:Label>
                        <asp:TextBox ID="txtTotalShopsInput" runat="server" CssClass="form-control" placeholder="e.g. 120" />
                        <asp:RequiredFieldValidator 
                            ID="rfvTotalShopsInput" 
                            runat="server" 
                            ControlToValidate="txtTotalShopsInput" 
                            ErrorMessage="Total shops count is required." 
                            CssClass="validation-error" 
                            Display="Dynamic" 
                            ValidationGroup="NewYardGroup" />
                        <asp:RangeValidator 
                            ID="rvTotalShopsInput" 
                            runat="server" 
                            ControlToValidate="txtTotalShopsInput" 
                            Type="Integer" 
                            MinimumValue="1" 
                            MaximumValue="10000" 
                            ErrorMessage="Total shops count must be between 1 and 10,000." 
                            CssClass="validation-error" 
                            Display="Dynamic" 
                            ValidationGroup="NewYardGroup" />
                    </div>

                    <div class="form-group">
                        <asp:Label ID="lblEstYear" runat="server" AssociatedControlID="txtEstYear" CssClass="form-label">Established Year</asp:Label>
                        <asp:TextBox ID="txtEstYear" runat="server" CssClass="form-control" placeholder="e.g. 1990" />
                        <asp:RequiredFieldValidator 
                            ID="rfvEstYear" 
                            runat="server" 
                            ControlToValidate="txtEstYear" 
                            ErrorMessage="Established year is required." 
                            CssClass="validation-error" 
                            Display="Dynamic" 
                            ValidationGroup="NewYardGroup" />
                        <asp:RangeValidator 
                            ID="rvEstYear" 
                            runat="server" 
                            ControlToValidate="txtEstYear" 
                            Type="Integer" 
                            MinimumValue="1900" 
                            MaximumValue="2026" 
                            ErrorMessage="Established year must be between 1900 and 2026." 
                            CssClass="validation-error" 
                            Display="Dynamic" 
                            ValidationGroup="NewYardGroup" />
                    </div>
                </div>

                <%-- Yard Image Upload from PC/Mobile, URL and Presets Selection --%>
                <div class="form-group" style="margin-bottom: 16px; background-color: #ffffff; padding: 16px; border: 1px solid #dbe6db; border-radius: 10px;">
                    <label class="form-label" style="font-size: 14px; color: var(--primary-green-dark);">
                        &#128247; Choose Image from PC / Mobile (Upload File):
                    </label>
                    <div style="display: flex; gap: 14px; align-items: center; flex-wrap: wrap;">
                        <asp:FileUpload ID="fuYardImage" runat="server" CssClass="form-control" accept="image/*" Style="max-width: 380px; padding: 8px 12px; height: auto;" onchange="previewUploadImage(this);" />
                        <span style="font-size: 12.5px; color: #607560;">JPG, PNG, WEBP from your phone or computer</span>
                    </div>

                    <%-- Live Preview of Image --%>
                    <div id="divYardPreview" style="margin-top: 12px; display: flex; align-items: center; gap: 14px;">
                        <img id="imgYardPreview" src="/Images/yard_rajkot.jpg" alt="Preview" style="width: 120px; height: 80px; object-fit: cover; border-radius: 8px; border: 2px solid var(--primary-green); box-shadow: 0 2px 8px rgba(0,0,0,0.08);" />
                        <div>
                            <span style="font-size: 12px; font-weight: 700; color: var(--primary-green-dark); display: block;">Selected Image Preview</span>
                            <asp:Literal ID="litCurrentImgPath" runat="server"></asp:Literal>
                        </div>
                    </div>
                </div>

                <div class="form-group" style="margin-bottom: 20px;">
                    <asp:Label ID="lblYardImageUrl" runat="server" AssociatedControlID="txtYardImageUrl" CssClass="form-label">
                        Or Enter Image URL / Path:
                    </asp:Label>
                    <div style="display: flex; gap: 12px; align-items: center;">
                        <asp:TextBox ID="txtYardImageUrl" runat="server" CssClass="form-control" placeholder="e.g. /Images/yard_rajkot.jpg" Style="flex: 1;" onchange="document.getElementById('imgYardPreview').src=this.value;" />
                    </div>
                    <div style="margin-top: 8px;">
                        <span style="font-size: 12.5px; font-weight: 600; color: #586e58; margin-right: 8px;">Quick Select Preset Photo:</span>
                        <div class="preset-chip-list" style="display: inline-flex; gap: 6px; flex-wrap: wrap;">
                            <asp:Button ID="btnPresetRajkot" runat="server" Text="Rajkot Photo" CssClass="preset-chip" OnClick="btnPresetImage_Click" CommandArgument="/Images/yard_rajkot.jpg" CausesValidation="false" />
                            <asp:Button ID="btnPresetJunagadh" runat="server" Text="Junagadh Photo" CssClass="preset-chip" OnClick="btnPresetImage_Click" CommandArgument="/Images/yard_junagadh.jpg" CausesValidation="false" />
                            <asp:Button ID="btnPresetGondal" runat="server" Text="Gondal Photo" CssClass="preset-chip" OnClick="btnPresetImage_Click" CommandArgument="/Images/yard_gondal.jpg" CausesValidation="false" />
                            <asp:Button ID="btnPresetMendarda" runat="server" Text="Mendarda Photo" CssClass="preset-chip" OnClick="btnPresetImage_Click" CommandArgument="/Images/yard_mendarda.jpg" CausesValidation="false" />
                            <asp:Button ID="btnPresetAlt" runat="server" Text="Alternative Photo" CssClass="preset-chip" OnClick="btnPresetImage_Click" CommandArgument="/Images/yard_rajkot_alt.jpg" CausesValidation="false" />
                        </div>
                    </div>
                </div>

                <asp:HiddenField ID="hfEditYardId" runat="server" />
                <div style="display: flex; gap: 12px;">
                    <asp:Button 
                        ID="btnSaveNewYard" 
                        runat="server" 
                        Text="Save Yard" 
                        CssClass="btn btn-primary" 
                        ValidationGroup="NewYardGroup" 
                        OnClick="btnSaveNewYard_Click" />

                    <asp:Button 
                        ID="btnCancelNewYard" 
                        runat="server" 
                        Text="Cancel" 
                        CssClass="btn btn-outline" 
                        OnClick="btnCancelNewYard_Click" />
                </div>
            </asp:Panel>

            <%-- List of Marketing Yards (Matching Page 18: Rajkot, Junagadh, etc.) --%>
            <asp:Repeater ID="rptYardsList" runat="server" OnItemCommand="rptYardsList_ItemCommand">
                <ItemTemplate>
                    <div class="admin-item-row-card" style="display: flex; align-items: center; justify-content: space-between; padding: 14px 18px; margin-bottom: 12px;">
                        <div class="admin-item-left" style="display: flex; align-items: center; gap: 16px;">
                            <img src='<%# ResolveUrl(Eval("ImageUrl").ToString()) %>' alt='<%# Eval("YardName") %>' style="width: 76px; height: 52px; border-radius: 8px; object-fit: cover; border: 1.5px solid #d8e5d8;" onerror="this.src='/Images/yard_rajkot.jpg';" />
                            <div>
                                <h4 class="admin-item-name" style="font-size: 16px; font-weight: 700; color: var(--primary-green-dark); margin-bottom: 3px;"><%# Eval("YardName") %></h4>
                                <p class="admin-item-meta" style="font-size: 13px; color: #607560; margin: 0;">
                                    <strong><%# Eval("TotalShops") %></strong> &bull; <%# Eval("Location") %> &bull; Est. <%# Eval("EstablishedYear") %>
                                </p>
                            </div>
                        </div>
                        <div class="admin-item-actions" style="display: flex; gap: 8px; align-items: center;">
                            <asp:LinkButton 
                                ID="btnEditYard" 
                                runat="server" 
                                CommandName="EditYard" 
                                CommandArgument='<%# Eval("YardId") %>' 
                                CssClass="btn-table-action" 
                                ToolTip="Edit Yard Details & Change Image">
                                <svg width="13" height="13" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round"><path d="M11 4H4a2 2 0 0 0-2 2v14a2 2 0 0 0 2 2h14a2 2 0 0 0 2-2v-7"></path><path d="M18.5 2.5a2.121 2.121 0 0 1 3 3L12 15l-4 1 1-4 9.5-9.5z"></path></svg>
                                <span>Edit / Change Image</span>
                            </asp:LinkButton>

                            <asp:LinkButton 
                                ID="btnDeleteYard" 
                                runat="server" 
                                CommandName="DeleteYard" 
                                CommandArgument='<%# Eval("YardId") %>' 
                                CssClass="btn-table-danger" 
                                ToolTip="Delete Yard"
                                OnClientClick="return confirm('Are you sure you want to delete this marketing yard?');">
                                <svg width="13" height="13" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><polyline points="3 6 5 6 21 6"></polyline><path d="M19 6v14a2 2 0 0 1-2 2H7a2 2 0 0 1-2-2V6m3 0V4a2 2 0 0 1 2-2h4a2 2 0 0 1 2 2v2"></path></svg>
                                <span>Delete</span>
                            </asp:LinkButton>
                        </div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </asp:Panel>

        <%-- 2. TAB CONTENT: CROPS --%>
        <asp:Panel ID="pnlCropsTab" runat="server" Visible="false">
            <div class="admin-top-action-bar">
                <asp:Button 
                    ID="btnToggleAddCrop" 
                    runat="server" 
                    Text="+ Add New Crop" 
                    CssClass="btn btn-primary" 
                    OnClick="btnToggleAddCrop_Click" />
            </div>

            <%-- Expandable Add Crop Form --%>
            <asp:Panel ID="pnlAddCropForm" runat="server" Visible="false" Style="background-color: #f7faf7; border: 1px solid #dbe6db; border-radius: 12px; padding: 20px; margin-bottom: 24px;">
                <h4 style="font-size: 16px; font-weight: 700; color: var(--primary-green-dark); margin-bottom: 14px;">Add New Agricultural Crop</h4>
                <div class="admin-fields-row">
                    <div class="form-group">
                        <label class="form-label">Crop English Name</label>
                        <asp:TextBox ID="txtNewCropName" runat="server" CssClass="form-control" placeholder="e.g. Cumin" />
                    </div>
                    <div class="form-group">
                        <label class="form-label">Gujarati Name</label>
                        <asp:TextBox ID="txtNewCropGuj" runat="server" CssClass="form-control" placeholder="e.g. Jeeru" />
                    </div>
                    <div class="form-group">
                        <label class="form-label">Category</label>
                        <asp:DropDownList ID="ddlNewCropCategory" runat="server" CssClass="form-control">
                            <asp:ListItem Value="Spices">Spices</asp:ListItem>
                            <asp:ListItem Value="Grains">Grains</asp:ListItem>
                            <asp:ListItem Value="Pulses">Pulses</asp:ListItem>
                            <asp:ListItem Value="Oilseeds">Oilseeds</asp:ListItem>
                            <asp:ListItem Value="Cash Crop">Cash Crop</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                </div>
                <div style="display: flex; gap: 12px; margin-top: 12px;">
                    <asp:Button ID="btnSaveNewCrop" runat="server" Text="Save Crop" CssClass="btn btn-primary" OnClick="btnSaveNewCrop_Click" />
                    <asp:Button ID="btnCancelNewCrop" runat="server" Text="Cancel" CssClass="btn btn-outline" OnClick="btnCancelNewCrop_Click" />
                </div>
            </asp:Panel>

            <asp:Repeater ID="rptCropsList" runat="server" OnItemCommand="rptCropsList_ItemCommand">
                <ItemTemplate>
                    <div class="admin-item-row-card">
                        <div class="admin-item-left">
                            <div class="admin-item-icon">
                                <svg width="22" height="22" viewBox="0 0 24 24" fill="none" stroke="var(--primary-green)" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
                                    <path d="M2 22s5.5-1.5 8.5-5.5C13.5 12.5 15 7 15 7s-5.5 1.5-9.5 5.5C1.5 16.5 2 22 2 22z" fill="var(--primary-green-tint)"></path>
                                    <path d="M12 12l8-8"></path>
                                    <path d="M17 4l3 3"></path>
                                </svg>
                            </div>
                            <div>
                                <h4 class="admin-item-name"><%# Eval("FullDisplayName") %></h4>
                                <p class="admin-item-meta">Category: <%# Eval("Category") %> &bull; Unit: <%# Eval("StandardUnit") %></p>
                            </div>
                        </div>
                        <div class="admin-item-actions">
                            <asp:LinkButton 
                                ID="btnToggleCrop" 
                                runat="server" 
                                CommandName="ToggleCrop" 
                                CommandArgument='<%# Eval("CropId") %>' 
                                CssClass='<%# Eval("Status").ToString() == "Active" ? "user-status-badge active-user" : "user-status-badge blocked-user" %>'>
                                <%# Eval("Status") %>
                            </asp:LinkButton>
                        </div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </asp:Panel>

        <%-- 3. TAB CONTENT: SHOPS --%>
        <asp:Panel ID="pnlShopsTab" runat="server" Visible="false">
            <%-- Step 1: Select Yard First --%>
            <div style="background: linear-gradient(135deg, #f4fbf4 0%, var(--primary-green-tint) 100%); border: 1.5px solid var(--primary-border); border-radius: 12px; padding: 16px 20px; margin-bottom: 20px; display: flex; align-items: center; justify-content: space-between; flex-wrap: wrap; gap: 14px;">
                <div style="display: flex; align-items: center; gap: 12px;">
                    <div style="width: 40px; height: 40px; border-radius: 8px; background: var(--primary-green); display: flex; align-items: center; justify-content: center; color: white;">
                        <svg width="22" height="22" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><path d="M3 9l9-7 9 7v11a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2z"></path><polyline points="9 22 9 12 15 12 15 22"></polyline></svg>
                    </div>
                    <div>
                        <div style="font-size: 11.5px; font-weight: 700; text-transform: uppercase; color: var(--primary-green);">Step 1: Select APMC Yard</div>
                        <div style="font-size: 14px; font-weight: 600; color: var(--primary-green-dark);">Choose a marketing yard to view &amp; manage shops:</div>
                    </div>
                </div>
                <div style="display: flex; align-items: center; gap: 10px;">
                    <asp:DropDownList ID="ddlManageShopsYardFilter" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlManageShopsYardFilter_SelectedIndexChanged" Style="width: 250px; height: 42px; font-weight: 700; border: 2px solid var(--primary-green); border-radius: 8px; color: var(--primary-green-dark);">
                    </asp:DropDownList>
                    <asp:Button ID="btnToggleAddShop" runat="server" Text="+ Add Shop" CssClass="btn btn-primary" OnClick="btnToggleAddShop_Click" Style="height: 42px; padding: 0 18px;" />
                </div>
            </div>

            <%-- Edit Shop Panel --%>
            <asp:Panel ID="pnlEditManageShopForm" runat="server" Visible="false" Style="background: #fffdf5; border: 2px solid #fbc02d; border-radius: 12px; padding: 20px; margin-bottom: 22px;">
                <div style="display: flex; justify-content: space-between; align-items: center; margin-bottom: 14px;">
                    <h4 style="font-size: 15px; font-weight: 700; color: #5d4037; margin: 0;">✏️ Edit Shop Details</h4>
                    <asp:LinkButton ID="btnCloseEditManageShop" runat="server" OnClick="btnCancelEditManageShop_Click" Style="color: #8d6e63; font-size: 16px; text-decoration: none;">✕</asp:LinkButton>
                </div>
                <asp:HiddenField ID="hfManageEditShopId" runat="server" />
                <div class="admin-fields-row" style="grid-template-columns: repeat(auto-fit, minmax(170px, 1fr));">
                    <div class="form-group">
                        <label class="form-label" style="color: #5d4037;">APMC Yard</label>
                        <asp:DropDownList ID="ddlManageEditShopYard" runat="server" CssClass="form-control" />
                    </div>
                    <div class="form-group">
                        <label class="form-label" style="color: #5d4037;">Shop Number</label>
                        <asp:TextBox ID="txtManageEditShopNum" runat="server" CssClass="form-control" placeholder="e.g. 13" />
                    </div>
                    <div class="form-group">
                        <label class="form-label" style="color: #5d4037;">Shop / Firm Name</label>
                        <asp:TextBox ID="txtManageEditShopName" runat="server" CssClass="form-control" placeholder="e.g. Ramdev Trading" />
                    </div>
                    <div class="form-group">
                        <label class="form-label" style="color: #5d4037;">Owner Name</label>
                        <asp:TextBox ID="txtManageEditShopOwner" runat="server" CssClass="form-control" placeholder="e.g. Rameshbhai Patel" />
                    </div>
                    <div class="form-group">
                        <label class="form-label" style="color: #5d4037;">Contact Phone</label>
                        <asp:TextBox ID="txtManageEditShopPhone" runat="server" CssClass="form-control" placeholder="e.g. +91 82389 30700" />
                    </div>
                    <div class="form-group">
                        <label class="form-label" style="color: #5d4037;">Status</label>
                        <asp:DropDownList ID="ddlManageEditShopStatus" runat="server" CssClass="form-control">
                            <asp:ListItem Value="Active">Active</asp:ListItem>
                            <asp:ListItem Value="Suspended">Suspended</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                </div>
                <div style="display: flex; gap: 10px; margin-top: 14px; justify-content: flex-end;">
                    <asp:Button ID="btnCancelEditManageShop" runat="server" Text="Cancel" CssClass="btn btn-outline" OnClick="btnCancelEditManageShop_Click" />
                    <asp:Button ID="btnUpdateManageShop" runat="server" Text="Save Changes" CssClass="btn btn-primary" OnClick="btnUpdateManageShop_Click" Style="background: #e65100; border-color: #e65100;" />
                </div>
            </asp:Panel>

            <%-- Expandable Add Shop Form --%>
            <asp:Panel ID="pnlAddShopForm" runat="server" Visible="false" Style="background-color: #f7faf7; border: 1.5px solid var(--primary-border); border-radius: 12px; padding: 20px; margin-bottom: 24px;">
                <h4 style="font-size: 16px; font-weight: 700; color: var(--primary-green-dark); margin-bottom: 14px;">+ Register New Commission Shop</h4>
                <div class="admin-fields-row" style="grid-template-columns: repeat(auto-fit, minmax(170px, 1fr));">
                    <div class="form-group">
                        <label class="form-label">Associated Yard</label>
                        <asp:DropDownList ID="ddlNewShopYard" runat="server" CssClass="form-control">
                        </asp:DropDownList>
                    </div>
                    <div class="form-group">
                        <label class="form-label">Shop Number</label>
                        <asp:TextBox ID="txtNewShopNum" runat="server" CssClass="form-control" placeholder="e.g. 23" />
                    </div>
                    <div class="form-group">
                        <label class="form-label">Shop / Firm Name</label>
                        <asp:TextBox ID="txtNewShopName" runat="server" CssClass="form-control" placeholder="e.g. Kisan Traders" />
                    </div>
                    <div class="form-group">
                        <label class="form-label">Owner Name</label>
                        <asp:TextBox ID="txtNewShopOwner" runat="server" CssClass="form-control" placeholder="e.g. Rameshbhai Patel" />
                    </div>
                    <div class="form-group">
                        <label class="form-label">Contact Number</label>
                        <asp:TextBox ID="txtNewShopPhone" runat="server" CssClass="form-control" placeholder="+91 98765 00000" />
                    </div>
                </div>
                <div style="display: flex; gap: 12px; margin-top: 14px; justify-content: flex-end;">
                    <asp:Button ID="btnCancelNewShop" runat="server" Text="Cancel" CssClass="btn btn-outline" OnClick="btnCancelNewShop_Click" />
                    <asp:Button ID="btnSaveNewShop" runat="server" Text="+ Save Shop" CssClass="btn btn-primary" OnClick="btnSaveNewShop_Click" />
                </div>
            </asp:Panel>

            <asp:Repeater ID="rptAdminShopsList" runat="server" OnItemCommand="rptAdminShopsList_ItemCommand">
                <ItemTemplate>
                    <div class="admin-item-row-card">
                        <div class="admin-item-left">
                            <div class="admin-item-icon">
                                <svg width="22" height="22" viewBox="0 0 24 24" fill="none" stroke="var(--primary-green)" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
                                    <path d="M3 9l9-7 9 7v11a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2z"></path>
                                    <polyline points="9 22 9 12 15 12 15 22"></polyline>
                                </svg>
                            </div>
                            <div>
                                <h4 class="admin-item-name">
                                    <span style="display: inline-block; background: var(--primary-green-tint); color: var(--primary-green); font-weight: 700; padding: 2px 7px; border-radius: 4px; font-size: 12px; margin-right: 6px;">#<%# Eval("ShopNumber") %></span>
                                    <%# Eval("ShopName") %>
                                </h4>
                                <p class="admin-item-meta"><%# Eval("AssociatedYard") %> &bull; Owner: <strong><%# Eval("OwnerName") %></strong> &bull; Phone: <%# Eval("ContactNumber") %></p>
                            </div>
                        </div>
                        <div class="admin-item-actions">
                            <asp:LinkButton 
                                ID="btnEditShop" 
                                runat="server" 
                                CommandName="EditShop" 
                                CommandArgument='<%# Eval("ShopId") %>' 
                                CssClass="btn-table-action" 
                                Style="padding: 5px 12px; font-size: 12px; border-radius: 6px; text-decoration: none; display: inline-flex; align-items: center; gap: 4px; background: #fff8e1; color: #e65100; border: 1px solid #ffe082;">
                                <svg width="12" height="12" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5"><path d="M11 4H4a2 2 0 0 0-2 2v14a2 2 0 0 0 2 2h14a2 2 0 0 0 2-2v-7"></path><path d="M18.5 2.5a2.121 2.121 0 0 1 3 3L12 15l-4 1 1-4 9.5-9.5z"></path></svg>
                                Edit
                            </asp:LinkButton>

                            <span class='<%# Eval("Status").ToString() == "Active" ? "user-status-badge active-user" : "user-status-badge blocked-user" %>'>
                                <%# Eval("Status") %>
                            </span>

                            <asp:LinkButton 
                                ID="btnDeleteShop" 
                                runat="server" 
                                CommandName="DeleteShop" 
                                CommandArgument='<%# Eval("ShopId") %>' 
                                CssClass="btn-icon-action delete-icon" 
                                ToolTip="Delete Shop"
                                OnClientClick="return confirm('Delete this shop from directory?');">
                                <svg width="15" height="15" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><polyline points="3 6 5 6 21 6"></polyline><path d="M19 6v14a2 2 0 0 1-2 2H7a2 2 0 0 1-2-2V6m3 0V4a2 2 0 0 1 2-2h4a2 2 0 0 1 2 2v2"></path></svg>
                            </asp:LinkButton>
                        </div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </asp:Panel>
    </div>

    <script type="text/javascript">
        function previewUploadImage(input) {
            if (input && input.files && input.files[0]) {
                var reader = new FileReader();
                reader.onload = function(e) {
                    var img = document.getElementById('imgYardPreview');
                    if (img) {
                        img.src = e.target.result;
                    }
                };
                reader.readAsDataURL(input.files[0]);
            }
        }
    </script>
</asp:Content>

