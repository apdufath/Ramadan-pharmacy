<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="DoctorVisit.aspx.cs" Inherits="RamadaanClinicManagementSystem.Pages.DoctorVisit" %>

<asp:Content ID="TitleContent" ContentPlaceHolderID="TitleContent" runat="server">
    Doctor Consultation &amp; Medical Records
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="d-flex flex-wrap align-items-center justify-content-between gap-2 mb-4">
        <div>
            <h4 class="fw-bold mb-1">Doctor Consultation Workbench</h4>
            <div class="text-muted small">Review assigned appointments, inspect patient medical history, and record clinical consultations.</div>
        </div>
    </div>

    <div class="row g-4">
        <!-- Assigned Appointments & History -->
        <div class="col-12 col-lg-6">
            <div class="rcms-card mb-4">
                <div class="rcms-card-header">
                    <h6 class="fw-bold mb-0"><i class="bi bi-calendar2-check me-2"></i>My Assigned Appointments</h6>
                    <asp:Button ID="btnRefreshAppts" runat="server" Text="Refresh" CssClass="btn btn-sm btn-outline-teal"
                        CausesValidation="false" OnClick="btnRefreshAppts_Click" />
                </div>
                <div class="rcms-card-body">
                    <div class="table-responsive">
                        <asp:GridView ID="gvDoctorAppointments" runat="server"
                            AutoGenerateColumns="False"
                            DataKeyNames="AppointmentID"
                            EmptyDataText="No active or scheduled appointments assigned to you."
                            CssClass="table table-hover align-middle small mb-0"
                            OnRowCommand="gvDoctorAppointments_RowCommand">
                            <Columns>
                                <asp:BoundField DataField="AppointmentID" HeaderText="#" />
                                <asp:BoundField DataField="DateFormatted" HeaderText="Date" />
                                <asp:BoundField DataField="TimeFormatted" HeaderText="Time" />
                                <asp:BoundField DataField="PatientName" HeaderText="Patient" />
                                <asp:BoundField DataField="Reason" HeaderText="Reason" />
                                <asp:BoundField DataField="Status" HeaderText="Status" />
                                <asp:TemplateField HeaderText="Action">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnkSelectVisit" runat="server"
                                            CommandName="SelectVisit"
                                            CommandArgument='<%# Eval("AppointmentID") %>'
                                            CausesValidation="false"
                                            CssClass="btn btn-sm btn-teal">
                                            <i class="bi bi-stethoscope me-1"></i>Consult
                                        </asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>

            <!-- Selected Patient Past History -->
            <asp:Panel ID="pnlHistory" runat="server" Visible="false" CssClass="rcms-card">
                <div class="rcms-card-header">
                    <h6 class="fw-bold mb-0">
                        <i class="bi bi-clock-history me-2"></i>Patient Medical History
                    </h6>
                </div>
                <div class="rcms-card-body">
                    <div class="table-responsive">
                        <asp:GridView ID="gvPastRecords" runat="server"
                            AutoGenerateColumns="False"
                            EmptyDataText="No previous medical records for this patient."
                            CssClass="table table-bordered table-sm align-middle small mb-0">
                            <Columns>
                                <asp:BoundField DataField="VisitDateFormatted" HeaderText="Date" />
                                <asp:BoundField DataField="Symptoms" HeaderText="Symptoms" />
                                <asp:BoundField DataField="Diagnosis" HeaderText="Diagnosis" />
                                <asp:BoundField DataField="PrescriptionText" HeaderText="Prescription" />
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </asp:Panel>
        </div>

        <!-- Consultation & Medical Record Form -->
        <div class="col-12 col-lg-6">
            <div class="rcms-card">
                <div class="rcms-card-header">
                    <h6 class="fw-bold mb-0"><i class="bi bi-clipboard2-pulse me-2"></i>Clinical Examination &amp; Prescription</h6>
                </div>
                <div class="rcms-card-body">
                    <asp:HiddenField ID="hfSelectedAppointmentId" runat="server" Value="0" />
                    <asp:HiddenField ID="hfSelectedPatientId" runat="server" Value="0" />

                    <div class="alert alert-light border small mb-3">
                        <strong>Active Patient:</strong> <asp:Literal ID="litActivePatient" runat="server">None selected (select an appointment on the left)</asp:Literal>
                        <br />
                        <strong>Visit Reason:</strong> <asp:Literal ID="litActiveReason" runat="server">—</asp:Literal>
                    </div>

                    <div class="mb-3">
                        <label class="form-label small fw-semibold">Symptoms *</label>
                        <asp:TextBox ID="txtSymptoms" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2"
                            placeholder="Reported symptoms, vitals, onset..." />
                        <asp:RequiredFieldValidator ID="rfvSymptoms" runat="server" ControlToValidate="txtSymptoms"
                            ValidationGroup="VisitForm" ErrorMessage="Symptoms are required." CssClass="text-danger small" Display="Dynamic" />
                    </div>

                    <div class="mb-3">
                        <label class="form-label small fw-semibold">Diagnosis *</label>
                        <asp:TextBox ID="txtDiagnosis" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2"
                            placeholder="Clinical diagnosis" />
                        <asp:RequiredFieldValidator ID="rfvDiagnosis" runat="server" ControlToValidate="txtDiagnosis"
                            ValidationGroup="VisitForm" ErrorMessage="Diagnosis is required." CssClass="text-danger small" Display="Dynamic" />
                    </div>

                    <div class="mb-3">
                        <label class="form-label small fw-semibold">Prescription (Medicines, Dosage &amp; Duration)</label>
                        <asp:TextBox ID="txtPrescription" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3"
                            placeholder="e.g. Amoxicillin 500mg 1 tab TID x 5 days; Paracetamol 500mg PRN" />
                    </div>

                    <div class="mb-4">
                        <label class="form-label small fw-semibold">Lab / Clinical Notes</label>
                        <asp:TextBox ID="txtLabNotes" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2"
                            placeholder="Optional lab tests or follow-up instructions" />
                    </div>

                    <div class="d-flex gap-2">
                        <asp:Button ID="btnSaveVisit" runat="server" Text="Save Medical Record &amp; Complete Visit"
                            CssClass="btn btn-teal flex-fill" ValidationGroup="VisitForm" OnClick="btnSaveVisit_Click" />
                        <asp:Button ID="btnClearVisit" runat="server" Text="Clear" CssClass="btn btn-outline-secondary"
                            CausesValidation="false" OnClick="btnClearVisit_Click" />
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>