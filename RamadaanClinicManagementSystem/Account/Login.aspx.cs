using System;
using System.Data.SqlClient;
using System.Web.UI;
using RamadaanClinicManagementSystem.Helpers;

namespace RamadaanClinicManagementSystem.Account
{
    public partial class Login : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
               

                if (AuthHelper.IsAuthenticated())
                {
                    RedirectByRole(AuthHelper.CurrentRole);
                    return;
                }

                string expiredParam = Request.QueryString["expired"];
                if (expiredParam == "1")
                {
                    pnlStatusBanner.Visible = true;
                    litStatusBanner.Text = "<i class=\"bi bi-clock-history me-1\"></i>Your session expired or you need to sign in to continue.";
                }
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            pnlError.Visible = false;

            if (!Page.IsValid)
            {
                return;
            }

            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (AuthHelper.Login(username, password, out string errorMessage))
            {
                RedirectByRole(AuthHelper.CurrentRole);
            }
            else
            {
                pnlError.Visible = true;
                litError.Text = Server.HtmlEncode(errorMessage);
            }
        }

        private void RedirectByRole(string role)
        {
            if (string.Equals(role, AuthHelper.RoleDoctor, StringComparison.OrdinalIgnoreCase))
            {
                Response.Redirect("~/Pages/DoctorVisit.aspx", endResponse: true);
            }
            else
            {
                Response.Redirect("~/Pages/Dashboard.aspx", endResponse: true);
            }
        }
    }
}