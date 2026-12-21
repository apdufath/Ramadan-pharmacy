<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Appointments.aspx.cs" Inherits="RamadaanClinicManagementSystem.Pages.Appointments" %>

<asp:Content ID="TitleContent" ContentPlaceHolderID="TitleContent" runat="server">
    Appointments Scheduling
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="d-flex flex-wrap align-items-center justify-content-between gap-2 mb-4">
        <div>
            <h4 class="fw-bold mb-1">Appointments Management</h4>
            <div class="text-muted small">Schedule patient visits, prevent doctor double-booking, and update appointment statuses.</div>
        </div>
    </div>

    <div class="row g-4">
        <!-- Book / Edit Appointment Form -->
        <div class="col-12 col-lg-4">
            <div class="rcms-card">
                <div class="rcms-card-header">
                    <h6 class="fw-bold mb-0">
                        <i class="bi bi-calendar-plus-fill me-2"></i>
                        <asp:Literal ID="litApptFormTitle" runat="server">Book Appointment</asp:Literal>
                    </h6>
                </div>
                <div class="rcms-card-body">
                    <asp:HiddenField ID="hfAppointmentId" runat="server" Value="0" />

                    <div class="mb-3">
                        <label class="form-label small fw-semibold">Patient *</label>
                        <asp:DropDownList ID="ddlPatient" runat="server" CssClass="form-select"></asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfvPatient" runat="server" ControlToValidate="ddlPatient" InitialValue="0"
                            ValidationGroup="ApptForm" ErrorMessage="Please select a patient." CssClass="text-danger small" Display="Dynamic" />
                    </div>

                    <div class="mb-3">
                        <label class="form-label small fw-semibold">Doctor *</label>
                        <asp:DropDownList ID="ddlDoctor" runat="server" CssClass="form-select"></asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfvDoctor" runat="server" ControlToValidate="ddlDoctor" InitialValue="0"
                            ValidationGroup="ApptForm" ErrorMessage="Please select a doctor." CssClass="text-danger small" Display="Dynamic" />
                    </div>

                    <div class="row g-2 mb-3">
                        <div class="col-6">
                            <label class="form-label small fw-semibold">Date *</label>
                            <asp:TextBox ID="txtApptDate" runat="server" CssClass="form-control" TextMode="Date" />
                            <asp:RequiredFieldValidator ID="rfvDate" runat="server" ControlToValidate="txtApptDate"
                                ValidationGroup="ApptForm" ErrorMessage="Date required." CssClass="text-danger small" Display="Dynamic" />
                        </div>

                        <div class="col-6">
                            <label class="form-label small fw-semibold">Time *</label>
                            <asp:TextBox ID="txtApptTime" runat="server" CssClass="form-control" TextMode="Time" />
                            <asp:RequiredFieldValidator ID="rfvTime" runat="server" ControlToValidate="txtApptTime"
                                ValidationGroup="ApptForm" ErrorMessage="Time required." CssClass="text-danger small" Display="Dynamic" />
                        </div>
                    </div>

                    <div class="mb-3">
                        <label class="form-label small fw-semibold">Status *</label>
                        <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-select">
                            <asp:ListItem Value="Pending" Text="Pending"></asp:ListItem>
                            <asp:ListItem Value="Confirmed" Text="Confirmed"></asp:ListItem>
                            <asp:ListItem Value="Completed" Text="Completed"></asp:ListItem>
                            <asp:ListItem Value="Cancelled" Text="Cancelled"></asp:ListItem>
                        </asp:DropDownList>
                    </div>

                    <div class="mb-4">
                        <label class="form-label small fw-semibold">Reason for Visit *</label>
                        <asp:TextBox ID="txtReason" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2" placeholder="Chief complaint or visit reason" />
                        <asp:RequiredFieldValidator ID="rfvReason" runat="server" ControlToValidate="txtReason"
                            ValidationGroup="ApptForm" ErrorMessage="Reason is required." CssClass="text-danger small" Display="Dynamic" />
                    </div>

                    <div class="d-flex gap-2">
                        <asp:Button ID="btnSaveAppt" runat="server" Text="Save Appointment" CssClass="btn btn-teal flex-fill"
                            ValidationGroup="ApptForm" OnClick="btnSaveAppt_Click" />
                        <asp:Button ID="btnCancelApptEdit" runat="server" Text="Cancel Edit" CssClass="btn btn-outline-secondary"
                            CausesValidation="false" Visible="false" OnClick="btnCancelApptEdit_Click" />
                    </div>
                </div>
            </div>
        </div>

        <!-- Appointments Schedule Grid -->
        <div class="col-12 col-lg-8">
            <div class="rcms-card">
                <div class="rcms-card-header flex-wrap gap-2">
                    <h6 class="fw-bold mb-0"><i class="bi bi-calendar2-week me-2"></i>Scheduled Appointments</h6>
                    <div class="d-flex flex-wrap gap-2">
                        <asp:TextBox ID="txtFilterDate" runat="server" CssClass="form-control form-control-sm" TextMode="Date" />
                        <asp:DropDownList ID="ddlFilterStatus" runat="server" CssClass="form-select form-select-sm" style="width:auto;">
                            <asp:ListItem Value="" Text="All Statuses"></asp:ListItem>
                            <asp:ListItem Value="Pending" Text="Pending"></asp:ListItem>
                            <asp:ListItem Value="Confirmed" Text="Confirmed"></asp:ListItem>
                            <asp:ListItem Value="Completed" Text="Completed"></asp:ListItem>
                            <asp:ListItem Value="Cancelled" Text="Cancelled"></asp:ListItem>
                        </asp:DropDownList>
                        <asp:Button ID="btnFilterAppts" runat="server" Text="Filter" CssClass="btn btn-sm btn-outline-teal"
                            CausesValidation="false" OnClick="btnFilterAppts_Click" />
                        <asp:Button ID="btnShowAllAppts" runat="server" Text="All" CssClass="btn btn-sm btn-outline-secondary"
                            CausesValidation="false" OnClick="btnShowAllAppts_Click" />
                    </div>
                </div>

                <div class="rcms-card-body">
                    <div class="table-responsive">
                        <asp:GridView ID="gvAppointments" runat="server"
                            AutoGenerateColumns="False"
                            DataKeyNames="AppointmentID"
                            EmptyDataText="No appointments found for the selected filter."
                            CssClass="table table-hover align-middle small mb-0"
                            OnRowCommand="gvAppointments_RowCommand">
                            <Columns>
                                <asp:BoundField DataField="AppointmentID" HeaderText="#" />
                                <asp:BoundField DataField="DateFormatted" HeaderText="Date" />
                                <asp:BoundField DataField="TimeFormatted" HeaderText="Time" />
                                <asp:BoundField DataField="PatientName" HeaderText="Patient" />
                                <asp:BoundField DataField="DoctorName" HeaderText="Doctor" />
                                <asp:BoundField DataField="Reason" HeaderText="Reason" />
                                <asp:BoundField DataField="Status" HeaderText="Status" />
                                <asp:TemplateField HeaderText="Actions">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnkEditAppt" runat="server"
                                            CommandName="EditAppt"
                                            CommandArgument='<%# Eval("AppointmentID") %>'
                                            CausesValidation="false"
                                            CssClass="btn btn-sm btn-outline-teal me-1"
                                            ToolTip="Edit / Update Status">
                                            <i class="bi bi-pencil-square"></i>
                                        </asp:LinkButton>

                                        <asp:LinkButton ID="lnkCancelAppt" runat="server"
                                            CommandName="CancelAppt"
                                            CommandArgument='<%# Eval("AppointmentID") %>'
                                            CausesValidation="false"
                                            Visible='<%# Eval("Status").ToString() != "Cancelled" && Eval("Status").ToString() != "Completed" %>'
                                            OnClientClick="return confirm('Cancel this appointment? The time slot will be released.');"
                                            CssClass="btn btn-sm btn-outline-danger"
                                            ToolTip="Cancel Appointment">
                                            <i class="bi bi-x-circle"></i>
                                        </asp:LinkButton>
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