using Dapper;
using UchetMC.Web.Data;
using UchetMC.Web.Security;

namespace UchetMC.Web.Services;

/// <summary>
/// Сервис аутентификации. Сверяет логин и пароль с таблицей dbo.Пользователь:
/// хеш пароля вычисляется средствами СУБД (HASHBYTES SHA2_256) и сравнивается
/// параметрически — без конкатенации SQL. Роль берётся из таблицы dbo.Роль.
/// Примечание: хеш без соли сохранён ради единообразия с курсовой работой;
/// направление усиления ИБ — переход на соль/PBKDF2.
/// </summary>
public sealed class AuthService
{
    private readonly IDbConnectionFactory _factory;

    public AuthService(IDbConnectionFactory factory) => _factory = factory;

    /// <summary>
    /// Проверяет учётные данные. Возвращает сведения о пользователе при успехе,
    /// иначе null (без раскрытия причины отказа).
    /// </summary>
    public async Task<UserSession?> ValidateAsync(string login, string password, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(login) || string.IsNullOrEmpty(password))
            return null;

        const string sql = @"
SELECT  п.ИД_Пользователя AS UserId,
        п.Логин           AS Login,
        п.ИД_Сотрудника    AS EmployeeId,
        р.Наименование     AS Role,
        LTRIM(RTRIM(с.Фамилия + N' ' + с.Имя + N' ' + ISNULL(с.Отчество, N''))) AS FullName
FROM    dbo.Пользователь п
JOIN    dbo.Роль р       ON р.ИД_Роли      = п.ИД_Роли
JOIN    dbo.Сотрудник с  ON с.ИД_Сотрудника = п.ИД_Сотрудника
WHERE   п.Логин = @login
  AND   п.Активен = 1
  AND   п.Хеш_пароля = HASHBYTES('SHA2_256', @password);";

        using var connection = await _factory.CreateOpenConnectionAsync(ct);
        var command = new CommandDefinition(sql, new { login, password }, cancellationToken: ct);
        return await connection.QuerySingleOrDefaultAsync<UserSession>(command);
    }
}
