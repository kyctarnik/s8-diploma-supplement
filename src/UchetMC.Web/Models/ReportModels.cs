using System.ComponentModel.DataAnnotations.Schema;

namespace UchetMC.Web.Models;

// DTO-модели для отчётов. Заполняются Dapper-выборками из готовых
// процедур, функций и запросов части 3 курсовой работы. Имена свойств —
// английские; атрибут [Column] задаёт исходное имя столбца результата
// (русское имя из БД), которое сопоставляется через ColumnAttributeTypeMapper.

/// <summary>Строка отчёта остатков по подразделению (usp_ОтчётОстаткиПоПодразделению).</summary>
public sealed class BalanceReportRow
{
	[Column("Инвентарный_номер")] public string InventoryNumber { get; set; } = string.Empty;
	[Column("Наименование")] public string Name { get; set; } = string.Empty;
	[Column("Категория")] public string Category { get; set; } = string.Empty;
	[Column("Количество")] public decimal Quantity { get; set; }
	[Column("Балансовая_стоимость")] public decimal BookValue { get; set; }
	[Column("Стоимость_остатка")] public decimal BalanceValue { get; set; }
}

/// <summary>Строка ведомости движения (запрос 11: откуда/куда, МОЛ).</summary>
public sealed class MovementReportRow
{
	[Column("Дата_операции")] public DateTime OperationDate { get; set; }
	[Column("Тип_операции")] public string OperationType { get; set; } = string.Empty;
	[Column("Инвентарный_номер")] public string InventoryNumber { get; set; } = string.Empty;
	[Column("Наименование")] public string Name { get; set; } = string.Empty;
	[Column("Откуда")] public string? From { get; set; }
	[Column("Куда")] public string? To { get; set; }
	[Column("МОЛ")] public string ResponsiblePerson { get; set; } = string.Empty;
}

/// <summary>Строка ведомости расхождений инвентаризации (запрос 12).</summary>
public sealed class VarianceReportRow
{
	[Column("Инвентаризация")] public string Inventory { get; set; } = string.Empty;
	[Column("Подразделение")] public string Department { get; set; } = string.Empty;
	[Column("Инвентарный_номер")] public string InventoryNumber { get; set; } = string.Empty;
	[Column("Наименование")] public string Name { get; set; } = string.Empty;
	[Column("Количество_учёт")] public decimal AccountedQuantity { get; set; }
	[Column("Количество_факт")] public decimal ActualQuantity { get; set; }
	[Column("Расхождение")] public decimal Variance { get; set; }
}

/// <summary>Строка отчёта износа и остаточной стоимости (запрос 8).</summary>
public sealed class DepreciationReportRow
{
	[Column("Инвентарный_номер")] public string InventoryNumber { get; set; } = string.Empty;
	[Column("Наименование")] public string Name { get; set; } = string.Empty;
	[Column("Балансовая_стоимость")] public decimal BookValue { get; set; }
	[Column("Месяцев_в_эксплуатации")] public int MonthsInService { get; set; }
	[Column("Срок_службы_мес")] public int ServiceLifeMonths { get; set; }
	[Column("Процент_износа")] public decimal DepreciationPercent { get; set; }
	[Column("Остаточная_стоимость")] public decimal ResidualValue { get; set; }
}

/// <summary>Строка карточки МЦ (запрос 10).</summary>
public sealed class AssetCardRow
{
	[Column("Инвентарный_номер")] public string InventoryNumber { get; set; } = string.Empty;
	[Column("Наименование")] public string Name { get; set; } = string.Empty;
	[Column("Категория")] public string Category { get; set; } = string.Empty;
	[Column("Единица")] public string Unit { get; set; } = string.Empty;
	[Column("Подразделение")] public string? Department { get; set; }
	[Column("Количество")] public decimal? Quantity { get; set; }
}

/// <summary>Запись журнала аудита (таблица ЖурналАудита).</summary>
public sealed class AuditEntry
{
	[Column("ИД_Записи")] public long EntryId { get; set; }
	[Column("Дата_время")] public DateTime Timestamp { get; set; }
	[Column("Таблица")] public string TableName { get; set; } = string.Empty;
	[Column("Операция")] public string Operation { get; set; } = string.Empty;
	[Column("Новое_значение")] public string? NewValue { get; set; }
}
