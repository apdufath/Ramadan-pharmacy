using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;
using RamadaanClinicManagementSystem.Helpers;

namespace RamadaanClinicManagementSystem.Pages
{
    public partial class Reports : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            AuthHelper.RequireRoles(AuthHelper.RoleAdmin);

            if (!IsPostBack)
            {
                BindPatientsDropdown();
                txtFromDate.Text = string.Empty;
                txtToDate.Text = string.Empty;
                LoadReportData(null, null, 0);
            }
        }

        private void BindPatientsDropdown()
        {
            DataTable dt = DBHelper.ExecuteQuery(
                "SELECT PatientID, FullName + N' (' + ISNULL(Phone, N'No Phone') + N')' AS DisplayText FROM dbo.Patients ORDER BY FullName ASC;");

            ddlReportPatient.DataSource = dt;
            ddlReportPatient.DataTextField = "DisplayText";
            ddlReportPatient.DataValueField = "PatientID";
            ddlReportPatient.DataBind();
            ddlReportPatient.Items.Insert(0, new ListItem("-- All Patients --", "0"));
        }

        protected void btnGenerateReport_Click(object sender, EventArgs e)
        {
            DateTime? fromDate = null;
            DateTime? toDate = null;

            if (DateTime.TryParse(txtFromDate.Text.Trim(), out DateTime parsedFrom))
            {
                fromDate = parsedFrom.Date;
            }

            if (DateTime.TryParse(txtToDate.Text.Trim(), out DateTime parsedTo))
            {
                toDate = parsedTo.Date.AddDays(1).AddSeconds(-1);
            }

            if (fromDate.HasValue && toDate.HasValue && fromDate.Value > toDate.Value)
            {
                ShowAlert("'From Date' cannot be later than 'To Date'.", "warning");
                return;
            }

            int patientId = int.TryParse(ddlReportPatient.SelectedValue, out int parsedPatientId) ? parsedPatientId : 0;
            LoadReportData(fromDate, toDate, patientId);
        }

        protected void btnAllTime_Click(object sender, EventArgs e)
        {
            ddlReportPatient.SelectedValue = "0";
            txtFromDate.Text = string.Empty;
            txtToDate.Text = string.Empty;
            LoadReportData(null, null, 0);
        }

        private void LoadReportData(DateTime? fromDate, DateTime? toDate, int patientId)
        {
            object fromParam = fromDate.HasValue ? (object)fromDate.Value : DBNull.Value;
            object toParam = toDate.HasValue ? (object)toDate.Value : DBNull.Value;

            string financeSql = @"
                SELECT
                    ISNULL(SUM(TotalAmount), 0) AS BilledTotal,
                    ISNULL(SUM(PaidAmount), 0) AS CollectedTotal,
                    ISNULL(SUM(TotalAmount - PaidAmount), 0) AS PendingTotal
                FROM dbo.Invoices
                WHERE (@FromDate IS NULL OR CreatedAt >= @FromDate)
                  AND (@ToDate IS NULL OR CreatedAt <= @ToDate)
                  AND (@PatientID = 0 OR PatientID = @PatientID);";

            DataTable dtFinance = DBHelper.ExecuteQuery(
                financeSql,
                new SqlParameter("@FromDate", SqlDbType.DateTime) { Value = fromParam },
                new SqlParameter("@ToDate", SqlDbType.DateTime) { Value = toParam },
                new SqlParameter("@PatientID", SqlDbType.Int) { Value = patientId });

            if (dtFinance.Rows.Count > 0)
            {
                decimal billed = Convert.ToDecimal(dtFinance.Rows[0]["BilledTotal"]);
                decimal collected = Convert.ToDecimal(dtFinance.Rows[0]["CollectedTotal"]);
                decimal pending = Convert.ToDecimal(dtFinance.Rows[0]["PendingTotal"]);

                litRepBilled.Text = "$" + billed.ToString("N2");
                litRepCollected.Text = "$" + collected.ToString("N2");
                litRepPending.Text = "$" + pending.ToString("N2");
            }

            string visitsSql = @"
                SELECT
                    CONVERT(VARCHAR(11), mv.VisitDate, 106) AS VisitDateFormatted,
                    p.FullName AS PatientName,
                    ISNULL(u.FullName, N'Doctor') AS DoctorName,
                    mv.Diagnosis
                FROM dbo.MedicalRecords mv
                INNER JOIN dbo.Patients p ON mv.PatientID = p.PatientID
                LEFT JOIN dbo.Users u ON mv.DoctorUserID = u.UserID
                WHERE (@FromDate IS NULL OR mv.VisitDate >= @FromDate)
                  AND (@ToDate IS NULL OR mv.VisitDate <= @ToDate)
                  AND (@PatientID = 0 OR mv.PatientID = @PatientID)
                ORDER BY mv.RecordID DESC;";

            DataTable dtVisits = DBHelper.ExecuteQuery(
                visitsSql,
                new SqlParameter("@FromDate", SqlDbType.DateTime) { Value = fromParam },
                new SqlParameter("@ToDate", SqlDbType.DateTime) { Value = toParam },
                new SqlParameter("@PatientID", SqlDbType.Int) { Value = patientId });

            litRepVisits.Text = dtVisits.Rows.Count.ToString();
            gvReportVisits.DataSource = dtVisits;
            gvReportVisits.DataBind();

            if (patientId == 0)
            {
                pnlVisitsSection.CssClass = "col-12 col-lg-7";
                pnlLowStock.Visible = true;

                DataTable dtLowStock = DBHelper.ExecuteQuery(@"
                    SELECT MedicineName, StockQty, ReorderLevel
                    FROM dbo.Medicines
                    WHERE IsActive = 1 AND StockQty <= ReorderLevel
                    ORDER BY StockQty ASC, MedicineName ASC;");

                gvReportLowStock.DataSource = dtLowStock;
                gvReportLowStock.DataBind();
            }
            else
            {
                pnlVisitsSection.CssClass = "col-12";
                pnlLowStock.Visible = false;
                gvReportLowStock.DataSource = null;
                gvReportLowStock.DataBind();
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