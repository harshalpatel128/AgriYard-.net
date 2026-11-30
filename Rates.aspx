<%@ Page Title="Today's Market Rates" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Rates.aspx.cs" Inherits="AgriYard.Rates" %>

<asp:Content ID="HeadContent1" ContentPlaceHolderID="HeadContent" runat="server">
    <link rel="stylesheet" href="/Content/market.css" />
</asp:Content>

<asp:Content ID="MainContent1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="content-container">
        <%-- Page Header: Title and 20 Kg Price Disclaimer Badge (Page 9 of PDF) --%>
        <div class="market-page-header">
            <div class="market-title-group">
                <h1>Today's Market Rates</h1>
            </div>
            <div style="display: flex; align-items: center; gap: 8px; flex-wrap: wrap;">
                <span class="unit-pill-badge" style="background: var(--primary-green-tint); color: var(--primary-green-dark); border-color: var(--primary-border); font-weight: 700;">
                    <asp:Literal ID="litRatesTodayDate" runat="server" />
                </span>
                <span class="unit-pill-badge">Prices are for 20 Kg</span>
            </div>
        </div>

        <%-- Market Yard Selector Bar (Dynamic from Database) --%>
        <div class="yard-selector-bar">
            <span class="yard-selector-label">
                <svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><path d="M21 10c0 7-9 13-9 13s-9-6-9-13a9 9 0 0 1 18 0z"></path><circle cx="12" cy="10" r="3"></circle></svg>
                Select Yard:
            </span>
            <asp:HyperLink ID="lnkYardAll" runat="server" CssClass="yard-pill-btn" Text="All Yards" />
            <asp:Repeater ID="rptYardPills" runat="server">
                <ItemTemplate>
                    <a href='<%# GetYardUrl(Eval("YardId").ToString()) %>' 
                       class='<%# "yard-pill-btn" + (IsActiveYard(Eval("YardId").ToString(), Eval("ShortName").ToString()) ? " active" : "") %>'>
                        <%# Eval("YardName") %>
                    </a>
                </ItemTemplate>
            </asp:Repeater>
        </div>

        <%-- Search & Filter Toolbar --%>
        <div style="display: flex; gap: 12px; align-items: center; margin-bottom: 20px;">
            <div class="search-box-wrapper" style="flex: 1;">
                <span class="search-icon-prefix">
                    <svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="#8c9c8c" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round" style="display:block;">
                        <circle cx="11" cy="11" r="8"></circle>
                        <line x1="21" y1="21" x2="16.65" y2="16.65"></line>
                    </svg>
                </span>
                <asp:TextBox 
                    ID="txtRatesSearch" 
                    runat="server" 
                    CssClass="dash-search-input" 
                    placeholder="Search crop or market yard..." 
                    AutoPostBack="true" 
                    OnTextChanged="txtRatesSearch_TextChanged" />
            </div>

            <asp:HyperLink 
                ID="lnkFilterSort" 
                runat="server" 
                NavigateUrl="~/FilterSort.aspx" 
                CssClass="btn btn-outline" 
                Style="padding: 12px 20px; border-radius: 12px; display:inline-flex; align-items:center; gap:8px; font-weight:600; text-decoration:none; height:46px; box-sizing:border-box;" 
                ToolTip="Open Advanced Filter & Sort">
                <svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round">
                    <line x1="4" y1="6" x2="20" y2="6"></line>
                    <line x1="7" y1="12" x2="17" y2="12"></line>
                    <line x1="10" y1="18" x2="14" y2="18"></line>
                </svg>
                <span>Filter &amp; Sort</span>
            </asp:HyperLink>
        </div>

        <%-- Optional Active Filter Notification Banner --%>
        <asp:Panel ID="pnlFilterNotice" runat="server" Visible="false" CssClass="demo-info-banner">
            <asp:Literal ID="litFilterNotice" runat="server" />
            <a href="<%= ResolveUrl("~/Rates.aspx") %>" style="margin-left: 10px; font-weight: 700; text-decoration: underline;">Reset Filters</a>
        </asp:Panel>

        <%-- Responsive Market Rates Table Wrapper --%>
        <div class="table-responsive-wrapper">
            <table class="agri-table">
                <thead>
                    <tr>
                        <th style="min-width: 180px;">Crop</th>
                        <th style="min-width: 140px;">Market Yard</th>
                        <th style="min-width: 120px;">Arrival</th>
                        <th style="min-width: 100px;">Min</th>
                        <th style="min-width: 100px;">Avg</th>
                        <th style="min-width: 100px;">Max</th>
                        <th style="min-width: 110px;">Trend</th>
                        <th style="text-align: right; min-width: 140px;">Action</th>
                    </tr>
                </thead>
                <tbody>
                    <asp:Repeater ID="rptMarketRates" runat="server">
                        <ItemTemplate>
                            <tr>
                                <td>
                                    <div class="crop-cell">
                                        <span class="crop-icon-chip">
                                            <svg width="15" height="15" viewBox="0 0 24 24" fill="none" stroke="var(--primary-green)" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" style="display:block;">
                                                <path d="M2 22s5.5-1.5 8.5-5.5C13.5 12.5 15 7 15 7s-5.5 1.5-9.5 5.5C1.5 16.5 2 22 2 22z" fill="var(--primary-green-tint)"></path>
                                                <path d="M12 12l8-8"></path>
                                                <path d="M17 4l3 3"></path>
                                            </svg>
                                        </span>
                                        <strong><%# Eval("CropDisplayName") %></strong>
                                    </div>
                                </td>
                                <td>
                                    <span style="font-weight: 600; color: var(--primary-green-dark);"><%# Eval("YardName") %></span>
                                </td>
                                <td><%# Eval("ArrivalDisplay") %></td>
                                <td class="price-cell"><%# Eval("MinPriceFormatted") %></td>
                                <td class="price-cell" style="color: var(--primary-green); font-weight: 700;"><%# Eval("AvgPriceFormatted") %></td>
                                <td class="price-cell"><%# Eval("MaxPriceFormatted") %></td>
                                <td>
                                    <span class='<%# Eval("Direction").ToString() == "Rise" ? "trend-gain-tag" : "trend-loss-tag" %>'>
                                        <%# Eval("ChangeFormatted") %> (<%# Eval("PercentageFormatted") %>)
                                    </span>
                                </td>
                                <td style="text-align: right;">
                                    <a href='<%# ResolveUrl("~/CropDetails.aspx?crop=" + Eval("CropId") + "&yard=" + Eval("YardId")) %>' class="btn-table-action">
                                        View Details &rarr;
                                    </a>
                                </td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
                </tbody>
            </table>
        </div>
    </div>
</asp:Content>
