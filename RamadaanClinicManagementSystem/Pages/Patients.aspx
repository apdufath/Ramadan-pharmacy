<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Patients.aspx.cs" Inherits="RamadaanClinicManagementSystem.Pages.Patients" %>

<asp:Content ID="TitleContent" ContentPlaceHolderID="TitleContent" runat="server">
    Patient Management
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="d-flex flex-wrap align-items-center justify-content-between gap-2 mb-4">
        <div>
            <h4 class="fw-bold mb-1">Patients Directory &amp; Registration</h4>
            <div class="text-muted small">Register new patients, update contact details, and inspect clinical visit history.</div>
        </div>
    </div>

    <div class="row g-4">
        <!-- Registration / Edit Form -->
        <div class="col-12 col-lg-4">
            <div class="rcms-card">
                <div class="rcms-card-header">
                    <h6 class="fw-bold mb-0">
                        <i class="bi bi-person-plus-fill me-2"></i>
                        <asp:Literal ID="litPatientFormTitle" runat="server">Register Patient</asp:Literal>
                    </h6>
                </div>
                <div class="rcms-card-body">
                    <asp:HiddenField ID="hfPatientId" runat="server" Value="0" />

                    <div class="mb-3">
                        <label class="form-label small fw-semibold">Full Name *</label>
                        <asp:TextBox ID="txtFullName" runat="server" CssClass="form-control" placeholder="Patient full name" />
                        <asp:RequiredFieldValidator ID="rfvFullName" runat="server" ControlToValidate="txtFullName"
                            ValidationGroup="PatientForm" ErrorMessage="Full name is required." CssClass="text-danger small" Display="Dynamic" />
                    </div>

                    <div class="row g-2 mb-3">
                        <div class="col-6">
                            <label class="form-label small fw-semibold">Gender *</label>
                            <asp:DropDownList ID="ddlGender" runat="server" CssClass="form-select">
                                <asp:ListItem Value="" Text="-- Select --"></asp:ListItem>
                                <asp:ListItem Value="Male" Text="Male"></asp:ListItem>
                                <asp:ListItem Value="Female" Text="Female"></asp:ListItem>
                                <asp:ListItem Value="Other" Text="Other"></asp:ListItem>
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rfvGender" runat="server" ControlToValidate="ddlGender" InitialValue=""
                                ValidationGroup="PatientForm" ErrorMessage="Gender is required." CssClass="text-danger small" Display="Dynamic" />
                        </div>

                        <div class="col-6">
                            <label class="form-label small fw-semibold">Blood Group</label>
                            <asp:DropDownList ID="ddlBloodGroup" runat="server" CssClass="form-select">
                                <asp:ListItem Value="" Text="Unknown"></asp:ListItem>
                                <asp:ListItem Value="A+" Text="A+"></asp:ListItem>
                                <asp:ListItem Value="A-" Text="A-"></asp:ListItem>
                                <asp:ListItem Value="B+" Text="B+"></asp:ListItem>
                                <asp:ListItem Value="B-" Text="B-"></asp:ListItem>
                                <asp:ListItem Value="AB+" Text="AB+"></asp:ListItem>
                                <asp:ListItem Value="AB-" Text="AB-"></asp:ListItem>
                                <asp:ListItem Value="O+" Text="O+"></asp:ListItem>
                                <asp:ListItem Value="O-" Text="O-"></asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>

                    <div class="row g-2 mb-3">
                        <div class="col-6">
                            <label class="form-label small fw-semibold">Phone *</label>
                            <asp:TextBox ID="txtPhone" runat="server" CssClass="form-control" placeholder="+252-63-4000000" />
                            <asp:RequiredFieldValidator ID="rfvPhone" runat="server" ControlToValidate="txtPhone"
                                ValidationGroup="PatientForm" ErrorMessage="Phone is required." CssClass="text-danger small" Display="Dynamic" />
                        </div>

                        <div class="col-6">
                            <label class="form-label small fw-semibold">Date of Birth</label>
                            <asp:TextBox ID="txtDob" runat="server" CssClass="form-control" TextMode="Date" />
                        </div>
                    </div>

                    <div class="mb-4">
                        <label class="form-label small fw-semibold">Address</label>
                        <asp:TextBox ID="txtAddress" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2" placeholder="District / neighborhood / street" />
                    </div>

                    <div class="d-flex gap-2">
                        <asp:Button ID="btnSavePatient" runat="server" Text="Save Patient" CssClass="btn btn-teal flex-fill"
                            ValidationGroup="PatientForm" OnClick="btnSavePatient_Click" />
                        <asp:Button ID="btnCancelPatient" runat="server" Text="Cancel" CssClass="btn btn-outline-secondary"
                            CausesValidation="false" Visible="false" OnClick="btnCancelPatient_Click" />
                    </div>
                </div>
            </div>
        </div>

        <!-- Patients Grid + Patient Details & Medical History -->
        <div class="col-12 col-lg-8">
            <div class="rcms-card mb-4">
                <div class="rcms-card-header flex-wrap gap-2">
                    <h6 class="fw-bold mb-0"><i class="bi bi-people me-2"></i>Registered Patients</h6>
                    <div class="d-flex gap-2">
                        <asp:TextBox ID="txtSearchPatient" runat="server" CssClass="form-control form-control-sm" placeholder="Search name or phone..." />
                        <asp:Button ID="btnSearchPatient" runat="server" Text="Search" CssClass="btn btn-sm btn-outline-teal"
                            CausesValidation="false" OnClick="btnSearchPatient_Click" />
                        <asp:Button ID="btnClearPatientSearch" runat="server" Text="Reset" CssClass="btn btn-sm btn-outline-secondary"
                            CausesValidation="false" OnClick="btnClearPatientSearch_Click" />
                    </div>
                </div>
                <div class="rcms-card-body">
                    <div class="table-responsive">
                        <asp:GridView ID="gvPatients" runat="server"
                            AutoGenerateColumns="False"
                            DataKeyNames="PatientID"
                            EmptyDataText="No patient records found."
                            CssClass="table table-hover align-middle small mb-0"
                            OnRowCommand="gvPatients_RowCommand">
                            <Columns>
                                <asp:BoundField DataField="PatientID" HeaderText="ID" />
                                <asp:BoundField DataField="FullName" HeaderText="Full Name" />
                                <asp:BoundField DataField="Gender" HeaderText="Gender" />
                                <asp:BoundField DataField="Phone" HeaderText="Phone" />
                                <asp:BoundField DataField="BloodGroup" HeaderText="Blood" />
                                <asp:BoundField DataField="DobFormatted" HeaderText="DOB" />
                                <asp:TemplateField HeaderText="Actions">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnkViewHistory" runat="server"
                                            CommandName="ViewDetails"
                                            CommandArgument='<%# Eval("PatientID") %>'
                                            CausesValidation="false"
                                            CssClass="btn btn-sm btn-outline-primary me-1"
                                            ToolTip="View Details &amp; Medical History">
                                            <i class="bi bi-journal-medical"></i>
                                        </asp:LinkButton>

                                        <asp:LinkButton ID="lnkEditPatient" runat="server"
                                            CommandName="EditPatient"
                                            CommandArgument='<%# Eval("PatientID") %>'
                                            CausesValidation="false"
                                            CssClass="btn btn-sm btn-outline-teal"
                                            ToolTip="Edit Patient">
                                            <i class="bi bi-pencil-square"></i>
                                        </asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>

            <!-- Selected Patient Profile & Visit History -->
            <asp:Panel ID="pnlPatientDetails" runat="server" Visible="false" CssClass="rcms-card">
                <div class="rcms-card-header">
                    <h6 class="fw-bold mb-0">
                        <i class="bi bi-clipboard2-heart-fill me-2"></i>
                        Patient Profile &amp; Medical History &mdash; <asp:Literal ID="litSelectedPatientName" runat="server"></asp:Literal>
                    </h6>
                    <asp:LinkButton ID="btnCloseDetails" runat="server" CausesValidation="false" CssClass="btn-close" OnClick="btnCloseDetails_Click" />
                </div>
                <div class="rcms-card-body">
                    <div class="row g-2 small mb-3 bg-light p-3 rounded">
                        <div class="col-sm-4"><strong>Phone:</strong> <asp:Literal ID="litDetailPhone" runat="server"></asp:Literal></div>
                        <div class="col-sm-4"><strong>Gender / Blood:</strong> <asp:Literal ID="litDetailGenderBlood" runat="server"></asp:Literal></div>
                        <div class="col-sm-4"><strong>DOB:</strong> <asp:Literal ID="litDetailDob" runat="server"></asp:Literal></div>
                        <div class="col-12 mt-1"><strong>Address:</strong> <asp:Literal ID="litDetailAddress" runat="server"></asp:Literal></div>
                    </div>

                    <h6 class="fw-bold small text-uppercase text-muted mb-2">Past Clinical Visits</h6>
                    <div class="table-responsive">
                        <asp:GridView ID="gvMedicalHistory" runat="server"
                            AutoGenerateColumns="False"
                            EmptyDataText="No clinical visit records recorded for this patient yet."
                            CssClass="table table-bordered table-sm align-middle small mb-0">
                            <Columns>
                                <asp:BoundField DataField="VisitDateFormatted" HeaderText="Visit Date" />
                                <asp:BoundField DataField="DoctorName" HeaderText="Doctor" />
                                <asp:BoundField DataField="Symptoms" HeaderText="Symptoms" />
                                <asp:BoundField DataField="Diagnosis" HeaderText="Diagnosis" />
                                <asp:BoundField DataField="PrescriptionText" HeaderText="Prescription" />
                                <asp:BoundField DataField="LabNotes" HeaderText="Lab Notes" />
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </asp:Panel>
        </div>
    </div>
</asp:Content>