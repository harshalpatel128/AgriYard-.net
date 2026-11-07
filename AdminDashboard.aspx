<%@ Page Title="Admin Dashboard" Language="C#" MasterPageFile="~/Admin.Master" AutoEventWireup="true" CodeBehind="AdminDashboard.aspx.cs" Inherits="AgriYard.AdminDashboard" %>

<asp:Content ID="AdminHead1" ContentPlaceHolderID="AdminHeadContent" runat="server">
</asp:Content>

<asp:Content ID="AdminMain1" ContentPlaceHolderID="AdminMainContent" runat="server">
    <%-- Page Heading (Matching Figma PDF) --%>
    <div style="display: flex; justify-content: space-between; align-items: center; margin-bottom: 24px;">
        <div>
            <h1 class="admin-page-title" style="margin-bottom: 4px;">Admin Dashboard</h1>
            <p style="font-size: 14px; color: #586e58; margin: 0;">Comprehensive multi-yard crop rate, shop, and pricing control</p>
        </div>
        <div>
            <a href="<%= ResolveUrl("~/Default.aspx") %>" class="btn btn-outline" style="font-size: 13px; padding: 8px 16px;">
                <svg width="15" height="15" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M18 13v6a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2V8a2 2 0 0 1 2-2h6"></path><polyline points="15 3 21 3 21 9"></polyline><line x1="10" y1="14" x2="21" y2="3"></line></svg>
                View Live Site
            </a>
        </div>
    </div>

    <%-- Two Statistic Metric Cards --%>
    <div class="admin-metrics-row">
        <div class="admin-stat-card">
            <div class="admin-stat-label">Total Users</div>
            <div class="admin-stat-number"><asp:Literal ID="litTotalUsers" runat="server">20</asp:Literal></div>
        </div>
        <div class="admin-stat-card">
            <div class="admin-stat-label">Active Marketing Yards</div>
            <div class="admin-stat-number"><asp:Literal ID="litActiveYards" runat="server">4</asp:Literal></div>
        </div>
    </div>

    <%-- Section 1: Per-Yard Crop Rates Table & Quick Management --%>
    <div class="admin-form-card" style="margin-bottom: 28px;">
        <div style="display: flex; justify-content: space-between; align-items: center; margin-bottom: 16px; flex-wrap: wrap; gap: 12px;">
            <div>
                <h3 class="admin-section-heading" style="margin-bottom: 4px;">Marketing Yard Crop Rates</h3>
                <p style="font-size: 13.5px; color: #607560; margin: 0;">Select a marketing yard to manage its crops, arrivals, and prices</p>
            </div>
            <div style="display: flex; align-items: center; gap: 10px;">
                <label class="form-label" style="margin: 0; white-space: nowrap; font-weight: 700; color: #1b5e20;">Active Yard:</label>
                <asp:DropDownList ID="ddlYardFilterRates" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlYardFilterRates_SelectedIndexChanged" Style="width: 240px; height: 40px;">
                </asp:DropDownList>
            </div>
        </div>

        <%-- Yard Rates Feedback Banner --%>
        <asp:Panel ID="pnlYardRatesFeedback" runat="server" Visible="false" CssClass="demo-success-banner" Style="margin-bottom: 16px;">
            <asp:Literal ID="litYardRatesFeedback" runat="server" />
        </asp:Panel>

        <%-- Crops Table for Selected Yard --%>
        <div class="table-responsive-wrapper" style="margin-top: 0; box-shadow: none;">
            <table class="agri-table">
                <thead>
                    <tr>
                        <th>Crop Name</th>
                        <th>Yard</th>
                        <th>Arrival (Bags)</th>
                        <th>Min Price (&#8377;)</th>
                        <th>Avg Price (&#8377;)</th>
                        <th>Max Price (&#8377;)</th>
                        <th>Trend</th>
                        <th style="text-align: right;">Action</th>
                    </tr>
                </thead>
                <tbody>
                    <asp:Repeater ID="rptYardCropRates" runat="server" OnItemCommand="rptYardCropRates_ItemCommand">
                        <ItemTemplate>
                            <tr>
                                <td>
                                    <strong style="color: #1b5e20;"><%# Eval("CropDisplayName") %></strong>
                                </td>
                                <td><%# Eval("YardName") %></td>
                                <td><strong><%# Eval("ArrivalBags", "{0:N0}") %></strong> bags</td>
                                <td>&#8377;<%# Eval("MinPrice", "{0:N0}") %></td>
                                <td><strong style="color: #2e7d32;">&#8377;<%# Eval("AvgPrice", "{0:N0}") %></strong></td>
                                <td>&#8377;<%# Eval("MaxPrice", "{0:N0}") %></td>
                                <td>
                                    <span class='<%# Eval("Direction").ToString() == "Rise" ? "trend-gain-tag" : "trend-loss-tag" %>'>
                                        <%# Eval("Direction").ToString() == "Rise" ? "&#9650; +" : "&#9660; " %><%# Eval("PriceChange", "{0:N0}") %> (20 Kg)
                                    </span>
                                </td>
                                <td style="text-align: right;">
                                    <asp:LinkButton ID="btnEditThisCrop" runat="server" CommandName="EditCropRate" CommandArgument='<%# Eval("CropId") %>' CssClass="btn-table-action" ToolTip="Load into quick edit form below">
                                        <svg width="13" height="13" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round"><path d="M11 4H4a2 2 0 0 0-2 2v14a2 2 0 0 0 2 2h14a2 2 0 0 0 2-2v-7"></path><path d="M18.5 2.5a2.121 2.121 0 0 1 3 3L12 15l-4 1 1-4 9.5-9.5z"></path></svg>
                                        Edit Rates
                                    </asp:LinkButton>
                                </td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
                </tbody>
            </table>
        </div>

        <%-- Add New Crop to this Yard Toggle & Form --%>
        <div style="margin-top: 18px; padding-top: 16px; border-top: 1px solid #edf2ed;">
            <asp:Button ID="btnToggleAddCropToYard" runat="server" Text="+ Add Another Crop to this Yard" CssClass="btn btn-outline" Style="font-size: 13.5px; padding: 8px 16px;" OnClick="btnToggleAddCropToYard_Click" />
            
            <asp:Panel ID="pnlAddCropToYard" runat="server" Visible="false" Style="background-color: #f7faf7; border: 1.5px solid #dbe6db; border-radius: 12px; padding: 20px; margin-top: 16px;">
                <h4 style="font-size: 15px; font-weight: 700; color: #1b5e20; margin-bottom: 14px;">Add Crop Rate to <asp:Literal ID="litAddCropYardName" runat="server" /></h4>
                <div class="admin-fields-row" style="margin-bottom: 14px;">
                    <div class="form-group">
                        <label class="form-label">Crop English Name</label>
                        <asp:TextBox ID="txtNewCropName" runat="server" CssClass="form-control" placeholder="e.g. Groundnut" />
                    </div>
                    <div class="form-group">
                        <label class="form-label">Gujarati Name</label>
                        <asp:TextBox ID="txtNewCropGuj" runat="server" CssClass="form-control" placeholder="e.g. Magfali" />
                    </div>
                    <div class="form-group">
                        <label class="form-label">Category</label>
                        <asp:DropDownList ID="ddlNewCropCategory" runat="server" CssClass="form-control">
                            <asp:ListItem Value="Oilseeds">Oilseeds</asp:ListItem>
                            <asp:ListItem Value="Grains">Grains</asp:ListItem>
                            <asp:ListItem Value="Pulses">Pulses</asp:ListItem>
                            <asp:ListItem Value="Spices">Spices</asp:ListItem>
                            <asp:ListItem Value="Cash Crop">Cash Crop</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                </div>
                <div class="admin-rates-four-col" style="margin-bottom: 16px;">
                    <div class="form-group">
                        <label class="form-label">Arrival Bags</label>
                        <asp:TextBox ID="txtNewArrival" runat="server" CssClass="form-control" placeholder="e.g. 500" />
                    </div>
                    <div class="form-group">
                        <label class="form-label">Min Price (&#8377;)</label>
                        <asp:TextBox ID="txtNewMinPrice" runat="server" CssClass="form-control" placeholder="e.g. 1100" />
                    </div>
                    <div class="form-group">
                        <label class="form-label">Avg Price (&#8377;)</label>
                        <asp:TextBox ID="txtNewAvgPrice" runat="server" CssClass="form-control" placeholder="e.g. 1250" />
                    </div>
                    <div class="form-group">
                        <label class="form-label">Max Price (&#8377;)</label>
                        <asp:TextBox ID="txtNewMaxPrice" runat="server" CssClass="form-control" placeholder="e.g. 1400" />
                    </div>
                </div>
                <div style="display: flex; gap: 12px;">
                    <asp:Button ID="btnSaveCropToYard" runat="server" Text="Save Crop to Yard" CssClass="btn btn-primary" OnClick="btnSaveCropToYard_Click" />
                    <asp:Button ID="btnCancelAddCropToYard" runat="server" Text="Cancel" CssClass="btn btn-outline" OnClick="btnCancelAddCropToYard_Click" />
                </div>
            </asp:Panel>
        </div>
    </div>

    <%-- Section 2: Quick Price Update Card (Page 17 of Figma) --%>
    <div class="admin-form-card" id="quickEditCard">
        <h3 class="admin-section-heading">Quick Price Update</h3>

        <%-- Feedback Banner --%>
        <asp:Panel ID="pnlUpdateFeedback" runat="server" Visible="false" CssClass="demo-success-banner" Style="margin-bottom: 16px;">
            <asp:Literal ID="litUpdateFeedback" runat="server" />
        </asp:Panel>

        <asp:ValidationSummary 
            ID="valSummaryRateUpdate" 
            runat="server" 
            ValidationGroup="RateUpdateGroup"
            CssClass="validation-summary" 
            HeaderText="Please resolve the following rate errors:" 
            DisplayMode="BulletList" />

        <%-- Select Yard and Crop Row --%>
        <div class="admin-fields-row">
            <div class="form-group">
                <asp:Label ID="lblSelectYard" runat="server" AssociatedControlID="ddlSelectYard" CssClass="form-label">
                    Select Yard
                </asp:Label>
                <asp:DropDownList ID="ddlSelectYard" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlCropOrYard_Changed">
                </asp:DropDownList>
            </div>

            <div class="form-group">
                <asp:Label ID="lblSelectCrop" runat="server" AssociatedControlID="ddlSelectCrop" CssClass="form-label">
                    Select Crop
                </asp:Label>
                <asp:DropDownList ID="ddlSelectCrop" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlCropOrYard_Changed">
                </asp:DropDownList>
            </div>

            <div class="form-group">
                <asp:Label ID="lblDate" runat="server" CssClass="form-label">Date</asp:Label>
                <asp:TextBox ID="txtDateDisplay" runat="server" CssClass="form-control" Text="21 May 2025 (Today)" ReadOnly="true" />
            </div>
        </div>

        <%-- Active Crop Subheading --%>
        <div class="admin-sub-commodity-title">
            <asp:Literal ID="litCropSubhead" runat="server">Wheat (Ghau) &mdash; Rajkot Marketing Yard</asp:Literal>
        </div>

        <%-- Four-Column Numerical Rate Inputs --%>
        <div class="admin-rates-four-col">
            <%-- 1. Arrival Bags Input --%>
            <div class="form-group">
                <asp:Label ID="lblArrival" runat="server" AssociatedControlID="txtArrival" CssClass="form-label">
                    Arrival:
                </asp:Label>
                <asp:TextBox ID="txtArrival" runat="server" CssClass="form-control" Text="980" />

                <asp:RequiredFieldValidator 
                    ID="rfvArrival" 
                    runat="server" 
                    ControlToValidate="txtArrival" 
                    ErrorMessage="Arrival quantity is required." 
                    CssClass="validation-error" 
                    Display="Dynamic" 
                    ValidationGroup="RateUpdateGroup" />

                <asp:RangeValidator 
                    ID="rvArrival" 
                    runat="server" 
                    ControlToValidate="txtArrival" 
                    Type="Integer" 
                    MinimumValue="1" 
                    MaximumValue="100000" 
                    ErrorMessage="Arrival bags must be between 1 and 100,000." 
                    CssClass="validation-error" 
                    Display="Dynamic" 
                    ValidationGroup="RateUpdateGroup" />
            </div>

            <%-- 2. Minimum Price Input --%>
            <div class="form-group">
                <asp:Label ID="lblMinPrice" runat="server" AssociatedControlID="txtMinPrice" CssClass="form-label">
                    Min &#8377;:
                </asp:Label>
                <asp:TextBox ID="txtMinPrice" runat="server" CssClass="form-control" Text="620" />

                <asp:RequiredFieldValidator 
                    ID="rfvMinPrice" 
                    runat="server" 
                    ControlToValidate="txtMinPrice" 
                    ErrorMessage="Minimum price is required." 
                    CssClass="validation-error" 
                    Display="Dynamic" 
                    ValidationGroup="RateUpdateGroup" />

                <asp:RangeValidator 
                    ID="rvMinPrice" 
                    runat="server" 
                    ControlToValidate="txtMinPrice" 
                    Type="Double" 
                    MinimumValue="1" 
                    MaximumValue="50000" 
                    ErrorMessage="Minimum price must be between &#8377;1 and &#8377;50,000." 
                    CssClass="validation-error" 
                    Display="Dynamic" 
                    ValidationGroup="RateUpdateGroup" />
            </div>

            <%-- 3. Average Price Input --%>
            <div class="form-group">
                <asp:Label ID="lblAvgPrice" runat="server" AssociatedControlID="txtAvgPrice" CssClass="form-label">
                    Avg &#8377;:
                </asp:Label>
                <asp:TextBox ID="txtAvgPrice" runat="server" CssClass="form-control" Text="670" />

                <asp:RequiredFieldValidator 
                    ID="rfvAvgPrice" 
                    runat="server" 
                    ControlToValidate="txtAvgPrice" 
                    ErrorMessage="Average price is required." 
                    CssClass="validation-error" 
                    Display="Dynamic" 
                    ValidationGroup="RateUpdateGroup" />

                <asp:RangeValidator 
                    ID="rvAvgPrice" 
                    runat="server" 
                    ControlToValidate="txtAvgPrice" 
                    Type="Double" 
                    MinimumValue="1" 
                    MaximumValue="50000" 
                    ErrorMessage="Average price must be between &#8377;1 and &#8377;50,000." 
                    CssClass="validation-error" 
                    Display="Dynamic" 
                    ValidationGroup="RateUpdateGroup" />
            </div>

            <%-- 4. Maximum Price Input --%>
            <div class="form-group">
                <asp:Label ID="lblMaxPrice" runat="server" AssociatedControlID="txtMaxPrice" CssClass="form-label">
                    Max &#8377;:
                </asp:Label>
                <asp:TextBox ID="txtMaxPrice" runat="server" CssClass="form-control" Text="720" />

                <asp:RequiredFieldValidator 
                    ID="rfvMaxPrice" 
                    runat="server" 
                    ControlToValidate="txtMaxPrice" 
                    ErrorMessage="Maximum price is required." 
                    CssClass="validation-error" 
                    Display="Dynamic" 
                    ValidationGroup="RateUpdateGroup" />

                <asp:RangeValidator 
                    ID="rvMaxPrice" 
                    runat="server" 
                    ControlToValidate="txtMaxPrice" 
                    Type="Double" 
                    MinimumValue="1" 
                    MaximumValue="50000" 
                    ErrorMessage="Maximum price must be between &#8377;1 and &#8377;50,000." 
                    CssClass="validation-error" 
                    Display="Dynamic" 
                    ValidationGroup="RateUpdateGroup" />
            </div>
        </div>

        <%-- Business rule CustomValidator --%>
        <asp:CustomValidator 
            ID="cvPriceHierarchy" 
            runat="server" 
            OnServerValidate="cvPriceHierarchy_ServerValidate" 
            ErrorMessage="Business rule violation: Minimum price must not exceed Average price, and Average price must not exceed Maximum price." 
            CssClass="validation-error" 
            Display="Dynamic" 
            ValidationGroup="RateUpdateGroup" />

        <%-- Circular Green Checkmark Submit Button --%>
        <div style="display: flex; justify-content: flex-end; align-items: center; gap: 14px; margin-top: 16px;">
            <span style="font-size: 13px; color: #586e58;">Save rate updates to database:</span>
            <asp:LinkButton 
                ID="btnSubmitPriceUpdate" 
                runat="server" 
                CssClass="admin-floating-check-btn" 
                ValidationGroup="RateUpdateGroup" 
                OnClick="btnSubmitPriceUpdate_Click" 
                ToolTip="Save Price Update">
                <svg width="22" height="22" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="3" stroke-linecap="round" stroke-linejoin="round" style="vertical-align: middle;"><polyline points="20 6 9 17 4 12"></polyline></svg>
            </asp:LinkButton>
        </div>
    </div>

    <%-- Section 3: Yard Shop Management Card --%>
    <div class="admin-form-card" style="margin-top: 28px;">
        <div style="display: flex; justify-content: space-between; align-items: center; margin-bottom: 16px; flex-wrap: wrap; gap: 12px;">
            <div>
                <h3 class="admin-section-heading" style="margin-bottom: 4px;">Manage Marketing Yard Shops</h3>
                <p style="font-size: 13.5px; color: #607560; margin: 0;">Add, manage, and toggle merchant shops for all marketing yards</p>
            </div>
            <div style="display: flex; align-items: center; gap: 10px;">
                <label class="form-label" style="margin: 0; white-space: nowrap; font-weight: 700; color: #1b5e20;">Filter by Yard:</label>
                <asp:DropDownList ID="ddlFilterShopsYard" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlFilterShopsYard_SelectedIndexChanged" Style="width: 220px; height: 40px;">
                </asp:DropDownList>
            </div>
        </div>

        <asp:Panel ID="pnlShopAdminFeedback" runat="server" Visible="false" CssClass="demo-success-banner" Style="margin-bottom: 16px;">
            <asp:Literal ID="litShopAdminFeedback" runat="server" />
        </asp:Panel>

        <%-- Add New Shop Form --%>
        <div style="background-color: #f7faf7; border: 1px solid #dbe6db; border-radius: 12px; padding: 20px; margin-bottom: 24px;">
            <h4 style="font-size: 15px; font-weight: 700; color: #1b5e20; margin-bottom: 14px;">+ Register New APMC Merchant Shop</h4>
            <div style="display: grid; grid-template-columns: repeat(auto-fit, minmax(200px, 1fr)); gap: 14px; margin-bottom: 16px;">
                <div class="form-group" style="margin-bottom: 0;">
                    <asp:Label ID="lblNewShopYard" runat="server" CssClass="form-label" Style="font-weight: 600; font-size: 13px;">Assign to Yard</asp:Label>
                    <asp:DropDownList ID="ddlNewShopYard" runat="server" CssClass="form-control" Style="height: 42px; border-radius: 8px;">
                    </asp:DropDownList>
                </div>
                <div class="form-group" style="margin-bottom: 0;">
                    <asp:Label ID="lblNewShopNum" runat="server" CssClass="form-label" Style="font-weight: 600; font-size: 13px;">Shop Number</asp:Label>
                    <asp:TextBox ID="txtNewShopNum" runat="server" CssClass="form-control" placeholder="e.g. 108" Style="height: 42px; border-radius: 8px;" />
                </div>
                <div class="form-group" style="margin-bottom: 0;">
                    <asp:Label ID="lblNewShopName" runat="server" CssClass="form-label" Style="font-weight: 600; font-size: 13px;">Shop / Firm Name</asp:Label>
                    <asp:TextBox ID="txtNewShopName" runat="server" CssClass="form-control" placeholder="e.g. Kisan Trading" Style="height: 42px; border-radius: 8px;" />
                </div>
                <div class="form-group" style="margin-bottom: 0;">
                    <asp:Label ID="lblNewShopOwner" runat="server" CssClass="form-label" Style="font-weight: 600; font-size: 13px;">Owner Name</asp:Label>
                    <asp:TextBox ID="txtNewShopOwner" runat="server" CssClass="form-control" placeholder="e.g. Ramesh Patel" Style="height: 42px; border-radius: 8px;" />
                </div>
                <div class="form-group" style="margin-bottom: 0;">
                    <asp:Label ID="lblNewShopPhone" runat="server" CssClass="form-label" Style="font-weight: 600; font-size: 13px;">Mobile Contact</asp:Label>
                    <asp:TextBox ID="txtNewShopPhone" runat="server" CssClass="form-control" placeholder="e.g. +91 98250 12345" Style="height: 42px; border-radius: 8px;" />
                </div>
            </div>

            <div style="display: flex; justify-content: flex-end;">
                <asp:Button ID="btnAddShop" runat="server" Text="+ Add Shop to Yard" CssClass="btn btn-primary" OnClick="btnAddShop_Click" Style="padding: 10px 22px; font-weight: 600; border-radius: 8px;" />
            </div>
        </div>

        <%-- Existing Yard Shops List --%>
        <div style="display: flex; justify-content: space-between; align-items: center; margin-bottom: 12px;">
            <h4 style="font-size: 15px; font-weight: 700; color: #1b5e20; margin: 0;">Active APMC Yard Shops</h4>
            <span style="font-size: 13px; color: #607560; background: #eaf2ea; padding: 4px 12px; border-radius: 20px; font-weight: 600;"><asp:Literal ID="litShopsCount" runat="server" /> shops listed</span>
        </div>

        <div style="background: #ffffff; border: 1px solid #dbe6db; border-radius: 12px; overflow: hidden; box-shadow: 0 2px 6px rgba(0,0,0,0.02);">
            <table class="agri-table" style="margin: 0; width: 100%;">
                <thead>
                    <tr style="background: #eef6ee; border-bottom: 2px solid #d4e3d4;">
                        <th style="padding: 14px 18px; color: #1b5e20; font-weight: 700; font-size: 13px;">Yard</th>
                        <th style="padding: 14px 18px; color: #1b5e20; font-weight: 700; font-size: 13px;">Shop #</th>
                        <th style="padding: 14px 18px; color: #1b5e20; font-weight: 700; font-size: 13px;">Firm Name</th>
                        <th style="padding: 14px 18px; color: #1b5e20; font-weight: 700; font-size: 13px;">Owner</th>
                        <th style="padding: 14px 18px; color: #1b5e20; font-weight: 700; font-size: 13px;">Phone</th>
                        <th style="padding: 14px 18px; color: #1b5e20; font-weight: 700; font-size: 13px; text-align: center;">Status</th>
                        <th style="padding: 14px 18px; color: #1b5e20; font-weight: 700; font-size: 13px; text-align: right;">Action</th>
                    </tr>
                </thead>
                <tbody>
                    <asp:Repeater ID="rptAdminShops" runat="server" OnItemCommand="rptAdminShops_ItemCommand">
                        <ItemTemplate>
                            <tr style="border-bottom: 1px solid #eef3ee; transition: background 0.15s ease;">
                                <td style="padding: 14px 18px;"><strong style="color: #1b5e20;"><%# Eval("AssociatedYard") %></strong></td>
                                <td style="padding: 14px 18px;"><span style="display: inline-block; padding: 2px 8px; background: #f0f4f0; border-radius: 6px; font-weight: 600; font-size: 13px;"><%# Eval("ShopNumber") %></span></td>
                                <td style="padding: 14px 18px;"><strong><%# Eval("ShopName") %></strong></td>
                                <td style="padding: 14px 18px; color: #445944;"><%# Eval("OwnerName") %></td>
                                <td style="padding: 14px 18px; color: #556b55; font-family: monospace; font-size: 13px;"><%# Eval("ContactNumber") %></td>
                                <td style="padding: 14px 18px; text-align: center;">
                                    <span style='display: inline-block; padding: 4px 12px; border-radius: 20px; font-size: 12px; font-weight: 700; background: <%# Eval("Status").ToString() == "Active" ? "#e8f5e9" : "#ffebee" %>; color: <%# Eval("Status").ToString() == "Active" ? "#2e7d32" : "#c62828" %>; border: 1px solid <%# Eval("Status").ToString() == "Active" ? "#a5d6a7" : "#ef9a9a" %>;'>
                                        <%# Eval("Status") %>
                                    </span>
                                </td>
                                <td style="padding: 14px 18px; text-align: right; white-space: nowrap;">
                                    <asp:LinkButton ID="btnToggleShop" runat="server" CommandName="ToggleStatus" CommandArgument='<%# Eval("ShopId") %>' CssClass="btn-table-action" Style="margin-right: 6px; padding: 5px 12px; font-size: 12px; border-radius: 6px; text-decoration: none; display: inline-flex; align-items: center; gap: 4px; background: #e8f5e9; color: #2e7d32; border: 1px solid #c8e6c9;">
                                        <svg width="12" height="12" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5"><polyline points="20 6 9 17 4 12"></polyline></svg>
                                        Toggle
                                    </asp:LinkButton>
                                    <asp:LinkButton ID="btnDeleteShop" runat="server" CommandName="DeleteShop" CommandArgument='<%# Eval("ShopId") %>' CssClass="btn-table-danger" Style="padding: 5px 12px; font-size: 12px; border-radius: 6px; text-decoration: none; display: inline-flex; align-items: center; gap: 4px; background: #ffebee; color: #c62828; border: 1px solid #ffcdd2;" OnClientClick="return confirm('Delete this shop?');">
                                        <svg width="12" height="12" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5"><line x1="18" y1="6" x2="6" y2="18"></line><line x1="6" y1="6" x2="18" y2="18"></line></svg>
                                        Delete
                                    </asp:LinkButton>
                                </td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
                </tbody>
            </table>
        </div>
    </div>
</asp:Content>
