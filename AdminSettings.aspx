<%@ Page Title="Admin Settings" Language="C#" MasterPageFile="~/Admin.Master" AutoEventWireup="true" CodeBehind="AdminSettings.aspx.cs" Inherits="AgriYard.AdminSettings" %>

<asp:Content ID="AdminHead1" ContentPlaceHolderID="AdminHeadContent" runat="server">
</asp:Content>

<asp:Content ID="AdminMain1" ContentPlaceHolderID="AdminMainContent" runat="server">
    <%-- Page Heading (Matching Page 20 of Figma PDF) --%>
    <h1 class="admin-page-title">Settings</h1>

    <%-- Feedback Banner --%>
    <asp:Panel ID="pnlSettingsNotice" runat="server" Visible="false" CssClass="demo-success-banner">
        <asp:Literal ID="litSettingsNotice" runat="server" />
    </asp:Panel>

    <%-- Settings Card Container --%>
    <div class="admin-settings-card">
        <div class="admin-settings-list">
            <%-- Row 0: Website Theme & Brand Color (100% Dynamic Color Engine) --%>
            <div id="btnOpenThemeRow" class="admin-settings-row" onclick="toggleThemePanel()" style="cursor: pointer; user-select: none;">
                <div style="display: flex; align-items: center; gap: 10px;">
                    <span style="display: inline-block; width: 20px; height: 20px; border-radius: 50%; background: var(--primary-green); border: 2px solid #ffffff; box-shadow: 0 2px 6px rgba(0,0,0,0.25);"></span>
                    <span style="font-weight: 700; color: #1e293b;">Website Theme &amp; Brand Color (100% Dynamic Theme)</span>
                </div>
                <div style="display: flex; align-items: center; gap: 8px;">
                    <span class="admin-version-tag" style="background: var(--primary-green-tint); color: var(--primary-green-dark); font-weight: 800; border: 1.5px solid var(--primary-border); padding: 4px 10px; border-radius: 6px;">
                        <asp:Literal ID="litActiveThemeColorDisplay" runat="server" />
                    </span>
                    <svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="#90a4ae" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round"><polyline points="9 18 15 12 9 6"></polyline></svg>
                </div>
            </div>

            <%-- Inline Expandable Theme Customizer Panel (Instant JS Toggle) --%>
            <div id="pnlThemeFormDiv" style="display: none; padding: 20px; background: #ffffff; border: 2px solid var(--primary-border); border-radius: 12px; margin: 12px 0; box-shadow: 0 4px 16px rgba(0,0,0,0.06);">
                <div style="display: flex; justify-content: space-between; align-items: center; margin-bottom: 14px; border-bottom: 1.5px solid #e2e8f0; padding-bottom: 10px;">
                    <div>
                        <h4 style="font-size: 16px; font-weight: 800; color: var(--primary-green-dark); margin: 0 0 4px 0;">🎨 100% Dynamic Theme &amp; Color Customizer</h4>
                        <p style="font-size: 12.5px; color: #64748b; margin: 0;">Select a preset or pick any custom color. Changes apply instantly across the entire website (User &amp; Admin).</p>
                    </div>
                    <div id="liveColorPreviewBox" style="display: flex; align-items: center; gap: 8px; padding: 6px 14px; border-radius: 8px; background: var(--primary-green-tint); border: 1px solid var(--primary-border);">
                        <span id="previewDot" style="width: 16px; height: 16px; border-radius: 50%; background: var(--primary-green); display: inline-block;"></span>
                        <strong id="previewHex" style="font-size: 13px; font-family: monospace; color: var(--primary-green-dark);"><asp:Literal ID="litCurrentHexDisplay" runat="server" /></strong>
                    </div>
                </div>

                <%-- Quick Preset Palettes --%>
                <div style="margin-bottom: 16px;">
                    <label style="display: block; font-size: 12px; font-weight: 700; color: #475569; text-transform: uppercase; letter-spacing: 0.5px; margin-bottom: 8px;">1-Click Popular Preset Palettes:</label>
                    <div style="display: grid; grid-template-columns: repeat(auto-fill, minmax(130px, 1fr)); gap: 10px;">
                        <button type="button" onclick="selectPresetTheme('#2e7d32', 'Emerald Green')" style="cursor: pointer; display: flex; align-items: center; gap: 8px; padding: 8px 12px; border: 1.5px solid #2e7d32; border-radius: 8px; background: #f0fdf4; text-align: left; transition: all 0.2s;">
                            <span style="width: 18px; height: 18px; border-radius: 50%; background: #2e7d32; display: inline-block; flex-shrink: 0;"></span>
                            <div><strong style="display: block; font-size: 11.5px; color: #166534;">Green (Agri)</strong><span style="font-size: 10px; color: #65a30d;">#2e7d32</span></div>
                        </button>
                        <button type="button" onclick="selectPresetTheme('#1976d2', 'Ocean Blue')" style="cursor: pointer; display: flex; align-items: center; gap: 8px; padding: 8px 12px; border: 1.5px solid #1976d2; border-radius: 8px; background: #eff6ff; text-align: left; transition: all 0.2s;">
                            <span style="width: 18px; height: 18px; border-radius: 50%; background: #1976d2; display: inline-block; flex-shrink: 0;"></span>
                            <div><strong style="display: block; font-size: 11.5px; color: #1e40af;">Ocean Blue</strong><span style="font-size: 10px; color: #3b82f6;">#1976d2</span></div>
                        </button>
                        <button type="button" onclick="selectPresetTheme('#f57c00', 'Harvest Amber')" style="cursor: pointer; display: flex; align-items: center; gap: 8px; padding: 8px 12px; border: 1.5px solid #f57c00; border-radius: 8px; background: #fffbeb; text-align: left; transition: all 0.2s;">
                            <span style="width: 18px; height: 18px; border-radius: 50%; background: #f57c00; display: inline-block; flex-shrink: 0;"></span>
                            <div><strong style="display: block; font-size: 11.5px; color: #b45309;">Harvest Amber</strong><span style="font-size: 10px; color: #d97706;">#f57c00</span></div>
                        </button>
                        <button type="button" onclick="selectPresetTheme('#7b1fa2', 'Royal Purple')" style="cursor: pointer; display: flex; align-items: center; gap: 8px; padding: 8px 12px; border: 1.5px solid #7b1fa2; border-radius: 8px; background: #faf5ff; text-align: left; transition: all 0.2s;">
                            <span style="width: 18px; height: 18px; border-radius: 50%; background: #7b1fa2; display: inline-block; flex-shrink: 0;"></span>
                            <div><strong style="display: block; font-size: 11.5px; color: #6b21a8;">Royal Purple</strong><span style="font-size: 10px; color: #9333ea;">#7b1fa2</span></div>
                        </button>
                        <button type="button" onclick="selectPresetTheme('#00796b', 'Teal Nature')" style="cursor: pointer; display: flex; align-items: center; gap: 8px; padding: 8px 12px; border: 1.5px solid #00796b; border-radius: 8px; background: #f0fdfa; text-align: left; transition: all 0.2s;">
                            <span style="width: 18px; height: 18px; border-radius: 50%; background: #00796b; display: inline-block; flex-shrink: 0;"></span>
                            <div><strong style="display: block; font-size: 11.5px; color: #115e59;">Teal Nature</strong><span style="font-size: 10px; color: #0d9488;">#00796b</span></div>
                        </button>
                        <button type="button" onclick="selectPresetTheme('#c2185b', 'Crimson Ruby')" style="cursor: pointer; display: flex; align-items: center; gap: 8px; padding: 8px 12px; border: 1.5px solid #c2185b; border-radius: 8px; background: #fff1f2; text-align: left; transition: all 0.2s;">
                            <span style="width: 18px; height: 18px; border-radius: 50%; background: #c2185b; display: inline-block; flex-shrink: 0;"></span>
                            <div><strong style="display: block; font-size: 11.5px; color: #9f1239;">Crimson Ruby</strong><span style="font-size: 10px; color: #e11d48;">#c2185b</span></div>
                        </button>
                    </div>
                </div>

                <%-- Custom Hex / Native Picker Row --%>
                <div style="display: flex; align-items: flex-end; gap: 14px; background: #f8fafc; padding: 14px; border-radius: 8px; border: 1px solid #e2e8f0; margin-bottom: 16px;">
                    <div style="flex: 1;">
                        <label style="display: block; font-size: 12px; font-weight: 700; color: #475569; margin-bottom: 6px;">Custom Color Hex Code:</label>
                        <div style="display: flex; gap: 8px; align-items: center;">
                            <input type="color" id="nativeColorPicker" oninput="onNativePickerInput(this.value)" style="width: 44px; height: 42px; border-radius: 8px; border: 1px solid #cbd5e1; cursor: pointer; padding: 2px;" />
                            <asp:TextBox ID="txtThemeColorHex" runat="server" ClientIDMode="Static" CssClass="form-control" Style="font-family: monospace; font-size: 14px; font-weight: 700; text-transform: uppercase;" onkeyup="onHexTextKeyup(this.value)" placeholder="#2E7D32" />
                        </div>
                    </div>
                    <div style="font-size: 11px; color: #64748b; line-height: 1.4; max-width: 240px;">
                        💡 Tip: Moving the color picker shows a <strong>real-time live preview</strong> on this page immediately!
                    </div>
                </div>

                <%-- Action Buttons --%>
                <div style="display: flex; gap: 10px; align-items: center;">
                    <asp:Button ID="btnSaveThemeColor" runat="server" Text="Save &amp; Apply Theme Everywhere" CssClass="btn btn-primary" Style="padding: 10px 20px; font-weight: 700;" OnClick="btnSaveThemeColor_Click" />
                    <asp:Button ID="btnResetThemeDefault" runat="server" Text="Reset to Default Green" CssClass="btn btn-outline" Style="padding: 10px 16px;" OnClick="btnResetThemeDefault_Click" />
                    <button type="button" class="btn btn-outline" style="padding: 10px 16px;" onclick="toggleThemePanel()">Close</button>
                </div>
            </div>

            <script type="text/javascript">
                function toggleThemePanel() {
                    var pnl = document.getElementById("pnlThemeFormDiv");
                    if (pnl) {
                        pnl.style.display = (pnl.style.display === "none" || pnl.style.display === "") ? "block" : "none";
                    }
                }

                function selectPresetTheme(hex, name) {
                    var txt = document.getElementById("txtThemeColorHex");
                    var picker = document.getElementById("nativeColorPicker");
                    if (txt) txt.value = hex.toUpperCase();
                    if (picker) picker.value = hex;
                    applyLiveThemePreview(hex);
                }

                function onNativePickerInput(hex) {
                    var txt = document.getElementById("txtThemeColorHex");
                    if (txt) txt.value = hex.toUpperCase();
                    applyLiveThemePreview(hex);
                }

                function onHexTextKeyup(hex) {
                    if (hex && hex.length === 7 && hex.charAt(0) === '#') {
                        var picker = document.getElementById("nativeColorPicker");
                        if (picker) picker.value = hex;
                        applyLiveThemePreview(hex);
                    }
                }

                function applyLiveThemePreview(hex) {
                    if (!hex || hex.length < 4) return;
                    document.documentElement.style.setProperty('--primary-green', hex);
                    document.documentElement.style.setProperty('--primary-color', hex);
                    document.documentElement.style.setProperty('--primary', hex);
                    var dot = document.getElementById("previewDot");
                    var hexDisp = document.getElementById("previewHex");
                    if (dot) dot.style.background = hex;
                    if (hexDisp) hexDisp.innerText = hex.toUpperCase();
                }

                window.addEventListener("DOMContentLoaded", function () {
                    var txt = document.getElementById("txtThemeColorHex");
                    var picker = document.getElementById("nativeColorPicker");
                    if (txt && picker && txt.value) {
                        picker.value = txt.value;
                    }
                });
            </script>

            <%-- Row 1: Change Admin Password --%>
            <asp:LinkButton ID="btnOpenPasswordModal" runat="server" CssClass="admin-settings-row" OnClick="btnOpenPasswordModal_Click">
                <span>Change Admin Password</span>
                <span>
                    <svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="#90a4ae" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round"><polyline points="9 18 15 12 9 6"></polyline></svg>
                </span>
            </asp:LinkButton>

            <%-- Inline Expandable Password Form --%>
            <asp:Panel ID="pnlAdminPasswordForm" runat="server" Visible="false" Style="padding: 16px; background-color: #f7faf7; border-radius: 8px; margin: 10px 0;">
                <h4 style="font-size: 15px; font-weight: 700; color: var(--primary-green-dark); margin-bottom: 12px;">Update Admin Password</h4>
                <asp:ValidationSummary ID="valSummaryAdminPass" runat="server" ValidationGroup="AdminPassGroup" CssClass="validation-summary" />
                
                <div class="form-group">
                    <asp:Label ID="lblAdminNewPass" runat="server" CssClass="form-label">New Admin Password</asp:Label>
                    <asp:TextBox ID="txtAdminNewPass" runat="server" CssClass="form-control" TextMode="Password" />
                    <asp:RequiredFieldValidator ID="rfvAdminNewPass" runat="server" ControlToValidate="txtAdminNewPass" ErrorMessage="New password is required." CssClass="validation-error" ValidationGroup="AdminPassGroup" />
                </div>
                <div class="form-group">
                    <asp:Label ID="lblAdminConfirmPass" runat="server" CssClass="form-label">Confirm Admin Password</asp:Label>
                    <asp:TextBox ID="txtAdminConfirmPass" runat="server" CssClass="form-control" TextMode="Password" />
                    <asp:RequiredFieldValidator ID="rfvAdminConfirmPass" runat="server" ControlToValidate="txtAdminConfirmPass" ErrorMessage="Confirm password is required." CssClass="validation-error" ValidationGroup="AdminPassGroup" />
                    <asp:CompareValidator ID="cvAdminPass" runat="server" ControlToValidate="txtAdminConfirmPass" ControlToCompare="txtAdminNewPass" Operator="Equal" ErrorMessage="Passwords do not match." CssClass="validation-error" ValidationGroup="AdminPassGroup" />
                </div>
                <div style="display: flex; gap: 10px;">
                    <asp:Button ID="btnSaveAdminPass" runat="server" Text="Update Password" CssClass="btn btn-primary" ValidationGroup="AdminPassGroup" OnClick="btnSaveAdminPass_Click" />
                    <asp:Button ID="btnCancelAdminPass" runat="server" Text="Cancel" CssClass="btn btn-outline" OnClick="btnCancelAdminPass_Click" />
                </div>
            </asp:Panel>

            <%-- Row 2: Update Helpline Number --%>
            <asp:LinkButton ID="btnOpenHelplineModal" runat="server" CssClass="admin-settings-row" OnClick="btnOpenHelplineModal_Click">
                <span>Update Helpline Number</span>
                <span>
                    <svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="#90a4ae" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round"><polyline points="9 18 15 12 9 6"></polyline></svg>
                </span>
            </asp:LinkButton>

            <%-- Inline Expandable Helpline Form --%>
            <asp:Panel ID="pnlHelplineForm" runat="server" Visible="false" Style="padding: 16px; background-color: #f7faf7; border-radius: 8px; margin: 10px 0;">
                <h4 style="font-size: 15px; font-weight: 700; color: var(--primary-green-dark); margin-bottom: 12px;">Update Support Helpline</h4>
                <div class="form-group">
                    <asp:Label ID="lblHelplinePhone" runat="server" CssClass="form-label">Helpline Phone Number</asp:Label>
                    <asp:TextBox ID="txtHelplinePhone" runat="server" CssClass="form-control" Text="+91 8238930700" />
                    <asp:RequiredFieldValidator ID="rfvHelpline" runat="server" ControlToValidate="txtHelplinePhone" ErrorMessage="Phone number is required." CssClass="validation-error" ValidationGroup="HelplineGroup" />
                </div>
                <div style="display: flex; gap: 10px;">
                    <asp:Button ID="btnSaveHelpline" runat="server" Text="Save Helpline" CssClass="btn btn-primary" ValidationGroup="HelplineGroup" OnClick="btnSaveHelpline_Click" />
                    <asp:Button ID="btnCancelHelpline" runat="server" Text="Cancel" CssClass="btn btn-outline" OnClick="btnCancelHelpline_Click" />
                </div>
            </asp:Panel>

            <%-- Row 3: Edit Privacy & Terms --%>
            <a href="<%= ResolveUrl("~/HelpSupport.aspx") %>" class="admin-settings-row">
                <span>Edit Privacy &amp; Terms</span>
                <span>
                    <svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="#90a4ae" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round"><polyline points="9 18 15 12 9 6"></polyline></svg>
                </span>
            </a>

            <%-- Row 4: Force App Update / Version --%>
            <div class="admin-settings-row">
                <span>Force App Update / Version</span>
                <div style="display: flex; align-items: center; gap: 8px;">
                    <span class="admin-version-tag">v1.0.0</span>
                    <svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="#90a4ae" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round"><polyline points="9 18 15 12 9 6"></polyline></svg>
                </div>
            </div>
        </div>
    </div>

    <%-- Logout from Admin (Red Outline Button) --%>
    <asp:LinkButton 
        ID="btnLogoutAdmin" 
        runat="server" 
        CssClass="btn btn-danger-outline btn-block" 
        Style="padding: 14px;" 
        OnClick="btnLogoutAdmin_Click">
        Logout from Admin
    </asp:LinkButton>
</asp:Content>

