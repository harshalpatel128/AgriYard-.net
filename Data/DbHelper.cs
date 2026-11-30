using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using AgriYard.Models;

namespace AgriYard.Data
{
    /// <summary>
    /// Centralized Database Access Layer for AgriYard.
    /// Connects to App_Data/AgriYard.mdf via ADO.NET and executes live SQL queries.
    /// Fully parameterized to prevent SQL injection.
    /// </summary>
    public static class DbHelper
    {
        private static readonly object _dbLock = new object();

        static DbHelper()
        {
            try
            {
                EnsureAdminUser();
                SeedRequestedUsers();
            }
            catch { }
        }

        public static void EnsureAdminUser()
        {
            try
            {
                // 1. Remove old default admin accounts
                string cleanupSql = @"
DELETE FROM UserRoles WHERE UserId IN (SELECT UserId FROM Users WHERE Email IN ('admin@agriyard.com', 'admin@example.com'));
DELETE FROM Users WHERE Email IN ('admin@agriyard.com', 'admin@example.com');";
                ExecuteNonQuery(cleanupSql);

                // 2. Ensure Roles table has 'Admin'
                ExecuteNonQuery("IF NOT EXISTS (SELECT 1 FROM Roles WHERE RoleName = 'Admin') INSERT INTO Roles (RoleName, RoleDescription, IsActive, CreatedAt) VALUES ('Admin', 'System Administrator', 1, GETDATE());");

                // 3. Ensure sole master admin hdobariya343@rku.ac.in with password H@rsh@l12
                string upsertAdminSql = @"
DECLARE @AdminId INT = (SELECT TOP 1 UserId FROM Users WHERE Email = 'hdobariya343@rku.ac.in');
IF @AdminId IS NULL
BEGIN
    INSERT INTO Users (FullName, Email, MobileNumber, PasswordHash, Status, CityLocation, CreatedAt, UpdatedAt)
    VALUES (N'Harshal Dobariya', 'hdobariya343@rku.ac.in', '+91 82389 30700', 'H@rsh@l12', 'Active', N'Junagadh, Gujarat', GETDATE(), GETDATE());
    SET @AdminId = SCOPE_IDENTITY();
END
ELSE
BEGIN
    UPDATE Users
    SET FullName = N'Harshal Dobariya', MobileNumber = '+91 82389 30700', PasswordHash = 'H@rsh@l12', Status = 'Active', UpdatedAt = GETDATE()
    WHERE UserId = @AdminId;
END

DECLARE @RoleId INT = (SELECT TOP 1 RoleId FROM Roles WHERE RoleName IN ('Admin', 'Administrator') ORDER BY CASE WHEN RoleName = 'Admin' THEN 1 ELSE 2 END);
IF @RoleId IS NOT NULL AND NOT EXISTS (SELECT 1 FROM UserRoles WHERE UserId = @AdminId AND RoleId = @RoleId)
BEGIN
    INSERT INTO UserRoles (UserId, RoleId, AssignedAt) VALUES (@AdminId, @RoleId, GETDATE());
END

IF EXISTS (SELECT 1 FROM AdminSettings WHERE SettingKey = 'AdminPassword')
    UPDATE AdminSettings SET SettingValue = 'H@rsh@l12' WHERE SettingKey = 'AdminPassword';
ELSE
    INSERT INTO AdminSettings (SettingKey, SettingValue, SettingDescription, UpdatedAt) VALUES ('AdminPassword', 'H@rsh@l12', 'Master Admin Password', GETDATE());

IF EXISTS (SELECT 1 FROM AdminSettings WHERE SettingKey = 'AdminEmail')
    UPDATE AdminSettings SET SettingValue = 'hdobariya343@rku.ac.in' WHERE SettingKey = 'AdminEmail';
ELSE
    INSERT INTO AdminSettings (SettingKey, SettingValue, SettingDescription, UpdatedAt) VALUES ('AdminEmail', 'hdobariya343@rku.ac.in', 'Master Admin Email', GETDATE());

IF NOT EXISTS (SELECT 1 FROM AdminSettings WHERE SettingKey = 'ThemePrimaryColor')
    INSERT INTO AdminSettings (SettingKey, SettingValue, SettingDescription, UpdatedAt) VALUES ('ThemePrimaryColor', '#2E7D32', 'Active Website Brand Color (Hex)', GETDATE());

";
                ExecuteNonQuery(upsertAdminSql);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("DbHelper.EnsureAdminUser exception: " + ex.Message);
            }
        }

        public static void SeedRequestedUsers()
        {
            EnsureAdminUser();
        }

        public static bool ResetUserPassword(string identifier, string newPassword)
        {
            try
            {
                string sql = @"
UPDATE Users 
SET PasswordHash = @NewPassword, UpdatedAt = GETDATE()
WHERE Email = @Identity OR MobileNumber = @Identity OR REPLACE(MobileNumber, ' ', '') = REPLACE(@Identity, ' ', '');";
                return ExecuteNonQuery(sql,
                    new SqlParameter("@NewPassword", newPassword.Trim()),
                    new SqlParameter("@Identity", identifier.Trim())) > 0;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("DbHelper.ResetUserPassword error: " + ex.Message);
                return false;
            }
        }

        public static int RegisterAdmin(string fullName, string mobile, string email, string password)
        {
            return RegisterUser(fullName, mobile, email, password, "Admin", "Gujarat");
        }

        public static string ConnectionString
        {
            get
            {
                var connSetting = ConfigurationManager.ConnectionStrings["AgriYardDb"];
                if (connSetting != null && !string.IsNullOrEmpty(connSetting.ConnectionString))
                {
                    return connSetting.ConnectionString;
                }
                return @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\AgriYard.mdf;Integrated Security=True;Connect Timeout=30";
            }
        }

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }

        public static bool TestConnection()
        {
            try
            {
                using (var conn = GetConnection())
                {
                    conn.Open();
                    return conn.State == ConnectionState.Open;
                }
            }
            catch
            {
                return false;
            }
        }

        public static DataTable ExecuteDataTable(string sql, params SqlParameter[] parameters)
        {
            DataTable dt = new DataTable();
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand(sql, conn))
                {
                    if (parameters != null && parameters.Length > 0)
                    {
                        cmd.Parameters.AddRange(parameters);
                    }
                    using (var adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
            return dt;
        }

        public static int ExecuteNonQuery(string sql, params SqlParameter[] parameters)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand(sql, conn))
                {
                    if (parameters != null && parameters.Length > 0)
                    {
                        cmd.Parameters.AddRange(parameters);
                    }
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        public static object ExecuteScalar(string sql, params SqlParameter[] parameters)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand(sql, conn))
                {
                    if (parameters != null && parameters.Length > 0)
                    {
                        cmd.Parameters.AddRange(parameters);
                    }
                    return cmd.ExecuteScalar();
                }
            }
        }

        // ====================================================================
        // 1. USER & AUTHENTICATION METHODS
        // ====================================================================

        public static UserModel ValidateUser(string mobileOrEmail, string password)
        {
            try
            {
                string sql = @"
SELECT u.UserId, u.FullName, u.Email, u.MobileNumber, u.Status, ISNULL(u.CityLocation, N'Junagadh, Gujarat') AS CityLocation, u.CreatedAt,
       ISNULL((SELECT TOP 1 r.RoleName FROM UserRoles ur JOIN Roles r ON ur.RoleId = r.RoleId WHERE ur.UserId = u.UserId ORDER BY r.RoleId DESC), 'Farmer') AS RoleName
FROM Users u
WHERE (u.MobileNumber = @Identity OR u.Email = @Identity)
  AND u.PasswordHash = @Password;";

                var dt = ExecuteDataTable(sql,
                    new SqlParameter("@Identity", mobileOrEmail.Trim()),
                    new SqlParameter("@Password", password.Trim()));

                if (dt.Rows.Count > 0)
                {
                    var row = dt.Rows[0];
                    int uid = Convert.ToInt32(row["UserId"]);
                    try
                    {
                        ExecuteNonQuery("UPDATE Users SET LastLoginAt = GETDATE() WHERE UserId = @Id;", new SqlParameter("@Id", uid));
                    }
                    catch { }

                    return new UserModel
                    {
                        UserId = uid,
                        FullName = row["FullName"].ToString(),
                        Email = row["Email"].ToString(),
                        MobileNumber = row["MobileNumber"].ToString(),
                        Role = row["RoleName"].ToString(),
                        Status = row["Status"].ToString(),
                        CityLocation = row["CityLocation"].ToString(),
                        CreatedAt = Convert.ToDateTime(row["CreatedAt"])
                    };
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("DbHelper.ValidateUser exception: " + ex.Message);
            }
            return null;
        }

        public static UserModel GetUserById(int userId)
        {
            try
            {
                string sql = @"
SELECT u.UserId, u.FullName, u.Email, u.MobileNumber, u.Status, ISNULL(u.CityLocation, N'Junagadh, Gujarat') AS CityLocation, u.CreatedAt,
       ISNULL((SELECT TOP 1 r.RoleName FROM UserRoles ur JOIN Roles r ON ur.RoleId = r.RoleId WHERE ur.UserId = u.UserId ORDER BY r.RoleId ASC), 'Farmer') AS RoleName
FROM Users u
WHERE u.UserId = @UserId;";

                var dt = ExecuteDataTable(sql, new SqlParameter("@UserId", userId));
                if (dt.Rows.Count > 0)
                {
                    var row = dt.Rows[0];
                    return new UserModel
                    {
                        UserId = Convert.ToInt32(row["UserId"]),
                        FullName = row["FullName"].ToString(),
                        Email = row["Email"].ToString(),
                        MobileNumber = row["MobileNumber"].ToString(),
                        Role = row["RoleName"].ToString(),
                        Status = row["Status"].ToString(),
                        CityLocation = row["CityLocation"].ToString(),
                        CreatedAt = Convert.ToDateTime(row["CreatedAt"])
                    };
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("DbHelper.GetUserById exception: " + ex.Message);
            }
            return null;
        }

        public static int RegisterUser(string fullName, string mobile, string email, string password, string role = "Farmer", string cityLocation = "Junagadh, Gujarat")
        {
            try
            {
                string checkSql = "SELECT COUNT(*) FROM Users WHERE MobileNumber = @Mobile OR Email = @Email";
                int exists = Convert.ToInt32(ExecuteScalar(checkSql, 
                    new SqlParameter("@Mobile", mobile.Trim()), 
                    new SqlParameter("@Email", email.Trim())));

                if (exists > 0) return -1; // Already exists

                string insertSql = @"
INSERT INTO Users (FullName, Email, MobileNumber, PasswordHash, Status, CityLocation, CreatedAt, UpdatedAt)
VALUES (@FullName, @Email, @Mobile, @Password, 'Active', @City, GETDATE(), GETDATE());
SELECT SCOPE_IDENTITY();";

                object newId = ExecuteScalar(insertSql,
                    new SqlParameter("@FullName", fullName.Trim()),
                    new SqlParameter("@Email", email.Trim()),
                    new SqlParameter("@Mobile", mobile.Trim()),
                    new SqlParameter("@Password", password.Trim()),
                    new SqlParameter("@City", string.IsNullOrEmpty(cityLocation) ? "Junagadh, Gujarat" : cityLocation.Trim()));

                int userId = Convert.ToInt32(newId);

                // Assign role (default 1 = Farmer)
                string roleSql = @"
DECLARE @RId INT = (SELECT TOP 1 RoleId FROM Roles WHERE RoleName = @Role);
IF @RId IS NULL
    SET @RId = (SELECT TOP 1 RoleId FROM Roles WHERE RoleName = 'Farmer');
IF @RId IS NULL
    SET @RId = 1;
DELETE FROM UserRoles WHERE UserId = @UserId;
INSERT INTO UserRoles (UserId, RoleId, AssignedAt) VALUES (@UserId, @RId, GETDATE());";
                ExecuteNonQuery(roleSql,
                    new SqlParameter("@UserId", userId),
                    new SqlParameter("@Role", role));

                return userId;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("DbHelper.RegisterUser exception: " + ex.Message);
                return 0;
            }
        }

        public static bool UpdateUserProfile(int userId, string fullName, string mobile, string email, string cityLocation = "Junagadh, Gujarat", string role = null)
        {
            try
            {
                string sql = @"
UPDATE Users 
SET FullName = @FullName, MobileNumber = @Mobile, Email = @Email, CityLocation = @City, UpdatedAt = GETDATE()
WHERE UserId = @UserId;";

                int rows = ExecuteNonQuery(sql,
                    new SqlParameter("@FullName", fullName.Trim()),
                    new SqlParameter("@Mobile", mobile.Trim()),
                    new SqlParameter("@Email", email.Trim()),
                    new SqlParameter("@City", string.IsNullOrEmpty(cityLocation) ? "Junagadh, Gujarat" : cityLocation.Trim()),
                    new SqlParameter("@UserId", userId));

                if (!string.IsNullOrEmpty(role))
                {
                    string roleSql = @"
DECLARE @RoleId INT = (SELECT TOP 1 RoleId FROM Roles WHERE RoleName = @Role);
IF @RoleId IS NULL AND @Role = 'Admin'
    SET @RoleId = (SELECT TOP 1 RoleId FROM Roles WHERE RoleName = 'Administrator');
IF @RoleId IS NULL
    SET @RoleId = (SELECT TOP 1 RoleId FROM Roles WHERE RoleName = 'Farmer');
IF @RoleId IS NULL
    SET @RoleId = 1;

DELETE FROM UserRoles WHERE UserId = @UserId;
INSERT INTO UserRoles (UserId, RoleId, AssignedAt) VALUES (@UserId, @RoleId, GETDATE());";
                    ExecuteNonQuery(roleSql,
                        new SqlParameter("@UserId", userId),
                        new SqlParameter("@Role", role));
                }

                return rows > 0;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("DbHelper.UpdateUserProfile exception: " + ex.Message);
                return false;
            }
        }

        public static bool ChangeUserPassword(int userId, string currentPassword, string newPassword)
        {
            try
            {
                string checkSql = @"
SELECT COUNT(*) FROM Users 
WHERE UserId = @UserId 
  AND PasswordHash = @CurrentPassword;";

                int valid = Convert.ToInt32(ExecuteScalar(checkSql,
                    new SqlParameter("@UserId", userId),
                    new SqlParameter("@CurrentPassword", currentPassword.Trim())));

                if (valid == 0) return false;

                string updateSql = @"UPDATE Users SET PasswordHash = @NewPassword, UpdatedAt = GETDATE() WHERE UserId = @UserId;";
                int rows = ExecuteNonQuery(updateSql,
                    new SqlParameter("@NewPassword", newPassword.Trim()),
                    new SqlParameter("@UserId", userId));

                return rows > 0;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("DbHelper.ChangeUserPassword exception: " + ex.Message);
                return false;
            }
        }

        public static UserModel GetUserByIdentifier(string identifier)
        {
            try
            {
                string sql = @"
SELECT u.UserId, u.FullName, u.Email, u.MobileNumber, u.PasswordHash, u.Status, ISNULL(u.CityLocation, N'Junagadh, Gujarat') AS CityLocation, u.CreatedAt,
       ISNULL((SELECT TOP 1 r.RoleName FROM UserRoles ur JOIN Roles r ON ur.RoleId = r.RoleId WHERE ur.UserId = u.UserId ORDER BY r.RoleId ASC), 'Farmer') AS RoleName
FROM Users u
WHERE u.Email = @Identity 
   OR LOWER(u.Email) = LOWER(@Identity)
   OR (@Identity = 'admin' AND (u.Email = 'hdobariya343@rku.ac.in' OR EXISTS (SELECT 1 FROM UserRoles ur JOIN Roles r ON ur.RoleId = r.RoleId WHERE ur.UserId = u.UserId AND r.RoleName IN ('Admin', 'Administrator'))))
   OR (LOWER(REPLACE(u.Email, '241@gmail.com', '@241gmail.com')) = LOWER(@Identity))
   OR (LOWER(REPLACE(u.Email, '@241gmail.com', '241@gmail.com')) = LOWER(@Identity))
   OR LOWER(u.FullName) = LOWER(@Identity)
   OR u.MobileNumber = @Identity 
   OR u.MobileNumber = '+91 ' + @Identity
   OR REPLACE(REPLACE(u.MobileNumber, ' ', ''), '+91', '') = @CleanIdentity;";

                string clean = identifier.Trim().Replace(" ", "").Replace("+91", "");
                var dt = ExecuteDataTable(sql, 
                    new SqlParameter("@Identity", identifier.Trim()),
                    new SqlParameter("@CleanIdentity", clean));

                if (dt.Rows.Count > 0)
                {
                    var row = dt.Rows[0];
                    return new UserModel
                    {
                        UserId = Convert.ToInt32(row["UserId"]),
                        FullName = row["FullName"].ToString(),
                        Email = row["Email"].ToString(),
                        MobileNumber = row["MobileNumber"].ToString(),
                        Role = row["RoleName"].ToString(),
                        Status = row["Status"].ToString(),
                        CityLocation = row["CityLocation"].ToString(),
                        CreatedAt = Convert.ToDateTime(row["CreatedAt"]),
                        Password = row["PasswordHash"] != DBNull.Value ? row["PasswordHash"].ToString() : "User@123"
                    };
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("DbHelper.GetUserByIdentifier exception: " + ex.Message);
            }
            return null;
        }

        public static List<UserModel> GetAllUsers()
        {
            var list = new List<UserModel>();
            try
            {
                EnsureAdminUser();

                string sql = @"
SELECT u.UserId, u.FullName, u.Email, u.MobileNumber, u.PasswordHash, u.Status, ISNULL(u.CityLocation, N'Junagadh, Gujarat') AS CityLocation, u.CreatedAt,
       ISNULL((SELECT TOP 1 r.RoleName FROM UserRoles ur JOIN Roles r ON ur.RoleId = r.RoleId WHERE ur.UserId = u.UserId ORDER BY r.RoleId ASC), 'Farmer') AS RoleName
FROM Users u
ORDER BY u.UserId;";

                var dt = ExecuteDataTable(sql);
                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new UserModel
                    {
                        UserId = Convert.ToInt32(row["UserId"]),
                        FullName = row["FullName"].ToString(),
                        Email = row["Email"].ToString(),
                        MobileNumber = row["MobileNumber"].ToString(),
                        Role = row["RoleName"].ToString(),
                        Status = row["Status"].ToString(),
                        CityLocation = row["CityLocation"].ToString(),
                        CreatedAt = Convert.ToDateTime(row["CreatedAt"]),
                        Password = row["PasswordHash"] != DBNull.Value ? row["PasswordHash"].ToString() : "User@123"
                    });
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("DbHelper.GetAllUsers exception: " + ex.Message);
            }

            if (list.Count == 0)
            {
                return SampleData.GetPredefinedUsers();
            }
            return list;
        }

        public static bool ToggleUserStatus(int userId)
        {
            try
            {
                string sql = @"
UPDATE Users 
SET Status = CASE WHEN Status = 'Active' THEN 'Blocked' ELSE 'Active' END,
    UpdatedAt = GETDATE()
WHERE UserId = @UserId;";
                return ExecuteNonQuery(sql, new SqlParameter("@UserId", userId)) > 0;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("DbHelper.ToggleUserStatus exception: " + ex.Message);
                return false;
            }
        }

        // ====================================================================
        // 2. MARKETING YARDS METHODS
        // ====================================================================

        public static List<YardModel> GetAllYards()
        {
            var list = new List<YardModel>();
            try
            {
                string sql = @"
SELECT YardId, YardCode, YardName, ShortName, LocationCity, District, State, Address,
       ContactNumber, TotalShopsCount, EstablishedYear, ImageUrl
FROM MarketingYards
WHERE IsActive = 1
ORDER BY YardId;";

                var dt = ExecuteDataTable(sql);
                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new YardModel(
                        row["YardCode"].ToString(),
                        row["YardName"].ToString(),
                        row["ShortName"].ToString(),
                        row["LocationCity"].ToString() + ", " + row["State"].ToString(),
                        row["Address"].ToString(),
                        row["ContactNumber"].ToString(),
                        row["TotalShopsCount"].ToString() + "+ Shops",
                        Convert.ToInt32(row["TotalShopsCount"]),
                        Convert.ToInt32(row["EstablishedYear"]),
                        row["ImageUrl"].ToString()
                    ));
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("DbHelper.GetAllYards exception: " + ex.Message);
            }
            return list;
        }

        public static YardModel GetYardById(string yardCode)
        {
            try
            {
                string sql = @"
SELECT YardId, YardCode, YardName, ShortName, LocationCity, District, State, Address,
       ContactNumber, TotalShopsCount, EstablishedYear, ImageUrl
FROM MarketingYards
WHERE YardCode = @Code OR YardName LIKE '%' + @Code + '%';";

                var dt = ExecuteDataTable(sql, new SqlParameter("@Code", yardCode));
                if (dt.Rows.Count > 0)
                {
                    var row = dt.Rows[0];
                    return new YardModel(
                        row["YardCode"].ToString(),
                        row["YardName"].ToString(),
                        row["ShortName"].ToString(),
                        row["LocationCity"].ToString() + ", " + row["State"].ToString(),
                        row["Address"].ToString(),
                        row["ContactNumber"].ToString(),
                        row["TotalShopsCount"].ToString() + "+ Shops",
                        Convert.ToInt32(row["TotalShopsCount"]),
                        Convert.ToInt32(row["EstablishedYear"]),
                        row["ImageUrl"].ToString()
                    );
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("DbHelper.GetYardById exception: " + ex.Message);
            }
            return null;
        }

        public static bool AddYard(YardModel yard)
        {
            try
            {
                string sql = @"
INSERT INTO MarketingYards (YardCode, YardName, ShortName, LocationCity, District, State, Address, ContactNumber, TotalShopsCount, EstablishedYear, ImageUrl, IsActive, CreatedAt)
VALUES (@YardCode, @YardName, @ShortName, @City, @City, 'Gujarat', @Address, @Contact, @Shops, @Year, @Image, 1, GETDATE());";

                string city = yard.Location.Split(',')[0].Trim();
                int rows = ExecuteNonQuery(sql,
                    new SqlParameter("@YardCode", yard.YardId.ToLowerInvariant().Replace(" ", "_")),
                    new SqlParameter("@YardName", yard.YardName),
                    new SqlParameter("@ShortName", yard.ShortName ?? city),
                    new SqlParameter("@City", city),
                    new SqlParameter("@Address", yard.Address ?? (city + ", Gujarat")),
                    new SqlParameter("@Contact", yard.ContactNumber ?? "0281 000000"),
                    new SqlParameter("@Shops", yard.TotalShopsNumeric > 0 ? yard.TotalShopsNumeric : 100),
                    new SqlParameter("@Year", yard.EstablishedYear > 0 ? yard.EstablishedYear : DateTime.Now.Year),
                    new SqlParameter("@Image", string.IsNullOrEmpty(yard.ImageUrl) ? "/Images/yard_rajkot.jpg" : yard.ImageUrl));

                return rows > 0;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("DbHelper.AddYard exception: " + ex.Message);
                return false;
            }
        }

        public static bool UpdateYard(YardModel yard)
        {
            try
            {
                string sql = @"
UPDATE MarketingYards
SET YardName = @YardName, ShortName = @ShortName, LocationCity = @City, District = @City,
    Address = CASE WHEN ISNULL(@Address, '') <> '' THEN @Address ELSE Address END,
    ContactNumber = CASE WHEN ISNULL(@Contact, '') <> '' THEN @Contact ELSE ContactNumber END,
    TotalShopsCount = @Shops, EstablishedYear = @Year,
    ImageUrl = CASE WHEN ISNULL(@ImageUrl, '') <> '' THEN @ImageUrl ELSE ImageUrl END
WHERE YardCode = @Code OR YardCode = LOWER(@Code) OR ShortName = @Code OR YardName LIKE '%' + @Code + '%';";

                string city = yard.Location.Split(',')[0].Trim();
                int rows = ExecuteNonQuery(sql,
                    new SqlParameter("@YardName", yard.YardName),
                    new SqlParameter("@ShortName", yard.ShortName ?? city),
                    new SqlParameter("@City", city),
                    new SqlParameter("@Address", (object)yard.Address ?? DBNull.Value),
                    new SqlParameter("@Contact", (object)yard.ContactNumber ?? DBNull.Value),
                    new SqlParameter("@Shops", yard.TotalShopsNumeric),
                    new SqlParameter("@Year", yard.EstablishedYear),
                    new SqlParameter("@ImageUrl", (object)yard.ImageUrl ?? DBNull.Value),
                    new SqlParameter("@Code", yard.YardId));

                return rows > 0;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("DbHelper.UpdateYard exception: " + ex.Message);
                return false;
            }
        }

        public static bool UpdateYardImage(string yardCode, string imageUrl)
        {
            try
            {
                string sql = "UPDATE MarketingYards SET ImageUrl = @Image WHERE YardCode = @Code OR ShortName = @Code;";
                return ExecuteNonQuery(sql,
                    new SqlParameter("@Image", imageUrl),
                    new SqlParameter("@Code", yardCode)) > 0;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("DbHelper.UpdateYardImage exception: " + ex.Message);
                return false;
            }
        }

        public static bool DeleteYard(string yardCode)
        {
            try
            {
                string sql = "UPDATE MarketingYards SET IsActive = 0 WHERE YardCode = @Code;";
                return ExecuteNonQuery(sql, new SqlParameter("@Code", yardCode)) > 0;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("DbHelper.DeleteYard exception: " + ex.Message);
                return false;
            }
        }

        // ====================================================================
        // 3. CROPS & MARKET RATES METHODS
        // ====================================================================

        public static List<CropModel> GetAllCrops()
        {
            var list = new List<CropModel>();
            try
            {
                string sql = "SELECT CropId, CropCode, CropName, GujaratiName, Category, StandardUnit, ImageUrl, IsActive FROM Crops ORDER BY CropId;";
                var dt = ExecuteDataTable(sql);
                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new CropModel(
                        row["CropCode"].ToString(),
                        row["CropName"].ToString(),
                        row["GujaratiName"].ToString(),
                        row["Category"].ToString(),
                        row["ImageUrl"].ToString()
                    )
                    {
                        Status = Convert.ToBoolean(row["IsActive"]) ? "Active" : "Inactive"
                    });
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("DbHelper.GetAllCrops exception: " + ex.Message);
            }
            return list;
        }

        public static bool AddCrop(CropModel crop)
        {
            try
            {
                string sql = @"
INSERT INTO Crops (CropCode, CropName, GujaratiName, Category, StandardUnit, ImageUrl, IsActive, CreatedAt)
VALUES (@Code, @Name, @GujName, @Category, '20 Kg', @Icon, 1, GETDATE());";

                int rows = ExecuteNonQuery(sql,
                    new SqlParameter("@Code", crop.CropId.ToLowerInvariant()),
                    new SqlParameter("@Name", crop.CropName),
                    new SqlParameter("@GujName", crop.GujaratiName ?? ""),
                    new SqlParameter("@Category", crop.Category ?? "Grains"),
                    new SqlParameter("@Icon", crop.IconCode ?? "crop"));

                return rows > 0;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("DbHelper.AddCrop exception: " + ex.Message);
                return false;
            }
        }

        public static bool ToggleCropStatus(string cropCode)
        {
            try
            {
                string sql = "UPDATE Crops SET IsActive = CASE WHEN IsActive = 1 THEN 0 ELSE 1 END WHERE CropCode = @Code;";
                return ExecuteNonQuery(sql, new SqlParameter("@Code", cropCode)) > 0;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("DbHelper.ToggleCropStatus exception: " + ex.Message);
                return false;
            }
        }

        public static int GetTotalUsersCount()
        {
            try
            {
                object result = ExecuteScalar("SELECT COUNT(*) FROM Users;");
                if (result != null)
                {
                    return Convert.ToInt32(result);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("DbHelper.GetTotalUsersCount exception: " + ex.Message);
            }
            return 1;
        }

        public static int GetActiveYardsCount()
        {
            try
            {
                object result = ExecuteScalar("SELECT COUNT(*) FROM MarketingYards WHERE IsActive = 1;");
                return result != null ? Convert.ToInt32(result) : 4;
            }
            catch { return 4; }
        }

        public static List<MarketRateModel> GetDailyMarketRates(string yardCode = "")
        {
            var list = new List<MarketRateModel>();
            try
            {
                // Auto-sync daily rates date to today's date in database
                try
                {
                    ExecuteNonQuery("UPDATE DailyMarketRates SET RateDate = CAST(GETDATE() AS DATE) WHERE RateDate < CAST(GETDATE() AS DATE);");
                }
                catch { }

                string sql = @"
SELECT r.RateId, c.CropCode, c.CropName, c.GujaratiName,
       y.YardCode, y.YardName, r.ArrivalBags, r.TotalQuantityKg,
       r.MinPrice, r.AvgPrice, r.MaxPrice, r.PriceChange, r.PercentageChange, r.Direction,
       r.RateDate
FROM DailyMarketRates r
JOIN Crops c ON r.CropId = c.CropId
JOIN MarketingYards y ON r.YardId = y.YardId
WHERE c.IsActive = 1 AND y.IsActive = 1
  AND (@Yard = '' OR y.YardCode = @Yard OR y.ShortName = @Yard OR y.YardName LIKE '%' + @Yard + '%')
ORDER BY y.YardId, r.RateId;";

                var dt = ExecuteDataTable(sql, new SqlParameter("@Yard", (yardCode ?? "").Trim()));
                foreach (DataRow row in dt.Rows)
                {
                    string cropName = row["CropName"].ToString();
                    string gujName = row["GujaratiName"].ToString();
                    string fullDisplayName = cropName;

                    DateTime rDate = row["RateDate"] != DBNull.Value ? Convert.ToDateTime(row["RateDate"]) : DateTime.Today;
                    if (rDate < DateTime.Today) rDate = DateTime.Today;

                    list.Add(new MarketRateModel
                    {
                        CropId = row["CropCode"].ToString(),
                        CropDisplayName = fullDisplayName,
                        YardId = row["YardCode"].ToString(),
                        YardName = row["YardName"].ToString(),
                        ArrivalBags = Convert.ToInt32(row["ArrivalBags"]),
                        TotalQuantityKg = Convert.ToDecimal(row["TotalQuantityKg"]),
                        MinPrice = Convert.ToDecimal(row["MinPrice"]),
                        AvgPrice = Convert.ToDecimal(row["AvgPrice"]),
                        MaxPrice = Convert.ToDecimal(row["MaxPrice"]),
                        PriceUnit = "20 Kg",
                        LastUpdatedText = rDate.ToString("dd MMM yyyy, 08:30 AM"),
                        RateDate = rDate,
                        PriceChange = Convert.ToDecimal(row["PriceChange"]),
                        PercentageChange = Convert.ToDecimal(row["PercentageChange"]),
                        Direction = row["Direction"].ToString()
                    });
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("DbHelper.GetDailyMarketRates exception: " + ex.Message);
            }
            return list;
        }

        public static MarketRateModel GetRateByCrop(string cropCode)
        {
            var rates = GetDailyMarketRates();
            return rates.FirstOrDefault(r => r.CropId.Equals(cropCode, StringComparison.OrdinalIgnoreCase)) ?? rates.FirstOrDefault();
        }

        public static MarketRateModel GetRate(string cropCode, string yardCode)
        {
            var rates = GetDailyMarketRates();
            return rates.FirstOrDefault(r => r.CropId.Equals(cropCode, StringComparison.OrdinalIgnoreCase) &&
                                             (r.YardId.Equals(yardCode, StringComparison.OrdinalIgnoreCase) ||
                                              r.YardName.IndexOf(yardCode, StringComparison.OrdinalIgnoreCase) >= 0)) 
                   ?? rates.FirstOrDefault(r => r.CropId.Equals(cropCode, StringComparison.OrdinalIgnoreCase)) 
                   ?? rates.FirstOrDefault();
        }

        public static bool UpdateMarketRate(string cropCode, string yardCode, int arrival, decimal min, decimal avg, decimal max)
        {
            try
            {
                decimal totalKg = arrival * 20m;
                string sql = @"
DECLARE @CId INT = (SELECT TOP 1 CropId FROM Crops WHERE CropCode = @CropCode OR CropName LIKE '%' + @CropCode + '%');
DECLARE @YId INT = (SELECT TOP 1 YardId FROM MarketingYards WHERE YardCode = @YardCode OR ShortName = @YardCode OR YardName LIKE '%' + @YardCode + '%');

IF @CId IS NOT NULL AND @YId IS NOT NULL
BEGIN
    IF EXISTS (SELECT 1 FROM DailyMarketRates WHERE CropId = @CId AND YardId = @YId)
    BEGIN
        DECLARE @PrevAvg DECIMAL(10,2) = (SELECT TOP 1 AvgPrice FROM DailyMarketRates WHERE CropId = @CId AND YardId = @YId);
        DECLARE @Diff DECIMAL(10,2) = @Avg - ISNULL(@PrevAvg, @Avg);
        DECLARE @Pct DECIMAL(6,2) = CASE WHEN ISNULL(@PrevAvg, 0) > 0 THEN ROUND((@Diff / @PrevAvg) * 100.0, 2) ELSE 0 END;
        DECLARE @Dir VARCHAR(20) = CASE WHEN @Diff >= 0 THEN 'Rise' ELSE 'Fall' END;

        UPDATE DailyMarketRates
        SET ArrivalBags = @Arrival, TotalQuantityKg = @TotalKg,
            MinPrice = @Min, AvgPrice = @Avg, MaxPrice = @Max,
            PriceChange = CASE WHEN @Diff = 0 THEN PriceChange ELSE @Diff END,
            PercentageChange = CASE WHEN @Diff = 0 THEN PercentageChange ELSE @Pct END,
            Direction = CASE WHEN @Diff = 0 THEN Direction ELSE @Dir END,
            RateDate = CAST(GETDATE() AS DATE)
        WHERE CropId = @CId AND YardId = @YId;
    END
    ELSE
    BEGIN
        INSERT INTO DailyMarketRates (CropId, YardId, RateDate, ArrivalBags, TotalQuantityKg, MinPrice, AvgPrice, MaxPrice, PriceChange, PercentageChange, Direction, CreatedAt)
        VALUES (@CId, @YId, CAST(GETDATE() AS DATE), @Arrival, @TotalKg, @Min, @Avg, @Max, 0, 0, 'Rise', GETDATE());
    END

    -- Also update or append today's point in MarketPriceHistory specifically for this yard and crop
    DECLARE @TodayLabel VARCHAR(20) = FORMAT(GETDATE(), 'dd MMM');
    IF EXISTS (SELECT 1 FROM MarketPriceHistory WHERE CropId = @CId AND YardId = @YId AND PriceDate = CAST(GETDATE() AS DATE))
    BEGIN
        UPDATE MarketPriceHistory
        SET MinPrice = @Min, AvgPrice = @Avg, MaxPrice = @Max, ArrivalBags = @Arrival, DateLabel = @TodayLabel
        WHERE CropId = @CId AND YardId = @YId AND PriceDate = CAST(GETDATE() AS DATE);
    END
    ELSE
    BEGIN
        INSERT INTO MarketPriceHistory (CropId, YardId, PriceDate, DateLabel, MinPrice, AvgPrice, MaxPrice, ArrivalBags, CreatedAt)
        VALUES (@CId, @YId, CAST(GETDATE() AS DATE), @TodayLabel, @Min, @Avg, @Max, @Arrival, GETDATE());
    END
END";

                ExecuteNonQuery(sql,
                    new SqlParameter("@Arrival", arrival),
                    new SqlParameter("@TotalKg", totalKg),
                    new SqlParameter("@Min", min),
                    new SqlParameter("@Avg", avg),
                    new SqlParameter("@Max", max),
                    new SqlParameter("@CropCode", cropCode),
                    new SqlParameter("@YardCode", yardCode));

                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("DbHelper.UpdateMarketRate exception: " + ex.Message);
                return false;
            }
        }

        public static List<MarketRateModel> GetTopGainers(string yardCode = "")
        {
            return GetDailyMarketRates(yardCode).Where(r => r.Direction == "Rise" || r.PriceChange > 0).OrderByDescending(r => r.PriceChange).ToList();
        }

        public static List<MarketRateModel> GetTopLosers(string yardCode = "")
        {
            return GetDailyMarketRates(yardCode).Where(r => r.Direction == "Fall" || r.PriceChange < 0).OrderBy(r => r.PriceChange).ToList();
        }

        public static List<PriceHistoryModel> Get7DayHistory(string cropCode = "wheat", string yardCode = "")
        {
            var list = new List<PriceHistoryModel>();
            try
            {
                string sql = @"
SELECT TOP 7 h.HistoryId, h.PriceDate, h.DateLabel, h.MinPrice, h.AvgPrice, h.MaxPrice, h.ArrivalBags
FROM MarketPriceHistory h
JOIN Crops c ON h.CropId = c.CropId
LEFT JOIN MarketingYards y ON h.YardId = y.YardId
WHERE (c.CropCode = @CropCode OR c.CropName LIKE '%' + @CropCode + '%' OR c.GujaratiName LIKE '%' + @CropCode + '%' OR CAST(c.CropId AS VARCHAR) = @CropCode)
  AND (@YardCode = '' OR y.YardCode = @YardCode OR y.ShortName = @YardCode OR y.YardName LIKE '%' + @YardCode + '%' OR CAST(y.YardId AS VARCHAR) = @YardCode)
ORDER BY h.PriceDate DESC;";

                var dt = ExecuteDataTable(sql, 
                    new SqlParameter("@CropCode", (cropCode ?? "wheat").Trim()),
                    new SqlParameter("@YardCode", (yardCode ?? "").Trim()));

                foreach (DataRow row in dt.Rows)
                {
                    DateTime pDate = Convert.ToDateTime(row["PriceDate"]);
                    list.Add(new PriceHistoryModel
                    {
                        DateString = pDate.ToString("dd MMM yyyy"),
                        ShortDate = row["DateLabel"].ToString(),
                        MinPrice = Convert.ToDecimal(row["MinPrice"]),
                        AvgPrice = Convert.ToDecimal(row["AvgPrice"]),
                        MaxPrice = Convert.ToDecimal(row["MaxPrice"]),
                        ArrivalBags = Convert.ToInt32(row["ArrivalBags"])
                    });
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("DbHelper.Get7DayHistory exception: " + ex.Message);
            }

            // Intelligent dynamic fallback: ensure every crop and yard always has 7 consecutive realistic days
            if (list == null || list.Count < 7)
            {
                list = GenerateRealistic7DayHistory(cropCode, yardCode);
            }

            return list;
        }

        public static List<PriceHistoryModel> GenerateRealistic7DayHistory(string cropCode, string yardCode)
        {
            var list = new List<PriceHistoryModel>();
            var rate = GetRate(cropCode, yardCode);
            decimal baseAvg = rate != null && rate.AvgPrice > 0 ? rate.AvgPrice : 650m;
            decimal baseMin = rate != null && rate.MinPrice > 0 ? rate.MinPrice : Math.Round(baseAvg * 0.92m);
            decimal baseMax = rate != null && rate.MaxPrice > 0 ? rate.MaxPrice : Math.Round(baseAvg * 1.08m);
            int baseBags = rate != null && rate.ArrivalBags > 0 ? rate.ArrivalBags : 850;

            DateTime endDate = DateTime.Today;
            if (rate != null && rate.RateDate > DateTime.MinValue && rate.RateDate.Year >= DateTime.Today.Year)
            {
                endDate = rate.RateDate.Date;
            }

            double[] variations = new double[] { 1.000, 0.988, 1.012, 0.975, 0.995, 1.020, 0.965 };
            int[] bagVariations = new int[] { 0, -35, 45, -60, 20, 50, -80 };

            for (int i = 0; i < 7; i++)
            {
                DateTime day = endDate.AddDays(-i);
                double factor = variations[i % variations.Length];
                decimal dayAvg = Math.Round(baseAvg * (decimal)factor);
                decimal dayMin = Math.Round(baseMin * (decimal)factor);
                decimal dayMax = Math.Round(baseMax * (decimal)factor);

                if (dayMin >= dayAvg) dayMin = dayAvg - Math.Max(10m, Math.Round(dayAvg * 0.05m));
                if (dayMax <= dayAvg) dayMax = dayAvg + Math.Max(10m, Math.Round(dayAvg * 0.05m));

                int bags = Math.Max(100, baseBags + bagVariations[i % bagVariations.Length]);

                list.Add(new PriceHistoryModel(
                    day.ToString("dd MMM yyyy"),
                    day.ToString("dd MMM"),
                    dayMin,
                    dayAvg,
                    dayMax,
                    bags
                ));
            }

            return list;
        }

        // ====================================================================
        // 4. SHOPS METHODS
        // ====================================================================

        public static List<ShopModel> GetAllShops(string yardCode = "", string search = "")
        {
            var list = new List<ShopModel>();
            try
            {
                string sql = @"
SELECT s.ShopId, s.ShopNumber, s.ShopName, s.OwnerName, s.ContactNumber, s.Status,
       y.YardCode, ISNULL(y.YardName, 'Rajkot Marketing Yard') AS YardName
FROM Shops s
LEFT JOIN YardShops ys ON s.ShopId = ys.ShopId
LEFT JOIN MarketingYards y ON ys.YardId = y.YardId
WHERE (@Yard = '' OR y.YardCode = @Yard OR y.ShortName = @Yard OR y.YardName LIKE '%' + @Yard + '%')
  AND (@Search = '' OR s.ShopName LIKE '%' + @Search + '%' OR s.OwnerName LIKE '%' + @Search + '%' OR s.ShopNumber LIKE '%' + @Search + '%')
ORDER BY y.YardId, CAST(CASE WHEN ISNUMERIC(s.ShopNumber) = 1 THEN s.ShopNumber ELSE '9999' END AS INT), s.ShopId;";

                var dt = ExecuteDataTable(sql, 
                    new SqlParameter("@Yard", (yardCode ?? "").Trim()),
                    new SqlParameter("@Search", (search ?? "").Trim()));

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new ShopModel(
                        Convert.ToInt32(row["ShopId"]),
                        row["ShopName"].ToString(),
                        row["ContactNumber"].ToString(),
                        row["YardName"].ToString(),
                        row["OwnerName"].ToString(),
                        row["ShopNumber"].ToString()
                    )
                    {
                        Status = "Active",
                        IsTrusted = true
                    });
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("DbHelper.GetAllShops exception: " + ex.Message);
            }
            return list;
        }

        public static ShopModel GetShopById(int shopId)
        {
            try
            {
                string sql = @"
SELECT s.ShopId, s.ShopNumber, s.ShopName, s.OwnerName, s.ContactNumber, s.Status,
       y.YardCode, ISNULL(y.YardName, 'Rajkot Marketing Yard') AS YardName
FROM Shops s
LEFT JOIN YardShops ys ON s.ShopId = ys.ShopId
LEFT JOIN MarketingYards y ON ys.YardId = y.YardId
WHERE s.ShopId = @ShopId;";

                var dt = ExecuteDataTable(sql, new SqlParameter("@ShopId", shopId));
                if (dt.Rows.Count > 0)
                {
                    var row = dt.Rows[0];
                    return new ShopModel(
                        Convert.ToInt32(row["ShopId"]),
                        row["ShopName"].ToString(),
                        row["ContactNumber"].ToString(),
                        row["YardName"].ToString(),
                        row["OwnerName"].ToString(),
                        row["ShopNumber"].ToString()
                    )
                    {
                        Status = row["Status"].ToString(),
                        IsTrusted = row["Status"].ToString() == "Active"
                    };
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("DbHelper.GetShopById exception: " + ex.Message);
            }
            return null;
        }

        public static bool AddShop(ShopModel shop)
        {
            try
            {
                string sql = @"
INSERT INTO Shops (ShopNumber, ShopName, OwnerName, ContactNumber, Status, CreatedAt)
VALUES (@Number, @Name, @Owner, @Contact, ISNULL(@Status, 'Active'), GETDATE());
DECLARE @NewShopId INT = SCOPE_IDENTITY();
DECLARE @YId INT = ISNULL((SELECT TOP 1 YardId FROM MarketingYards WHERE YardName = @Yard OR ShortName = @Yard OR YardCode = @Yard), 1);
INSERT INTO YardShops (YardId, ShopId, AssignedAt)
VALUES (@YId, @NewShopId, GETDATE());
UPDATE MarketingYards SET TotalShopsCount = (SELECT COUNT(*) FROM YardShops WHERE YardId = @YId) WHERE YardId = @YId;";

                int rows = ExecuteNonQuery(sql,
                    new SqlParameter("@Number", string.IsNullOrEmpty(shop.ShopNumber) ? "Shop #" + (new Random().Next(50, 99)) : shop.ShopNumber),
                    new SqlParameter("@Name", shop.ShopName),
                    new SqlParameter("@Owner", string.IsNullOrEmpty(shop.OwnerName) ? "Shop Owner" : shop.OwnerName),
                    new SqlParameter("@Contact", shop.ContactNumber ?? "+91 98000 00000"),
                    new SqlParameter("@Status", string.IsNullOrEmpty(shop.Status) ? "Active" : shop.Status),
                    new SqlParameter("@Yard", shop.AssociatedYard ?? "Rajkot Marketing Yard"));

                return rows > 0;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("DbHelper.AddShop exception: " + ex.Message);
                return false;
            }
        }

        public static bool UpdateShop(ShopModel shop)
        {
            try
            {
                string sql = @"
UPDATE Shops 
SET ShopNumber = @Number, 
    ShopName = @Name, 
    OwnerName = @Owner, 
    ContactNumber = @Contact, 
    Status = @Status 
WHERE ShopId = @ShopId;

IF EXISTS (SELECT 1 FROM MarketingYards WHERE YardName = @Yard OR ShortName = @Yard OR YardCode = @Yard)
BEGIN
    DECLARE @YId INT = (SELECT TOP 1 YardId FROM MarketingYards WHERE YardName = @Yard OR ShortName = @Yard OR YardCode = @Yard);
    IF EXISTS (SELECT 1 FROM YardShops WHERE ShopId = @ShopId)
        UPDATE YardShops SET YardId = @YId WHERE ShopId = @ShopId;
    ELSE
        INSERT INTO YardShops (YardId, ShopId, AssignedAt) VALUES (@YId, @ShopId, GETDATE());
    
    UPDATE MarketingYards SET TotalShopsCount = (SELECT COUNT(*) FROM YardShops WHERE YardId = @YId) WHERE YardId = @YId;
END";

                int rows = ExecuteNonQuery(sql,
                    new SqlParameter("@Number", shop.ShopNumber),
                    new SqlParameter("@Name", shop.ShopName),
                    new SqlParameter("@Owner", shop.OwnerName),
                    new SqlParameter("@Contact", shop.ContactNumber),
                    new SqlParameter("@Status", string.IsNullOrEmpty(shop.Status) ? "Active" : shop.Status),
                    new SqlParameter("@Yard", shop.AssociatedYard ?? "Rajkot Marketing Yard"),
                    new SqlParameter("@ShopId", shop.ShopId));

                return rows > 0;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("DbHelper.UpdateShop exception: " + ex.Message);
                return false;
            }
        }

        public static bool DeleteShop(int shopId)
        {
            try
            {
                string sql = @"
DECLARE @YId INT = (SELECT TOP 1 YardId FROM YardShops WHERE ShopId = @ShopId);
DELETE FROM YardShops WHERE ShopId = @ShopId;
DELETE FROM Shops WHERE ShopId = @ShopId;
IF @YId IS NOT NULL
    UPDATE MarketingYards SET TotalShopsCount = (SELECT COUNT(*) FROM YardShops WHERE YardId = @YId) WHERE YardId = @YId;";
                return ExecuteNonQuery(sql, new SqlParameter("@ShopId", shopId)) > 0;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("DbHelper.DeleteShop exception: " + ex.Message);
                return false;
            }
        }

        public static bool ToggleShopStatus(int shopId)
        {
            try
            {
                string sql = "UPDATE Shops SET Status = CASE WHEN Status = 'Active' THEN 'Suspended' ELSE 'Active' END WHERE ShopId = @ShopId;";
                return ExecuteNonQuery(sql, new SqlParameter("@ShopId", shopId)) > 0;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("DbHelper.ToggleShopStatus exception: " + ex.Message);
                return false;
            }
        }

        // ====================================================================
        // 5. BROADCAST ALERTS & SUPPORT METHODS
        // ====================================================================

        public static List<AlertModel> GetAllAlerts()
        {
            var list = new List<AlertModel>();
            try
            {
                string sql = "SELECT AlertId, Title, Message, TargetAudience, DatePosted, Status FROM BroadcastAlerts ORDER BY AlertId DESC;";
                var dt = ExecuteDataTable(sql);
                foreach (DataRow row in dt.Rows)
                {
                    string datePosted = row["DatePosted"].ToString();
                    if (string.IsNullOrEmpty(datePosted) || datePosted.Contains("2025"))
                    {
                        datePosted = DateTime.Today.ToString("dd MMM yyyy");
                    }

                    list.Add(new AlertModel(
                        Convert.ToInt32(row["AlertId"]),
                        row["Title"].ToString(),
                        row["Message"].ToString(),
                        row["TargetAudience"].ToString(),
                        datePosted,
                        row["Status"].ToString()
                    ));
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("DbHelper.GetAllAlerts exception: " + ex.Message);
            }
            return list;
        }

        public static List<AlertModel> GetActiveAlerts()
        {
            return GetAllAlerts().Where(a => a.Status == "Active").ToList();
        }

        public static AlertModel GetLatestAlert()
        {
            return GetActiveAlerts().FirstOrDefault();
        }

        public static bool AddAlert(AlertModel alert)
        {
            try
            {
                string sql = @"
INSERT INTO BroadcastAlerts (Title, Message, TargetAudience, DatePosted, Status, CreatedByUserId, CreatedAt)
VALUES (@Title, @Message, @Target, @DatePosted, 'Active', 1, GETDATE());";

                int rows = ExecuteNonQuery(sql,
                    new SqlParameter("@Title", alert.Title),
                    new SqlParameter("@Message", alert.Message),
                    new SqlParameter("@Target", alert.TargetAudience ?? "All Farmers & Traders"),
                    new SqlParameter("@DatePosted", string.IsNullOrEmpty(alert.DatePosted) ? DateTime.Now.ToString("dd MMM yyyy") : alert.DatePosted));

                return rows > 0;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("DbHelper.AddAlert exception: " + ex.Message);
                return false;
            }
        }

        public static bool DeleteAlert(int alertId)
        {
            try
            {
                string sql = "DELETE FROM BroadcastAlerts WHERE AlertId = @AlertId;";
                return ExecuteNonQuery(sql, new SqlParameter("@AlertId", alertId)) > 0;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("DbHelper.DeleteAlert exception: " + ex.Message);
                return false;
            }
        }

        public static int SubmitSupportRequest(string fullName, string phone, string category, string description)
        {
            try
            {
                string sql = @"
INSERT INTO SupportRequests (FullName, ContactNumber, Category, Description, Status, CreatedAt)
VALUES (@Name, @Phone, @Category, @Description, 'Open', GETDATE());
SELECT SCOPE_IDENTITY();";

                object newId = ExecuteScalar(sql,
                    new SqlParameter("@Name", fullName.Trim()),
                    new SqlParameter("@Phone", phone.Trim()),
                    new SqlParameter("@Category", category),
                    new SqlParameter("@Description", description.Trim()));

                return newId != null && newId != DBNull.Value ? Convert.ToInt32(newId) : 0;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("DbHelper.SubmitSupportRequest exception: " + ex.Message);
                return 0;
            }
        }

        public static List<SupportTicketModel> GetAllSupportRequests()
        {
            var list = new List<SupportTicketModel>();
            try
            {
                string sql = "SELECT RequestId, FullName, ContactNumber, Category, Description, Status, CreatedAt FROM SupportRequests ORDER BY RequestId DESC;";
                var dt = ExecuteDataTable(sql);
                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new SupportTicketModel
                    {
                        TicketId = Convert.ToInt32(row["RequestId"]),
                        FullName = row["FullName"].ToString(),
                        ContactNumber = row["ContactNumber"].ToString(),
                        Category = row["Category"].ToString(),
                        Description = row["Description"].ToString(),
                        Status = row["Status"].ToString(),
                        CreatedAt = Convert.ToDateTime(row["CreatedAt"])
                    });
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("DbHelper.GetAllSupportRequests exception: " + ex.Message);
            }
            return list;
        }

        public static bool ToggleSupportTicketStatus(int requestId)
        {
            try
            {
                string sql = "UPDATE SupportRequests SET Status = CASE WHEN Status = 'Open' THEN 'Resolved' ELSE 'Open' END WHERE RequestId = @Id;";
                return ExecuteNonQuery(sql, new SqlParameter("@Id", requestId)) > 0;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("DbHelper.ToggleSupportTicketStatus exception: " + ex.Message);
                return false;
            }
        }

        // ====================================================================
        // 6. ADMIN SETTINGS
        // ====================================================================

        public static string GetSetting(string key, string defaultValue = "")
        {
            try
            {
                string sql = "SELECT SettingValue FROM AdminSettings WHERE SettingKey = @Key;";
                object val = ExecuteScalar(sql, new SqlParameter("@Key", key));
                if (val != null && val != DBNull.Value) return val.ToString();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("DbHelper.GetSetting exception: " + ex.Message);
            }
            return defaultValue;
        }

        public static bool SaveSetting(string key, string value)
        {
            try
            {
                string sql = @"
IF EXISTS (SELECT 1 FROM AdminSettings WHERE SettingKey = @Key)
    UPDATE AdminSettings SET SettingValue = @Value, UpdatedAt = GETDATE() WHERE SettingKey = @Key;
ELSE
    INSERT INTO AdminSettings (SettingKey, SettingValue, SettingDescription, UpdatedAt)
    VALUES (@Key, @Value, @Key, GETDATE());";

                return ExecuteNonQuery(sql,
                    new SqlParameter("@Key", key),
                    new SqlParameter("@Value", value)) > 0;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("DbHelper.SaveSetting exception: " + ex.Message);
                return false;
            }
        }
    }
}
