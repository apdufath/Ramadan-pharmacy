<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="RamadaanClinicManagementSystem.Pages.Dashboard" %>

<asp:Content ID="TitleContent" ContentPlaceHolderID="TitleContent" runat="server">
    Clinic Dashboard
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">
    <style>
        .rcms-dash-full {
            animation: rcmsFullFadeIn 0.45s cubic-bezier(0.22, 1, 0.36, 1) both;
        }

        @keyframes rcmsFullFadeIn {
            from {
                opacity: 0;
                transform: translateY(12px);
            }
            to {
                opacity: 1;
                transform: translateY(0);
            }
        }

        /* Glass Hero Banner */
        .rcms-hero-full {
            background: linear-gradient(125deg, rgba(255, 255, 255, 0.88) 0%, rgba(224, 242, 254, 0.78) 55%, rgba(240, 249, 255, 0.86) 100%);
            backdrop-filter: blur(22px) saturate(160%);
            -webkit-backdrop-filter: blur(22px) saturate(160%);
            border: 1px solid rgba(255, 255, 255, 0.92);
            box-shadow: 0 12px 30px rgba(15, 23, 42, 0.08), inset 0 1px 0 rgba(255, 255, 255, 0.95);
            border-radius: 22px;
            padding: 1.15rem 1.4rem;
            margin-bottom: 1rem;
        }

        .rcms-hero-media {
            width: 58px;
            height: 58px;
            border-radius: 18px;
            object-fit: cover;
            border: 2px solid rgba(2, 132, 199, 0.42);
            box-shadow: 0 8px 18px rgba(2, 132, 199, 0.18);
            flex-shrink: 0;
        }

        .rcms-hero-title {
            font-size: 1.44rem;
            font-weight: 800;
            color: #0f172a;
            margin: 0;
            letter-spacing: -0.02em;
        }

        .rcms-hero-sub {
            font-size: 0.85rem;
            font-weight: 700;
            color: #0369a1;
            margin: 0.18rem 0 0.25rem 0;
        }

        .rcms-hero-desc {
            font-size: 0.8rem;
            color: #475569;
            margin: 0;
        }

        .rcms-hero-actions .btn,
        .rcms-hero-actions a.btn {
            border-radius: 999px !important;
            font-size: 0.78rem !important;
            font-weight: 600 !important;
            padding: 0.38rem 0.84rem !important;
            text-decoration: none;
            transition: transform 0.2s cubic-bezier(0.22, 1, 0.36, 1), box-shadow 0.2s ease !important;
        }

        .rcms-hero-actions .btn:hover,
        .rcms-hero-actions a.btn:hover {
            transform: translateY(-2px) scale(1.02);
            box-shadow: 0 8px 16px rgba(15, 23, 42, 0.14);
        }

        /* Colorful Interactive Glass KPI Cards (Click goes to target page/table) */
        .rcms-stat-link {
            display: block;
            text-decoration: none;
            color: inherit;
            height: 100%;
            border-radius: 22px;
        }

        .rcms-stat-card {
            position: relative;
            border-radius: 22px;
            padding: 0.95rem 1.05rem;
            border: 1px solid rgba(255, 255, 255, 0.9);
            backdrop-filter: blur(20px) saturate(165%);
            -webkit-backdrop-filter: blur(20px) saturate(165%);
            transition: transform 0.25s cubic-bezier(0.22, 1, 0.36, 1), box-shadow 0.25s ease, border-color 0.25s ease;
            cursor: pointer;
            height: 100%;
            overflow: hidden;
        }

        .rcms-stat-card:hover {
            transform: translateY(-6px) scale(1.015);
        }

        .rcms-stat-card:active {
            transform: translateY(-2px) scale(0.99);
        }

        .rcms-stat-blue {
            background: linear-gradient(140deg, rgba(224, 242, 254, 0.92) 0%, rgba(186, 230, 253, 0.72) 100%);
            box-shadow: 0 10px 24px rgba(2, 132, 199, 0.16), inset 0 1px 0 rgba(255, 255, 255, 0.95);
        }
        .rcms-stat-blue:hover {
            border-color: rgba(2, 132, 199, 0.55);
            box-shadow: 0 16px 32px rgba(2, 132, 199, 0.28);
        }

        .rcms-stat-emerald {
            background: linear-gradient(140deg, rgba(209, 250, 229, 0.92) 0%, rgba(167, 243, 208, 0.72) 100%);
            box-shadow: 0 10px 24px rgba(5, 150, 105, 0.15), inset 0 1px 0 rgba(255, 255, 255, 0.95);
        }
        .rcms-stat-emerald:hover {
            border-color: rgba(5, 150, 105, 0.55);
            box-shadow: 0 16px 32px rgba(5, 150, 105, 0.26);
        }

        .rcms-stat-amber {
            background: linear-gradient(140deg, rgba(254, 243, 199, 0.94) 0%, rgba(253, 230, 138, 0.74) 100%);
            box-shadow: 0 10px 24px rgba(217, 119, 6, 0.15), inset 0 1px 0 rgba(255, 255, 255, 0.95);
        }
        .rcms-stat-amber:hover {
            border-color: rgba(217, 119, 6, 0.55);
            box-shadow: 0 16px 32px rgba(217, 119, 6, 0.26);
        }

        .rcms-stat-indigo {
            background: linear-gradient(140deg, rgba(224, 231, 255, 0.92) 0%, rgba(199, 210, 254, 0.74) 100%);
            box-shadow: 0 10px 24px rgba(79, 70, 229, 0.15), inset 0 1px 0 rgba(255, 255, 255, 0.95);
        }
        .rcms-stat-indigo:hover {
            border-color: rgba(79, 70, 229, 0.55);
            box-shadow: 0 16px 32px rgba(79, 70, 229, 0.26);
        }

        .rcms-stat-bubble {
            width: 46px;
            height: 46px;
            border-radius: 50%;
            display: inline-flex;
            align-items: center;
            justify-content: center;
            font-size: 1.2rem;
            color: #ffffff;
            flex-shrink: 0;
            box-shadow: 0 6px 14px rgba(15, 23, 42, 0.16);
            transition: transform 0.25s ease;
        }

        .rcms-stat-card:hover .rcms-stat-bubble {
            transform: scale(1.1) rotate(-4deg);
        }

        .rcms-bubble-blue { background: linear-gradient(135deg, #0284c7 0%, #0369a1 100%); }
        .rcms-bubble-emerald { background: linear-gradient(135deg, #10b981 0%, #047857 100%); }
        .rcms-bubble-amber { background: linear-gradient(135deg, #f59e0b 0%, #b45309 100%); }
        .rcms-bubble-indigo { background: linear-gradient(135deg, #6366f1 0%, #4338ca 100%); }

        .rcms-stat-title {
            font-size: 0.72rem;
            font-weight: 700;
            color: #334155;
            margin-bottom: 0.12rem;
            white-space: nowrap;
        }

        .rcms-stat-num {
            font-size: 1.5rem;
            font-weight: 800;
            color: #0f172a;
            line-height: 1.1;
            white-space: nowrap;
        }

        .rcms-stat-go {
            font-size: 0.7rem;
            font-weight: 700;
            padding: 0.22rem 0.55rem;
            border-radius: 999px;
            background: rgba(255, 255, 255, 0.82);
            color: #0f172a;
            white-space: nowrap;
            display: inline-flex;
            align-items: center;
            gap: 0.2rem;
            transition: transform 0.2s ease, background-color 0.2s ease;
        }

        .rcms-stat-card:hover .rcms-stat-go {
            background: #ffffff;
            transform: translateX(2px);
        }

        /* Unified Blue Glass Panels */
        .rcms-glass-box {
            background: linear-gradient(160deg, rgba(255, 255, 255, 0.88) 0%, rgba(240, 249, 255, 0.76) 100%);
            backdrop-filter: blur(22px) saturate(165%);
            -webkit-backdrop-filter: blur(22px) saturate(165%);
            border: 1px solid rgba(255, 255, 255, 0.94);
            box-shadow: 0 14px 32px rgba(11, 44, 77, 0.09), inset 0 1px 0 rgba(255, 255, 255, 0.96);
            border-radius: 24px;
            overflow: hidden;
            height: 100%;
            transition: transform 0.25s cubic-bezier(0.22, 1, 0.36, 1), box-shadow 0.25s ease;
        }

        .rcms-glass-box:hover {
            transform: translateY(-3px);
            box-shadow: 0 18px 36px rgba(11, 44, 77, 0.13), inset 0 1px 0 rgba(255, 255, 255, 0.98);
        }

        .rcms-glass-box-hdr {
            background: linear-gradient(95deg, #0b2c4d 0%, #0284c7 100%);
            backdrop-filter: blur(16px);
            -webkit-backdrop-filter: blur(16px);
            border-bottom: 1px solid rgba(255, 255, 255, 0.22);
            padding: 0.85rem 1.2rem;
            display: flex;
            align-items: center;
            justify-content: space-between;
            gap: 0.75rem;
        }

        .rcms-glass-box-title {
            margin: 0;
            font-size: 0.92rem;
            font-weight: 700;
            color: #ffffff;
            letter-spacing: -0.01em;
            display: inline-flex;
            align-items: center;
            gap: 0.5rem;
        }

        .rcms-glass-title-icon {
            width: 28px;
            height: 28px;
            border-radius: 9px;
            background: rgba(255, 255, 255, 0.18);
            border: 1px solid rgba(255, 255, 255, 0.28);
            display: inline-flex;
            align-items: center;
            justify-content: center;
            font-size: 0.88rem;
            color: #f0f9ff;
        }

        .rcms-glass-action-pill {
            background: rgba(255, 255, 255, 0.22);
            color: #ffffff !important;
            border: 1px solid rgba(255, 255, 255, 0.36);
            border-radius: 999px;
            padding: 0.25rem 0.78rem;
            font-size: 0.73rem;
            font-weight: 700;
            text-decoration: none;
            white-space: nowrap;
            transition: all 0.2s ease;
        }

        .rcms-glass-action-pill:hover {
            background: rgba(255, 255, 255, 0.34);
            transform: translateX(2px);
        }

        .rcms-glass-box-body {
            padding: 1rem 1.15rem;
        }

        /* Empty state glass card when no appointments today */
        .rcms-empty-glass {
            background: linear-gradient(135deg, rgba(224, 242, 254, 0.68) 0%, rgba(255, 255, 255, 0.84) 100%);
            border: 1px dashed rgba(2, 132, 199, 0.34);
            border-radius: 18px;
            padding: 1.5rem 1.2rem;
            text-align: center;
            backdrop-filter: blur(12px);
            -webkit-backdrop-filter: blur(12px);
        }

        .rcms-empty-icon {
            width: 44px;
            height: 44px;
            border-radius: 14px;
            margin: 0 auto 0.6rem auto;
            background: rgba(2, 132, 199, 0.14);
            color: #0369a1;
            display: flex;
            align-items: center;
            justify-content: center;
            font-size: 1.25rem;
        }

        /* Glass Table Styling */
        .rcms-glass-grid thead th {
            background: rgba(224, 242, 254, 0.78) !important;
            color: #0f172a !important;
            font-size: 0.71rem !important;
            font-weight: 800 !important;
            text-transform: uppercase;
            letter-spacing: 0.04em;
            border-bottom: 1px solid rgba(2, 132, 199, 0.18) !important;
            padding: 0.6rem 0.55rem !important;
            white-space: nowrap;
        }

        .rcms-glass-grid tbody td {
            padding: 0.65rem 0.55rem !important;
            vertical-align: middle !important;
            border-bottom: 1px solid rgba(15, 23, 42, 0.06) !important;
            color: #1e293b;
        }

        .rcms-glass-grid tbody tr {
            transition: background-color 0.18s ease, transform 0.18s ease;
        }

        .rcms-glass-grid tbody tr:hover {
            background-color: rgba(2, 132, 199, 0.08) !important;
        }

        .rcms-doc-glass-img {
            width: 26px;
            height: 26px;
            border-radius: 50%;
            object-fit: cover;
            border: 1.5px solid rgba(2, 132, 199, 0.4);
            box-shadow: 0 2px 6px rgba(2, 132, 199, 0.16);
            flex-shrink: 0;
        }

        .rcms-slot-badge {
            display: inline-block;
            background: rgba(2, 132, 199, 0.14);
            border: 1px solid rgba(2, 132, 199, 0.24);
            color: #0369a1;
            font-weight: 700;
            font-size: 0.73rem;
            padding: 0.22rem 0.55rem;
            border-radius: 9px;
            white-space: nowrap;
        }

        .rcms-state-pill {
            display: inline-flex;
            align-items: center;
            gap: 0.28rem;
            font-weight: 700;
            font-size: 0.72rem;
            padding: 0.22rem 0.6rem;
            border-radius: 999px;
            background: rgba(2, 132, 199, 0.14);
            border: 1px solid rgba(2, 132, 199, 0.24);
            color: #0369a1;
            white-space: nowrap;
        }

        .rcms-avatar-circle {
            width: 30px;
            height: 30px;
            border-radius: 50%;
            background: rgba(2, 132, 199, 0.16);
            border: 1px solid rgba(2, 132, 199, 0.30);
            color: #0369a1;
            display: inline-flex;
            align-items: center;
            justify-content: center;
            font-size: 0.76rem;
            font-weight: 800;
            flex-shrink: 0;
        }

        .rcms-gender-tag {
            display: inline-block;
            font-size: 0.71rem;
            font-weight: 700;
            padding: 0.18rem 0.52rem;
            border-radius: 999px;
            background: rgba(255, 255, 255, 0.78);
            border: 1px solid rgba(15, 23, 42, 0.1);
            color: #334155;
            white-space: nowrap;
        }

        @media (prefers-reduced-motion: reduce) {
            .rcms-dash-full,
            .rcms-stat-card,
            .rcms-stat-bubble,
            .rcms-hero-actions .btn,
            .rcms-hero-actions a.btn,
            .rcms-glass-box,
            .rcms-glass-action-pill,
            .rcms-glass-grid tbody tr {
                animation: none !important;
                transition: none !important;
            }
        }
    </style>

    <div class="rcms-dash-full">
        <!-- Glass Hero Banner with Doctor Image -->
        <div class="rcms-hero-full">
            <div class="d-flex flex-wrap align-items-center justify-content-between gap-3">
                <div class="d-flex align-items-center gap-3">
                    <img src='<%= ResolveClientUrl("~/images/doctor.webp") %>' alt="Clinic Doctor" class="rcms-hero-media"
                         onerror="this.style.display='none';" />
                    <div>
                        <h2 class="rcms-hero-title">Ramadaan Clinic</h2>
                        <div class="rcms-hero-sub">Management System &mdash; Your Health, Our Priority</div>
                        <p class="rcms-hero-desc">
                            Welcome back, <strong><asp:Literal ID="litWelcomeName" runat="server" Text="Administrator" /></strong> &mdash;
                            <asp:Literal ID="litRoleScopeNote" runat="server" Text="Full administrative overview of clinic operations and revenue." />
                        </p>
                    </div>
                </div>

                <div class="d-flex flex-wrap gap-2 rcms-hero-actions">
                    <asp:HyperLink ID="lnkQuickPatient" runat="server" NavigateUrl="~/Pages/Patients.aspx" CssClass="btn btn-primary text-white">
                        <i class="bi bi-person-plus-fill me-1"></i>New Patient
                    </asp:HyperLink>
                    <asp:HyperLink ID="lnkQuickAppointment" runat="server" NavigateUrl="~/Pages/Appointments.aspx" CssClass="btn btn-info text-dark">
                        <i class="bi bi-calendar2-plus me-1"></i>Book Appointment
                    </asp:HyperLink>
                    <asp:HyperLink ID="lnkQuickVisit" runat="server" NavigateUrl="~/Pages/DoctorVisit.aspx" CssClass="btn btn-warning text-dark">
                        <i class="bi bi-stethoscope me-1"></i>Doctor Visit
                    </asp:HyperLink>
                    <asp:HyperLink ID="lnkQuickBilling" runat="server" NavigateUrl="~/Pages/Billing.aspx" CssClass="btn btn-success text-white">
                        <i class="bi bi-receipt me-1"></i>Billing
                    </asp:HyperLink>
                </div>
            </div>
        </div>

        <!-- 4 Colorful Animated KPI Cards -> Direct Navigation to Target Page/Table -->
        <div class="row g-3 mb-3">
            <div class="col-12 col-sm-6 col-xl-3">
                <a href='<%= ResolveClientUrl("~/Pages/Patients.aspx") %>' class="rcms-stat-link" title="Open Patients Table">
                    <div class="rcms-stat-card rcms-stat-blue">
                        <div class="d-flex align-items-center justify-content-between gap-2">
                            <div class="d-flex align-items-center gap-2">
                                <div class="rcms-stat-bubble rcms-bubble-blue">
                                    <i class="bi bi-people-fill"></i>
                                </div>
                                <div>
                                    <div class="rcms-stat-title">Total Patients</div>
                                    <div class="rcms-stat-num rcms-num-anim" data-prefix="" data-decimals="0">
                                        <asp:Literal ID="litTotalPatients" runat="server" Text="0" />
                                    </div>
                                </div>
                            </div>
                            <span class="rcms-stat-go">Table <i class="bi bi-arrow-right-short"></i></span>
                        </div>
                    </div>
                </a>
            </div>

            <div class="col-12 col-sm-6 col-xl-3">
                <a href='<%= ResolveClientUrl("~/Pages/Appointments.aspx") %>' class="rcms-stat-link" title="Open Appointments Schedule">
                    <div class="rcms-stat-card rcms-stat-emerald">
                        <div class="d-flex align-items-center justify-content-between gap-2">
                            <div class="d-flex align-items-center gap-2">
                                <div class="rcms-stat-bubble rcms-bubble-emerald">
                                    <i class="bi bi-calendar2-check-fill"></i>
                                </div>
                                <div>
                                    <div class="rcms-stat-title">Today's Visits</div>
                                    <div class="rcms-stat-num rcms-num-anim" data-prefix="" data-decimals="0">
                                        <asp:Literal ID="litTodaysVisits" runat="server" Text="0" />
                                    </div>
                                </div>
                            </div>
                            <span class="rcms-stat-go">Schedule <i class="bi bi-arrow-right-short"></i></span>
                        </div>
                    </div>
                </a>
            </div>

            <div class="col-12 col-sm-6 col-xl-3">
                <a href='<%= ResolveClientUrl("~/Pages/Pharmacy.aspx") %>' class="rcms-stat-link" title="Open Medicine Stock Table">
                    <div class="rcms-stat-card rcms-stat-amber">
                        <div class="d-flex align-items-center justify-content-between gap-2">
                            <div class="d-flex align-items-center gap-2">
                                <div class="rcms-stat-bubble rcms-bubble-amber">
                                    <i class="bi bi-capsule-pill"></i>
                                </div>
                                <div>
                                    <div class="rcms-stat-title">Low Stock Medicines</div>
                                    <div class="rcms-stat-num rcms-num-anim" data-prefix="" data-decimals="0">
                                        <asp:Literal ID="litLowStock" runat="server" Text="0" />
                                    </div>
                                </div>
                            </div>
                            <span class="rcms-stat-go">Stock <i class="bi bi-arrow-right-short"></i></span>
                        </div>
                    </div>
                </a>
            </div>

            <div class="col-12 col-sm-6 col-xl-3">
                <a href='<%= ResolveClientUrl("~/Pages/Billing.aspx") %>' class="rcms-stat-link" title="Open Invoices & Revenue Table">
                    <div class="rcms-stat-card rcms-stat-indigo">
                        <div class="d-flex align-items-center justify-content-between gap-2">
                            <div class="d-flex align-items-center gap-2">
                                <div class="rcms-stat-bubble rcms-bubble-indigo">
                                    <i class="bi bi-wallet2"></i>
                                </div>
                                <div>
                                    <div class="rcms-stat-title">Total Revenue</div>
                                    <div class="rcms-stat-num rcms-num-anim" data-prefix="$" data-decimals="2">
                                        <asp:Literal ID="litTotalRevenue" runat="server" Text="0.00" />
                                    </div>
                                </div>
                            </div>
                            <span class="rcms-stat-go">Invoices <i class="bi bi-arrow-right-short"></i></span>
                        </div>
                    </div>
                </a>
            </div>
        </div>

        <!-- Two Unified Blue Glass Panels -->
        <div class="row g-3">
            <div class="col-12 col-lg-7">
                <div class="rcms-glass-box">
                    <div class="rcms-glass-box-hdr">
                        <h6 class="rcms-glass-box-title">
                            <span class="rcms-glass-title-icon"><i class="bi bi-clock-history"></i></span>
                            <span>Today's Appointment Schedule</span>
                        </h6>
                        <asp:HyperLink ID="lnkAllAppointments" runat="server" NavigateUrl="~/Pages/Appointments.aspx" CssClass="rcms-glass-action-pill">
                            View All &rarr;
                        </asp:HyperLink>
                    </div>
                    <div class="rcms-glass-box-body">
                        <div class="table-responsive">
                            <asp:GridView ID="gvTodayAppointments" runat="server"
                                AutoGenerateColumns="False"
                                EmptyDataText="No appointments scheduled for today."
                                CssClass="table table-hover align-middle small mb-0 rcms-glass-grid">
                                <Columns>
                                    <asp:TemplateField HeaderText="Time">
                                        <ItemTemplate>
                                            <span class="rcms-slot-badge"><%# Eval("AppointmentTimeFormatted") %></span>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="PatientName" HeaderText="Patient" />
                                    <asp:TemplateField HeaderText="Doctor">
                                        <ItemTemplate>
                                            <div class="d-flex align-items-center gap-2">
                                                <img src='<%= ResolveClientUrl("~/images/doctor.webp") %>' alt="Doctor" class="rcms-doc-glass-img"
                                                     onerror="this.style.display='none';" />
                                                <span><%# Eval("DoctorName") %></span>
                                            </div>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="Reason" HeaderText="Reason" />
                                    <asp:TemplateField HeaderText="Status">
                                        <ItemTemplate>
                                            <span class="rcms-state-pill"><%# Eval("Status") %></span>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>

                        <div id="rcmsEmptyApptHelper" class="rcms-empty-glass mt-2 d-none">
                            <div class="rcms-empty-icon"><i class="bi bi-calendar2-plus"></i></div>
                            <div class="fw-bold text-dark small mb-1">No appointments scheduled for today.</div>
                            <div class="text-muted small mb-2">Schedule a patient visit to see today's clinical queue here.</div>
                            <a href='<%= ResolveClientUrl("~/Pages/Appointments.aspx") %>' class="btn btn-sm btn-primary rounded-pill px-3">
                                Book Appointment
                            </a>
                        </div>
                    </div>
                </div>
            </div>

            <div class="col-12 col-lg-5">
                <div class="rcms-glass-box">
                    <div class="rcms-glass-box-hdr">
                        <h6 class="rcms-glass-box-title">
                            <span class="rcms-glass-title-icon"><i class="bi bi-person-lines-fill"></i></span>
                            <span>Recent Patient Registrations</span>
                        </h6>
                        <asp:HyperLink ID="lnkAllPatients" runat="server" NavigateUrl="~/Pages/Patients.aspx" CssClass="rcms-glass-action-pill">
                            Manage &rarr;
                        </asp:HyperLink>
                    </div>
                    <div class="rcms-glass-box-body">
                        <div class="table-responsive">
                            <asp:GridView ID="gvRecentPatients" runat="server"
                                AutoGenerateColumns="False"
                                EmptyDataText="No recent patients registered."
                                CssClass="table table-hover align-middle small mb-0 rcms-glass-grid">
                                <Columns>
                                    <asp:TemplateField HeaderText="Patient Name">
                                        <ItemTemplate>
                                            <div class="d-flex align-items-center gap-2">
                                                <span class="rcms-avatar-circle">
                                                    <%# string.IsNullOrEmpty(Convert.ToString(Eval("FullName"))) ? "?" : Convert.ToString(Eval("FullName")).Trim().Substring(0, 1).ToUpper() %>
                                                </span>
                                                <span class="fw-semibold"><%# Eval("FullName") %></span>
                                            </div>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="Phone" HeaderText="Phone" />
                                    <asp:TemplateField HeaderText="Gender">
                                        <ItemTemplate>
                                            <span class="rcms-gender-tag"><%# Eval("Gender") %></span>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="CreatedAtFormatted" HeaderText="Registered" />
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <script>
        (function () {
            document.querySelectorAll(".rcms-num-anim").forEach(function (el) {
                var prefix = el.getAttribute("data-prefix") || "";
                var decimals = parseInt(el.getAttribute("data-decimals") || "0", 10);
                var target = parseFloat((el.textContent || "").trim().replace(/[^0-9.\-]/g, ""));
                if (isNaN(target) || target === 0) return;

                var start = null;
                var duration = 550;
                function step(ts) {
                    if (!start) start = ts;
                    var p = Math.min((ts - start) / duration, 1);
                    var cur = target * (1 - Math.pow(1 - p, 3));
                    el.textContent = prefix + cur.toLocaleString(undefined, {
                        minimumFractionDigits: decimals,
                        maximumFractionDigits: decimals
                    });
                    if (p < 1) requestAnimationFrame(step);
                    else el.textContent = prefix + target.toLocaleString(undefined, {
                        minimumFractionDigits: decimals,
                        maximumFractionDigits: decimals
                    });
                }
                requestAnimationFrame(step);
            });

            var grid = document.getElementById("<%= gvTodayAppointments.ClientID %>");
            var emptyBox = document.getElementById("rcmsEmptyApptHelper");
            if (grid && emptyBox) {
                var rows = grid.querySelectorAll("tbody tr");
                var hasDataRow = false;
                rows.forEach(function (r) {
                    if (r.querySelectorAll("td").length > 1) {
                        hasDataRow = true;
                    }
                });
                if (!hasDataRow) {
                    grid.style.display = "none";
                    emptyBox.classList.remove("d-none");
                }
            }
        })();
    </script>
</asp:Content>