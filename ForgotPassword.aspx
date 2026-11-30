<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ForgotPassword.aspx.cs" Inherits="AgriYard.ForgotPassword" %>
<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Forgot Password - AgriYard</title>

    <%-- Stylesheets --%>
    <link rel="stylesheet" href="~/Content/site.css" />
    <link rel="stylesheet" href="~/Content/auth.css" />
    <link rel="stylesheet" href="~/Content/validation.css" />
    <style id="dynamic-forgot-theme-style">
        <%= AgriYard.Data.ThemeHelper.GetDynamicThemeCss() %>
    </style>
</head>
<body class="auth-page-wrapper">
    <form id="forgotForm" runat="server">
        <%-- Top Navigation Bar matching Page 2 of Figma PDF --%>
        <header class="auth-header">
            <a href="<%= ResolveUrl("~/Default.aspx") %>" class="auth-header-brand">
                AgriYard
            </a>
            <a href="<%= ResolveUrl("~/Login.aspx") %>" class="auth-back-link">
                &lt; Back to Login
            </a>
        </header>

        <%-- Centered Forgot Password Card --%>
        <main class="auth-main">
            <div class="auth-card" style="max-width: 440px;">
                <%-- Circular Green Lock Icon Badge --%>
                <div class="auth-icon-badge">
                    <img src="<%= ResolveUrl("~/Images/lock_icon.svg") %>" alt="Lock Security Icon" />
                </div>

                <h1 class="auth-title">Forgot Password</h1>
                <h2 style="font-size: 17px; font-weight: 700; color: #1e291e; margin-bottom: 8px;">Reset Your Password</h2>
                <p class="auth-description">
                    Enter your registered email or mobile number.<br />
                    We will send a 6-digit OTP verification code.
                </p>

                <%-- Informational Result Message --%>
                <asp:Panel ID="pnlForgotNotice" runat="server" Visible="false" CssClass="demo-success-banner" Style="margin-bottom: 18px; text-align: left;">
                    <asp:Literal ID="litForgotNotice" runat="server" />
                </asp:Panel>

                <asp:Panel ID="pnlForgotError" runat="server" Visible="false" CssClass="validation-summary" Style="margin-bottom: 18px; text-align: left;">
                    <asp:Literal ID="litForgotError" runat="server" />
                </asp:Panel>

                <%-- STEP 1: Enter Email / Mobile --%>
                <asp:Panel ID="pnlStep1" runat="server">
                    <asp:ValidationSummary 
                        ID="valSummaryForgot" 
                        runat="server" 
                        ValidationGroup="ForgotGroup"
                        CssClass="validation-summary" 
                        HeaderText="Please fix the following:" 
                        DisplayMode="BulletList" />

                    <div class="form-group" style="text-align: left;">
                        <asp:Label ID="lblIdentifier" runat="server" AssociatedControlID="txtIdentifier" CssClass="form-label">
                            Registered Email or Mobile Number
                        </asp:Label>
                        <asp:TextBox 
                            ID="txtIdentifier" 
                            runat="server" 
                            CssClass="form-control" 
                            placeholder="e.g. dhyey241@gmail.com" />

                        <asp:RequiredFieldValidator 
                            ID="rfvIdentifier" 
                            runat="server" 
                            ControlToValidate="txtIdentifier" 
                            ErrorMessage="Email or mobile number is required." 
                            CssClass="validation-error" 
                            Display="Dynamic" 
                            ValidationGroup="ForgotGroup" />
                    </div>

                    <asp:Button 
                        ID="btnSendReset" 
                        runat="server" 
                        Text="Send Verification OTP" 
                        CssClass="auth-submit-btn" 
                        ValidationGroup="ForgotGroup" 
                        OnClick="btnSendReset_Click" />
                </asp:Panel>

                <%-- STEP 2: Verify OTP & Enter New Password --%>
                <asp:Panel ID="pnlStep2Otp" runat="server" Visible="false">
                    <asp:HiddenField ID="hfVerifiedUserEmail" runat="server" />
                    <asp:HiddenField ID="hfGeneratedOtp" runat="server" />

                    <div class="form-group" style="text-align: left; margin-bottom: 14px;">
                        <asp:Label ID="lblOtpInput" runat="server" AssociatedControlID="txtOtpInput" CssClass="form-label">
                            Enter 6-Digit OTP Received on Email
                        </asp:Label>
                        <asp:TextBox 
                            ID="txtOtpInput" 
                            runat="server" 
                            CssClass="form-control" 
                            placeholder="e.g. 742918" 
                            MaxLength="6" 
                            Style="font-size: 18px; letter-spacing: 4px; text-align: center; font-weight: 700;" />
                        <asp:RequiredFieldValidator 
                            ID="rfvOtpInput" 
                            runat="server" 
                            ControlToValidate="txtOtpInput" 
                            ErrorMessage="Please enter the 6-digit OTP." 
                            CssClass="validation-error" 
                            Display="Dynamic" 
                            ValidationGroup="ResetPasswordGroup" />
                    </div>

                    <div class="form-group" style="text-align: left; margin-bottom: 14px;">
                        <asp:Label ID="lblNewPassword" runat="server" AssociatedControlID="txtNewPassword" CssClass="form-label">
                            Set New Password
                        </asp:Label>
                        <asp:TextBox 
                            ID="txtNewPassword" 
                            runat="server" 
                            CssClass="form-control" 
                            TextMode="Password" 
                            placeholder="Enter new secure password" />
                        <asp:RequiredFieldValidator 
                            ID="rfvNewPassword" 
                            runat="server" 
                            ControlToValidate="txtNewPassword" 
                            ErrorMessage="New password is required." 
                            CssClass="validation-error" 
                            Display="Dynamic" 
                            ValidationGroup="ResetPasswordGroup" />
                    </div>

                    <div class="form-group" style="text-align: left; margin-bottom: 20px;">
                        <asp:Label ID="lblConfirmPassword" runat="server" AssociatedControlID="txtConfirmPassword" CssClass="form-label">
                            Confirm New Password
                        </asp:Label>
                        <asp:TextBox 
                            ID="txtConfirmPassword" 
                            runat="server" 
                            CssClass="form-control" 
                            TextMode="Password" 
                            placeholder="Re-enter new password" />
                        <asp:RequiredFieldValidator 
                            ID="rfvConfirmPassword" 
                            runat="server" 
                            ControlToValidate="txtConfirmPassword" 
                            ErrorMessage="Confirm password is required." 
                            CssClass="validation-error" 
                            Display="Dynamic" 
                            ValidationGroup="ResetPasswordGroup" />
                        <asp:CompareValidator 
                            ID="cvPasswordMatch" 
                            runat="server" 
                            ControlToValidate="txtConfirmPassword" 
                            ControlToCompare="txtNewPassword" 
                            ErrorMessage="Passwords do not match." 
                            CssClass="validation-error" 
                            Display="Dynamic" 
                            ValidationGroup="ResetPasswordGroup" />
                    </div>

                    <asp:Button 
                        ID="btnVerifyAndReset" 
                        runat="server" 
                        Text="Verify OTP &amp; Reset Password" 
                        CssClass="auth-submit-btn" 
                        ValidationGroup="ResetPasswordGroup" 
                        OnClick="btnVerifyAndReset_Click" />
                </asp:Panel>

                <%-- STEP 3: Success Completed Panel --%>
                <asp:Panel ID="pnlStep3Success" runat="server" Visible="false">
                    <div style="margin: 20px 0;">
                        <a href="<%= ResolveUrl("~/Login.aspx") %>" class="auth-submit-btn" style="display: block; text-decoration: none; line-height: 44px; text-align: center;">
                            Login with New Password &rarr;
                        </a>
                    </div>
                </asp:Panel>

                <%-- Bottom Back to Login Link --%>
                <div class="auth-footer-link" style="margin-top: 20px;">
                    <a href="<%= ResolveUrl("~/Login.aspx") %>">&lt; Back to Login</a>
                </div>
            </div>
        </main>
    </form>
</body>
</html>
