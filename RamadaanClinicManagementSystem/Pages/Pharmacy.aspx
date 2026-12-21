<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Pharmacy.aspx.cs" Inherits="RamadaanClinicManagementSystem.Pages.Pharmacy" %>

<asp:Content ID="TitleContent" ContentPlaceHolderID="TitleContent" runat="server">
    Pharmacy &amp; Medicine Inventory
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="d-flex flex-wrap align-items-center justify-content-between gap-2 mb-4">
        <div>
            <h4 class="fw-bold mb-1">Pharmacy Inventory &amp; Dispensing</h4>
            <div class="text-muted small">Manage medicines stock, monitor low-stock alerts, and dispense prescriptions safely.</div>
        </div>
    </div>

    <div class="row g-4">
        <!-- Left Column: Add/Edit Medicine + Dispense Medicine -->
        <div class="col-12 col-lg-4">
            <!-- Medicine Inventory Form -->
            <div class="rcms-card mb-4">
                <div class="rcms-card-header">
                    <h6 class="fw-bold mb-0">
                        <i class="bi bi-capsule me-2"></i>
                        <asp:Literal ID="litMedFormTitle" runat="server">Add Medicine</asp:Literal>
                    </h6>
                </div>
                <div class="rcms-card-body">
                    <asp:HiddenField ID="hfMedicineId" runat="server" Value="0" />

                    <div class="mb-2">
                        <label class="form-label small fw-semibold">Medicine Name *</label>
                        <asp:TextBox ID="txtMedName" runat="server" CssClass="form-control form-control-sm" placeholder="e.g. Amoxicillin 500mg" />
                        <asp:RequiredFieldValidator ID="rfvMedName" runat="server" ControlToValidate="txtMedName"
                            ValidationGroup="MedForm" ErrorMessage="Medicine name is required." CssClass="text-danger small" Display="Dynamic" />
                    </div>

                    <div class="row g-2 mb-2">
                        <div class="col-6">
                            <label class="form-label small fw-semibold">Category *</label>
                            <asp:TextBox ID="txtCategory" runat="server" CssClass="form-control form-control-sm" placeholder="Antibiotic" />
                            <asp:RequiredFieldValidator ID="rfvCategory" runat="server" ControlToValidate="txtCategory"
                                ValidationGroup="MedForm" ErrorMessage="Category required." CssClass="text-danger small" Display="Dynamic" />
                        </div>
                        <div class="col-6">
                            <label class="form-label small fw-semibold">Unit Price ($) *</label>
                            <asp:TextBox ID="txtUnitPrice" runat="server" CssClass="form-control form-control-sm" placeholder="0.00" />
                            <asp:RequiredFieldValidator ID="rfvPrice" runat="server" ControlToValidate="txtUnitPrice"
                                ValidationGroup="MedForm" ErrorMessage="Price required." CssClass="text-danger small" Display="Dynamic" />
                        </div>
                    </div>

                    <div class="row g-2 mb-2">
                        <div class="col-6">
                            <label class="form-label small fw-semibold">Stock Qty *</label>
                            <asp:TextBox ID="txtStockQty" runat="server" CssClass="form-control form-control-sm" TextMode="Number" Text="0" />
                        </div>
                        <div class="col-6">
                            <label class="form-label small fw-semibold">Reorder Level *</label>
                            <asp:TextBox ID="txtReorderLevel" runat="server" CssClass="form-control form-control-sm" TextMode="Number" Text="10" />
                        </div>
                    </div>

                    <div class="mb-3">
                        <label class="form-label small fw-semibold">Expiry Date</label>
                        <asp:TextBox ID="txtExpiryDate" runat="server" CssClass="form-control form-control-sm" TextMode="Date" />
                    </div>

                    <div class="d-flex gap-2">
                        <asp:Button ID="btnSaveMedicine" runat="server" Text="Save Medicine" CssClass="btn btn-teal btn-sm flex-fill"
                            ValidationGroup="MedForm" OnClick="btnSaveMedicine_Click" />
                        <asp:Button ID="btnCancelMedEdit" runat="server" Text="Cancel" CssClass="btn btn-outline-secondary btn-sm"
                            CausesValidation="false" Visible="false" OnClick="btnCancelMedEdit_Click" />
                    </div>
                </div>
            </div>

            <!-- Dispense Medicine Form -->
            <div class="rcms-card">
                <div class="rcms-card-header">
                    <h6 class="fw-bold mb-0"><i class="bi bi-bag-check-fill me-2"></i>Dispense Medicine</h6>
                </div>
                <div class="rcms-card-body">
                    <div class="mb-2">
                        <label class="form-label small fw-semibold">Patient *</label>
                        <asp:DropDownList ID="ddlDispensePatient" runat="server" CssClass="form-select form-select-sm"></asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfvDispPatient" runat="server" ControlToValidate="ddlDispensePatient" InitialValue="0"
                            ValidationGroup="DispenseForm" ErrorMessage="Select patient." CssClass="text-danger small" Display="Dynamic" />
                    </div>

                    <div class="mb-2">
                        <label class="form-label small fw-semibold">Medicine *</label>
                        <asp:DropDownList ID="ddlDispenseMedicine" runat="server" CssClass="form-select form-select-sm"></asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfvDispMed" runat="server" ControlToValidate="ddlDispenseMedicine" InitialValue="0"
                            ValidationGroup="DispenseForm" ErrorMessage="Select medicine." CssClass="text-danger small" Display="Dynamic" />
                    </div>

                    <div class="mb-3">
                        <label class="form-label small fw-semibold">Quantity *</label>
                        <asp:TextBox ID="txtDispenseQty" runat="server" CssClass="form-control form-control-sm" TextMode="Number" Text="1" />
                    </div>

                    <asp:Button ID="btnDispense" runat="server" Text="Dispense &amp; Deduct Stock" CssClass="btn btn-teal btn-sm w-100"
                        ValidationGroup="DispenseForm" OnClick="btnDispense_Click" />
                </div>
            </div>
        </div>

        <!-- Right Column: Medicine Stock Grid & Dispense Log -->
        <div class="col-12 col-lg-8">
            <div class="rcms-card mb-4">
                <div class="rcms-card-header flex-wrap gap-2">
                    <h6 class="fw-bold mb-0"><i class="bi bi-box-seam me-2"></i>Medicine Stock</h6>
                    <div class="d-flex gap-2">
                        <asp:TextBox ID="txtSearchMed" runat="server" CssClass="form-control form-control-sm" placeholder="Search medicine or category..." />
                        <asp:Button ID="btnSearchMed" runat="server" Text="Search" CssClass="btn btn-sm btn-outline-teal"
                            CausesValidation="false" OnClick="btnSearchMed_Click" />
                        <asp:Button ID="btnLowStockOnly" runat="server" Text="Low Stock" CssClass="btn btn-sm btn-outline-warning"
                            CausesValidation="false" OnClick="btnLowStockOnly_Click" />
                        <asp:Button ID="btnResetMed" runat="server" Text="All" CssClass="btn btn-sm btn-outline-secondary"
                            CausesValidation="false" OnClick="btnResetMed_Click" />
                    </div>
                </div>
                <div class="rcms-card-body">
                    <div class="table-responsive">
                        <asp:GridView ID="gvMedicines" runat="server"
                            AutoGenerateColumns="False"
                            DataKeyNames="MedicineID"
                            EmptyDataText="No medicines found in inventory."
                            CssClass="table table-hover align-middle small mb-0"
                            OnRowCommand="gvMedicines_RowCommand">
                            <Columns>
                                <asp:BoundField DataField="MedicineID" HeaderText="#" />
                                <asp:BoundField DataField="MedicineName" HeaderText="Medicine" />
                                <asp:BoundField DataField="Category" HeaderText="Category" />
                                <asp:BoundField DataField="UnitPriceFormatted" HeaderText="Unit Price" />
                                <asp:BoundField DataField="StockQty" HeaderText="In Stock" />
                                <asp:BoundField DataField="ReorderLevel" HeaderText="Reorder" />
                                <asp:BoundField DataField="StockAlertText" HeaderText="Status" />
                                <asp:BoundField DataField="ExpiryFormatted" HeaderText="Expiry" />
                                <asp:TemplateField HeaderText="Edit">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnkEditMed" runat="server"
                                            CommandName="EditMed"
                                            CommandArgument='<%# Eval("MedicineID") %>'
                                            CausesValidation="false"
                                            CssClass="btn btn-sm btn-outline-teal">
                                            <i class="bi bi-pencil-square"></i>
                                        </asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>

            <!-- Recent Dispensing History -->
            <div class="rcms-card">
                <div class="rcms-card-header">
                    <h6 class="fw-bold mb-0"><i class="bi bi-receipt-cutoff me-2"></i>Recent Dispensing History</h6>
                </div>
                <div class="rcms-card-body">
                    <div class="table-responsive">
                        <asp:GridView ID="gvDispenseLog" runat="server"
                            AutoGenerateColumns="False"
                            EmptyDataText="No medicines dispensed yet."
                            CssClass="table table-sm table-hover align-middle small mb-0">
                            <Columns>
                                <asp:BoundField DataField="DispensedAtFormatted" HeaderText="Date/Time" />
                                <asp:BoundField DataField="PatientName" HeaderText="Patient" />
                                <asp:BoundField DataField="MedicineName" HeaderText="Medicine" />
                                <asp:BoundField DataField="Quantity" HeaderText="Qty" />
                                <asp:BoundField DataField="TotalPriceFormatted" HeaderText="Total ($)" />
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>