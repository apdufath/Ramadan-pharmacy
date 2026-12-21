<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Reports.aspx.cs" Inherits="RamadaanClinicManagementSystem.Pages.Reports" %>

<asp:Content ID="TitleContent" ContentPlaceHolderID="TitleContent" runat="server">
    Operational &amp; Financial Reports
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="d-flex flex-wrap align-items-center justify-content-between gap-2 mb-4">
        <div>
            <h4 class="fw-bold mb-1">Operational &amp; Financial Reports</h4>
            <div class="text-muted small">Filter revenue summaries, clinical visit logs, and low-stock medicine alerts by date or single patient.</div>
        </div>
        <button type="button" class="btn btn-outline-secondary d-print-none" onclick="window.print();">
            <i class="bi bi-printer me-1"></i>Print Report
        </button>
    </div>

    <!-- Filter Bar -->
    <div class="rcms-card mb-4 d-print-none">
        <div class="rcms-card-body">
            <div class="row g-3 align-items-end">
                <div class="col-12 col-md-4">
                    <label class="form-label small fw-semibold">Patient (Single Selection)</label>
                    <asp:DropDownList ID="ddlReportPatient" runat="server" CssClass="form-select"></asp:DropDownList>
                </div>
                <div class="col-12 col-sm-6 col-md-2">
                    <label class="form-label small fw-semibold">From Date</label>
                    <asp:TextBox ID="txtFromDate" runat="server" TextMode="Date" CssClass="form-control" />
                </div>
                <div class="col-12 col-sm-6 col-md-2">
                    <label class="form-label small fw-semibold">To Date</label>
                    <asp:TextBox ID="txtToDate" runat="server" TextMode="Date" CssClass="form-control" />
                </div>
                <div class="col-12 col-md-4 d-flex gap-2">
                    <asp:Button ID="btnGenerateReport" runat="server" Text="Generate Report" CssClass="btn btn-teal flex-grow-1"
                        OnClick="btnGenerateReport_Click" />
                    <asp:Button ID="btnAllTime" runat="server" Text="All Time" CssClass="btn btn-outline-teal"
                        OnClick="btnAllTime_Click" />
                </div>
            </div>
        </div>
    </div>

    <!-- Summary KPIs -->
    <div class="row g-3 mb-4">
        <div class="col-12 col-sm-6 col-xl-3">
            <div class="rcms-stat-card">
                <div class="stat-label">BILLED TOTAL</div>
                <div class="stat-value"><asp:Literal ID="litRepBilled" runat="server" Text="$0.00" /></div>
                <div class="stat-icon"><i class="bi bi-receipt-cutoff"></i></div>
            </div>
        </div>
        <div class="col-12 col-sm-6 col-xl-3">
            <div class="rcms-stat-card">
                <div class="stat-label">COLLECTED REVENUE</div>
                <div class="stat-value text-success"><asp:Literal ID="litRepCollected" runat="server" Text="$0.00" /></div>
                <div class="stat-icon"><i class="bi bi-cash-stack"></i></div>
            </div>
        </div>
        <div class="col-12 col-sm-6 col-xl-3">
            <div class="rcms-stat-card">
                <div class="stat-label">PENDING BALANCE</div>
                <div class="stat-value text-warning"><asp:Literal ID="litRepPending" runat="server" Text="$0.00" /></div>
                <div class="stat-icon"><i class="bi bi-hourglass-split"></i></div>
            </div>
        </div>
        <div class="col-12 col-sm-6 col-xl-3">
            <div class="rcms-stat-card">
                <div class="stat-label">COMPLETED VISITS</div>
                <div class="stat-value"><asp:Literal ID="litRepVisits" runat="server" Text="0" /></div>
                <div class="stat-icon"><i class="bi bi-clipboard2-check"></i></div>
            </div>
        </div>
    </div>

    <!-- Detailed Sections -->
    <div class="row g-4">
        <asp:Panel ID="pnlVisitsSection" runat="server" CssClass="col-12 col-lg-7">
            <div class="rcms-card">
                <div class="rcms-card-header">
                    <h6 class="fw-bold mb-0"><i class="bi bi-file-medical me-2"></i>Clinical Visits &amp; Diagnoses</h6>
                </div>
                <div class="rcms-card-body">
                    <div class="table-responsive">
                        <asp:GridView ID="gvReportVisits" runat="server"
                            AutoGenerateColumns="False"
                            EmptyDataText="No clinical visits in selected filter."
                            CssClass="table table-sm table-hover align-middle mb-0">
                            <Columns>
                                <asp:BoundField DataField="VisitDateFormatted" HeaderText="Date" />
                                <asp:BoundField DataField="PatientName" HeaderText="Patient" />
                                <asp:BoundField DataField="DoctorName" HeaderText="Doctor" />
                                <asp:BoundField DataField="Diagnosis" HeaderText="Diagnosis" />
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </asp:Panel>

        <asp:Panel ID="pnlLowStock" runat="server" CssClass="col-12 col-lg-5">
            <div class="rcms-card">
                <div class="rcms-card-header">
                    <h6 class="fw-bold mb-0"><i class="bi bi-exclamation-triangle me-2"></i>Low-Stock Medicines</h6>
                </div>
                <div class="rcms-card-body">
                    <div class="table-responsive">
                        <asp:GridView ID="gvReportLowStock" runat="server"
                            AutoGenerateColumns="False"
                            EmptyDataText="All medicines have sufficient stock."
                            CssClass="table table-sm table-hover align-middle mb-0">
                            <Columns>
                                <asp:BoundField DataField="MedicineName" HeaderText="Medicine" />
                                <asp:BoundField DataField="StockQty" HeaderText="Stock" />
                                <asp:BoundField DataField="ReorderLevel" HeaderText="Reorder" />
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </asp:Panel>
    </div>
</asp:Content>