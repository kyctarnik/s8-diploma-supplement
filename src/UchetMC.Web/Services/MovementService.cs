using System.Data;
using Dapper;
using UchetMC.Web.Data;

namespace UchetMC.Web.Services;

/// <summary>
/// Сервис операций движения материальных ценностей.
/// Все операции выполняются исключительно через хранимые процедуры курсовой
/// работы (usp_ОприходоватьМЦ, usp_ПереместитьМЦ, usp_СписатьМЦ). Прямая запись
/// в таблицу ДвижениеМЦ из приложения не выполняется: контроль остатка, ведение
/// остатков и аудит обеспечиваются триггерами СУБД (цепочка владения процедур).
/// </summary>
public sealed class MovementService
{
    private readonly IDbConnectionFactory _factory;

    public MovementService(IDbConnectionFactory factory) => _factory = factory;

    /// <summary>Оприходование (поступление) МЦ — usp_ОприходоватьМЦ.</summary>
    public async Task ReceiveAsync(
        int assetId, decimal quantity, int toDepartmentId, int responsiblePersonId,
        int? documentId = null, int? locationId = null, CancellationToken ct = default)
    {
        var p = new DynamicParameters();
        p.Add("@ИД_МЦ", assetId);
        p.Add("@Количество", quantity);
        p.Add("@ИД_Подразделения_Куда", toDepartmentId);
        p.Add("@ИД_МОЛ", responsiblePersonId);
        p.Add("@ИД_Документа", documentId);
        p.Add("@ИД_Места", locationId);

        await ExecuteProcedureAsync("dbo.usp_ОприходоватьМЦ", p, ct);
    }

    /// <summary>Перемещение МЦ между подразделениями — usp_ПереместитьМЦ.</summary>
    public async Task MoveAsync(
        int assetId, decimal quantity, int fromDepartmentId, int toDepartmentId, int responsiblePersonId,
        int? locationId = null, CancellationToken ct = default)
    {
        var p = new DynamicParameters();
        p.Add("@ИД_МЦ", assetId);
        p.Add("@Количество", quantity);
        p.Add("@ИД_Откуда", fromDepartmentId);
        p.Add("@ИД_Куда", toDepartmentId);
        p.Add("@ИД_МОЛ", responsiblePersonId);
        p.Add("@ИД_Места", locationId);

        await ExecuteProcedureAsync("dbo.usp_ПереместитьМЦ", p, ct);
    }

    /// <summary>Списание МЦ по акту — usp_СписатьМЦ.</summary>
    public async Task WriteOffAsync(
        int assetId, decimal quantity, int fromDepartmentId, int responsiblePersonId,
        string actNumber, DateTime date, string reason, CancellationToken ct = default)
    {
        var p = new DynamicParameters();
        p.Add("@ИД_МЦ", assetId);
        p.Add("@Количество", quantity);
        p.Add("@ИД_Откуда", fromDepartmentId);
        p.Add("@ИД_МОЛ", responsiblePersonId);
        p.Add("@Номер_акта", actNumber);
        p.Add("@Дата", date.Date, DbType.Date);
        p.Add("@Причина", reason);

        await ExecuteProcedureAsync("dbo.usp_СписатьМЦ", p, ct);
    }

    private async Task ExecuteProcedureAsync(string procedure, DynamicParameters p, CancellationToken ct)
    {
        using var connection = await _factory.CreateOpenConnectionAsync(ct);
        var command = new CommandDefinition(
            procedure, p, commandType: CommandType.StoredProcedure, cancellationToken: ct);
        await connection.ExecuteAsync(command);
    }
}
