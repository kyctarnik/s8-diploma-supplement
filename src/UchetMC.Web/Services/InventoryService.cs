using System.Data;
using Dapper;
using Microsoft.EntityFrameworkCore;
using UchetMC.Web.Data;
using UchetMC.Web.Data.Entities;

namespace UchetMC.Web.Services;

/// <summary>
/// Сервис инвентаризации.
/// Заголовок и строки создаются через хранимые процедуры
/// usp_СоздатьИнвентаризацию и usp_ДобавитьСтрокуИнвентаризации (новые объекты
/// БД, добавленные для приложения). Учётное количество строки берётся процедурой
/// из таблицы ОстаткиМЦ, фактическое принимается параметром; расхождение —
/// вычисляемое PERSISTED-поле. Закрытие меняет статус на «завершена».
/// </summary>
public sealed class InventoryService
{
    private readonly IDbConnectionFactory _factory;
    private readonly IDbContextFactory<AppDbContext> _dbFactory;

    public InventoryService(IDbConnectionFactory factory, IDbContextFactory<AppDbContext> dbFactory)
    {
        _factory = factory;
        _dbFactory = dbFactory;
    }

    /// <summary>Создаёт инвентаризацию — usp_СоздатьИнвентаризацию. Возвращает ИД.</summary>
    public async Task<int> CreateAsync(string number, DateTime startDate, int departmentId,
        CancellationToken ct = default)
    {
        var p = new DynamicParameters();
        p.Add("@Номер", number);
        p.Add("@Дата_начала", startDate.Date, DbType.Date);
        p.Add("@ИД_Подразделения", departmentId);
        p.Add("@ИД_Инвентаризации", dbType: DbType.Int32, direction: ParameterDirection.Output);

        using var connection = await _factory.CreateOpenConnectionAsync(ct);
        var command = new CommandDefinition("dbo.usp_СоздатьИнвентаризацию", p,
            commandType: CommandType.StoredProcedure, cancellationToken: ct);
        await connection.ExecuteAsync(command);
        return p.Get<int>("@ИД_Инвентаризации");
    }

    /// <summary>Добавляет строку инвентаризации — usp_ДобавитьСтрокуИнвентаризации.</summary>
    public async Task AddLineAsync(int inventoryId, int assetId, decimal actualQuantity,
        CancellationToken ct = default)
    {
        var p = new DynamicParameters();
        p.Add("@ИД_Инвентаризации", inventoryId);
        p.Add("@ИД_МЦ", assetId);
        p.Add("@Количество_факт", actualQuantity);

        using var connection = await _factory.CreateOpenConnectionAsync(ct);
        var command = new CommandDefinition("dbo.usp_ДобавитьСтрокуИнвентаризации", p,
            commandType: CommandType.StoredProcedure, cancellationToken: ct);
        await connection.ExecuteAsync(command);
    }

    /// <summary>Завершает инвентаризацию: статус «завершена», дата окончания.</summary>
    public async Task CloseAsync(int inventoryId, DateTime endDate, CancellationToken ct = default)
    {
        const string sql = @"
UPDATE dbo.Инвентаризация
   SET Статус = N'завершена', Дата_окончания = @Дата
 WHERE ИД_Инвентаризации = @ИД;";

        using var connection = await _factory.CreateOpenConnectionAsync(ct);
        var command = new CommandDefinition(sql,
            new { ИД = inventoryId, Дата = endDate.Date }, cancellationToken: ct);
        await connection.ExecuteAsync(command);
    }

    /// <summary>Список инвентаризаций (с подразделением).</summary>
    public async Task<List<InventoryDocument>> ListAsync()
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        return await db.Inventories.Include(i => i.Department).AsNoTracking()
            .OrderByDescending(i => i.Id).ToListAsync();
    }

    /// <summary>Строки конкретной инвентаризации (с МЦ).</summary>
    public async Task<List<InventoryLine>> LinesAsync(int inventoryId)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        return await db.InventoryLines.Include(s => s.Asset).AsNoTracking()
            .Where(s => s.InventoryId == inventoryId).ToListAsync();
    }
}
