using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UchetMC.Web.Data.Entities;

/// <summary>Материальная ценность (учётная единица).</summary>
[Table("МатериальнаяЦенность")]
public class MaterialAsset
{
	[Key, Column("ИД_МЦ")] public int Id { get; set; }
	[Required, MaxLength(30), Column("Инвентарный_номер")] public string InventoryNumber { get; set; } = string.Empty;
	[Required, MaxLength(200), Column("Наименование")] public string Name { get; set; } = string.Empty;
	[Column("ИД_Категории")] public int CategoryId { get; set; }
	[Column("ИД_Единицы")] public int UnitId { get; set; }
	[Column("Балансовая_стоимость")] public decimal BookValue { get; set; }
	[Column("Дата_ввода_в_эксплуатацию")] public DateTime? CommissioningDate { get; set; }
	[Column("Срок_службы_мес")] public int ServiceLifeMonths { get; set; }
	[Required, MaxLength(20), Column("Статус")] public string Status { get; set; } = "на складе";

	public AssetCategory? Category { get; set; }
	public UnitOfMeasure? Unit { get; set; }
}

/// <summary>Текущий остаток материальной ценности по подразделению (ведётся триггером).</summary>
[Table("ОстаткиМЦ")]
public class AssetBalance
{
	[Key, Column("ИД_Остатка")] public int Id { get; set; }
	[Column("ИД_МЦ")] public int AssetId { get; set; }
	[Column("ИД_Подразделения")] public int DepartmentId { get; set; }
	[Column("Количество")] public decimal Quantity { get; set; }
	[Column("Дата_обновления")] public DateTime UpdatedAt { get; set; }

	public MaterialAsset? Asset { get; set; }
	public Department? Department { get; set; }
}

/// <summary>Документ поступления (накладная).</summary>
[Table("ДокументПоступления")]
public class ReceiptDocument
{
	[Key, Column("ИД_Документа")] public int Id { get; set; }
	[Required, MaxLength(30), Column("Номер")] public string Number { get; set; } = string.Empty;
	[Column("Дата")] public DateTime Date { get; set; }
	[Column("ИД_Поставщика")] public int SupplierId { get; set; }
	[MaxLength(200), Column("Основание")] public string? Basis { get; set; }

	public Supplier? Supplier { get; set; }
}

/// <summary>Строка документа поступления.</summary>
[Table("СтрокаПоступления")]
public class ReceiptLine
{
	[Key, Column("ИД_Строки")] public int Id { get; set; }
	[Column("ИД_Документа")] public int DocumentId { get; set; }
	[Column("ИД_МЦ")] public int AssetId { get; set; }
	[Column("Количество")] public decimal Quantity { get; set; }
	[Column("Цена")] public decimal Price { get; set; }

	// Вычисляемое поле (PERSISTED на стороне СУБД) — только для чтения.
	[DatabaseGenerated(DatabaseGeneratedOption.Computed), Column("Сумма")]
	public decimal Amount { get; private set; }
}

/// <summary>Заголовок инвентаризации.</summary>
[Table("Инвентаризация")]
public class InventoryDocument
{
	[Key, Column("ИД_Инвентаризации")] public int Id { get; set; }
	[Required, MaxLength(30), Column("Номер")] public string Number { get; set; } = string.Empty;
	[Column("Дата_начала")] public DateTime StartDate { get; set; }
	[Column("Дата_окончания")] public DateTime? EndDate { get; set; }
	[Column("ИД_Подразделения")] public int DepartmentId { get; set; }
	[Required, MaxLength(20), Column("Статус")] public string Status { get; set; } = "запланирована";

	public Department? Department { get; set; }
}

/// <summary>Строка инвентаризационной ведомости.</summary>
[Table("СтрокаИнвентаризации")]
public class InventoryLine
{
	[Key, Column("ИД_Строки")] public int Id { get; set; }
	[Column("ИД_Инвентаризации")] public int InventoryId { get; set; }
	[Column("ИД_МЦ")] public int AssetId { get; set; }
	[Column("Количество_учёт")] public decimal AccountedQuantity { get; set; }
	[Column("Количество_факт")] public decimal ActualQuantity { get; set; }

	// Вычисляемое поле (PERSISTED на стороне СУБД) — только для чтения.
	[DatabaseGenerated(DatabaseGeneratedOption.Computed), Column("Расхождение")]
	public decimal Variance { get; private set; }

	public MaterialAsset? Asset { get; set; }
}
