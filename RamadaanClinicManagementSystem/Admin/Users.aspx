<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Users.aspx.cs" Inherits="RamadaanClinicManagementSystem.Admin.Users" %>

<asp:Content ID="TitleContent" ContentPlaceHolderID="TitleContent" runat="server">
    User &amp; Doctor Management
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">
    <style>
        .rcms-users-wrap {
            animation: rcmsUsersFade 0.4s cubic-bezier(0.22, 1, 0.36, 1) both;
        }
 
        @keyframes rcmsUsersFade {
            from { opacity: 0; transform: translateY(10px); }
            to { opacity: 1; transform: translateY(0); }
        }

        .rcms-card {
            background: linear-gradient(160deg, rgba(255, 255, 255, 0.88) 0%, rgba(240, 249, 255, 0.78) 100%);
            backdrop-filter: blur(22px) saturate(165%);
            -webkit-backdrop-filter: blur(22px) saturate(165%);
            border: 1px solid rgba(255, 255, 255, 0.94);
            box-shadow: 0 14px 32px rgba(11, 44, 77, 0.09), inset 0 1px 0 rgba(255, 255, 255, 0.96);
            border-radius: 22px;
            overflow: hidden;
        }

        .rcms-card-header {
            background: linear-gradient(95deg, #0b2c4d 0%, #0284c7 100%);
            color: #ffffff;
            padding: 0.85rem 1.2rem;
            display: flex;
            align-items: center;
            justify-content: space-between;
            border-bottom: 1px solid rgba(255, 255, 255, 0.2);
        }

        .rcms-card-body {
            padding: 1.2rem;
        }

        .btn-teal {
            background: linear-gradient(100deg, #0b2c4d 0%, #0284c7 100%);
            border: none;
            color: #ffffff !important;
            font-weight: 600;
            border-radius: 12px;
            box-shadow: 0 6px 16px rgba(2, 132, 199, 0.24);
            transition: transform 0.2s ease, box-shadow 0.2s ease;
        }

        .btn-teal:hover {
            transform: translateY(-1px);
            box-shadow: 0 10px 22px rgba(2, 132, 199, 0.34);
            color: #ffffff !important;
        }

        .btn-outline-teal {
            border: 1px solid #0284c7;
            color: #0369a1;
            background: rgba(255, 255, 255, 0.85);
            font-weight: 600;
            border-radius: 10px;
        }

        .btn-outline-teal:hover {
            background: #0284c7;
            color: #ffffff;
        }

        .rcms-grid-avatar {
            width: 34px;
            height: 34px;
            border-radius: 50%;
            object-fit: cover;
            border: 1.5px solid rgba(2, 132, 199, 0.45);
            box-shadow: 0 2px 6px rgba(2, 132, 199, 0.16);
        }

        .rcms-edit-preview {
            width: 44px;
            height: 44px;
            border-radius: 50%;
            object-fit: cover;
            border: 2px solid rgba(2, 132, 199, 0.45);
        }
    </style>

    <div class="rcms-users-wrap">
        <div class="d-flex flex-wrap align-items-center justify-content-between gap-2 mb-4">
            <div>
                <h4 class="fw-bold mb-1">Staff &amp; Doctor Accounts</h4>
                <div class="text-muted small">Create accounts, upload individual user photos, assign doctor specializations, and manage access status.</div>
            </div>
        </div>

        <div class="row g-4">
            <div class="col-12 col-lg-4">
                <div class="rcms-card">
                    <div class="rcms-card-header">
                        <h6 class="fw-bold mb-0">
                            <i class="bi bi-person-plus-fill me-2"></i>
                            <asp:Literal ID="litFormTitle" runat="server">Add New Account</asp:Literal>
                        </h6>
                    </div>
                    <div class="rcms-card-body">
                        <asp:HiddenField ID="hfEditUserId" runat="server" Value="0" />
                        <asp:HiddenField ID="hfExistingImage" runat="server" Value="" />

                        <div class="mb-3">
                            <label class="form-label small fw-semibold">Full Name *</label>
                            <asp:TextBox ID="txtFullName" runat="server" CssClass="form-control" placeholder="e.g. Dr. Halima Hassan" />
                            <asp:RequiredFieldValidator ID="rfvFullName" runat="server" ControlToValidate="txtFullName"
                                ValidationGroup="UserForm" ErrorMessage="Full name is required." CssClass="text-danger small" Display="Dynamic" />
                        </div>

                        <div class="mb-3">
                            <label class="form-label small fw-semibold">Username *</label>
                            <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control" placeholder="e.g. dr.halima" />
                            <asp:RequiredFieldValidator ID="rfvUsername" runat="server" ControlToValidate="txtUsername"
                                ValidationGroup="UserForm" ErrorMessage="Username is required." CssClass="text-danger small" Display="Dynamic" />
                        </div>

                        <div class="mb-3">
                            <label class="form-label small fw-semibold">
                                Password <asp:Literal ID="litPasswordHint" runat="server">*</asp:Literal>
                            </label>
                            <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control" TextMode="Password" placeholder="Min 8 chars, letters &amp; digits" />
                            <div class="form-text small">Leave blank when editing an existing user to keep current password.</div>
                        </div>

                        <div class="mb-3">
                            <label class="form-label small fw-semibold">Role *</label>
                            <asp:DropDownList ID="ddlRole" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="ddlRole_SelectedIndexChanged">
                                <asp:ListItem Value="Receptionist" Text="Receptionist" Selected="True"></asp:ListItem>
                                <asp:ListItem Value="Doctor" Text="Doctor"></asp:ListItem>
                                <asp:ListItem Value="Admin" Text="Admin"></asp:ListItem>
                            </asp:DropDownList>
                        </div>

                        <asp:Panel ID="pnlSpecialization" runat="server" Visible="false" CssClass="mb-3">
                            <label class="form-label small fw-semibold">Doctor Specialization *</label>
                            <asp:TextBox ID="txtSpecialization" runat="server" CssClass="form-control" placeholder="e.g. General Medicine, Pediatrics" />
                        </asp:Panel>

                        <div class="mb-3">
                            <label class="form-label small fw-semibold">Phone *</label>
                            <asp:TextBox ID="txtPhone" runat="server" CssClass="form-control" placeholder="+252-63-4000000" />
                            <asp:RequiredFieldValidator ID="rfvPhone" runat="server" ControlToValidate="txtPhone"
                                ValidationGroup="UserForm" ErrorMessage="Phone number is required." CssClass="text-danger small" Display="Dynamic" />
                        </div>

                        <div class="mb-3">
                            <label class="form-label small fw-semibold" for="<%= fuProfileImage.ClientID %>">
                                Profile Photo
                            </label>
                            <div class="d-flex align-items-center gap-2 mb-2" id="pnlCurrentPhoto" runat="server" visible="false">
                                <asp:Image ID="imgCurrentUserPhoto" runat="server" CssClass="rcms-edit-preview" AlternateText="Current Photo" />
                                <span class="small text-muted">Current user photo</span>
                            </div>
                            <asp:FileUpload ID="fuProfileImage" runat="server" CssClass="form-control" accept=".jpg,.jpeg,.png,.webp" />
                            <div class="form-text small">Upload a unique photo (.jpg, .png, .webp). Optional when editing.</div>
                        </div>

                        <div class="form-check mb-4">
                            <asp:CheckBox ID="chkIsActive" runat="server" Checked="true" CssClass="form-check-input" />
                            <label class="form-check-label small fw-semibold" for="<%= chkIsActive.ClientID %>">
                                Account Active
                            </label>
                        </div>

                        <div class="d-flex gap-2">
                            <asp:Button ID="btnSaveUser" runat="server" Text="Save Account" CssClass="btn btn-teal flex-fill"
                                ValidationGroup="UserForm" OnClick="btnSaveUser_Click" />
                            <asp:Button ID="btnCancelEdit" runat="server" Text="Cancel" CssClass="btn btn-outline-secondary"
                                CausesValidation="false" Visible="false" OnClick="btnCancelEdit_Click" />
                        </div>
                    </div>
                </div>
            </div>

            <div class="col-12 col-lg-8">
                <div class="rcms-card">
                    <div class="rcms-card-header flex-wrap gap-2">
                        <h6 class="fw-bold mb-0"><i class="bi bi-people me-2"></i>System Users</h6>
                        <div class="d-flex gap-2">
                            <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control form-control-sm" placeholder="Search name, username, role..." />
                            <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn btn-sm btn-light fw-semibold"
                                CausesValidation="false" OnClick="btnSearch_Click" />
                            <asp:Button ID="btnResetSearch" runat="server" Text="Reset" CssClass="btn btn-sm btn-outline-light"
                                CausesValidation="false" OnClick="btnResetSearch_Click" />
                        </div>
                    </div>
                    <div class="rcms-card-body">
                        <div class="table-responsive">
                            <asp:GridView ID="gvUsers" runat="server"
                                AutoGenerateColumns="False"
                                DataKeyNames="UserID"
                                EmptyDataText="No matching user accounts found."
                                CssClass="table table-hover align-middle small mb-0"
                                OnRowCommand="gvUsers_RowCommand">
                                <Columns>
                                    <asp:BoundField DataField="UserID" HeaderText="ID" />
                                    <asp:TemplateField HeaderText="Photo">
                                        <ItemTemplate>
                                            <img src='<%# ResolveClientUrl(string.IsNullOrWhiteSpace(Convert.ToString(Eval("ProfileImage"))) ? (string.Equals(Convert.ToString(Eval("Role")), "Doctor", StringComparison.OrdinalIgnoreCase) ? "~/images/doctor.webp" : "~/images/user.webp") : Convert.ToString(Eval("ProfileImage"))) %>'
                                                 alt="User" class="rcms-grid-avatar" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="FullName" HeaderText="Full Name" />
                                    <asp:BoundField DataField="Username" HeaderText="Username" />
                                    <asp:BoundField DataField="Role" HeaderText="Role" />
                                    <asp:BoundField DataField="Specialization" HeaderText="Specialization" />
                                    <asp:BoundField DataField="Phone" HeaderText="Phone" />
                                    <asp:BoundField DataField="StatusText" HeaderText="Status" />
                                    <asp:TemplateField HeaderText="Actions">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkEdit" runat="server"
                                                CommandName="EditUser"
                                                CommandArgument='<%# Eval("UserID") %>'
                                                CausesValidation="false"
                                                CssClass="btn btn-sm btn-outline-teal me-1"
                                                ToolTip="Edit User">
                                                <i class="bi bi-pencil-square"></i>
                                            </asp:LinkButton>

                                            <asp:LinkButton ID="lnkToggle" runat="server"
                                                CommandName="ToggleActive"
                                                CommandArgument='<%# Eval("UserID") %>'
                                                CausesValidation="false"
                                                OnClientClick="return confirm('Toggle active status for this account?');"
                                                CssClass="btn btn-sm btn-outline-warning"
                                                ToolTip="Activate / Deactivate">
                                                <i class="bi bi-arrow-repeat"></i>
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
    </div>
</asp:Content>
