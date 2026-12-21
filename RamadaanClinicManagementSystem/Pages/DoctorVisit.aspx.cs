using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;
using RamadaanClinicManagementSystem.Helpers;

namespace RamadaanClinicManagementSystem.Pages
{
    public partial class DoctorVisit : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            AuthHelper.RequireRoles(AuthHelper.RoleDoctor);

            if (!IsPostBack)
            {
                BindDoctorAppointments();
            }
        }

        protected void btnRefreshAppts_Click(object sender, EventArgs e)
        {
            BindDoctorAppointments();
        }

        private void BindDoctorAppointments()
        {
            if (!AuthHelper.CurrentUserId.HasValue) return;

            string sql = @"
                SELECT
                    a.AppointmentID,
                    a.PatientID,
                    CONVERT(VARCHAR(11), a.AppointmentDate, 106) AS DateFormatted,
                    CONVERT(VARCHAR(5), a.AppointmentTime, 108) AS TimeFormatted,
                    p.FullName AS PatientName,
                    a.Reason,
                    a.Status
                FROM dbo.Appointments a
                INNER JOIN dbo.Patients p ON a.PatientID = p.PatientID
                WHERE a.DoctorUserID = @DoctorUserID
                  AND a.Status IN (N'Pending', N'Confirmed')
                ORDER BY a.AppointmentDate ASC, a.AppointmentTime ASC;";

            DataTable dt = DBHelper.ExecuteQuery(
                sql,
                new SqlParameter("@DoctorUserID", SqlDbType.Int) { Value = AuthHelper.CurrentUserId.Value });

            gvDoctorAppointments.DataSource = dt;
            gvDoctorAppointments.DataBind();
        }

        protected void gvDoctorAppointments_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            AuthHelper.RequireRoles(AuthHelper.RoleDoctor);

            if (e.CommandName != "SelectVisit" || !int.TryParse(e.CommandArgument?.ToString(), out int apptId))
            {
                return;
            }

            string sql = @"
                SELECT a.AppointmentID, a.PatientID, a.Reason, p.FullName AS PatientName, p.Phone
                FROM dbo.Appointments a
                INNER JOIN dbo.Patients p ON a.PatientID = p.PatientID
                WHERE a.AppointmentID = @AppointmentID AND a.DoctorUserID = @DoctorUserID;";

            DataTable dt = DBHelper.ExecuteQuery(
                sql,
                new SqlParameter("@AppointmentID", SqlDbType.Int) { Value = apptId },
                new SqlParameter("@DoctorUserID", SqlDbType.Int) { Value = AuthHelper.CurrentUserId.Value });

            if (dt.Rows.Count == 0)
            {
                ShowAlert("Appointment not found or not assigned to your account.", "warning");
                return;
            }

            DataRow row = dt.Rows[0];
            int patientId = Convert.ToInt32(row["PatientID"]);
            hfSelectedAppointmentId.Value = apptId.ToString();
            hfSelectedPatientId.Value = patientId.ToString();
            litActivePatient.Text = $"{Server.HtmlEncode(row["PatientName"].ToString())} ({Server.HtmlEncode(row["Phone"].ToString())})";
            litActiveReason.Text = Server.HtmlEncode(row["Reason"].ToString());

            BindPatientPastHistory(patientId);
        }

        private void BindPatientPastHistory(int patientId)
        {
            string sql = @"
                SELECT
                    CONVERT(VARCHAR(11), VisitDate, 106) AS VisitDateFormatted,
                    Symptoms,
                    Diagnosis,
                    ISNULL(PrescriptionText, N'—') AS PrescriptionText
                FROM dbo.MedicalRecords
                WHERE PatientID = @PatientID
                ORDER BY VisitDate DESC;";

            DataTable dt = DBHelper.ExecuteQuery(
                sql,
                new SqlParameter("@PatientID", SqlDbType.Int) { Value = patientId });

            gvPastRecords.DataSource = dt;
            gvPastRecords.DataBind();
            pnlHistory.Visible = true;
        }

        protected void btnSaveVisit_Click(object sender, EventArgs e)
        {
            AuthHelper.RequireRoles(AuthHelper.RoleDoctor);
            if (!Page.IsValid) return;

            if (!int.TryParse(hfSelectedAppointmentId.Value, out int apptId) || apptId <= 0 ||
                !int.TryParse(hfSelectedPatientId.Value, out int patientId) || patientId <= 0 ||
                !AuthHelper.CurrentUserId.HasValue)
            {
                ShowAlert("Please select an appointment from 'My Assigned Appointments' before saving.", "warning");
                return;
            }

            string symptoms = SecurityHelper.CleanText(txtSymptoms.Text);
            string diagnosis = SecurityHelper.CleanText(txtDiagnosis.Text);
            string prescription = SecurityHelper.CleanText(txtPrescription.Text);
            string labNotes = SecurityHelper.CleanText(txtLabNotes.Text);

            if (string.IsNullOrWhiteSpace(symptoms) || string.IsNullOrWhiteSpace(diagnosis))
            {
                ShowAlert("Symptoms and Diagnosis are required.", "danger");
                return;
            }

            using (SqlConnection conn = DBHelper.GetConnection())
            {
                conn.Open();
                using (SqlTransaction tx = conn.BeginTransaction())
                {
                    try
                    {
                        string insertRecordSql = @"
                            INSERT INTO dbo.MedicalRecords (AppointmentID, PatientID, DoctorUserID, Symptoms, Diagnosis, PrescriptionText, LabNotes)
                            VALUES (@AppointmentID, @PatientID, @DoctorUserID, @Symptoms, @Diagnosis, @PrescriptionText, @LabNotes);";

                        DBHelper.ExecuteNonQuery(
                            conn,
                            tx,
                            insertRecordSql,
                            new SqlParameter("@AppointmentID", SqlDbType.Int) { Value = apptId },
                            new SqlParameter("@PatientID", SqlDbType.Int) { Value = patientId },
                            new SqlParameter("@DoctorUserID", SqlDbType.Int) { Value = AuthHelper.CurrentUserId.Value },
                            new SqlParameter("@Symptoms", SqlDbType.NVarChar, 500) { Value = symptoms },
                            new SqlParameter("@Diagnosis", SqlDbType.NVarChar, 500) { Value = diagnosis },
                            new SqlParameter("@PrescriptionText", SqlDbType.NVarChar, 1000) { Value = string.IsNullOrEmpty(prescription) ? (object)DBNull.Value : prescription },
                            new SqlParameter("@LabNotes", SqlDbType.NVarChar, 500) { Value = string.IsNullOrEmpty(labNotes) ? (object)DBNull.Value : labNotes });

                        string updateApptSql = @"
                            UPDATE dbo.Appointments
                            SET Status = N'Completed'
                            WHERE AppointmentID = @AppointmentID AND DoctorUserID = @DoctorUserID;";

                        DBHelper.ExecuteNonQuery(
                            conn,
                            tx,
                            updateApptSql,
                            new SqlParameter("@AppointmentID", SqlDbType.Int) { Value = apptId },
                            new SqlParameter("@DoctorUserID", SqlDbType.Int) { Value = AuthHelper.CurrentUserId.Value });

                        tx.Commit();
                        ShowAlert("Medical record saved and appointment marked as Completed.", "success");
                        ClearVisitForm();
                        BindDoctorAppointments();
                    }
                    catch (Exception ex)
                    {
                        tx.Rollback();
                        ShowAlert("Error saving medical record: " + ex.Message, "danger");
                    }
                }
            }
        }

        protected void btnClearVisit_Click(object sender, EventArgs e)
        {
            ClearVisitForm();
        }

        private void ClearVisitForm()
        {
            hfSelectedAppointmentId.Value = "0";
            hfSelectedPatientId.Value = "0";
            litActivePatient.Text = "None selected (select an appointment on the left)";
            litActiveReason.Text = "—";
            txtSymptoms.Text = string.Empty;
            txtDiagnosis.Text = string.Empty;
            txtPrescription.Text = string.Empty;
            txtLabNotes.Text = string.Empty;
            pnlHistory.Visible = false;
        }

        protected string GetStatusBadge(string status)
        {
            switch (status)
            {
                case "Completed":
                    return "badge bg-success";
                case "Confirmed":
                    return "badge bg-primary";
                case "Cancelled":
                    return "badge bg-danger";
                default:
                    return "badge bg-warning text-dark";
            }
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