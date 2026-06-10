using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection;
using Dapper;

namespace UchetMC.Web.Data;

/// <summary>
/// Сопоставление столбцов результата Dapper со свойствами DTO по атрибуту [Column].
/// Нужно потому, что хранимые процедуры и запросы возвращают столбцы с русскими
/// именами (имена в БД), а свойства DTO названы по-английски. При отсутствии
/// атрибута используется стандартное сопоставление по имени свойства.
/// </summary>
public sealed class ColumnAttributeTypeMapper<T> : FallbackTypeMapper
{
	public ColumnAttributeTypeMapper() : base(new SqlMapper.ITypeMap[]
	{
		new CustomPropertyTypeMap(typeof(T), (type, columnName) =>
			type.GetProperties().FirstOrDefault(prop =>
				prop.GetCustomAttributes(false)
					.OfType<ColumnAttribute>()
					.Any(attr => string.Equals(attr.Name, columnName, StringComparison.OrdinalIgnoreCase)))!),
		new DefaultTypeMap(typeof(T))
	})
	{ }
}

/// <summary>
/// Базовый «составной» сопоставитель: перебирает вложенные ITypeMap и возвращает
/// первый успешный результат (приоритет — у атрибута [Column], затем имя свойства).
/// </summary>
public class FallbackTypeMapper : SqlMapper.ITypeMap
{
	private readonly IReadOnlyList<SqlMapper.ITypeMap> _mappers;

	public FallbackTypeMapper(IEnumerable<SqlMapper.ITypeMap> mappers) => _mappers = mappers.ToList();

	public ConstructorInfo? FindConstructor(string[] names, Type[] types)
	{
		foreach (var m in _mappers)
		{
			try
			{
				var result = m.FindConstructor(names, types);
				if (result is not null) return result;
			}
			catch (NotImplementedException) { }
		}
		return null;
	}

	public ConstructorInfo? FindExplicitConstructor()
	{
		foreach (var m in _mappers)
		{
			var result = m.FindExplicitConstructor();
			if (result is not null) return result;
		}
		return null;
	}

	public SqlMapper.IMemberMap? GetConstructorParameter(ConstructorInfo constructor, string columnName)
	{
		foreach (var m in _mappers)
		{
			try
			{
				var result = m.GetConstructorParameter(constructor, columnName);
				if (result is not null) return result;
			}
			catch (NotImplementedException) { }
		}
		return null;
	}

	public SqlMapper.IMemberMap? GetMember(string columnName)
	{
		foreach (var m in _mappers)
		{
			try
			{
				var result = m.GetMember(columnName);
				if (result is not null) return result;
			}
			catch (NotImplementedException) { }
		}
		return null;
	}
}
