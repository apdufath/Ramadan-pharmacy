using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using RamadaanClinicManagementSystem.Helpers;

namespace RamadaanClinicManagementSystem.Pages
{
    public partial class Dashboard : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            AuthHelper.RequireRoles(AuthHelper.RoleAdmin, AuthHelper.RoleReceptionist, AuthHelper.RoleDoctor);

            if (!IsPostBack)
            {
                if (Request.QueryString["denied"] == "1" && Master is SiteMaster master)
                {
                    master.ShowAlert("Access denied: you do not have permission to open that page.", "warning");
                }

                litWelcomeName.Text = Server.HtmlEncode(AuthHelper.CurrentFullName);
                ConfigureRoleDashboard();
                LoadKpiCards();
                LoadTodayAppointments();
                LoadRecentPatients();
            }
        }

        private void ConfigureRoleDashboard()
        {
            string role = AuthHelper.CurrentRole;
            bool isDoctor = string.Equals(role, AuthHelper.RoleDoctor, StringComparison.OrdinalIgnoreCase);
            bool isAdmin = string.Equals(role, AuthHelper.RoleAdmin, StringComparison.OrdinalIgnoreCase);
            bool isReceptionist = string.Equals(role, AuthHelper.RoleReceptionist, StringComparison.OrdinalIgnoreCase);

            lnkQuickPatient.Visible = isAdmin || isReceptionist;
            lnkQuickAppointment.Visible = isAdmin || isReceptionist;
            lnkQuickVisit.Visible = isDoctor;
            lnkQuickBilling.Visible = isAdmin || isReceptionist;
            lnkAllAppointments.Visible = isAdmin || isReceptionist;
            lnkAllPatients.Visible = isAdmin || isReceptionist;

            if (isDoctor)
            {
                litRoleScopeNote.Text = "Showing your assigned clinical schedule and clinic overview.";
            }
            else if (isReceptionist)
            {
                litRoleScopeNote.Text = "Front-desk operations: patients, appointments, pharmacy dispensing, and billing.";
            }
            else
            {
                litRoleScopeNote.Text = "Full administrative overview of clinic operations and revenue.";
            }
        }

        private void LoadKpiCards()
        {
            object totalPatientsObj = DBHelper.ExecuteScalar("SELECT COUNT(*) FROM dbo.Patients;");
            litTotalPatients.Text = Convert.ToInt32(totalPatientsObj).ToString("N0");

            string todayVisitsSql;
            SqlParameter[] visitParams;
            if (string.Equals(AuthHelper.CurrentRole, AuthHelper.RoleDoctor, StringComparison.OrdinalIgnoreCase) && AuthHelper.CurrentUserId.HasValue)
            {
                todayVisitsSql = @"
                    SELECT COUNT(*)
                    FROM dbo.Appointments
                    WHERE AppointmentDate = CAST(GETDATE() AS DATE)
                      AND DoctorUserID = @DoctorUserID
                      AND Status <> N'Cancelled';";
                visitParams = new[]
                {
                    new SqlParameter("@DoctorUserID", SqlDbType.Int) { Value = AuthHelper.CurrentUserId.Value }
                };
            }
            else
            {
                todayVisitsSql = @"
                    SELECT COUNT(*)
                    FROM dbo.Appointments
                    WHERE AppointmentDate = CAST(GETDATE() AS DATE)
                      AND Status <> N'Cancelled';";
                visitParams = new SqlParameter[0];
            }

            object todayVisitsObj = DBHelper.ExecuteScalar(todayVisitsSql, visitParams);
            litTodaysVisits.Text = Convert.ToInt32(todayVisitsObj).ToString("N0");

            object lowStockObj = DBHelper.ExecuteScalar(@"
                SELECT COUNT(*)
                FROM dbo.Medicines
                WHERE IsActive = 1 AND StockQty <= ReorderLevel;");
            litLowStock.Text = Convert.ToInt32(lowStockObj).ToString("N0");

            object revenueObj = DBHelper.ExecuteScalar(@"
                SELECT ISNULL(SUM(PaidAmount), 0.00)
                FROM dbo.Invoices;");
            decimal totalRevenue = Convert.ToDecimal(revenueObj);
            litTotalRevenue.Text = totalRevenue.ToString("N2");
        }

        private void LoadTodayAppointments()
        {
            bool isDoctor = string.Equals(AuthHelper.CurrentRole, AuthHelper.RoleDoctor, StringComparison.OrdinalIgnoreCase);

            string sql = @"
                SELECT
                    a.AppointmentID,
                    CONVERT(VARCHAR(5), a.AppointmentTime, 108) AS AppointmentTimeFormatted,
                    p.FullName AS PatientName,
                    u.FullName AS DoctorName,
                    a.Reason,
                    a.Status
                FROM dbo.Appointments a
                INNER JOIN dbo.Patients p ON a.PatientID = p.PatientID
                INNER JOIN dbo.Users u ON a.DoctorUserID = u.UserID
                WHERE a.AppointmentDate = CAST(GETDATE() AS DATE)";

            if (isDoctor && AuthHelper.CurrentUserId.HasValue)
            {
                sql += " AND a.DoctorUserID = @DoctorUserID";
            }

            sql += " ORDER BY a.AppointmentTime ASC;";

            DataTable dt = isDoctor && AuthHelper.CurrentUserId.HasValue
                ? DBHelper.ExecuteQuery(sql, new SqlParameter("@DoctorUserID", SqlDbType.Int) { Value = AuthHelper.CurrentUserId.Value })
                : DBHelper.ExecuteQuery(sql);

            gvTodayAppointments.DataSource = dt;
            gvTodayAppointments.DataBind();
        }

        private void LoadRecentPatients()
        {
            string sql = @"
                SELECT TOP 6
                    PatientID,
                    FullName,
                    Phone,
                    Gender,
                    CONVERT(VARCHAR(11), CreatedAt, 106) AS CreatedAtFormatted
                FROM dbo.Patients
                ORDER BY CreatedAt DESC, PatientID DESC;";

            DataTable dt = DBHelper.ExecuteQuery(sql);
            gvRecentPatients.DataSource = dt;
            gvRecentPatients.DataBind();
        }
    }
}