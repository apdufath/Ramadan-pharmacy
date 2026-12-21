<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Billing.aspx.cs" Inherits="RamadaanClinicManagementSystem.Pages.Billing" %>

<asp:Content ID="TitleContent" ContentPlaceHolderID="TitleContent" runat="server">
    Billing &amp; Invoices
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="d-flex flex-wrap align-items-center justify-content-between gap-2 mb-4">
        <div>
            <h4 class="fw-bold mb-1">Billing &amp; Payment Collection</h4>
            <div class="text-muted small">Generate patient invoices for consultations and pharmacy charges, and record or update payments.</div>
        </div>
    </div>

    <!-- Update Invoice Panel (Visible when editing an invoice) -->
    <asp:Panel ID="pnlEditInvoice" runat="server" Visible="false" CssClass="rcms-card mb-4 border-primary">
        <div class="rcms-card-header d-flex align-items-center justify-content-between">
            <h6 class="fw-bold mb-0 text-primary">
                <i class="bi bi-pencil-square me-2"></i>Update Invoice #<asp:Literal ID="litEditInvoiceId" runat="server" />
                <span class="text-muted fw-normal small ms-2">(<asp:Literal ID="litEditPatientName" runat="server" /> — Total: <asp:Literal ID="litEditTotalAmount" runat="server" />)</span>
            </h6>
        </div>
        <div class="rcms-card-body">
            <asp:HiddenField ID="hfEditInvoiceId" runat="server" Value="0" />
            <asp:HiddenField ID="hfEditTotalAmount" runat="server" Value="0" />

            <div class="row g-3 align-items-end">
                <div class="col-12 col-sm-6 col-md-4">
                    <label class="form-label small fw-semibold">Paid Amount ($)</label>
                    <asp:TextBox ID="txtEditPaidAmount" runat="server" CssClass="form-control" />
                </div>
                <div class="col-12 col-sm-6 col-md-4">
                    <label class="form-label small fw-semibold">Payment Method</label>
                    <asp:DropDownList ID="ddlEditPaymentMethod" runat="server" CssClass="form-select">
                        <asp:ListItem Value="Cash" Text="Cash"></asp:ListItem>
                        <asp:ListItem Value="Zaad / EVC / Mobile Money" Text="Zaad / EVC / Mobile Money"></asp:ListItem>
                        <asp:ListItem Value="Card / Bank" Text="Card / Bank"></asp:ListItem>
                    </asp:DropDownList>
                </div>
                <div class="col-12 col-md-4 d-flex gap-2">
                    <asp:Button ID="btnUpdateInvoice" runat="server" Text="Update Invoice" CssClass="btn btn-primary flex-grow-1"
                        CausesValidation="false" OnClick="btnUpdateInvoice_Click" />
                    <asp:Button ID="btnCancelEdit" runat="server" Text="Cancel" CssClass="btn btn-outline-secondary"
                        CausesValidation="false" OnClick="btnCancelEdit_Click" />
                </div>
            </div>
        </div>
    </asp:Panel>

    <div class="row g-4">
        <!-- Create Invoice Form -->
        <div class="col-12 col-lg-4">
            <div class="rcms-card">
                <div class="rcms-card-header">
                    <h6 class="fw-bold mb-0"><i class="bi bi-receipt me-2"></i>Create Patient Invoice</h6>
                </div>
                <div class="rcms-card-body">
                    <div class="mb-3">
                        <label class="form-label small fw-semibold">Patient *</label>
                        <asp:DropDownList ID="ddlBillPatient" runat="server" CssClass="form-select"></asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfvBillPatient" runat="server" ControlToValidate="ddlBillPatient" InitialValue="0"
                            ValidationGroup="BillForm" ErrorMessage="Select a patient." CssClass="text-danger small" Display="Dynamic" />
                    </div>

                    <div class="row g-2 mb-3">
                        <div class="col-6">
                            <label class="form-label small fw-semibold">Consultation Fee ($)</label>
                            <asp:TextBox ID="txtConsultFee" runat="server" CssClass="form-control" Text="10.00" />
                        </div>
                        <div class="col-6">
                            <label class="form-label small fw-semibold">Medicine Charges ($)</label>
                            <asp:TextBox ID="txtMedicineFee" runat="server" CssClass="form-control" Text="0.00" />
                        </div>
                    </div>

                    <div class="row g-2 mb-3">
                        <div class="col-6">
                            <label class="form-label small fw-semibold">Lab / Other Fee ($)</label>
                            <asp:TextBox ID="txtLabFee" runat="server" CssClass="form-control" Text="5.00" />
                        </div>
                        <div class="col-6">
                            <label class="form-label small fw-semibold">Amount Paid Now ($)</label>
                            <asp:TextBox ID="txtPaidAmount" runat="server" CssClass="form-control" Text="15.00" />
                        </div>
                    </div>

                    <div class="mb-4">
                        <label class="form-label small fw-semibold">Payment Method *</label>
                        <asp:DropDownList ID="ddlPaymentMethod" runat="server" CssClass="form-select">
                            <asp:ListItem Value="Cash" Text="Cash"></asp:ListItem>
                            <asp:ListItem Value="Zaad / EVC / Mobile Money" Text="Zaad / EVC / Mobile Money"></asp:ListItem>
                            <asp:ListItem Value="Card / Bank" Text="Card / Bank"></asp:ListItem>
                        </asp:DropDownList>
                    </div>

                    <asp:Button ID="btnCreateInvoice" runat="server" Text="Generate Invoice" CssClass="btn btn-teal w-100"
                        ValidationGroup="BillForm" OnClick="btnCreateInvoice_Click" />
                </div>
            </div>
        </div>

        <!-- Invoices List -->
        <div class="col-12 col-lg-8">
            <div class="rcms-card">
                <div class="rcms-card-header flex-wrap gap-2">
                    <h6 class="fw-bold mb-0"><i class="bi bi-cash-coin me-2"></i>Clinic Invoices</h6>
                    <div class="d-flex gap-2">
                        <asp:DropDownList ID="ddlFilterPayStatus" runat="server" CssClass="form-select form-select-sm" style="width:auto;">
                            <asp:ListItem Value="" Text="All Invoices"></asp:ListItem>
                            <asp:ListItem Value="Paid" Text="Paid"></asp:ListItem>
                            <asp:ListItem Value="Partial" Text="Partial"></asp:ListItem>
                            <asp:ListItem Value="Unpaid" Text="Unpaid"></asp:ListItem>
                        </asp:DropDownList>
                        <asp:Button ID="btnFilterInvoices" runat="server" Text="Filter" CssClass="btn btn-sm btn-outline-teal"
                            CausesValidation="false" OnClick="btnFilterInvoices_Click" />
                    </div>
                </div>
                <div class="rcms-card-body">
                    <div class="table-responsive">
                        <asp:GridView ID="gvInvoices" runat="server"
                            AutoGenerateColumns="False"
                            DataKeyNames="InvoiceID"
                            EmptyDataText="No invoices generated yet."
                            CssClass="table table-hover align-middle small mb-0"
                            OnRowCommand="gvInvoices_RowCommand">
                            <Columns>
                                <asp:BoundField DataField="InvoiceID" HeaderText="Inv #" />
                                <asp:BoundField DataField="DateFormatted" HeaderText="Date" />
                                <asp:BoundField DataField="PatientName" HeaderText="Patient" />
                                <asp:BoundField DataField="TotalFormatted" HeaderText="Total" />
                                <asp:BoundField DataField="PaidFormatted" HeaderText="Paid" />
                                <asp:BoundField DataField="BalanceFormatted" HeaderText="Balance" />
                                <asp:BoundField DataField="PaymentStatus" HeaderText="Status" />
                                <asp:BoundField DataField="PaymentMethod" HeaderText="Method" />
                                <asp:TemplateField HeaderText="Action">
                                    <ItemTemplate>
                                        <div class="d-flex gap-1 flex-nowrap">
                                            <asp:LinkButton ID="lnkMarkPaid" runat="server"
                                                CommandName="MarkPaid"
                                                CommandArgument='<%# Eval("InvoiceID") %>'
                                                CausesValidation="false"
                                                Visible='<%# Eval("PaymentStatus").ToString() != "Paid" %>'
                                                OnClientClick="return confirm('Mark full balance as Paid?');"
                                                CssClass="btn btn-sm btn-outline-success">
                                                <i class="bi bi-check2-circle me-1"></i>Settle
                                            </asp:LinkButton>

                                            <asp:LinkButton ID="lnkEditInvoice" runat="server"
                                                CommandName="EditInvoice"
                                                CommandArgument='<%# Eval("InvoiceID") %>'
                                                CausesValidation="false"
                                                CssClass="btn btn-sm btn-outline-primary">
                                                <i class="bi bi-pencil me-1"></i>Edit
                                            </asp:LinkButton>

                                            <asp:LinkButton ID="lnkDeleteInvoice" runat="server"
                                                CommandName="DeleteInvoice"
                                                CommandArgument='<%# Eval("InvoiceID") %>'
                                                CausesValidation="false"
                                                OnClientClick="return confirm('Are you sure you want to delete this invoice?');"
                                                CssClass="btn btn-sm btn-outline-danger">
                                                <i class="bi bi-trash me-1"></i>Delete
                                            </asp:LinkButton>
                                        </div>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>