<%@ Page Title="Advanced Filter & Sort" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="FilterSort.aspx.cs" Inherits="AgriYard.FilterSort" %>

<asp:Content ID="HeadContent1" ContentPlaceHolderID="HeadContent" runat="server">
    <link rel="stylesheet" href="~/Content/market.css" />
</asp:Content>

<asp:Content ID="MainContent1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="content-container" style="padding-top: 10px;">
        <div style="max-width: 1050px; margin: 0 auto;">
            <%-- Page Heading (Exact match to Page 6 of Figma PDF) --%>
            <div style="margin-bottom: 28px;">
            <h1 style="font-size: 26px; font-weight: 800; color: #1e5e22; margin-bottom: 4px; letter-spacing: -0.3px;">
                Advanced Filter &amp; Sort
            </h1>
            <p style="font-size: 14px; color: #5c6f5c; margin: 0;">
                Customize your market data view
            </p>
        </div>

        <%-- Two Column Filter Card --%>
        <div class="filter-card-figma">
            <div class="filter-grid-two-col">
                <%-- Column 1: Sort By --%>
                <div class="filter-col-left">
                    <h3 class="filter-col-title">Sort By</h3>
                    <div class="filter-option-list">
                        <label class="filter-option-row">
                            <asp:RadioButton ID="rbHighToLow" runat="server" GroupName="SortOption" Checked="true" />
                            <span class="custom-indicator custom-radio-indicator"></span>
                            <span class="filter-option-text">Price: High to Low</span>
                        </label>
                        <label class="filter-option-row">
                            <asp:RadioButton ID="rbLowToHigh" runat="server" GroupName="SortOption" />
                            <span class="custom-indicator custom-radio-indicator"></span>
                            <span class="filter-option-text">Price: Low to High</span>
                        </label>
                        <label class="filter-option-row">
                            <asp:RadioButton ID="rbLatestUpdated" runat="server" GroupName="SortOption" />
                            <span class="custom-indicator custom-radio-indicator"></span>
                            <span class="filter-option-text">Latest Updated First</span>
                        </label>
                    </div>
                </div>

                <%-- Column 2: Filter by Market Yard --%>
                <div class="filter-col-right">
                    <h3 class="filter-col-title">Filter by Market Yard</h3>
                    <div class="filter-option-list">
                        <asp:Repeater ID="rptYardsFilter" runat="server">
                            <ItemTemplate>
                                <label class="filter-option-row">
                                    <asp:CheckBox ID="chkYard" runat="server" />
                                    <span class="custom-indicator custom-checkbox-indicator"></span>
                                    <asp:HiddenField ID="hfYardShortName" runat="server" Value='<%# Eval("ShortName") %>' />
                                    <span class="filter-option-text"><%# Eval("YardName") %></span>
                                </label>
                            </ItemTemplate>
                        </asp:Repeater>
                    </div>
                </div>
            </div>

            <%-- Action Buttons: Clear All & Apply Filters --%>
            <div class="filter-actions-row">
                <asp:Button 
                    ID="btnClearAll" 
                    runat="server" 
                    Text="Clear All" 
                    CssClass="btn-clear-pink" 
                    OnClick="btnClearAll_Click" />

                <asp:Button 
                    ID="btnApplyFilters" 
                    runat="server" 
                    Text="Apply Filters" 
                    CssClass="btn-apply-green" 
                    OnClick="btnApplyFilters_Click" />
            </div>
        </div>
        </div>
    </div>
</asp:Content>
