<%@ Page Title="Users & Broadcast Alerts" Language="C#" MasterPageFile="~/Admin.Master" AutoEventWireup="true" CodeBehind="AdminUsersAlerts.aspx.cs" Inherits="AgriYard.AdminUsersAlerts" %>

<asp:Content ID="AdminHead1" ContentPlaceHolderID="AdminHeadContent" runat="server">
</asp:Content>

<asp:Content ID="AdminMain1" ContentPlaceHolderID="AdminMainContent" runat="server">
    <%-- Page Heading (Matching Page 19 of Figma PDF) --%>
    <h1 class="admin-page-title">Users &amp; Broadcast Alerts</h1>

    <%-- Broadcast Alert Feedback Banner --%>
    <asp:Panel ID="pnlAlertNotice" runat="server" Visible="false" CssClass="demo-success-banner">
        <asp:Literal ID="litAlertNotice" runat="server" />
    </asp:Panel>

    <%-- Main Card Container --%>
    <div class="admin-form-card">
        <%-- Top Header: Registered Users Title, Add Admin & Broadcast Alert Button --%>
        <div class="admin-users-header-row" style="display: flex; justify-content: space-between; align-items: center; flex-wrap: wrap; gap: 12px;">
            <div>
                <h3 style="font-size: 18px; font-weight: 700; color: #1a271a; margin-bottom: 4px;">
                    Registered App Users &amp; Administrators
                </h3>
                <p style="font-size: 13px; color: #6b7280; margin: 0;">Manage user accounts, add system administrators, or toggle access.</p>
            </div>
            <div style="display: flex; gap: 10px; flex-wrap: wrap;">
                <asp:Button 
                    ID="btnToggleAddAdminModal" 
                    runat="server" 
                    Text="+ Add New Admin" 
                    CssClass="btn btn-outline" 
                    OnClick="btnToggleAddAdminModal_Click" />
                <asp:Button 
                    ID="btnToggleBroadcastModal" 
                    runat="server" 
                    Text="Broadcast Alert" 
                    CssClass="btn btn-primary" 
                    OnClick="btnToggleBroadcastModal_Click" />
            </div>
        </div>

        <%-- Expandable Add New Admin Form --%>
        <asp:Panel ID="pnlAddAdminForm" runat="server" Visible="false" Style="background-color: #f7faf7; border: 1.5px solid var(--primary-green); border-radius: 12px; padding: 22px; margin-bottom: 24px; margin-top: 16px;">
            <div style="display: flex; align-items: center; gap: 8px; margin-bottom: 14px;">
                <svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="var(--primary-green)" stroke-width="2.5"><path d="M16 21v-2a4 4 0 0 0-4-4H5a4 4 0 0 0-4 4v2"></path><circle cx="9" cy="7" r="4"></circle><line x1="20" y1="8" x2="20" y2="14"></line><line x1="23" y1="11" x2="17" y2="11"></line></svg>
                <h4 style="font-size: 16px; font-weight: 700; color: var(--primary-green-dark); margin: 0;">Register New System Administrator</h4>
            </div>

            <asp:ValidationSummary 
                ID="valSummaryAdmin" 
                runat="server" 
                ValidationGroup="AddAdminGroup" 
                CssClass="validation-summary" 
                HeaderText="Please fix the following admin registration errors:" />

            <div class="admin-fields-row">
                <div class="form-group">
                    <asp:Label ID="lblAdminFullName" runat="server" AssociatedControlID="txtAdminFullName" CssClass="form-label">Admin Full Name</asp:Label>
                    <asp:TextBox ID="txtAdminFullName" runat="server" CssClass="form-control" placeholder="e.g. Ramesh Patel" />
                    <asp:RequiredFieldValidator 
                        ID="rfvAdminFullName" 
                        runat="server" 
                        ControlToValidate="txtAdminFullName" 
                        ErrorMessage="Admin full name is required." 
                        CssClass="validation-error" 
                        Display="Dynamic" 
                        ValidationGroup="AddAdminGroup" />
                </div>

                <div class="form-group">
                    <asp:Label ID="lblAdminEmail" runat="server" AssociatedControlID="txtAdminEmail" CssClass="form-label">Email Address (Login Username)</asp:Label>
                    <asp:TextBox ID="txtAdminEmail" runat="server" CssClass="form-control" placeholder="e.g. ramesh.admin@agriyard.com" />
                    <asp:RequiredFieldValidator 
                        ID="rfvAdminEmail" 
                        runat="server" 
                        ControlToValidate="txtAdminEmail" 
                        ErrorMessage="Email is required." 
                        CssClass="validation-error" 
                        Display="Dynamic" 
                        ValidationGroup="AddAdminGroup" />
                </div>
            </div>

            <div class="admin-fields-row">
                <div class="form-group">
                    <asp:Label ID="lblAdminMobile" runat="server" AssociatedControlID="txtAdminMobile" CssClass="form-label">Mobile Number</asp:Label>
                    <asp:TextBox ID="txtAdminMobile" runat="server" CssClass="form-control" placeholder="e.g. +91 98765 12345" />
                    <asp:RequiredFieldValidator 
                        ID="rfvAdminMobile" 
                        runat="server" 
                        ControlToValidate="txtAdminMobile" 
                        ErrorMessage="Mobile number is required." 
                        CssClass="validation-error" 
                        Display="Dynamic" 
                        ValidationGroup="AddAdminGroup" />
                </div>

                <div class="form-group">
                    <asp:Label ID="lblAdminPassword" runat="server" AssociatedControlID="txtAdminPassword" CssClass="form-label">Secure Password</asp:Label>
                    <asp:TextBox ID="txtAdminPassword" runat="server" CssClass="form-control" TextMode="Password" placeholder="Minimum 6 characters" />
                    <asp:RequiredFieldValidator 
                        ID="rfvAdminPassword" 
                        runat="server" 
                        ControlToValidate="txtAdminPassword" 
                        ErrorMessage="Password is required." 
                        CssClass="validation-error" 
                        Display="Dynamic" 
                        ValidationGroup="AddAdminGroup" />
                </div>
            </div>

            <div style="display: flex; gap: 12px; margin-top: 10px;">
                <asp:Button 
                    ID="btnCreateAdmin" 
                    runat="server" 
                    Text="Create Administrator" 
                    CssClass="btn btn-primary" 
                    ValidationGroup="AddAdminGroup" 
                    OnClick="btnCreateAdmin_Click" />

                <asp:Button 
                    ID="btnCancelAddAdmin" 
                    runat="server" 
                    Text="Cancel" 
                    CssClass="btn btn-outline" 
                    OnClick="btnCancelAddAdmin_Click" />
            </div>
        </asp:Panel>

        <%-- Expandable Broadcast Alert Form --%>
        <asp:Panel ID="pnlBroadcastForm" runat="server" Visible="false" Style="background-color: #f7faf7; border: 1px solid #dbe6db; border-radius: 12px; padding: 20px; margin-bottom: 24px; margin-top: 16px;">
            <h4 style="font-size: 16px; font-weight: 700; color: var(--primary-green-dark); margin-bottom: 14px;">Create Broadcast Announcement</h4>

            <asp:ValidationSummary 
                ID="valSummaryAlert" 
                runat="server" 
                ValidationGroup="AlertGroup" 
                CssClass="validation-summary" 
                HeaderText="Please fix the following:" />

            <div class="admin-fields-row">
                <div class="form-group">
                    <asp:Label ID="lblAlertTitle" runat="server" AssociatedControlID="txtAlertTitle" CssClass="form-label">
                        Alert Title
                    </asp:Label>
                    <asp:TextBox ID="txtAlertTitle" runat="server" CssClass="form-control" placeholder="e.g. Groundnut Auction Schedule Update" />
                    <asp:RequiredFieldValidator 
                        ID="rfvAlertTitle" 
                        runat="server" 
                        ControlToValidate="txtAlertTitle" 
                        ErrorMessage="Alert title is required." 
                        CssClass="validation-error" 
                        Display="Dynamic" 
                        ValidationGroup="AlertGroup" />
                </div>

                <div class="form-group">
                    <asp:Label ID="lblTargetAudience" runat="server" AssociatedControlID="ddlTargetAudience" CssClass="form-label">
                        Target Audience
                    </asp:Label>
                    <asp:DropDownList ID="ddlTargetAudience" runat="server" CssClass="form-control">
                        <asp:ListItem Value="All" Selected="True">All Farmers &amp; Traders</asp:ListItem>
                        <asp:ListItem Value="Farmers">Farmers Only</asp:ListItem>
                        <asp:ListItem Value="Traders">Traders Only</asp:ListItem>
                        <asp:ListItem Value="ShopOwners">Shop Owners Only</asp:ListItem>
                    </asp:DropDownList>
                </div>
            </div>

            <div class="form-group">
                <asp:Label ID="lblAlertMsg" runat="server" AssociatedControlID="txtAlertMsg" CssClass="form-label">
                    Message Body
                </asp:Label>
                <asp:TextBox ID="txtAlertMsg" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" placeholder="Enter broadcast message text..." />
                <asp:RequiredFieldValidator 
                    ID="rfvAlertMsg" 
                    runat="server" 
                    ControlToValidate="txtAlertMsg" 
                    ErrorMessage="Message body is required." 
                    CssClass="validation-error" 
                    Display="Dynamic" 
                    ValidationGroup="AlertGroup" />
            </div>

            <div style="display: flex; gap: 12px;">
                <asp:Button 
                    ID="btnSendBroadcast" 
                    runat="server" 
                    Text="Send Broadcast" 
                    CssClass="btn btn-primary" 
                    ValidationGroup="AlertGroup" 
                    OnClick="btnSendBroadcast_Click" />

                <asp:Button 
                    ID="btnCancelBroadcast" 
                    runat="server" 
                    Text="Cancel" 
                    CssClass="btn btn-outline" 
                    OnClick="btnCancelBroadcast_Click" />
            </div>
        </asp:Panel>

        <%-- Registered App Users Table (Matching Page 19 Table) --%>
        <div style="display: flex; justify-content: space-between; align-items: center; margin-bottom: 12px; margin-top: 24px;">
            <h3 style="font-size: 18px; font-weight: 700; color: var(--primary-green-dark); margin: 0;">Registered App Users</h3>
            <span style="font-size: 13px; color: #607560; background: #eaf2ea; padding: 4px 14px; border-radius: 20px; font-weight: 700;"><asp:Literal ID="litUsersCount" runat="server">20</asp:Literal> active users</span>
        </div>

        <div style="background: #ffffff; border: 1px solid #dbe6db; border-radius: 12px; overflow: hidden; box-shadow: 0 2px 6px rgba(0,0,0,0.02); margin-bottom: 28px;">
            <table class="agri-table" style="margin: 0; width: 100%;">
                <thead>
                    <tr style="background: #eef6ee; border-bottom: 2px solid #d4e3d4;">
                        <th style="padding: 14px 18px; color: var(--primary-green-dark); font-weight: 700; font-size: 13px;">User Name</th>
                        <th style="padding: 14px 18px; color: var(--primary-green-dark); font-weight: 700; font-size: 13px;">Email / Login</th>
                        <th style="padding: 14px 18px; color: var(--primary-green-dark); font-weight: 700; font-size: 13px;">Mobile Number</th>
                        <th style="padding: 14px 18px; color: var(--primary-green-dark); font-weight: 700; font-size: 13px;">Role</th>
                        <th style="padding: 14px 18px; color: var(--primary-green-dark); font-weight: 700; font-size: 13px; text-align: center;">Status</th>
                    </tr>
                </thead>
                <tbody>
                    <asp:Repeater ID="rptRegisteredUsers" runat="server" OnItemCommand="rptRegisteredUsers_ItemCommand">
                        <ItemTemplate>
                            <tr style="border-bottom: 1px solid #eef3ee; transition: background 0.15s ease;">
                                <td style="padding: 14px 18px; font-weight: 700; color: var(--primary-green-dark);">
                                    <%# Eval("FullName") %>
                                </td>
                                <td style="padding: 14px 18px; color: var(--primary-green); font-family: monospace; font-size: 13.5px;"><%# Eval("Email") %></td>
                                <td style="padding: 14px 18px; color: #556b55; font-family: monospace; font-size: 13px;"><%# Eval("MobileNumber") %></td>
                                <td style="padding: 14px 18px;">
                                    <span style='display: inline-block; padding: 4px 12px; border-radius: 20px; font-size: 12px; font-weight: 700; background: <%# Eval("Role").ToString() == "Admin" ? "var(--primary-green-tint)" : (Eval("Role").ToString() == "Trader" ? "#e3f2fd" : (Eval("Role").ToString() == "Shop Owner" ? "#fff3e0" : "#f1f8e9")) %>; color: <%# Eval("Role").ToString() == "Admin" ? "var(--primary-green-dark)" : (Eval("Role").ToString() == "Trader" ? "#1565c0" : (Eval("Role").ToString() == "Shop Owner" ? "#e65100" : "var(--primary-green)")) %>; border: 1px solid <%# Eval("Role").ToString() == "Admin" ? "var(--primary-border)" : (Eval("Role").ToString() == "Trader" ? "#90caf9" : (Eval("Role").ToString() == "Shop Owner" ? "#ffcc80" : "var(--primary-border)")) %>;'>
                                        <%# Eval("Role") %>
                                    </span>
                                </td>
                                <td style="padding: 14px 18px; text-align: center;">
                                    <asp:LinkButton 
                                        ID="btnToggleUserStatus" 
                                        runat="server" 
                                        CommandName="ToggleStatus" 
                                        CommandArgument='<%# Eval("UserId") %>'
                                        Style='<%# "display: inline-block; padding: 4px 12px; border-radius: 20px; font-size: 12px; font-weight: 700; text-decoration: none; cursor: pointer; background: " + (Eval("Status").ToString() == "Active" ? "var(--primary-green-tint); color: var(--primary-green); border: 1px solid var(--primary-border);" : "#ffebee; color: #c62828; border: 1px solid #ef9a9a;") %>'
                                        ToolTip="Click to toggle Active / Blocked">
                                        <%# Eval("Status") %>
                                    </asp:LinkButton>
                                </td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
                </tbody>
            </table>
        </div>

        <%-- Active Broadcast Announcements Section --%>
        <div style="margin-top: 36px; padding-top: 24px; border-top: 1px solid #f0f4f0;">
            <div style="display: flex; justify-content: space-between; align-items: center; margin-bottom: 16px;">
                <h3 style="font-size: 18px; font-weight: 700; color: #1a271a; margin: 0;">
                    Live Broadcast Announcements (<asp:Literal ID="litAlertsCount" runat="server">0</asp:Literal>)
                </h3>
                <span style="font-size: 12px; color: var(--primary-green); font-weight: 600;">Displayed to farmers on Home Dashboard</span>
            </div>

            <asp:Repeater ID="rptActiveAlerts" runat="server" OnItemCommand="rptActiveAlerts_ItemCommand">
                <ItemTemplate>
                    <div class="admin-item-row-card">
                        <div class="admin-item-left">
                            <div class="admin-item-icon">
                                <svg width="22" height="22" viewBox="0 0 24 24" fill="none" stroke="var(--primary-green)" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
                                    <path d="M18 8A6 6 0 0 0 6 8c0 7-3 9-3 9h18s-3-2-3-9"></path>
                                    <path d="M13.73 21a2 2 0 0 1-3.46 0"></path>
                                </svg>
                            </div>
                            <div>
                                <h4 class="admin-item-name"><%# Eval("Title") %> <span style="font-size: 12px; font-weight: normal; color: #6b7280;">&bull; Target: <%# Eval("TargetAudience") %></span></h4>
                                <p class="admin-item-meta"><%# Eval("Message") %> &bull; <%# Eval("DatePosted") %></p>
                            </div>
                        </div>
                        <div class="admin-item-actions">
                            <asp:LinkButton 
                                ID="btnDeleteAlert" 
                                runat="server" 
                                CommandName="DeleteAlert" 
                                CommandArgument='<%# Eval("AlertId") %>' 
                                CssClass="btn-icon-action delete-icon" 
                                ToolTip="Delete Alert"
                                OnClientClick="return confirm('Remove this broadcast announcement?');">
                                <svg width="15" height="15" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><polyline points="3 6 5 6 21 6"></polyline><path d="M19 6v14a2 2 0 0 1-2 2H7a2 2 0 0 1-2-2V6m3 0V4a2 2 0 0 1 2-2h4a2 2 0 0 1 2 2v2"></path></svg>
                            </asp:LinkButton>
                        </div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>
    </div>
</asp:Content>

