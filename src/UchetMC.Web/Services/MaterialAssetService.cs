using System.Data;
using Dapper;
using UchetMC.Web.Data;

namespace UchetMC.Web.Services;

/// <summary>
/// Сервис добавления материальных ценностей.
/// Создание МЦ выполняется через хранимую процедуру usp_ДобавитьМЦ,
/// которая контролирует уникальность инвентарного номера на стороне СУБД
/// (THROW 50003 при дубле). Возвращает идентификатор созданной записи (OUTPUT).
/// </summary>
public sealed class MaterialAssetService
{
    private readonly IDbConnectionFactory _factory;

    public MaterialAssetService(IDbConnectionFactory factory) => _factory = factory;

    /// <summary>Добавляет новую МЦ. Возвращает ИД созданной записи.</summary>
    public async Task<int> AddAsync(
        string inventoryNumber,
        string name,
        int categoryId,
        int unitId,
        decimal bookValue,
        int serviceLifeMonths,
        CancellationToken ct = default)
    {
        var p = new DynamicParameters();
        p.Add("@Инвентарный_номер", inventoryNumber);
        p.Add("@Наименование", name);
        p.Add("@ИД_Категории", categoryId);
        p.Add("@ИД_Единицы", unitId);
        p.Add("@Балансовая_стоимость", bookValue);
        p.Add("@Срок_службы_мес", serviceLifeMonths);
        p.Add("@ИД_МЦ", dbType: DbType.Int32, direction: ParameterDirection.Output);

        using var connection = await _factory.CreateOpenConnectionAsync(ct);
        var command = new CommandDefinition(
            "dbo.usp_ДобавитьМЦ", p, commandType: CommandType.StoredProcedure, cancellationToken: ct);
        await connection.ExecuteAsync(command);

        return p.Get<int>("@ИД_МЦ");
    }
}
