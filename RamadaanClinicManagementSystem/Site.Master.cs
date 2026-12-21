using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using RamadaanClinicManagementSystem.Helpers;

namespace RamadaanClinicManagementSystem
{
    public partial class SiteMaster : MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!AuthHelper.IsAuthenticated())
            {
                Response.Redirect("~/Account/Login.aspx?expired=1", endResponse: true);
                return;
            }

            litCurrentDate.Text = DateTime.Now.ToString("dddd, dd MMMM yyyy");
            litUserFullName.Text = Server.HtmlEncode(AuthHelper.CurrentFullName);
            litUserRole.Text = Server.HtmlEncode(AuthHelper.CurrentRole);

            BindUserAvatar(AuthHelper.CurrentRole);
            ConfigureNavigationByRole(AuthHelper.CurrentRole);
            HighlightActiveNavLink();
        }

        private void BindUserAvatar(string role)
        {
            if (imgUserAvatar == null)
            {
                return;
            }

            string fallbackPath = string.Equals(role, AuthHelper.RoleDoctor, StringComparison.OrdinalIgnoreCase)
                ? "~/images/doctor.webp"
                : "~/images/user.webp";

            string rawPath = Session["ProfileImage"] as string;
            string safePath = NormalizeSafeImageUrl(rawPath, fallbackPath);

            imgUserAvatar.ImageUrl = safePath;
        }

        private string NormalizeSafeImageUrl(string candidatePath, string fallbackPath)
        {
            if (string.IsNullOrWhiteSpace(candidatePath))
            {
                return fallbackPath;
            }

            string clean = candidatePath.Trim().Replace("\\", "/");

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

        private void ConfigureNavigationByRole(string role)
        {
            bool isAdmin = string.Equals(role, AuthHelper.RoleAdmin, StringComparison.OrdinalIgnoreCase);
            bool isReceptionist = string.Equals(role, AuthHelper.RoleReceptionist, StringComparison.OrdinalIgnoreCase);
            bool isDoctor = string.Equals(role, AuthHelper.RoleDoctor, StringComparison.OrdinalIgnoreCase);

            lnkDashboard.Visible = isAdmin || isReceptionist || isDoctor;
            lnkPatients.Visible = isAdmin || isReceptionist;
            lnkAppointments.Visible = isAdmin || isReceptionist;
            lnkDoctorVisit.Visible = isDoctor;
            lnkPharmacy.Visible = isAdmin || isReceptionist;
            lnkBilling.Visible = isAdmin || isReceptionist;

            lnkUsers.Visible = isAdmin;
            lnkReports.Visible = isAdmin;
            adminSectionLabel.Visible = isAdmin;
        }

        private void HighlightActiveNavLink()
        {
            string currentPath = (Request.AppRelativeCurrentExecutionFilePath ?? string.Empty).TrimStart('~');

            HyperLink[] links = new[]
            {
                lnkDashboard, lnkPatients, lnkAppointments, lnkDoctorVisit,
                lnkPharmacy, lnkBilling, lnkUsers, lnkReports
            };

            foreach (HyperLink link in links)
            {
                if (!link.Visible) continue;

                string baseClass = (link.CssClass ?? "nav-link")
                    .Replace("active", string.Empty)
                    .Trim();

                string navPath = (link.NavigateUrl ?? string.Empty).TrimStart('~');

                if (!string.IsNullOrEmpty(navPath) &&
                    !string.IsNullOrEmpty(currentPath) &&
                    currentPath.IndexOf(navPath, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    link.CssClass = string.IsNullOrEmpty(baseClass) ? "active" : baseClass + " active";
                }
                else
                {
                    link.CssClass = baseClass;
                }
            }
        }

        public void ShowAlert(string message, string type = "success")
        {
            string cssType = "alert-success";
            string icon = "bi-check-circle-fill";

            switch (type.ToLowerInvariant())
            {
                case "danger":
                case "error":
                    cssType = "alert-danger";
                    icon = "bi-exclamation-triangle-fill";
                    break;
                case "warning":
                    cssType = "alert-warning";
                    icon = "bi-exclamation-circle-fill";
                    break;
                case "info":
                    cssType = "alert-info";
                    icon = "bi-info-circle-fill";
                    break;
            }

            pnlMasterAlert.CssClass = $"alert {cssType} alert-dismissible fade show mb-3";
            litMasterAlert.Text = $"<i class=\"bi {icon} me-2\"></i>{Server.HtmlEncode(message)}";
            pnlMasterAlert.Visible = true;
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            AuthHelper.Logout(redirectToLogin: true);
        }
    }
}