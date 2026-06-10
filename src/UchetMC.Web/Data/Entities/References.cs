using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UchetMC.Web.Data.Entities;

// Справочные сущности системы учёта материальных ценностей.
// Имена классов и свойств — на английском, сопоставление с таблицами и столбцами
// БД «УчётМЦ» задаётся явно атрибутами [Table] и [Column].

/// <summary>Организационное подразделение университета (иерархия).</summary>
[Table("Подразделение")]
public class Department
{
	[Key, Column("ИД_Подразделения")] public int Id { get; set; }
	[Required, MaxLength(150), Column("Наименование")] public string Name { get; set; } = string.Empty;
	[Required, MaxLength(20), Column("Код")] public string Code { get; set; } = string.Empty;
	[Column("ИД_Родителя")] public int? ParentId { get; set; }
	[Required, MaxLength(50), Column("Тип")] public string Type { get; set; } = string.Empty;
}

/// <summary>Сотрудник подразделения.</summary>
[Table("Сотрудник")]
public class Employee
{
	[Key, Column("ИД_Сотрудника")] public int Id { get; set; }
	[Required, MaxLength(50), Column("Фамилия")] public string LastName { get; set; } = string.Empty;
	[Required, MaxLength(50), Column("Имя")] public string FirstName { get; set; } = string.Empty;
	[MaxLength(50), Column("Отчество")] public string? MiddleName { get; set; }
	[Required, MaxLength(100), Column("Должность")] public string Position { get; set; } = string.Empty;
	[Column("ИД_Подразделения")] public int DepartmentId { get; set; }
	[Required, MaxLength(20), Column("Табельный_номер")] public string PersonnelNumber { get; set; } = string.Empty;

	public Department? Department { get; set; }

	[NotMapped] public string FullName => $"{LastName} {FirstName} {MiddleName}".Trim();
}

/// <summary>Материально ответственное лицо (назначение сотрудника МОЛ).</summary>
[Table("МОЛ")]
public class ResponsiblePerson
{
	[Key, Column("ИД_МОЛ")] public int Id { get; set; }
	[Column("ИД_Сотрудника")] public int EmployeeId { get; set; }
	[Column("Дата_назначения")] public DateTime AssignedFrom { get; set; }
	[Column("Дата_окончания")] public DateTime? AssignedTo { get; set; }
	[Required, MaxLength(100), Column("Реквизиты_приказа")] public string OrderReference { get; set; } = string.Empty;
	[Column("Действующий")] public bool IsActive { get; set; } = true;

	public Employee? Employee { get; set; }
}

/// <summary>Категория (вид) материальных ценностей.</summary>
[Table("КатегорияМЦ")]
public class AssetCategory
{
	[Key, Column("ИД_Категории")] public int Id { get; set; }
	[Required, MaxLength(100), Column("Наименование")] public string Name { get; set; } = string.Empty;
	[MaxLength(20), Column("Код_ОКОФ")] public string? OkofCode { get; set; }
	[Column("Срок_службы_мес")] public int ServiceLifeMonths { get; set; }
}

/// <summary>Единица измерения.</summary>
[Table("ЕдиницаИзмерения")]
public class UnitOfMeasure
{
	[Key, Column("ИД_Единицы")] public int Id { get; set; }
	[Required, MaxLength(50), Column("Наименование")] public string Name { get; set; } = string.Empty;
	[MaxLength(10), Column("Код_ОКЕИ")] public string? OkeiCode { get; set; }
}

/// <summary>Поставщик материальных ценностей.</summary>
[Table("Поставщик")]
public class Supplier
{
	[Key, Column("ИД_Поставщика")] public int Id { get; set; }
	[Required, MaxLength(200), Column("Наименование")] public string Name { get; set; } = string.Empty;
	[Required, MaxLength(12), Column("ИНН")] public string Inn { get; set; } = string.Empty;
	[MaxLength(9), Column("КПП")] public string? Kpp { get; set; }
	[MaxLength(200), Column("Контакты")] public string? Contacts { get; set; }
}

/// <summary>Место хранения материальных ценностей.</summary>
[Table("МестоХранения")]
public class StorageLocation
{
	[Key, Column("ИД_Места")] public int Id { get; set; }
	[Required, MaxLength(150), Column("Наименование")] public string Name { get; set; } = string.Empty;
	[Column("ИД_Подразделения")] public int DepartmentId { get; set; }
	[MaxLength(100), Column("Корпус_кабинет")] public string? Room { get; set; }

	public Department? Department { get; set; }
}
