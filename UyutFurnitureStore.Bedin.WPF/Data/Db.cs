using System.IO;
using System.Security.Cryptography;
using System.Text;
using Npgsql;

namespace UyutFurnitureStore.Bedin.WPF.Data;

/// <summary>
/// Единая точка подключения к PostgreSQL и выполнения параметризованных запросов.
/// </summary>
public static class Db
{
    private static string? _connectionString;

    public static string ConnectionString => _connectionString ??= BuildConnectionString();

    public static NpgsqlConnection OpenConnection()
    {
        var conn = new NpgsqlConnection(ConnectionString);
        conn.Open();
        return conn;
    }

    public static List<T> Query<T>(
        string sql,
        Func<NpgsqlDataReader, T> map,
        params (string Name, object? Value)[] parameters)
    {
        using var conn = OpenConnection();
        using var cmd = CreateCommand(conn, null, sql, parameters);
        using var reader = cmd.ExecuteReader();
        var list = new List<T>();
        while (reader.Read())
            list.Add(map(reader));
        return list;
    }

    public static T? QueryFirstOrDefault<T>(
        string sql,
        Func<NpgsqlDataReader, T> map,
        params (string Name, object? Value)[] parameters)
    {
        using var conn = OpenConnection();
        using var cmd = CreateCommand(conn, null, sql, parameters);
        using var reader = cmd.ExecuteReader();
        return reader.Read() ? map(reader) : default;
    }

    public static int Execute(string sql, params (string Name, object? Value)[] parameters)
    {
        using var conn = OpenConnection();
        using var cmd = CreateCommand(conn, null, sql, parameters);
        return cmd.ExecuteNonQuery();
    }

    public static T Scalar<T>(string sql, params (string Name, object? Value)[] parameters)
    {
        using var conn = OpenConnection();
        using var cmd = CreateCommand(conn, null, sql, parameters);
        var result = cmd.ExecuteScalar();
        return (T)Convert.ChangeType(result!, typeof(T));
    }

    public static void InTransaction(Action<NpgsqlConnection, NpgsqlTransaction> work)
    {
        using var conn = OpenConnection();
        using var tx = conn.BeginTransaction();
        try
        {
            work(conn, tx);
            tx.Commit();
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }

    public static NpgsqlCommand CreateCommand(
        NpgsqlConnection conn,
        NpgsqlTransaction? tx,
        string sql,
        params (string Name, object? Value)[] parameters)
    {
        var cmd = new NpgsqlCommand(sql, conn, tx);
        foreach (var (name, value) in parameters)
            cmd.Parameters.AddWithValue(name, value ?? DBNull.Value);
        return cmd;
    }

    public static string HashPassword(string password)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }

    private static string BuildConnectionString()
    {
        var explicitConn = Environment.GetEnvironmentVariable("UYUT_DB_CONNECTION");
        if (!string.IsNullOrWhiteSpace(explicitConn))
            return explicitConn;

        var envMap = LoadDotEnv();
        string GetVal(string key, string fallback = "") =>
            Environment.GetEnvironmentVariable(key)
            ?? (envMap.TryGetValue(key, out var val) ? val : fallback);

        var host = GetVal("POSTGRES_HOST", "localhost");
        var port = GetVal("POSTGRES_PORT", "5432");
        var db = GetVal("POSTGRES_DB", "store_bedin");
        var user = GetVal("POSTGRES_USER");
        var pass = GetVal("POSTGRES_PASSWORD");

        if (string.IsNullOrWhiteSpace(user) || string.IsNullOrWhiteSpace(pass))
        {
            throw new InvalidOperationException(
                "Не найдены параметры подключения к PostgreSQL. Создайте файл .env на основе .env.example или задайте UYUT_DB_CONNECTION.");
        }

        return $"Host={host};Port={port};Database={db};Username={user};Password={pass};Timeout=5";
    }

    private static Dictionary<string, string> LoadDotEnv()
    {
        var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var envPath = FindEnvFile(AppContext.BaseDirectory) ?? FindEnvFile(Directory.GetCurrentDirectory());
        if (envPath is null) return map;

        foreach (var rawLine in File.ReadAllLines(envPath))
        {
            var line = rawLine.Trim();
            if (string.IsNullOrEmpty(line) || line.StartsWith('#')) continue;
            var sep = line.IndexOf('=');
            if (sep <= 0) continue;
            var key = line[..sep].Trim();
            var value = line[(sep + 1)..].Trim().Trim('"', '\'');
            map[key] = value;
        }
        return map;
    }

    private static string? FindEnvFile(string startDir)
    {
        var dir = new DirectoryInfo(startDir);
        for (var i = 0; i < 8 && dir is not null; i++, dir = dir.Parent)
        {
            var candidate = Path.Combine(dir.FullName, ".env");
            if (File.Exists(candidate))
                return candidate;
        }
        return null;
    }
}
