using System;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.Security;

namespace RamadaanClinicManagementSystem.Helpers
{
    public static class AuthHelper
    {
        public const string RoleAdmin = "Admin";
        public const string RoleReceptionist = "Receptionist";
        public const string RoleDoctor = "Doctor";

        private const string SessionUserIdKey = "RCMS_UserID";
        private const string SessionFullNameKey = "RCMS_FullName";
        private const string SessionRoleKey = "RCMS_Role";
        private const string SessionProfileImageKey = "ProfileImage";
        private const string SessionLastActivityKey = "RCMS_LastActivityUtc";
        private const int SessionTimeoutMinutes = 20;

        public static int? CurrentUserId
        {
            get
            {
                object val = HttpContext.Current?.Session?[SessionUserIdKey];
                if (val != null && int.TryParse(val.ToString(), out int id))
                {
                    return id;
                }
                return null;
            }
        }

        public static string CurrentFullName
        {
            get
            {
                return HttpContext.Current?.Session?[SessionFullNameKey]?.ToString() ?? string.Empty;
            }
        }

        public static string CurrentRole
        {
            get
            {
                return HttpContext.Current?.Session?[SessionRoleKey]?.ToString() ?? string.Empty;
            }
        }

        public static string CurrentProfileImage
        {
            get
            {
                return HttpContext.Current?.Session?[SessionProfileImageKey]?.ToString() ?? string.Empty;
            }
        }

        public static bool IsAuthenticated()
        {
            HttpContext ctx = HttpContext.Current;
            if (ctx == null || ctx.Session == null)
            {
                return false;
            }

            if (!CurrentUserId.HasValue || string.IsNullOrWhiteSpace(CurrentRole))
            {
                return false;
            }

            object lastActivityObj = ctx.Session[SessionLastActivityKey];
            if (lastActivityObj == null || !(lastActivityObj is DateTime lastActivityUtc))
            {
                Logout(redirectToLogin: false);
                return false;
            }

            if ((DateTime.UtcNow - lastActivityUtc).TotalMinutes > SessionTimeoutMinutes)
            {
                Logout(redirectToLogin: false);
                return false;
            }

            ctx.Session[SessionLastActivityKey] = DateTime.UtcNow;
            return true;
        }

        public static bool IsInRole(params string[] allowedRoles)
        {
            if (!IsAuthenticated() || allowedRoles == null || allowedRoles.Length == 0)
            {
                return false;
            }

            string role = CurrentRole;
            foreach (string allowed in allowedRoles)
            {
                if (string.Equals(role, allowed, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            return false;
        }

        public static bool Login(string username, string password, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
            {
                errorMessage = "Please enter both username and password.";
                return false;
            }

            string sql = @"
                SELECT TOP 1 UserID, FullName, Username, PasswordHash, Role, ProfileImage, IsActive
                FROM dbo.Users
                WHERE Username = @Username;";

            DataTable dt = DBHelper.ExecuteQuery(
                sql,
                new SqlParameter("@Username", SqlDbType.NVarChar, 60) { Value = username.Trim() });

            if (dt.Rows.Count == 0)
            {
                errorMessage = "Invalid username or password.";
                return false;
            }

            DataRow row = dt.Rows[0];
            bool isActive = Convert.ToBoolean(row["IsActive"]);
            string storedHash = row["PasswordHash"]?.ToString() ?? string.Empty;

            if (!SecurityHelper.VerifyPassword(password, storedHash))
            {
                errorMessage = "Invalid username or password.";
                return false;
            }

            if (!isActive)
            {
                errorMessage = "Your account is inactive. Please contact the clinic administrator.";
                return false;
            }

            HttpContext ctx = HttpContext.Current;
            if (ctx?.Session == null)
            {
                errorMessage = "Session is unavailable.";
                return false;
            }

            string role = row["Role"].ToString();
            string fallbackImage = string.Equals(role, RoleDoctor, StringComparison.OrdinalIgnoreCase)
                ? "~/images/doctor.webp"
                : "~/images/user.webp";

            string rawImage = row["ProfileImage"] == DBNull.Value ? string.Empty : row["ProfileImage"].ToString();
            string safeImage = SanitizeProfileImagePath(rawImage, fallbackImage);

            ctx.Session.Clear();
            ctx.Session[SessionUserIdKey] = Convert.ToInt32(row["UserID"]);
            ctx.Session[SessionFullNameKey] = row["FullName"].ToString();
            ctx.Session[SessionRoleKey] = role;
            ctx.Session[SessionProfileImageKey] = safeImage;
            ctx.Session[SessionLastActivityKey] = DateTime.UtcNow;

            FormsAuthentication.SetAuthCookie(row["Username"].ToString(), createPersistentCookie: false);
            return true;
        }

        private static string SanitizeProfileImagePath(string rawPath, string fallbackPath)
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

            if (string.IsNullOrWhiteSpace(clean))
            {
                return fallbackPath;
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

        public static void Logout(bool redirectToLogin = true)
        {
            FormsAuthentication.SignOut();

            HttpContext ctx = HttpContext.Current;
            if (ctx?.Session != null)
            {
                ctx.Session.Clear();
                ctx.Session.RemoveAll();
                ctx.Session.Abandon();
            }

            if (redirectToLogin && ctx != null)
            {
                ctx.Response.Redirect("~/Account/Login.aspx?expired=0", endResponse: true);
            }
        }

        public static void RequireRoles(params string[] allowedRoles)
        {
            HttpContext ctx = HttpContext.Current;
            if (!IsAuthenticated())
            {
                ctx.Response.Redirect("~/Account/Login.aspx?expired=1", endResponse: true);
                return;
            }

            if (allowedRoles != null && allowedRoles.Length > 0 && !IsInRole(allowedRoles))
            {
                ctx.Response.Redirect("~/Pages/Dashboard.aspx?denied=1", endResponse: true);
            }
        }
    }
}