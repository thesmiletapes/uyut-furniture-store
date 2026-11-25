using Npgsql;
using UyutFurnitureStore.Bedin.WPF.Data;
using UyutFurnitureStore.Bedin.WPF.Models;

namespace UyutFurnitureStore.Bedin.WPF.Services;

public sealed class AuthService
{
    public User? Authenticate(string login, string password)
    {
        var normalizedLogin = login.Trim();
        if (string.IsNullOrWhiteSpace(normalizedLogin) || string.IsNullOrEmpty(password))
            return null;

        const string sql = """
            SELECT id, login, full_name, phone, role, created_at
            FROM users
            WHERE login = @login AND password_hash = @hash;
            """;

        return Db.QueryFirstOrDefault(
            sql,
            MapUser,
            ("@login", normalizedLogin),
            ("@hash", Db.HashPassword(password)));
    }

    public User Register(string login, string password, string fullName, string phone)
    {
        var cleanLogin = login.Trim();
        var cleanName = fullName.Trim();
        var cleanPhone = phone.Trim();

        if (string.IsNullOrWhiteSpace(cleanLogin) || string.IsNullOrWhiteSpace(cleanName) || string.IsNullOrWhiteSpace(password))
            throw new ArgumentException("Заполните логин, ФИО и пароль.");

        if (cleanLogin.Length < 3)
            throw new ArgumentException("Логин должен содержать минимум 3 символа.");

        if (password.Length < 4)
            throw new ArgumentException("Пароль должен содержать минимум 4 символа.");

        const string existsSql = "SELECT COUNT(*) FROM users WHERE login = @login;";
        if (Db.Scalar<long>(existsSql, ("@login", cleanLogin)) > 0)
            throw new InvalidOperationException("Этот логин уже занят.");

        const string insertSql = """
            INSERT INTO users (login, password_hash, full_name, phone, role)
            VALUES (@login, @hash, @full_name, @phone, 'client')
            RETURNING id, login, full_name, phone, role, created_at;
            """;

        return Db.QueryFirstOrDefault(
                   insertSql,
                   MapUser,
                   ("@login", cleanLogin),
                   ("@hash", Db.HashPassword(password)),
                   ("@full_name", cleanName),
                   ("@phone", cleanPhone))
               ?? throw new InvalidOperationException("Не удалось создать пользователя.");
    }

    public User UpdateProfile(int userId, string fullName, string phone, string? newPassword)
    {
        var cleanName = fullName.Trim();
        if (string.IsNullOrWhiteSpace(cleanName))
            throw new ArgumentException("ФИО не может быть пустым.");

        if (!string.IsNullOrEmpty(newPassword) && newPassword.Length < 4)
            throw new ArgumentException("Новый пароль должен содержать минимум 4 символа.");

        const string sqlNoPass = """
            UPDATE users
            SET full_name = @full_name, phone = @phone
            WHERE id = @id
            RETURNING id, login, full_name, phone, role, created_at;
            """;

        const string sqlWithPass = """
            UPDATE users
            SET full_name = @full_name, phone = @phone, password_hash = @hash
            WHERE id = @id
            RETURNING id, login, full_name, phone, role, created_at;
            """;

        if (string.IsNullOrEmpty(newPassword))
        {
            return Db.QueryFirstOrDefault(
                       sqlNoPass,
                       MapUser,
                       ("@id", userId),
                       ("@full_name", cleanName),
                       ("@phone", phone.Trim()))
                   ?? throw new InvalidOperationException("Пользователь не найден.");
        }

        return Db.QueryFirstOrDefault(
                   sqlWithPass,
                   MapUser,
                   ("@id", userId),
                   ("@full_name", cleanName),
                   ("@phone", phone.Trim()),
                   ("@hash", Db.HashPassword(newPassword)))
               ?? throw new InvalidOperationException("Пользователь не найден.");
    }

    private static User MapUser(NpgsqlDataReader r) => new()
    {
        Id = r.GetInt32(0),
        Login = r.GetString(1),
        FullName = r.GetString(2),
        Phone = r.GetString(3),
        Role = r.GetString(4),
        CreatedAt = r.GetDateTime(5)
    };
}
