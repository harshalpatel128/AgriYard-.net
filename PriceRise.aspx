<%@ Page Title="Price Rise - Top Gainers" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="PriceRise.aspx.cs" Inherits="AgriYard.PriceRise" %>

<asp:Content ID="HeadContent1" ContentPlaceHolderID="HeadContent" runat="server">
    <link rel="stylesheet" href="~/Content/market.css" />
</asp:Content>

<asp:Content ID="MainContent1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="content-container">
        <%-- Page Header (Page 12 of PDF) --%>
        <div class="market-page-header">
            <div class="market-title-group">
                <h1 class="rise-title">Price Rise</h1>
                <p class="market-subtitle">Top Gainers Today</p>
            </div>
            <div>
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

        <%-- Top Gainers Table --%>
        <div class="table-responsive-wrapper">
            <table class="agri-table">
                <thead>
                    <tr>
                        <th style="min-width: 200px;">Crop</th>
                        <th style="min-width: 140px;">Market Yard</th>
                        <th style="min-width: 130px;">Today's Price</th>
                        <th style="min-width: 130px;">Price Increase</th>
                        <th style="min-width: 130px;">Percentage</th>
                        <th style="text-align: right; min-width: 130px;">Action</th>
                    </tr>
                </thead>
                <tbody>
                    <asp:Repeater ID="rptPriceRise" runat="server">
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
                                <td class="price-cell"><%# Eval("AvgPriceFormatted") %></td>
                                <td class="gain-cell">
                                    <svg width="10" height="10" viewBox="0 0 10 10" fill="var(--primary-green)" style="display:inline-block; vertical-align:middle; margin-right:4px;">
                                        <polygon points="5,1 9,8 1,8" />
                                    </svg>
                                    <%# Eval("ChangeFormatted") %>
                                </td>
                                <td class="gain-cell"><%# Eval("PercentageFormatted") %></td>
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
