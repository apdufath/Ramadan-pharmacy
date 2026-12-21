<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="RamadaanClinicManagementSystem.Account.Login" %>

<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Sign In - Ramadaan Clinic Management System</title>

    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css" rel="stylesheet" />

    <style>
        html, body {
            min-height: 100%;
            margin: 0;
            font-family: -apple-system, BlinkMacSystemFont, "SF Pro Display", "Segoe UI", Roboto, sans-serif;
            color: #0f172a;
            background:
                radial-gradient(circle at 15% 18%, rgba(2, 132, 199, 0.24), transparent 40%),
                radial-gradient(circle at 85% 22%, rgba(12, 43, 74, 0.20), transparent 42%),
                radial-gradient(circle at 50% 90%, rgba(14, 165, 233, 0.16), transparent 45%),
                linear-gradient(150deg, #cddff0 0%, #e1eef9 50%, #c8dcef 100%);
            background-attachment: fixed;
            display: flex;
            align-items: center;
            justify-content: center;
            padding: 1.5rem 1rem;
        }

        .rcms-login-wrap {
            width: 100%;
            max-width: 430px;
            animation: rcmsLoginEnter 0.5s cubic-bezier(0.22, 1, 0.36, 1) both;
        }

        @keyframes rcmsLoginEnter {
            from {
                opacity: 0;
                transform: translateY(16px) scale(0.985);
            }
            to {
                opacity: 1;
                transform: translateY(0) scale(1);
            }
        }

        .rcms-login-card {
            background: rgba(255, 255, 255, 0.84);
            backdrop-filter: blur(24px) saturate(165%);
            -webkit-backdrop-filter: blur(24px) saturate(165%);
            border: 1px solid rgba(255, 255, 255, 0.94);
            border-radius: 26px;
            overflow: hidden;
            box-shadow:
                0 20px 45px rgba(7, 22, 42, 0.16),
                inset 0 1px 0 rgba(255, 255, 255, 0.96);
        }

        .rcms-login-hdr {
            background: linear-gradient(155deg, #07162a 0%, #0c2b4a 58%, #0284c7 100%);
            padding: 1.85rem 1.5rem 1.65rem 1.5rem;
            text-align: center;
            color: #ffffff;
            position: relative;
            border-bottom: 1px solid rgba(255, 255, 255, 0.18);
        }

        .rcms-login-logo {
            width: 58px;
            height: 58px;
            border-radius: 18px;
            margin: 0 auto 0.85rem auto;
            background: rgba(255, 255, 255, 0.16);
            backdrop-filter: blur(12px);
            -webkit-backdrop-filter: blur(12px);
            border: 1px solid rgba(255, 255, 255, 0.34);
            display: flex;
            align-items: center;
            justify-content: center;
            font-size: 1.65rem;
            color: #f0f9ff;
            box-shadow: 0 10px 22px rgba(7, 22, 42, 0.25);
        }

        .rcms-login-title {
            font-size: 1.4rem;
            font-weight: 800;
            letter-spacing: -0.02em;
            margin: 0;
        }

        .rcms-login-sub {
            font-size: 0.82rem;
            color: rgba(224, 242, 254, 0.86);
            margin-top: 0.25rem;
        }

        .rcms-login-body {
            padding: 1.65rem 1.6rem 1.45rem 1.6rem;
        }

        .rcms-field-label {
            font-size: 0.8rem;
            font-weight: 700;
            color: #1e293b;
            margin-bottom: 0.4rem;
            display: block;
        }

        .rcms-input-box {
            display: flex;
            align-items: center;
            background: rgba(255, 255, 255, 0.9);
            border: 1px solid rgba(15, 23, 42, 0.14);
            border-radius: 14px;
            overflow: hidden;
            transition: border-color 0.2s ease, box-shadow 0.2s ease, background-color 0.2s ease;
        }

        .rcms-input-box:focus-within {
            background: #ffffff;
            border-color: #0284c7;
            box-shadow: 0 0 0 4px rgba(2, 132, 199, 0.16);
        }

        .rcms-input-icon {
            padding: 0 0.85rem;
            color: #0369a1;
            font-size: 1rem;
            display: inline-flex;
            align-items: center;
        }

        .rcms-input-box .form-control {
            border: none !important;
            background: transparent !important;
            box-shadow: none !important;
            padding: 0.68rem 0.75rem 0.68rem 0.1rem;
            font-size: 0.9rem;
            color: #0f172a;
        }

        .rcms-signin-btn {
            width: 100%;
            border: none;
            border-radius: 14px;
            padding: 0.72rem 1rem;
            font-size: 0.94rem;
            font-weight: 700;
            color: #ffffff;
            background: linear-gradient(100deg, #0b2c4d 0%, #0284c7 100%);
            box-shadow: 0 10px 22px rgba(2, 132, 199, 0.28);
            transition: transform 0.2s cubic-bezier(0.22, 1, 0.36, 1), box-shadow 0.2s ease, filter 0.2s ease;
            cursor: pointer;
        }

        .rcms-signin-btn:hover {
            transform: translateY(-2px);
            box-shadow: 0 14px 28px rgba(2, 132, 199, 0.36);
            filter: brightness(1.04);
        }

        .rcms-signin-btn:active {
            transform: translateY(0);
        }

        .rcms-login-foot {
            margin-top: 1.15rem;
            padding-top: 0.85rem;
            border-top: 1px solid rgba(15, 23, 42, 0.08);
            text-align: center;
            font-size: 0.75rem;
            color: #475569;
        }

        @media (prefers-reduced-motion: reduce) {
            .rcms-login-wrap,
            .rcms-signin-btn {
                animation: none !important;
                transition: none !important;
            }
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="rcms-login-wrap">
            <div class="rcms-login-card">
                <div class="rcms-login-hdr">
                    <div class="rcms-login-logo">
                        <i class="bi bi-heart-pulse-fill"></i>
                    </div>
                    <h1 class="rcms-login-title">Ramadaan Clinic</h1>
                    <div class="rcms-login-sub">Clinic Management System (RCMS)</div>
                </div>

                <div class="rcms-login-body">
                    <asp:Panel ID="pnlStatusBanner" runat="server" Visible="false" CssClass="alert alert-info py-2 px-3 small rounded-3 mb-3">
                        <asp:Literal ID="litStatusBanner" runat="server" />
                    </asp:Panel>

                    <asp:Panel ID="pnlError" runat="server" Visible="false" CssClass="alert alert-danger py-2 px-3 small rounded-3 mb-3">
                        <asp:Literal ID="litError" runat="server" />
                    </asp:Panel>

                    <div class="mb-3">
                        <label for="<%= txtUsername.ClientID %>" class="rcms-field-label">Username</label>
                        <div class="rcms-input-box">
                            <span class="rcms-input-icon"><i class="bi bi-person"></i></span>
                            <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control" placeholder="Enter username" />
                        </div>
                    </div>

                    <div class="mb-4">
                        <label for="<%= txtPassword.ClientID %>" class="rcms-field-label">Password</label>
                        <div class="rcms-input-box">
                            <span class="rcms-input-icon"><i class="bi bi-lock"></i></span>
                            <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control" TextMode="Password" placeholder="Enter password" />
                        </div>
                    </div>

                    <asp:Button ID="btnLogin" runat="server" Text="Sign In" OnClick="btnLogin_Click" CssClass="rcms-signin-btn" />

                    <div class="rcms-login-foot">
                        <i class="bi bi-shield-lock me-1 text-primary"></i>
                        Authorized Clinic Staff Only &bull; Session Timeout: 20m
                    </div>
                </div>
            </div>
        </div>
    </form>
</body>
</html>