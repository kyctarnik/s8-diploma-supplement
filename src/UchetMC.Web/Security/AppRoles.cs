namespace UchetMC.Web.Security;

/// <summary>
/// Имена прикладных ролей. Значения совпадают со столбцом «Наименование»
/// таблицы dbo.Роль и с ролями базы данных из части 4 курсовой работы,
/// поэтому остаются на русском языке (изменяются только имена констант).
/// </summary>
public static class AppRoles
{
	public const string Administrator = "Администратор";
	public const string Accountant = "Бухгалтер-оператор";
	public const string ResponsiblePerson = "Материально ответственное лицо";
	public const string Auditor = "Аудитор";

	/// <summary>Роли, которым разрешены операции движения и ведение документов.</summary>
	public const string Operators = Administrator + "," + Accountant;

	/// <summary>Роли, которым доступны справочники на изменение.</summary>
	public const string ReferenceEditors = Administrator + "," + Accountant;
}
