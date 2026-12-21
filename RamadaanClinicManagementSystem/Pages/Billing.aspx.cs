using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using RamadaanClinicManagementSystem.Helpers;

namespace RamadaanClinicManagementSystem.Pages
{
    public partial class Billing : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            AuthHelper.RequireRoles(AuthHelper.RoleAdmin, AuthHelper.RoleReceptionist);

            if (!IsPostBack)
            {
                BindPatientsDropdown();
                BindInvoicesGrid();
            }
        }

        private void BindPatientsDropdown()
        {
            DataTable dt = DBHelper.ExecuteQuery(
                "SELECT PatientID, FullName + N' (' + Phone + N')' AS DisplayText FROM dbo.Patients ORDER BY FullName ASC;");
            ddlBillPatient.DataSource = dt;
            ddlBillPatient.DataTextField = "DisplayText";
            ddlBillPatient.DataValueField = "PatientID";
            ddlBillPatient.DataBind();
            ddlBillPatient.Items.Insert(0, new ListItem("-- Select Patient --", "0"));
        }

        protected void btnCreateInvoice_Click(object sender, EventArgs e)
        {
            AuthHelper.RequireRoles(AuthHelper.RoleAdmin, AuthHelper.RoleReceptionist);
            if (!Page.IsValid) return;

            if (!int.TryParse(ddlBillPatient.SelectedValue, out int patientId) || patientId <= 0)
            {
                ShowAlert("Please select a patient.", "danger");
                return;
            }

            if (!decimal.TryParse(txtConsultFee.Text.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out decimal consultFee) || consultFee < 0 ||
                !decimal.TryParse(txtMedicineFee.Text.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out decimal medicineFee) || medicineFee < 0 ||
                !decimal.TryParse(txtLabFee.Text.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out decimal labFee) || labFee < 0 ||
                !decimal.TryParse(txtPaidAmount.Text.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out decimal paidAmount) || paidAmount < 0)
            {
                ShowAlert("All fee and payment amounts must be valid non-negative numbers.", "danger");
                return;
            }

            decimal totalAmount = consultFee + medicineFee + labFee;
            if (totalAmount <= 0)
            {
                ShowAlert("Total invoice amount must be greater than $0.00.", "danger");
                return;
            }

            if (paidAmount > totalAmount)
            {
                paidAmount = totalAmount;
            }

            string payStatus = paidAmount >= totalAmount ? "Paid" : (paidAmount > 0 ? "Partial" : "Unpaid");
            string payMethod = ddlPaymentMethod.SelectedValue;

            string insertSql = @"
                INSERT INTO dbo.Invoices (PatientID, ConsultationFee, MedicineCharges, LabCharges, TotalAmount, PaidAmount, PaymentStatus, PaymentMethod, CreatedByUserID)
                VALUES (@PatientID, @ConsultationFee, @MedicineCharges, @LabCharges, @TotalAmount, @PaidAmount, @PaymentStatus, @PaymentMethod, @UserID);";

            DBHelper.ExecuteNonQuery(
                insertSql,
                new SqlParameter("@PatientID", SqlDbType.Int) { Value = patientId },
                new SqlParameter("@ConsultationFee", SqlDbType.Decimal) { Value = consultFee },
                new SqlParameter("@MedicineCharges", SqlDbType.Decimal) { Value = medicineFee },
                new SqlParameter("@LabCharges", SqlDbType.Decimal) { Value = labFee },
                new SqlParameter("@TotalAmount", SqlDbType.Decimal) { Value = totalAmount },
                new SqlParameter("@PaidAmount", SqlDbType.Decimal) { Value = paidAmount },
                new SqlParameter("@PaymentStatus", SqlDbType.NVarChar, 20) { Value = payStatus },
                new SqlParameter("@PaymentMethod", SqlDbType.NVarChar, 50) { Value = payMethod },
                new SqlParameter("@UserID", SqlDbType.Int) { Value = AuthHelper.CurrentUserId ?? 1 });

            ShowAlert($"Invoice created (${totalAmount:N2}) - Status: {payStatus}.", "success");
            ddlBillPatient.SelectedIndex = 0;
            BindInvoicesGrid();
        }

        protected void gvInvoices_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            AuthHelper.RequireRoles(AuthHelper.RoleAdmin, AuthHelper.RoleReceptionist);

            if (!int.TryParse(e.CommandArgument?.ToString(), out int invoiceId))
            {
                return;
            }

            if (e.CommandName == "MarkPaid")
            {
                DBHelper.ExecuteNonQuery(
                    "UPDATE dbo.Invoices SET PaidAmount = TotalAmount, PaymentStatus = N'Paid' WHERE InvoiceID = @InvoiceID;",
                    new SqlParameter("@InvoiceID", SqlDbType.Int) { Value = invoiceId });

                ShowAlert("Invoice #" + invoiceId + " marked as Paid.", "success");
                BindInvoicesGrid();
            }
            else if (e.CommandName == "EditInvoice")
            {
                DataTable dt = DBHelper.ExecuteQuery(@"
                    SELECT
                        i.InvoiceID,
                        i.TotalAmount,
                        i.PaidAmount,
                        ISNULL(i.PaymentMethod, N'Cash') AS PaymentMethod,
                        p.FullName AS PatientName
                    FROM dbo.Invoices i
                    INNER JOIN dbo.Patients p ON i.PatientID = p.PatientID
                    WHERE i.InvoiceID = @InvoiceID;",
                    new SqlParameter("@InvoiceID", SqlDbType.Int) { Value = invoiceId });

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    decimal total = Convert.ToDecimal(row["TotalAmount"]);
                    decimal paid = Convert.ToDecimal(row["PaidAmount"]);
                    string method = row["PaymentMethod"].ToString();

                    hfEditInvoiceId.Value = invoiceId.ToString();
                    hfEditTotalAmount.Value = total.ToString(CultureInfo.InvariantCulture);
                    litEditInvoiceId.Text = invoiceId.ToString();
                    litEditPatientName.Text = row["PatientName"].ToString();
                    litEditTotalAmount.Text = "$" + total.ToString("N2");
                    txtEditPaidAmount.Text = paid.ToString("0.00", CultureInfo.InvariantCulture);

                    ListItem item = ddlEditPaymentMethod.Items.FindByValue(method);
                    ddlEditPaymentMethod.SelectedValue = item != null ? method : "Cash";

                    pnlEditInvoice.Visible = true;
                }
            }
            else if (e.CommandName == "DeleteInvoice")
            {
                DBHelper.ExecuteNonQuery(
                    "DELETE FROM dbo.Invoices WHERE InvoiceID = @InvoiceID;",
                    new SqlParameter("@InvoiceID", SqlDbType.Int) { Value = invoiceId });

                if (hfEditInvoiceId.Value == invoiceId.ToString())
                {
                    ResetEditPanel();
                }

                ShowAlert("Invoice #" + invoiceId + " deleted.", "success");
                BindInvoicesGrid();
            }
        }

        protected void btnUpdateInvoice_Click(object sender, EventArgs e)
        {
            AuthHelper.RequireRoles(AuthHelper.RoleAdmin, AuthHelper.RoleReceptionist);

            if (!int.TryParse(hfEditInvoiceId.Value, out int invoiceId) || invoiceId <= 0)
            {
                ShowAlert("No invoice selected for update.", "danger");
                return;
            }

            if (!decimal.TryParse(txtEditPaidAmount.Text.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out decimal paidAmount) || paidAmount < 0)
            {
                ShowAlert("Paid amount must be a valid non-negative number.", "danger");
                return;
            }

            decimal totalAmount = decimal.TryParse(hfEditTotalAmount.Value, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal parsedTotal)
                ? parsedTotal
                : 0m;

            if (totalAmount > 0 && paidAmount > totalAmount)
            {
                paidAmount = totalAmount;
            }

            string payStatus = paidAmount >= totalAmount && totalAmount > 0
                ? "Paid"
                : (paidAmount > 0 ? "Partial" : "Unpaid");
            string payMethod = ddlEditPaymentMethod.SelectedValue;

            DBHelper.ExecuteNonQuery(@"
                UPDATE dbo.Invoices
                SET PaidAmount = @PaidAmount,
                    PaymentStatus = @PaymentStatus,
                    PaymentMethod = @PaymentMethod
                WHERE InvoiceID = @InvoiceID;",
                new SqlParameter("@PaidAmount", SqlDbType.Decimal) { Value = paidAmount },
                new SqlParameter("@PaymentStatus", SqlDbType.NVarChar, 20) { Value = payStatus },
                new SqlParameter("@PaymentMethod", SqlDbType.NVarChar, 50) { Value = payMethod },
                new SqlParameter("@InvoiceID", SqlDbType.Int) { Value = invoiceId });

            ResetEditPanel();
            ShowAlert($"Invoice #{invoiceId} updated (${paidAmount:N2} — {payStatus}).", "success");
            BindInvoicesGrid();
        }

        protected void btnCancelEdit_Click(object sender, EventArgs e)
        {
            ResetEditPanel();
        }

        private void ResetEditPanel()
        {
            hfEditInvoiceId.Value = "0";
            hfEditTotalAmount.Value = "0";
            txtEditPaidAmount.Text = string.Empty;
            pnlEditInvoice.Visible = false;
        }

        protected void btnFilterInvoices_Click(object sender, EventArgs e)
        {
            BindInvoicesGrid();
        }

        private void BindInvoicesGrid()
        {
            string statusFilter = ddlFilterPayStatus.SelectedValue ?? string.Empty;
            string sql = @"
                SELECT
                    i.InvoiceID,
                    CONVERT(VARCHAR(11), i.CreatedAt, 106) AS DateFormatted,
                    p.FullName AS PatientName,
                    N'$' + CAST(i.TotalAmount AS NVARCHAR(20)) AS TotalFormatted,
                    N'$' + CAST(i.PaidAmount AS NVARCHAR(20)) AS PaidFormatted,
                    N'$' + CAST((i.TotalAmount - i.PaidAmount) AS NVARCHAR(20)) AS BalanceFormatted,
                    i.PaymentStatus,
                    ISNULL(i.PaymentMethod, N'—') AS PaymentMethod
                FROM dbo.Invoices i
                INNER JOIN dbo.Patients p ON i.PatientID = p.PatientID
                WHERE (@Status = N'' OR i.PaymentStatus = @Status)
                ORDER BY i.InvoiceID DESC;";

            DataTable dt = DBHelper.ExecuteQuery(
                sql,
                new SqlParameter("@Status", SqlDbType.NVarChar, 20) { Value = statusFilter });

            gvInvoices.DataSource = dt;
            gvInvoices.DataBind();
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