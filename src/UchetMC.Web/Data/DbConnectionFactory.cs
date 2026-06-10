using System.Data;
using Microsoft.Data.SqlClient;

namespace UchetMC.Web.Data;

/// <summary>
/// Фабрика подключений к БД «УчётМЦ» для слоя Dapper/ADO.NET.
/// Используется при вызове хранимых процедур, функций и параметризованных
/// запросов части 3 курсовой работы. Строка подключения берётся из конфигурации.
/// </summary>
public interface IDbConnectionFactory
{
    /// <summary>Создаёт новое открытое подключение к БД.</summary>
    Task<IDbConnection> CreateOpenConnectionAsync(CancellationToken ct = default);

    /// <summary>Создаёт новое (неоткрытое) подключение к БД.</summary>
    IDbConnection CreateConnection();
}

/// <inheritdoc />
public sealed class DbConnectionFactory : IDbConnectionFactory
{
    private readonly string _connectionString;

    public DbConnectionFactory(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("УчётМЦ")
            ?? throw new InvalidOperationException(
                "Строка подключения 'УчётМЦ' не задана в конфигурации.");
    }

    public IDbConnection CreateConnection() => new SqlConnection(_connectionString);

    public async Task<IDbConnection> CreateOpenConnectionAsync(CancellationToken ct = default)
    {
        var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync(ct);
        return connection;
    }
}
