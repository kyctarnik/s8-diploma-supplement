using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UchetMC.Web.Data.Entities;

/// <summary>Прикладная роль пользователя системы.</summary>
[Table("Роль")]
public class Role
{
	[Key, Column("ИД_Роли")] public int Id { get; set; }
	[Required, MaxLength(50), Column("Наименование")] public string Name { get; set; } = string.Empty;
	[MaxLength(200), Column("Описание")] public string? Description { get; set; }
}

/// <summary>Учётная запись пользователя приложения.</summary>
[Table("Пользователь")]
public class User
{
	[Key, Column("ИД_Пользователя")] public int Id { get; set; }
	[Required, MaxLength(50), Column("Логин")] public string Login { get; set; } = string.Empty;
	[Column("Хеш_пароля")] public byte[] PasswordHash { get; set; } = Array.Empty<byte>();
	[Column("ИД_Роли")] public int RoleId { get; set; }
	[Column("ИД_Сотрудника")] public int EmployeeId { get; set; }
	[Column("Активен")] public bool IsActive { get; set; } = true;

	public Role? Role { get; set; }
	public Employee? Employee { get; set; }
}
