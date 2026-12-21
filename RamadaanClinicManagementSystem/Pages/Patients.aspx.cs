using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;
using RamadaanClinicManagementSystem.Helpers;

namespace RamadaanClinicManagementSystem.Pages
{
    public partial class Patients : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            AuthHelper.RequireRoles(AuthHelper.RoleAdmin, AuthHelper.RoleReceptionist);

            if (!IsPostBack)
            {
                BindPatientsGrid();
            }
        }

        protected void btnSavePatient_Click(object sender, EventArgs e)
        {
            AuthHelper.RequireRoles(AuthHelper.RoleAdmin, AuthHelper.RoleReceptionist);
            if (!Page.IsValid) return;

            string fullName = SecurityHelper.CleanText(txtFullName.Text);
            string gender = ddlGender.SelectedValue;
            string phone = SecurityHelper.CleanText(txtPhone.Text);
            string bloodGroup = string.IsNullOrWhiteSpace(ddlBloodGroup.SelectedValue) ? null : ddlBloodGroup.SelectedValue.Trim();
            string address = SecurityHelper.CleanText(txtAddress.Text);

            if (string.IsNullOrWhiteSpace(fullName) || fullName.Length > 120)
            {
                ShowAlert("Full name must be between 1 and 120 characters.", "danger");
                return;
            }

            if (gender != "Male" && gender != "Female" && gender != "Other")
            {
                ShowAlert("Please select a valid gender.", "danger");
                return;
            }

            if (!SecurityHelper.IsValidPhone(phone))
            {
                ShowAlert("Please enter a valid phone number.", "danger");
                return;
            }

            object dobParamValue = DBNull.Value;
            if (!string.IsNullOrWhiteSpace(txtDob.Text))
            {
                if (DateTime.TryParse(txtDob.Text.Trim(), out DateTime dob))
                {
                    if (dob > DateTime.Today)
                    {
                        ShowAlert("Date of birth cannot be in the future.", "danger");
                        return;
                    }
                    dobParamValue = dob.Date;
                }
                else
                {
                    ShowAlert("Invalid date of birth format.", "danger");
                    return;
                }
            }

            object bloodParamValue = string.IsNullOrEmpty(bloodGroup) ? (object)DBNull.Value : bloodGroup;
            object addressParamValue = string.IsNullOrEmpty(address) ? (object)DBNull.Value : address;

            int patientId = int.TryParse(hfPatientId.Value, out int parsedId) ? parsedId : 0;

            if (patientId == 0)
            {
                string insertSql = @"
                    INSERT INTO dbo.Patients (FullName, Gender, Phone, DateOfBirth, BloodGroup, Address)
                    VALUES (@FullName, @Gender, @Phone, @DateOfBirth, @BloodGroup, @Address);";

                DBHelper.ExecuteNonQuery(
                    insertSql,
                    new SqlParameter("@FullName", SqlDbType.NVarChar, 120) { Value = fullName },
                    new SqlParameter("@Gender", SqlDbType.NVarChar, 15) { Value = gender },
                    new SqlParameter("@Phone", SqlDbType.NVarChar, 30) { Value = phone },
                    new SqlParameter("@DateOfBirth", SqlDbType.Date) { Value = dobParamValue },
                    new SqlParameter("@BloodGroup", SqlDbType.NVarChar, 5) { Value = bloodParamValue },
                    new SqlParameter("@Address", SqlDbType.NVarChar, 250) { Value = addressParamValue });

                ShowAlert("Patient registered successfully.", "success");
            }
            else
            {
                string updateSql = @"
                    UPDATE dbo.Patients
                    SET FullName = @FullName,
                        Gender = @Gender,
                        Phone = @Phone,
                        DateOfBirth = @DateOfBirth,
                        BloodGroup = @BloodGroup,
                        Address = @Address
                    WHERE PatientID = @PatientID;";

                DBHelper.ExecuteNonQuery(
                    updateSql,
                    new SqlParameter("@FullName", SqlDbType.NVarChar, 120) { Value = fullName },
                    new SqlParameter("@Gender", SqlDbType.NVarChar, 15) { Value = gender },
                    new SqlParameter("@Phone", SqlDbType.NVarChar, 30) { Value = phone },
                    new SqlParameter("@DateOfBirth", SqlDbType.Date) { Value = dobParamValue },
                    new SqlParameter("@BloodGroup", SqlDbType.NVarChar, 5) { Value = bloodParamValue },
                    new SqlParameter("@Address", SqlDbType.NVarChar, 250) { Value = addressParamValue },
                    new SqlParameter("@PatientID", SqlDbType.Int) { Value = patientId });

                ShowAlert("Patient information updated successfully.", "success");
            }

            ResetForm();
            BindPatientsGrid();
        }

        protected void gvPatients_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            AuthHelper.RequireRoles(AuthHelper.RoleAdmin, AuthHelper.RoleReceptionist);

            if (!int.TryParse(e.CommandArgument?.ToString(), out int patientId))
            {
                return;
            }

            if (e.CommandName == "EditPatient")
            {
                DataTable dt = DBHelper.ExecuteQuery(
                    "SELECT PatientID, FullName, Gender, Phone, DateOfBirth, BloodGroup, Address FROM dbo.Patients WHERE PatientID = @PatientID;",
                    new SqlParameter("@PatientID", SqlDbType.Int) { Value = patientId });

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    hfPatientId.Value = row["PatientID"].ToString();
                    txtFullName.Text = row["FullName"].ToString();
                    ddlGender.SelectedValue = row["Gender"].ToString();
                    txtPhone.Text = row["Phone"].ToString();
                    txtDob.Text = row["DateOfBirth"] == DBNull.Value
                        ? string.Empty
                        : Convert.ToDateTime(row["DateOfBirth"]).ToString("yyyy-MM-dd");
                    ddlBloodGroup.SelectedValue = row["BloodGroup"] == DBNull.Value ? string.Empty : row["BloodGroup"].ToString();
                    txtAddress.Text = row["Address"] == DBNull.Value ? string.Empty : row["Address"].ToString();

                    litPatientFormTitle.Text = "Edit Patient #" + patientId;
                    btnCancelPatient.Visible = true;
                }
            }
            else if (e.CommandName == "ViewDetails")
            {
                LoadPatientDetailsAndHistory(patientId);
            }
        }

        private void LoadPatientDetailsAndHistory(int patientId)
        {
            DataTable dtPatient = DBHelper.ExecuteQuery(
                "SELECT PatientID, FullName, Gender, Phone, DateOfBirth, BloodGroup, Address FROM dbo.Patients WHERE PatientID = @PatientID;",
                new SqlParameter("@PatientID", SqlDbType.Int) { Value = patientId });

            if (dtPatient.Rows.Count == 0)
            {
                ShowAlert("Patient record not found.", "warning");
                return;
            }

            DataRow pRow = dtPatient.Rows[0];
            litSelectedPatientName.Text = Server.HtmlEncode(pRow["FullName"].ToString());
            litDetailPhone.Text = Server.HtmlEncode(pRow["Phone"].ToString());
            string blood = pRow["BloodGroup"] == DBNull.Value ? "N/A" : pRow["BloodGroup"].ToString();
            litDetailGenderBlood.Text = $"{Server.HtmlEncode(pRow["Gender"].ToString())} / {Server.HtmlEncode(blood)}";
            litDetailDob.Text = pRow["DateOfBirth"] == DBNull.Value
                ? "N/A"
                : Convert.ToDateTime(pRow["DateOfBirth"]).ToString("dd MMM yyyy");
            litDetailAddress.Text = pRow["Address"] == DBNull.Value || string.IsNullOrWhiteSpace(pRow["Address"].ToString())
                ? "N/A"
                : Server.HtmlEncode(pRow["Address"].ToString());

            string historySql = @"
                SELECT
                    CONVERT(VARCHAR(16), mr.VisitDate, 120) AS VisitDateFormatted,
                    u.FullName AS DoctorName,
                    mr.Symptoms,
                    mr.Diagnosis,
                    ISNULL(mr.PrescriptionText, N'—') AS PrescriptionText,
                    ISNULL(mr.LabNotes, N'—') AS LabNotes
                FROM dbo.MedicalRecords mr
                INNER JOIN dbo.Users u ON mr.DoctorUserID = u.UserID
                WHERE mr.PatientID = @PatientID
                ORDER BY mr.VisitDate DESC;";

            DataTable dtHistory = DBHelper.ExecuteQuery(
                historySql,
                new SqlParameter("@PatientID", SqlDbType.Int) { Value = patientId });

            gvMedicalHistory.DataSource = dtHistory;
            gvMedicalHistory.DataBind();
            pnlPatientDetails.Visible = true;
        }

        protected void btnCloseDetails_Click(object sender, EventArgs e)
        {
            pnlPatientDetails.Visible = false;
        }

        protected void btnSearchPatient_Click(object sender, EventArgs e)
        {
            BindPatientsGrid();
        }

        protected void btnClearPatientSearch_Click(object sender, EventArgs e)
        {
            txtSearchPatient.Text = string.Empty;
            BindPatientsGrid();
        }

        protected void btnCancelPatient_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        private void ResetForm()
        {
            hfPatientId.Value = "0";
            txtFullName.Text = string.Empty;
            ddlGender.SelectedIndex = 0;
            txtPhone.Text = string.Empty;
            txtDob.Text = string.Empty;
            ddlBloodGroup.SelectedIndex = 0;
            txtAddress.Text = string.Empty;
            litPatientFormTitle.Text = "Register Patient";
            btnCancelPatient.Visible = false;
        }

        private void BindPatientsGrid()
        {
            string keyword = txtSearchPatient.Text.Trim();
            string sql = @"
                SELECT
                    PatientID,
                    FullName,
                    Gender,
                    Phone,
                    ISNULL(BloodGroup, N'—') AS BloodGroup,
                    CASE WHEN DateOfBirth IS NULL THEN N'—' ELSE CONVERT(VARCHAR(11), DateOfBirth, 106) END AS DobFormatted
                FROM dbo.Patients
                WHERE (@Keyword = N''
                    OR FullName LIKE N'%' + @Keyword + N'%'
                    OR Phone LIKE N'%' + @Keyword + N'%')
                ORDER BY PatientID DESC;";

            DataTable dt = DBHelper.ExecuteQuery(
                sql,
                new SqlParameter("@Keyword", SqlDbType.NVarChar, 120) { Value = keyword });

            gvPatients.DataSource = dt;
            gvPatients.DataBind();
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