using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SmartCampusManagementSystem
{
    public static class DbHelper
    {
        private static readonly string connectionString =
            @"Data Source=.\SQLEXPRESS;Initial Catalog=SCMS_DB;Integrated Security=True";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }

    public static class Session
    {
        public static int UserID { get; set; }
        public static string Username { get; set; }
        public static string FullName { get; set; }
        public static string Role { get; set; }
        public static string PortalCategory { get; set; }
        public static int EmployeeID { get; set; }
        public static int TeacherID { get; set; }
        public static int StudentID { get; set; }
        public static HashSet<string> Permissions { get; private set; } = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        public static void Clear()
        {
            UserID = 0;
            Username = "";
            FullName = "";
            Role = "";
            PortalCategory = "";
            EmployeeID = 0;
            TeacherID = 0;
            StudentID = 0;
            Permissions.Clear();
        }

        public static void LoadPermissionsFromDatabase(int roleId)
        {
            Permissions.Clear();
            try
            {
                using (SqlConnection con = DbHelper.GetConnection())
                {
                    con.Open();
                    string sql = @"SELECT p.PermissionCode
                                   FROM RolePermissions rp
                                   INNER JOIN Permissions p ON rp.PermissionID = p.PermissionID
                                   WHERE rp.RoleID = @rid";
                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@rid", roleId);
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                                Permissions.Add(dr.GetString(0));
                        }
                    }
                }
            }
            catch { }
        }

        public static bool HasPermission(string permissionCode)
        {
            return Permissions.Contains(permissionCode);
        }

        public static bool AuthorizeOperation(string permissionCode, string actionDescription)
        {
            if (!HasPermission(permissionCode))
            {
                LogAudit("UNAUTHORIZED_ATTEMPT", permissionCode, $"Blocked: {actionDescription}");
                MessageBox.Show($"Access Denied: Your role ({Role}) is not authorized to perform '{actionDescription}'.",
                    "RBAC Security Enforcement", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return false;
            }
            return true;
        }

        public static void LogAudit(string actionType, string moduleName, string details)
        {
            try
            {
                using (SqlConnection con = DbHelper.GetConnection())
                {
                    con.Open();
                    string sql = @"INSERT INTO AuditLogs (UserID, Username, RoleName, ActionType, ModuleName, Details)
                                   VALUES (@uid, @uname, @role, @act, @mod, @det)";
                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@uid", UserID);
                        cmd.Parameters.AddWithValue("@uname", Username ?? "Guest");
                        cmd.Parameters.AddWithValue("@role", Role ?? "None");
                        cmd.Parameters.AddWithValue("@act", actionType);
                        cmd.Parameters.AddWithValue("@mod", moduleName);
                        cmd.Parameters.AddWithValue("@det", details);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch { }
        }
    }
}