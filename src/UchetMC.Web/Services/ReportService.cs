using System.Data;
using Dapper;
using UchetMC.Web.Data;
using UchetMC.Web.Models;

namespace UchetMC.Web.Services;

/// <summary>
/// Сервис отчётности. Вызывает готовые объекты БД из курсовой работы:
/// хранимую процедуру usp_ОтчётОстаткиПоПодразделению, скалярную функцию
/// ufn_СтоимостьПодразделения, а также параметризованные запросы 8, 10, 11, 12
/// и таблицу журнала аудита. Только чтение.
/// </summary>
public sealed class ReportService
{
    private readonly IDbConnectionFactory _factory;

    public ReportService(IDbConnectionFactory factory) => _factory = factory;

    /// <summary>Остатки по подразделению — usp_ОтчётОстаткиПоПодразделению.</summary>
    public async Task<List<BalanceReportRow>> BalancesAsync(int departmentId, CancellationToken ct = default)
    {
        using var connection = await _factory.CreateOpenConnectionAsync(ct);
        var command = new CommandDefinition("dbo.usp_ОтчётОстаткиПоПодразделению",
            new { ИД_Подразделения = departmentId },
            commandType: CommandType.StoredProcedure, cancellationToken: ct);
        return (await connection.QueryAsync<BalanceReportRow>(command)).AsList();
    }

    /// <summary>Суммарная стоимость остатков подразделения — ufn_СтоимостьПодразделения.</summary>
    public async Task<decimal> DepartmentValueAsync(int departmentId, CancellationToken ct = default)
    {
        const string sql = "SELECT dbo.ufn_СтоимостьПодразделения(@Id);";
        using var connection = await _factory.CreateOpenConnectionAsync(ct);
        var command = new CommandDefinition(sql, new { Id = departmentId }, cancellationToken: ct);
        return await connection.ExecuteScalarAsync<decimal>(command);
    }

    /// <summary>Ведомость движения (запрос 11: двойное самосоединение, МОЛ).</summary>
    public async Task<List<MovementReportRow>> MovementSheetAsync(CancellationToken ct = default)
    {
        const string sql = @"
SELECT дв.Дата_операции, дв.Тип_операции,
       м.Инвентарный_номер, м.Наименование,
       отк.Наименование  AS Откуда,
       куда.Наименование AS Куда,
       (с.Фамилия + N' ' + LEFT(с.Имя,1) + N'.') AS МОЛ
FROM dbo.ДвижениеМЦ дв
JOIN dbo.МатериальнаяЦенность м ON м.ИД_МЦ = дв.ИД_МЦ
LEFT JOIN dbo.Подразделение отк  ON отк.ИД_Подразделения  = дв.ИД_Подразделения_Откуда
LEFT JOIN dbo.Подразделение куда ON куда.ИД_Подразделения = дв.ИД_Подразделения_Куда
JOIN dbo.МОЛ мол     ON мол.ИД_МОЛ       = дв.ИД_МОЛ
JOIN dbo.Сотрудник с ON с.ИД_Сотрудника  = мол.ИД_Сотрудника
ORDER BY дв.Дата_операции DESC;";
        using var connection = await _factory.CreateOpenConnectionAsync(ct);
        var command = new CommandDefinition(sql, cancellationToken: ct);
        return (await connection.QueryAsync<MovementReportRow>(command)).AsList();
    }

    /// <summary>Ведомость расхождений по инвентаризации (запрос 12).</summary>
    public async Task<List<VarianceReportRow>> VariancesAsync(CancellationToken ct = default)
    {
        const string sql = @"
SELECT и.Номер AS Инвентаризация, п.Наименование AS Подразделение,
       м.Инвентарный_номер, м.Наименование,
       си.Количество_учёт, си.Количество_факт, си.Расхождение
FROM dbo.СтрокаИнвентаризации си
JOIN dbo.Инвентаризация и       ON и.ИД_Инвентаризации = си.ИД_Инвентаризации
JOIN dbo.Подразделение п        ON п.ИД_Подразделения  = и.ИД_Подразделения
JOIN dbo.МатериальнаяЦенность м ON м.ИД_МЦ             = си.ИД_МЦ
WHERE си.Расхождение <> 0
ORDER BY и.Номер;";
        using var connection = await _factory.CreateOpenConnectionAsync(ct);
        var command = new CommandDefinition(sql, cancellationToken: ct);
        return (await connection.QueryAsync<VarianceReportRow>(command)).AsList();
    }

    /// <summary>Износ и остаточная стоимость (запрос 8: линейная амортизация).</summary>
    public async Task<List<DepreciationReportRow>> DepreciationAsync(CancellationToken ct = default)
    {
        const string sql = @"
SELECT м.Инвентарный_номер,
       м.Наименование,
       м.Балансовая_стоимость,
       DATEDIFF(MONTH, м.Дата_ввода_в_эксплуатацию, GETDATE()) AS Месяцев_в_эксплуатации,
       м.Срок_службы_мес,
       CAST(100.0 * DATEDIFF(MONTH, м.Дата_ввода_в_эксплуатацию, GETDATE())
            / м.Срок_службы_мес AS DECIMAL(5,1)) AS Процент_износа,
       CAST(м.Балансовая_стоимость *
            (1 - 1.0 * DATEDIFF(MONTH, м.Дата_ввода_в_эксплуатацию, GETDATE())
                 / м.Срок_службы_мес) AS DECIMAL(12,2)) AS Остаточная_стоимость
FROM dbo.МатериальнаяЦенность м
WHERE м.Дата_ввода_в_эксплуатацию IS NOT NULL
  AND м.Статус <> N'списано'
ORDER BY м.Наименование;";
        using var connection = await _factory.CreateOpenConnectionAsync(ct);
        var command = new CommandDefinition(sql, cancellationToken: ct);
        return (await connection.QueryAsync<DepreciationReportRow>(command)).AsList();
    }

    /// <summary>Карточка МЦ: объект, категория, единица, подразделение (запрос 10).</summary>
    public async Task<List<AssetCardRow>> AssetCardsAsync(CancellationToken ct = default)
    {
        const string sql = @"
SELECT м.Инвентарный_номер, м.Наименование,
       к.Наименование AS Категория,
       е.Наименование AS Единица,
       п.Наименование AS Подразделение,
       о.Количество
FROM dbo.МатериальнаяЦенность м
JOIN dbo.КатегорияМЦ к        ON к.ИД_Категории    = м.ИД_Категории
JOIN dbo.ЕдиницаИзмерения е   ON е.ИД_Единицы      = м.ИД_Единицы
LEFT JOIN dbo.ОстаткиМЦ о     ON о.ИД_МЦ           = м.ИД_МЦ
LEFT JOIN dbo.Подразделение п ON п.ИД_Подразделения = о.ИД_Подразделения
ORDER BY м.Наименование;";
        using var connection = await _factory.CreateOpenConnectionAsync(ct);
        var command = new CommandDefinition(sql, cancellationToken: ct);
        return (await connection.QueryAsync<AssetCardRow>(command)).AsList();
    }

    /// <summary>Журнал аудита: записи с фильтром по дате и таблице (только чтение).</summary>
    public async Task<List<AuditEntry>> GetAuditAsync(
        DateTime? from = null, DateTime? to = null, string? tableName = null, CancellationToken ct = default)
    {
        const string sql = @"
SELECT TOP 200 ИД_Записи, Дата_время, Таблица, Операция, Новое_значение
FROM dbo.ЖурналАудита
WHERE (@From IS NULL OR Дата_время >= @From)
  AND (@To IS NULL OR Дата_время < DATEADD(DAY, 1, @To))
  AND (@TableName IS NULL OR Таблица = @TableName)
ORDER BY ИД_Записи DESC;";
        using var connection = await _factory.CreateOpenConnectionAsync(ct);
        var command = new CommandDefinition(sql,
            new { From = from, To = to, TableName = tableName }, cancellationToken: ct);
        return (await connection.QueryAsync<AuditEntry>(command)).AsList();
    }
}
