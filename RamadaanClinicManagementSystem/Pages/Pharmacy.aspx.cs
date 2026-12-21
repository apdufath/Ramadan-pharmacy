using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using RamadaanClinicManagementSystem.Helpers;

namespace RamadaanClinicManagementSystem.Pages
{
    public partial class Pharmacy : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            AuthHelper.RequireRoles(AuthHelper.RoleAdmin, AuthHelper.RoleReceptionist);

            if (!IsPostBack)
            {
                BindDispenseDropdowns();
                BindMedicinesGrid(lowStockOnly: false);
                BindDispenseHistory();
            }
        }

        private void BindDispenseDropdowns()
        {
            DataTable dtPatients = DBHelper.ExecuteQuery(
                "SELECT PatientID, FullName + N' (' + Phone + N')' AS DisplayText FROM dbo.Patients ORDER BY FullName ASC;");
            ddlDispensePatient.DataSource = dtPatients;
            ddlDispensePatient.DataTextField = "DisplayText";
            ddlDispensePatient.DataValueField = "PatientID";
            ddlDispensePatient.DataBind();
            ddlDispensePatient.Items.Insert(0, new ListItem("-- Select Patient --", "0"));

            DataTable dtMeds = DBHelper.ExecuteQuery(@"
                SELECT MedicineID,
                       MedicineName + N' [Stock: ' + CAST(StockQty AS NVARCHAR(10)) + N' | $' + CAST(UnitPrice AS NVARCHAR(20)) + N']' AS DisplayText
                FROM dbo.Medicines
                WHERE IsActive = 1 AND StockQty > 0
                ORDER BY MedicineName ASC;");
            ddlDispenseMedicine.DataSource = dtMeds;
            ddlDispenseMedicine.DataTextField = "DisplayText";
            ddlDispenseMedicine.DataValueField = "MedicineID";
            ddlDispenseMedicine.DataBind();
            ddlDispenseMedicine.Items.Insert(0, new ListItem("-- Select Medicine --", "0"));
        }

        protected void btnSaveMedicine_Click(object sender, EventArgs e)
        {
            AuthHelper.RequireRoles(AuthHelper.RoleAdmin, AuthHelper.RoleReceptionist);
            if (!Page.IsValid) return;

            string medName = SecurityHelper.CleanText(txtMedName.Text);
            string category = SecurityHelper.CleanText(txtCategory.Text);

            if (!decimal.TryParse(txtUnitPrice.Text.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out decimal unitPrice) || unitPrice < 0)
            {
                ShowAlert("Please enter a valid non-negative unit price.", "danger");
                return;
            }

            if (!int.TryParse(txtStockQty.Text.Trim(), out int stockQty) || stockQty < 0)
            {
                ShowAlert("Stock quantity must be 0 or greater.", "danger");
                return;
            }

            if (!int.TryParse(txtReorderLevel.Text.Trim(), out int reorderLevel) || reorderLevel < 0)
            {
                ShowAlert("Reorder level must be 0 or greater.", "danger");
                return;
            }

            object expiryParam = DBNull.Value;
            if (!string.IsNullOrWhiteSpace(txtExpiryDate.Text))
            {
                if (DateTime.TryParse(txtExpiryDate.Text.Trim(), out DateTime expDate))
                {
                    expiryParam = expDate.Date;
                }
                else
                {
                    ShowAlert("Invalid expiry date.", "danger");
                    return;
                }
            }

            int medId = int.TryParse(hfMedicineId.Value, out int parsedId) ? parsedId : 0;

            if (medId == 0)
            {
                string insertSql = @"
                    INSERT INTO dbo.Medicines (MedicineName, Category, UnitPrice, StockQty, ReorderLevel, ExpiryDate, IsActive)
                    VALUES (@MedicineName, @Category, @UnitPrice, @StockQty, @ReorderLevel, @ExpiryDate, 1);";

                DBHelper.ExecuteNonQuery(
                    insertSql,
                    new SqlParameter("@MedicineName", SqlDbType.NVarChar, 120) { Value = medName },
                    new SqlParameter("@Category", SqlDbType.NVarChar, 80) { Value = category },
                    new SqlParameter("@UnitPrice", SqlDbType.Decimal) { Value = unitPrice },
                    new SqlParameter("@StockQty", SqlDbType.Int) { Value = stockQty },
                    new SqlParameter("@ReorderLevel", SqlDbType.Int) { Value = reorderLevel },
                    new SqlParameter("@ExpiryDate", SqlDbType.Date) { Value = expiryParam });

                ShowAlert("Medicine added to inventory.", "success");
            }
            else
            {
                string updateSql = @"
                    UPDATE dbo.Medicines
                    SET MedicineName = @MedicineName,
                        Category = @Category,
                        UnitPrice = @UnitPrice,
                        StockQty = @StockQty,
                        ReorderLevel = @ReorderLevel,
                        ExpiryDate = @ExpiryDate
                    WHERE MedicineID = @MedicineID;";

                DBHelper.ExecuteNonQuery(
                    updateSql,
                    new SqlParameter("@MedicineName", SqlDbType.NVarChar, 120) { Value = medName },
                    new SqlParameter("@Category", SqlDbType.NVarChar, 80) { Value = category },
                    new SqlParameter("@UnitPrice", SqlDbType.Decimal) { Value = unitPrice },
                    new SqlParameter("@StockQty", SqlDbType.Int) { Value = stockQty },
                    new SqlParameter("@ReorderLevel", SqlDbType.Int) { Value = reorderLevel },
                    new SqlParameter("@ExpiryDate", SqlDbType.Date) { Value = expiryParam },
                    new SqlParameter("@MedicineID", SqlDbType.Int) { Value = medId });

                ShowAlert("Medicine updated successfully.", "success");
            }

            ResetMedicineForm();
            BindDispenseDropdowns();
            BindMedicinesGrid(lowStockOnly: false);
        }

        protected void btnDispense_Click(object sender, EventArgs e)
        {
            AuthHelper.RequireRoles(AuthHelper.RoleAdmin, AuthHelper.RoleReceptionist);
            if (!Page.IsValid) return;

            if (!int.TryParse(ddlDispensePatient.SelectedValue, out int patientId) || patientId <= 0 ||
                !int.TryParse(ddlDispenseMedicine.SelectedValue, out int medId) || medId <= 0)
            {
                ShowAlert("Please select both a patient and a medicine.", "danger");
                return;
            }

            if (!int.TryParse(txtDispenseQty.Text.Trim(), out int qty) || qty <= 0)
            {
                ShowAlert("Dispense quantity must be at least 1.", "danger");
                return;
            }

            using (SqlConnection conn = DBHelper.GetConnection())
            {
                conn.Open();
                using (SqlTransaction tx = conn.BeginTransaction())
                {
                    try
                    {
                        int currentStock = Convert.ToInt32(DBHelper.ExecuteScalar(
                            conn, tx,
                            "SELECT StockQty FROM dbo.Medicines WITH (UPDLOCK) WHERE MedicineID = @MedicineID AND IsActive = 1;",
                            new SqlParameter("@MedicineID", SqlDbType.Int) { Value = medId }));

                        if (currentStock < qty)
                        {
                            tx.Rollback();
                            ShowAlert($"Insufficient stock. Available quantity: {currentStock}.", "danger");
                            return;
                        }

                        decimal unitPrice = Convert.ToDecimal(DBHelper.ExecuteScalar(
                            conn, tx,
                            "SELECT UnitPrice FROM dbo.Medicines WHERE MedicineID = @MedicineID;",
                            new SqlParameter("@MedicineID", SqlDbType.Int) { Value = medId }));

                        decimal totalPrice = unitPrice * qty;

                        DBHelper.ExecuteNonQuery(
                            conn, tx,
                            @"INSERT INTO dbo.DispensedMedicines (PatientID, MedicineID, Quantity, UnitPrice, TotalPrice, DispensedByUserID)
                              VALUES (@PatientID, @MedicineID, @Quantity, @UnitPrice, @TotalPrice, @UserID);",
                            new SqlParameter("@PatientID", SqlDbType.Int) { Value = patientId },
                            new SqlParameter("@MedicineID", SqlDbType.Int) { Value = medId },
                            new SqlParameter("@Quantity", SqlDbType.Int) { Value = qty },
                            new SqlParameter("@UnitPrice", SqlDbType.Decimal) { Value = unitPrice },
                            new SqlParameter("@TotalPrice", SqlDbType.Decimal) { Value = totalPrice },
                            new SqlParameter("@UserID", SqlDbType.Int) { Value = AuthHelper.CurrentUserId ?? 1 });

                        DBHelper.ExecuteNonQuery(
                            conn, tx,
                            "UPDATE dbo.Medicines SET StockQty = StockQty - @Quantity WHERE MedicineID = @MedicineID;",
                            new SqlParameter("@Quantity", SqlDbType.Int) { Value = qty },
                            new SqlParameter("@MedicineID", SqlDbType.Int) { Value = medId });

                        tx.Commit();
                        ShowAlert($"Dispensed {qty} unit(s) (${totalPrice:N2}) and deducted stock.", "success");
                        txtDispenseQty.Text = "1";
                        BindDispenseDropdowns();
                        BindMedicinesGrid(lowStockOnly: false);
                        BindDispenseHistory();
                    }
                    catch (Exception ex)
                    {
                        tx.Rollback();
                        ShowAlert("Dispensing failed: " + ex.Message, "danger");
                    }
                }
            }
        }

        protected void gvMedicines_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "EditMed" || !int.TryParse(e.CommandArgument?.ToString(), out int medId))
            {
                return;
            }

            DataTable dt = DBHelper.ExecuteQuery(
                "SELECT MedicineID, MedicineName, Category, UnitPrice, StockQty, ReorderLevel, ExpiryDate FROM dbo.Medicines WHERE MedicineID = @MedicineID;",
                new SqlParameter("@MedicineID", SqlDbType.Int) { Value = medId });

            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                hfMedicineId.Value = row["MedicineID"].ToString();
                txtMedName.Text = row["MedicineName"].ToString();
                txtCategory.Text = row["Category"].ToString();
                txtUnitPrice.Text = Convert.ToDecimal(row["UnitPrice"]).ToString("0.00", CultureInfo.InvariantCulture);
                txtStockQty.Text = row["StockQty"].ToString();
                txtReorderLevel.Text = row["ReorderLevel"].ToString();
                txtExpiryDate.Text = row["ExpiryDate"] == DBNull.Value
                    ? string.Empty
                    : Convert.ToDateTime(row["ExpiryDate"]).ToString("yyyy-MM-dd");

                litMedFormTitle.Text = "Edit Medicine #" + medId;
                btnCancelMedEdit.Visible = true;
            }
        }

        protected void btnCancelMedEdit_Click(object sender, EventArgs e)
        {
            ResetMedicineForm();
        }

        protected void btnSearchMed_Click(object sender, EventArgs e)
        {
            BindMedicinesGrid(lowStockOnly: false);
        }

        protected void btnLowStockOnly_Click(object sender, EventArgs e)
        {
            BindMedicinesGrid(lowStockOnly: true);
        }

        protected void btnResetMed_Click(object sender, EventArgs e)
        {
            txtSearchMed.Text = string.Empty;
            BindMedicinesGrid(lowStockOnly: false);
        }

        private void ResetMedicineForm()
        {
            hfMedicineId.Value = "0";
            txtMedName.Text = string.Empty;
            txtCategory.Text = string.Empty;
            txtUnitPrice.Text = string.Empty;
            txtStockQty.Text = "0";
            txtReorderLevel.Text = "10";
            txtExpiryDate.Text = string.Empty;
            litMedFormTitle.Text = "Add Medicine";
            btnCancelMedEdit.Visible = false;
        }

        private void BindMedicinesGrid(bool lowStockOnly)
        {
            string keyword = txtSearchMed.Text.Trim();
            string sql = @"
                SELECT
                    MedicineID,
                    MedicineName,
                    Category,
                    N'$' + CAST(UnitPrice AS NVARCHAR(20)) AS UnitPriceFormatted,
                    StockQty,
                    ReorderLevel,
                    CASE WHEN StockQty <= ReorderLevel THEN N'Low Stock' ELSE N'OK' END AS StockAlertText,
                    CASE WHEN ExpiryDate IS NULL THEN N'—' ELSE CONVERT(VARCHAR(11), ExpiryDate, 106) END AS ExpiryFormatted
                FROM dbo.Medicines
                WHERE IsActive = 1
                  AND (@Keyword = N'' OR MedicineName LIKE N'%' + @Keyword + N'%' OR Category LIKE N'%' + @Keyword + N'%')
                  AND (@LowStockOnly = 0 OR StockQty <= ReorderLevel)
                ORDER BY MedicineName ASC;";

            DataTable dt = DBHelper.ExecuteQuery(
                sql,
                new SqlParameter("@Keyword", SqlDbType.NVarChar, 120) { Value = keyword },
                new SqlParameter("@LowStockOnly", SqlDbType.Bit) { Value = lowStockOnly });

            gvMedicines.DataSource = dt;
            gvMedicines.DataBind();
        }

        private void BindDispenseHistory()
        {
            string sql = @"
                SELECT TOP 15
                    CONVERT(VARCHAR(16), dm.DispensedAt, 120) AS DispensedAtFormatted,
                    p.FullName AS PatientName,
                    m.MedicineName,
                    dm.Quantity,
                    N'$' + CAST(dm.TotalPrice AS NVARCHAR(20)) AS TotalPriceFormatted
                FROM dbo.DispensedMedicines dm
                INNER JOIN dbo.Patients p ON dm.PatientID = p.PatientID
                INNER JOIN dbo.Medicines m ON dm.MedicineID = m.MedicineID
                ORDER BY dm.DispensedAt DESC;";

            DataTable dt = DBHelper.ExecuteQuery(sql);
            gvDispenseLog.DataSource = dt;
            gvDispenseLog.DataBind();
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