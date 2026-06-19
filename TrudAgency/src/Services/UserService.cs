using System;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;

namespace TrudAgency.Services
{
    
    public class UserService
    {
        public void EnsureUsersTable()
        {
            using (var conn = DbHelper.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand(@"
IF OBJECT_ID(N'Пользователи', N'U') IS NULL
BEGIN
    CREATE TABLE Пользователи
    (
        ID_Пользователя INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        Логин NVARCHAR(50) NOT NULL UNIQUE,
        Пароль_Хеш NVARCHAR(64) NOT NULL,
        Дата_регистрации DATETIME NOT NULL DEFAULT GETDATE()
    );

    INSERT INTO Пользователи (Логин, Пароль_Хеш)
    VALUES (N'admin', N'240BE518FABD2724DDB6F04EEB1DA5967448D7E831C08C8FA822809F74C720A9');
END", conn);
                cmd.ExecuteNonQuery();
            }
        }

        public bool ValidateUser(string login, string password)
        {
            EnsureUsersTable();

            using (var conn = DbHelper.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand(@"
SELECT COUNT(*)
FROM Пользователи
WHERE Логин = @login AND Пароль_Хеш = @hash", conn);
                cmd.Parameters.AddWithValue("@login", login.Trim());
                cmd.Parameters.AddWithValue("@hash", HashPassword(password));
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        public bool RegisterUser(string login, string password, out string message)
        {
            message = string.Empty;
            EnsureUsersTable();

            if (string.IsNullOrWhiteSpace(login))
            {
                message = "Введите логин.";
                return false;
            }

            if (login.Trim().Length < 3)
            {
                message = "Логин должен содержать не менее 3 символов.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(password) || password.Length < 4)
            {
                message = "Пароль должен содержать не менее 4 символов.";
                return false;
            }

            using (var conn = DbHelper.GetConnection())
            {
                conn.Open();

                var checkCmd = new SqlCommand("SELECT COUNT(*) FROM Пользователи WHERE Логин = @login", conn);
                checkCmd.Parameters.AddWithValue("@login", login.Trim());
                if (Convert.ToInt32(checkCmd.ExecuteScalar()) > 0)
                {
                    message = "Пользователь с таким логином уже существует.";
                    return false;
                }

                var insertCmd = new SqlCommand(@"
INSERT INTO Пользователи (Логин, Пароль_Хеш)
VALUES (@login, @hash)", conn);
                insertCmd.Parameters.AddWithValue("@login", login.Trim());
                insertCmd.Parameters.AddWithValue("@hash", HashPassword(password));
                insertCmd.ExecuteNonQuery();
            }

            message = "Пользователь успешно зарегистрирован.";
            return true;
        }

        public static string HashPassword(string password)
        {
            using (var sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password ?? string.Empty));
                var sb = new StringBuilder();
                foreach (byte b in bytes)
                    sb.Append(b.ToString("X2"));
                return sb.ToString();
            }
        }
    }
}
