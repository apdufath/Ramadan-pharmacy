using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Web.UI; 
using System.Web.UI.WebControls;
using RamadaanClinicManagementSystem.Helpers;

namespace RamadaanClinicManagementSystem.Admin
{ 
    public partial class Users : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            AuthHelper.RequireRoles(AuthHelper.RoleAdmin);

            if (!IsPostBack)
            {
                ToggleSpecializationField();
                BindUsersGrid();
            }
        }

        protected void ddlRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            ToggleSpecializationField();
        }

        private void ToggleSpecializationField() 
        {
            bool isDoctor = string.Equals(ddlRole.SelectedValue, AuthHelper.RoleDoctor, StringComparison.OrdinalIgnoreCase);
            pnlSpecialization.Visible = isDoctor;
            if (!isDoctor)
            {
                txtSpecialization.Text = string.Empty;
            }
        }

        protected void btnSaveUser_Click(object sender, EventArgs e)
        {
            AuthHelper.RequireRoles(AuthHelper.RoleAdmin);
            if (!Page.IsValid) return;

            string fullName = SecurityHelper.CleanText(txtFullName.Text);
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            string role = ddlRole.SelectedValue;
            string specialization = SecurityHelper.CleanText(txtSpecialization.Text);
            string phone = SecurityHelper.CleanText(txtPhone.Text);
            bool isActive = chkIsActive.Checked;

            int editUserId = int.TryParse(hfEditUserId.Value, out int parsedId) ? parsedId : 0;
            bool isEdit = editUserId > 0;

            if (string.IsNullOrWhiteSpace(fullName) || fullName.Length > 120)
            {
                ShowAlert("Full name must be between 1 and 120 characters.", "danger");
                return;
            }

            if (!SecurityHelper.IsValidUsername(username))
            {
                ShowAlert("Username must be 3-60 characters (letters, numbers, dot, underscore, hyphen).", "danger");
                return;
            }

            if (!SecurityHelper.IsValidPhone(phone))
            {
                ShowAlert("Please enter a valid phone number.", "danger");
                return;
            }

            if (string.Equals(role, AuthHelper.RoleDoctor, StringComparison.OrdinalIgnoreCase) && string.IsNullOrWhiteSpace(specialization))
            {
                ShowAlert("Specialization is required when creating or updating a Doctor account.", "danger");
                return;
            }

            if (!isEdit && string.IsNullOrEmpty(password))
            {
                ShowAlert("Password is required for a new user account.", "danger");
                return;
            }

            if (!string.IsNullOrEmpty(password) && !SecurityHelper.IsStrongPassword(password))
            {
                ShowAlert("Password must be at least 8 characters and include both letters and numbers.", "danger");
                return;
            }

            if (!TrySaveUploadedProfileImage(fuProfileImage, role, hfExistingImage.Value, out string finalImagePath, out string uploadError))
            {
                ShowAlert(uploadError, "danger");
                return;
            }

            string dupSql = "SELECT COUNT(*) FROM dbo.Users WHERE Username = @Username AND UserID <> @UserID;";
            int dupCount = Convert.ToInt32(DBHelper.ExecuteScalar(
                dupSql,
                new SqlParameter("@Username", SqlDbType.NVarChar, 60) { Value = username },
                new SqlParameter("@UserID", SqlDbType.Int) { Value = editUserId }));

            if (dupCount > 0)
            {
                ShowAlert("That username is already taken by another account.", "danger");
                return;
            }

            object specParamValue = string.Equals(role, AuthHelper.RoleDoctor, StringComparison.OrdinalIgnoreCase)
                ? (object)specialization
                : DBNull.Value;

            if (!isEdit)
            {
                string passwordHash = SecurityHelper.HashPassword(password);
                string insertSql = @"
                    INSERT INTO dbo.Users (FullName, Username, PasswordHash, Role, Specialization, Phone, ProfileImage, IsActive)
                    VALUES (@FullName, @Username, @PasswordHash, @Role, @Specialization, @Phone, @ProfileImage, @IsActive);";

                DBHelper.ExecuteNonQuery(
                    insertSql,
                    new SqlParameter("@FullName", SqlDbType.NVarChar, 120) { Value = fullName },
                    new SqlParameter("@Username", SqlDbType.NVarChar, 60) { Value = username },
                    new SqlParameter("@PasswordHash", SqlDbType.NVarChar, 255) { Value = passwordHash },
                    new SqlParameter("@Role", SqlDbType.NVarChar, 20) { Value = role },
                    new SqlParameter("@Specialization", SqlDbType.NVarChar, 100) { Value = specParamValue },
                    new SqlParameter("@Phone", SqlDbType.NVarChar, 30) { Value = phone },
                    new SqlParameter("@ProfileImage", SqlDbType.NVarChar, 255) { Value = finalImagePath },
                    new SqlParameter("@IsActive", SqlDbType.Bit) { Value = isActive });

                ShowAlert("User account and profile photo created successfully.", "success");
            }
            else
            {
                if (!string.IsNullOrEmpty(password))
                {
                    string passwordHash = SecurityHelper.HashPassword(password);
                    string updateWithPassSql = @"
                        UPDATE dbo.Users
                        SET FullName = @FullName,
                            Username = @Username,
                            PasswordHash = @PasswordHash,
                            Role = @Role,
                            Specialization = @Specialization,
                            Phone = @Phone,
                            ProfileImage = @ProfileImage,
                            IsActive = @IsActive
                        WHERE UserID = @UserID;";

                    DBHelper.ExecuteNonQuery(
                        updateWithPassSql,
                        new SqlParameter("@FullName", SqlDbType.NVarChar, 120) { Value = fullName },
                        new SqlParameter("@Username", SqlDbType.NVarChar, 60) { Value = username },
                        new SqlParameter("@PasswordHash", SqlDbType.NVarChar, 255) { Value = passwordHash },
                        new SqlParameter("@Role", SqlDbType.NVarChar, 20) { Value = role },
                        new SqlParameter("@Specialization", SqlDbType.NVarChar, 100) { Value = specParamValue },
                        new SqlParameter("@Phone", SqlDbType.NVarChar, 30) { Value = phone },
                        new SqlParameter("@ProfileImage", SqlDbType.NVarChar, 255) { Value = finalImagePath },
                        new SqlParameter("@IsActive", SqlDbType.Bit) { Value = isActive },
                        new SqlParameter("@UserID", SqlDbType.Int) { Value = editUserId });
                }
                else
                {
                    string updateNoPassSql = @"
                        UPDATE dbo.Users
                        SET FullName = @FullName,
                            Username = @Username,
                            Role = @Role,
                            Specialization = @Specialization,
                            Phone = @Phone,
                            ProfileImage = @ProfileImage,
                            IsActive = @IsActive
                        WHERE UserID = @UserID;";

                    DBHelper.ExecuteNonQuery(
                        updateNoPassSql,
                        new SqlParameter("@FullName", SqlDbType.NVarChar, 120) { Value = fullName },
                        new SqlParameter("@Username", SqlDbType.NVarChar, 60) { Value = username },
                        new SqlParameter("@Role", SqlDbType.NVarChar, 20) { Value = role },
                        new SqlParameter("@Specialization", SqlDbType.NVarChar, 100) { Value = specParamValue },
                        new SqlParameter("@Phone", SqlDbType.NVarChar, 30) { Value = phone },
                        new SqlParameter("@ProfileImage", SqlDbType.NVarChar, 255) { Value = finalImagePath },
                        new SqlParameter("@IsActive", SqlDbType.Bit) { Value = isActive },
                        new SqlParameter("@UserID", SqlDbType.Int) { Value = editUserId });
                }

                if (AuthHelper.CurrentUserId.HasValue && AuthHelper.CurrentUserId.Value == editUserId)
                {
                    Session["ProfileImage"] = finalImagePath;
                }

                ShowAlert("User account updated successfully.", "success");
            }

            ResetForm();
            BindUsersGrid();
        }

        private bool TrySaveUploadedProfileImage(FileUpload uploadControl, string role, string existingImage, out string savedVirtualPath, out string errorMessage)
        {
            errorMessage = string.Empty;
            string defaultByRole = string.Equals(role, AuthHelper.RoleDoctor, StringComparison.OrdinalIgnoreCase)
                ? "~/images/doctor.webp"
                : "~/images/user.webp";

            if (uploadControl != null && uploadControl.HasFile)
            {
                string ext = Path.GetExtension(uploadControl.FileName)?.ToLowerInvariant() ?? string.Empty;
                string[] allowedExts = { ".jpg", ".jpeg", ".png", ".webp" };

                if (Array.IndexOf(allowedExts, ext) < 0)
                {
                    savedVirtualPath = NormalizeSafeImagePath(existingImage, defaultByRole);
                    errorMessage = "Only .jpg, .jpeg, .png, or .webp images are allowed for user profile photos.";
                    return false;
                }

                if (uploadControl.PostedFile.ContentLength > 3 * 1024 * 1024)
                {
                    savedVirtualPath = NormalizeSafeImagePath(existingImage, defaultByRole);
                    errorMessage = "Profile photo size must not exceed 3 MB.";
                    return false;
                }

                string virtualFolder = "~/images/users/";
                string physicalFolder = Server.MapPath(virtualFolder);

                if (!Directory.Exists(physicalFolder))
                {
                    Directory.CreateDirectory(physicalFolder);
                }

                string uniqueFileName = "user_" + Guid.NewGuid().ToString("N") + ext;
                string fullPhysicalPath = Path.Combine(physicalFolder, uniqueFileName);
                uploadControl.SaveAs(fullPhysicalPath);

                savedVirtualPath = virtualFolder + uniqueFileName;
                return true;
            }

            savedVirtualPath = NormalizeSafeImagePath(existingImage, defaultByRole);
            return true;
        }

        private string NormalizeSafeImagePath(string rawPath, string fallbackPath)
        {
            if (string.IsNullOrWhiteSpace(rawPath))
            {
                return fallbackPath;
            }

            string clean = rawPath.Trim().Replace("\\", "/");
            while (clean.StartsWith("../") || clean.StartsWith("./"))
            {
                if (clean.StartsWith("../"))
                {
                    clean = clean.Substring(3);
                }
                else if (clean.StartsWith("./"))
                {
                    clean = clean.Substring(2);
                }
            }

            if (clean.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                clean.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            {
                return clean;
            }

            if (clean.StartsWith("~/"))
            {
                return clean;
            }

            if (clean.StartsWith("/"))
            {
                return "~" + clean;
            }

            return "~/" + clean.TrimStart('/');
        }

        protected void gvUsers_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            AuthHelper.RequireRoles(AuthHelper.RoleAdmin);

            if (!int.TryParse(e.CommandArgument?.ToString(), out int userId))
            {
                return;
            }

            if (e.CommandName == "EditUser")
            {
                DataTable dt = DBHelper.ExecuteQuery(
                    "SELECT UserID, FullName, Username, Role, Specialization, Phone, ProfileImage, IsActive FROM dbo.Users WHERE UserID = @UserID;",
                    new SqlParameter("@UserID", SqlDbType.Int) { Value = userId });

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    hfEditUserId.Value = row["UserID"].ToString();
                    txtFullName.Text = row["FullName"].ToString();
                    txtUsername.Text = row["Username"].ToString();
                    txtPassword.Text = string.Empty;
                    ddlRole.SelectedValue = row["Role"].ToString();
                    ToggleSpecializationField();
                    txtSpecialization.Text = row["Specialization"] == DBNull.Value ? string.Empty : row["Specialization"].ToString();
                    txtPhone.Text = row["Phone"].ToString();
                    chkIsActive.Checked = Convert.ToBoolean(row["IsActive"]);

                    string roleVal = row["Role"].ToString();
                    string defaultByRole = string.Equals(roleVal, AuthHelper.RoleDoctor, StringComparison.OrdinalIgnoreCase)
                        ? "~/images/doctor.webp"
                        : "~/images/user.webp";

                    string dbImg = row["ProfileImage"] == DBNull.Value ? string.Empty : row["ProfileImage"].ToString().Trim();
                    string safeImg = NormalizeSafeImagePath(dbImg, defaultByRole);
                    hfExistingImage.Value = safeImg;

                    imgCurrentUserPhoto.ImageUrl = ResolveClientUrl(safeImg);
                    pnlCurrentPhoto.Visible = true;

                    litFormTitle.Text = "Edit Account #" + userId;
                    litPasswordHint.Text = "(Optional)";
                    btnCancelEdit.Visible = true;
                }
            }
            else if (e.CommandName == "ToggleActive")
            {
                if (AuthHelper.CurrentUserId.HasValue && AuthHelper.CurrentUserId.Value == userId)
                {
                    ShowAlert("You cannot deactivate your own currently logged-in account.", "warning");
                    return;
                }

                DBHelper.ExecuteNonQuery(
                    "UPDATE dbo.Users SET IsActive = CASE WHEN IsActive = 1 THEN 0 ELSE 1 END WHERE UserID = @UserID;",
                    new SqlParameter("@UserID", SqlDbType.Int) { Value = userId });

                ShowAlert("Account status updated.", "success");
                BindUsersGrid();
            }
        }

        protected void btnCancelEdit_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            BindUsersGrid();
        }

        protected void btnResetSearch_Click(object sender, EventArgs e)
        {
            txtSearch.Text = string.Empty;
            BindUsersGrid();
        }

        private void ResetForm()
        {
            hfEditUserId.Value = "0";
            hfExistingImage.Value = string.Empty;
            pnlCurrentPhoto.Visible = false;
            txtFullName.Text = string.Empty;
            txtUsername.Text = string.Empty;
            txtPassword.Text = string.Empty;
            ddlRole.SelectedValue = AuthHelper.RoleReceptionist;
            txtSpecialization.Text = string.Empty;
            txtPhone.Text = string.Empty;
            chkIsActive.Checked = true;
            litFormTitle.Text = "Add New Account";
            litPasswordHint.Text = "*";
            btnCancelEdit.Visible = false;
            ToggleSpecializationField();
        }

        private void BindUsersGrid()
        {
            string keyword = txtSearch.Text.Trim();
            string sql = @"
                SELECT
                    UserID,
                    FullName,
                    Username,
                    Role,
                    ISNULL(Specialization, N'—') AS Specialization,
                    Phone,
                    ProfileImage,
                    CASE WHEN IsActive = 1 THEN N'Active' ELSE N'Inactive' END AS StatusText
                FROM dbo.Users
                WHERE (@Keyword = N''
                    OR FullName LIKE N'%' + @Keyword + N'%'
                    OR Username LIKE N'%' + @Keyword + N'%'
                    OR Role LIKE N'%' + @Keyword + N'%'
                    OR ISNULL(Specialization, N'') LIKE N'%' + @Keyword + N'%')
                ORDER BY Role ASC, FullName ASC;";

            DataTable dt = DBHelper.ExecuteQuery(
                sql,
                new SqlParameter("@Keyword", SqlDbType.NVarChar, 120) { Value = keyword });

            gvUsers.DataSource = dt;
            gvUsers.DataBind();
        }

        private void ShowAlert(string message, string type)
        {
            if (Master is SiteMaster master)
            {
                master.ShowAlert(message, type);
            }
        }
    }
}
