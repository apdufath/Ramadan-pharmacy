using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;
using RamadaanClinicManagementSystem.Helpers;

namespace RamadaanClinicManagementSystem.Pages
{
    public partial class Appointments : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            AuthHelper.RequireRoles(AuthHelper.RoleAdmin, AuthHelper.RoleReceptionist);

            if (!IsPostBack)
            {
                BindPatientsDropdown();
                BindDoctorsDropdown();
                txtApptDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
                txtApptTime.Text = "09:00";
                BindAppointmentsGrid();
            }
        }

        private void BindPatientsDropdown()
        {
            DataTable dt = DBHelper.ExecuteQuery(
                "SELECT PatientID, FullName + N' (' + Phone + N')' AS DisplayText FROM dbo.Patients ORDER BY FullName ASC;");
            ddlPatient.DataSource = dt;
            ddlPatient.DataTextField = "DisplayText";
            ddlPatient.DataValueField = "PatientID";
            ddlPatient.DataBind();
            ddlPatient.Items.Insert(0, new ListItem("-- Select Patient --", "0"));
        }

        private void BindDoctorsDropdown()
        {
            DataTable dt = DBHelper.ExecuteQuery(@"
                SELECT UserID, FullName + CASE WHEN Specialization IS NULL OR Specialization = N'' THEN N'' ELSE N' (' + Specialization + N')' END AS DisplayText
                FROM dbo.Users
                WHERE Role = N'Doctor' AND IsActive = 1
                ORDER BY FullName ASC;");
            ddlDoctor.DataSource = dt;
            ddlDoctor.DataTextField = "DisplayText";
            ddlDoctor.DataValueField = "UserID";
            ddlDoctor.DataBind();
            ddlDoctor.Items.Insert(0, new ListItem("-- Select Doctor --", "0"));
        }

        protected void btnSaveAppt_Click(object sender, EventArgs e)
        {
            AuthHelper.RequireRoles(AuthHelper.RoleAdmin, AuthHelper.RoleReceptionist);
            if (!Page.IsValid) return;

            if (!int.TryParse(ddlPatient.SelectedValue, out int patientId) || patientId <= 0 ||
                !int.TryParse(ddlDoctor.SelectedValue, out int doctorUserId) || doctorUserId <= 0)
            {
                ShowAlert("Please select a valid patient and active doctor.", "danger");
                return;
            }

            if (!DateTime.TryParse(txtApptDate.Text.Trim(), out DateTime apptDate))
            {
                ShowAlert("Please enter a valid appointment date.", "danger");
                return;
            }

            if (!TimeSpan.TryParse(txtApptTime.Text.Trim(), out TimeSpan apptTime))
            {
                ShowAlert("Please enter a valid appointment time.", "danger");
                return;
            }

            string status = ddlStatus.SelectedValue;
            if (status != "Pending" && status != "Confirmed" && status != "Completed" && status != "Cancelled")
            {
                ShowAlert("Invalid appointment status.", "danger");
                return;
            }

            string reason = SecurityHelper.CleanText(txtReason.Text);
            if (string.IsNullOrWhiteSpace(reason) || reason.Length > 300)
            {
                ShowAlert("Reason for visit is required (max 300 characters).", "danger");
                return;
            }

            int apptId = int.TryParse(hfAppointmentId.Value, out int parsedId) ? parsedId : 0;

            if (!string.Equals(status, "Cancelled", StringComparison.OrdinalIgnoreCase))
            {
                string conflictSql = @"
                    SELECT COUNT(*)
                    FROM dbo.Appointments
                    WHERE DoctorUserID = @DoctorUserID
                      AND AppointmentDate = @AppointmentDate
                      AND AppointmentTime = @AppointmentTime
                      AND Status <> N'Cancelled'
                      AND AppointmentID <> @AppointmentID;";

                int conflictCount = Convert.ToInt32(DBHelper.ExecuteScalar(
                    conflictSql,
                    new SqlParameter("@DoctorUserID", SqlDbType.Int) { Value = doctorUserId },
                    new SqlParameter("@AppointmentDate", SqlDbType.Date) { Value = apptDate.Date },
                    new SqlParameter("@AppointmentTime", SqlDbType.Time) { Value = apptTime },
                    new SqlParameter("@AppointmentID", SqlDbType.Int) { Value = apptId }));

                if (conflictCount > 0)
                {
                    ShowAlert("Double-booking prevented: this doctor already has an active appointment at the selected date and time.", "danger");
                    return;
                }
            }

            try
            {
                if (apptId == 0)
                {
                    string insertSql = @"
                        INSERT INTO dbo.Appointments (PatientID, DoctorUserID, AppointmentDate, AppointmentTime, Reason, Status)
                        VALUES (@PatientID, @DoctorUserID, @AppointmentDate, @AppointmentTime, @Reason, @Status);";

                    DBHelper.ExecuteNonQuery(
                        insertSql,
                        new SqlParameter("@PatientID", SqlDbType.Int) { Value = patientId },
                        new SqlParameter("@DoctorUserID", SqlDbType.Int) { Value = doctorUserId },
                        new SqlParameter("@AppointmentDate", SqlDbType.Date) { Value = apptDate.Date },
                        new SqlParameter("@AppointmentTime", SqlDbType.Time) { Value = apptTime },
                        new SqlParameter("@Reason", SqlDbType.NVarChar, 300) { Value = reason },
                        new SqlParameter("@Status", SqlDbType.NVarChar, 20) { Value = status });

                    ShowAlert("Appointment booked successfully.", "success");
                }
                else
                {
                    string updateSql = @"
                        UPDATE dbo.Appointments
                        SET PatientID = @PatientID,
                            DoctorUserID = @DoctorUserID,
                            AppointmentDate = @AppointmentDate,
                            AppointmentTime = @AppointmentTime,
                            Reason = @Reason,
                            Status = @Status
                        WHERE AppointmentID = @AppointmentID;";

                    DBHelper.ExecuteNonQuery(
                        updateSql,
                        new SqlParameter("@PatientID", SqlDbType.Int) { Value = patientId },
                        new SqlParameter("@DoctorUserID", SqlDbType.Int) { Value = doctorUserId },
                        new SqlParameter("@AppointmentDate", SqlDbType.Date) { Value = apptDate.Date },
                        new SqlParameter("@AppointmentTime", SqlDbType.Time) { Value = apptTime },
                        new SqlParameter("@Reason", SqlDbType.NVarChar, 300) { Value = reason },
                        new SqlParameter("@Status", SqlDbType.NVarChar, 20) { Value = status },
                        new SqlParameter("@AppointmentID", SqlDbType.Int) { Value = apptId });

                    ShowAlert("Appointment updated successfully.", "success");
                }

                ResetForm();
                BindAppointmentsGrid();
            }
            catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
            {
                ShowAlert("Double-booking prevented by database constraint for this doctor, date, and time.", "danger");
            }
        }

        protected void gvAppointments_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            AuthHelper.RequireRoles(AuthHelper.RoleAdmin, AuthHelper.RoleReceptionist);

            if (!int.TryParse(e.CommandArgument?.ToString(), out int apptId))
            {
                return;
            }

            if (e.CommandName == "EditAppt")
            {
                DataTable dt = DBHelper.ExecuteQuery(@"
                    SELECT AppointmentID, PatientID, DoctorUserID, AppointmentDate, AppointmentTime, Reason, Status
                    FROM dbo.Appointments
                    WHERE AppointmentID = @AppointmentID;",
                    new SqlParameter("@AppointmentID", SqlDbType.Int) { Value = apptId });

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    hfAppointmentId.Value = row["AppointmentID"].ToString();
                    ddlPatient.SelectedValue = row["PatientID"].ToString();
                    ddlDoctor.SelectedValue = row["DoctorUserID"].ToString();
                    txtApptDate.Text = Convert.ToDateTime(row["AppointmentDate"]).ToString("yyyy-MM-dd");
                    TimeSpan ts = (TimeSpan)row["AppointmentTime"];
                    txtApptTime.Text = ts.ToString(@"hh\:mm");
                    ddlStatus.SelectedValue = row["Status"].ToString();
                    txtReason.Text = row["Reason"].ToString();

                    litApptFormTitle.Text = "Update Appointment #" + apptId;
                    btnCancelApptEdit.Visible = true;
                }
            }
            else if (e.CommandName == "CancelAppt")
            {
                DBHelper.ExecuteNonQuery(
                    "UPDATE dbo.Appointments SET Status = N'Cancelled' WHERE AppointmentID = @AppointmentID;",
                    new SqlParameter("@AppointmentID", SqlDbType.Int) { Value = apptId });

                ShowAlert("Appointment cancelled.", "info");
                BindAppointmentsGrid();
            }
        }

        protected void btnFilterAppts_Click(object sender, EventArgs e)
        {
            BindAppointmentsGrid();
        }

        protected void btnShowAllAppts_Click(object sender, EventArgs e)
        {
            txtFilterDate.Text = string.Empty;
            ddlFilterStatus.SelectedIndex = 0;
            BindAppointmentsGrid();
        }

        protected void btnCancelApptEdit_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        private void ResetForm()
        {
            hfAppointmentId.Value = "0";
            ddlPatient.SelectedIndex = 0;
            ddlDoctor.SelectedIndex = 0;
            txtApptDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
            txtApptTime.Text = "09:00";
            ddlStatus.SelectedValue = "Pending";
            txtReason.Text = string.Empty;
            litApptFormTitle.Text = "Book Appointment";
            btnCancelApptEdit.Visible = false;
        }

        private void BindAppointmentsGrid()
        {
            object filterDateVal = DBNull.Value;
            if (!string.IsNullOrWhiteSpace(txtFilterDate.Text) && DateTime.TryParse(txtFilterDate.Text.Trim(), out DateTime fDate))
            {
                filterDateVal = fDate.Date;
            }

            string filterStatus = ddlFilterStatus.SelectedValue ?? string.Empty;

            string sql = @"
                SELECT
                    a.AppointmentID,
                    CONVERT(VARCHAR(11), a.AppointmentDate, 106) AS DateFormatted,
                    CONVERT(VARCHAR(5), a.AppointmentTime, 108) AS TimeFormatted,
                    p.FullName AS PatientName,
                    u.FullName AS DoctorName,
                    a.Reason,
                    a.Status
                FROM dbo.Appointments a
                INNER JOIN dbo.Patients p ON a.PatientID = p.PatientID
                INNER JOIN dbo.Users u ON a.DoctorUserID = u.UserID
                WHERE (@FilterDate IS NULL OR a.AppointmentDate = @FilterDate)
                  AND (@FilterStatus = N'' OR a.Status = @FilterStatus)
                ORDER BY a.AppointmentDate DESC, a.AppointmentTime ASC;";

            DataTable dt = DBHelper.ExecuteQuery(
                sql,
                new SqlParameter("@FilterDate", SqlDbType.Date) { Value = filterDateVal },
                new SqlParameter("@FilterStatus", SqlDbType.NVarChar, 20) { Value = filterStatus });

            gvAppointments.DataSource = dt;
            gvAppointments.DataBind();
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