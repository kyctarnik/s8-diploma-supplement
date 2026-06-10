using Microsoft.EntityFrameworkCore;
using UchetMC.Web.Data;
using UchetMC.Web.Data.Entities;

namespace UchetMC.Web.Services;

/// <summary>
/// Сервис работы со справочниками (CRUD) через EF Core.
/// Используется фабрика контекста (IDbContextFactory), что безопасно для
/// модели Blazor Server, где компоненты живут дольше одного запроса.
/// </summary>
public sealed class ReferenceService
{
    private readonly IDbContextFactory<AppDbContext> _factory;

    public ReferenceService(IDbContextFactory<AppDbContext> factory) => _factory = factory;

    // ---- Универсальные операции CRUD ----

    /// <summary>Возвращает все записи указанной справочной сущности.</summary>
    public async Task<List<T>> ListAsync<T>() where T : class
    {
        await using var db = await _factory.CreateDbContextAsync();
        return await db.Set<T>().AsNoTracking().ToListAsync();
    }

    /// <summary>Добавляет новую запись справочника.</summary>
    public async Task AddAsync<T>(T entity) where T : class
    {
        await using var db = await _factory.CreateDbContextAsync();
        db.Add(entity);
        await db.SaveChangesAsync();
    }

    /// <summary>Обновляет существующую запись справочника.</summary>
    public async Task UpdateAsync<T>(T entity) where T : class
    {
        await using var db = await _factory.CreateDbContextAsync();
        db.Update(entity);
        await db.SaveChangesAsync();
    }

    /// <summary>Удаляет запись справочника.</summary>
    public async Task DeleteAsync<T>(T entity) where T : class
    {
        await using var db = await _factory.CreateDbContextAsync();
        db.Remove(entity);
        await db.SaveChangesAsync();
    }

    // ---- Типизированные выборки для выпадающих списков форм ----

    public async Task<List<Department>> DepartmentsAsync()
    {
        await using var db = await _factory.CreateDbContextAsync();
        return await db.Departments.AsNoTracking().OrderBy(x => x.Name).ToListAsync();
    }

    public async Task<List<ResponsiblePerson>> ActiveResponsiblePersonsAsync()
    {
        await using var db = await _factory.CreateDbContextAsync();
        return await db.ResponsiblePersons.Include(m => m.Employee).AsNoTracking()
            .Where(m => m.IsActive).ToListAsync();
    }

    public async Task<List<MaterialAsset>> MaterialAssetsAsync()
    {
        await using var db = await _factory.CreateDbContextAsync();
        return await db.MaterialAssets.Include(x => x.Category).Include(x => x.Unit)
            .AsNoTracking().OrderBy(x => x.Name).ToListAsync();
    }

    public async Task<List<AssetCategory>> CategoriesAsync()
    {
        await using var db = await _factory.CreateDbContextAsync();
        return await db.Categories.AsNoTracking().OrderBy(x => x.Name).ToListAsync();
    }

    public async Task<List<UnitOfMeasure>> UnitsAsync()
    {
        await using var db = await _factory.CreateDbContextAsync();
        return await db.Units.AsNoTracking().OrderBy(x => x.Name).ToListAsync();
    }

    public async Task<List<Supplier>> SuppliersAsync()
    {
        await using var db = await _factory.CreateDbContextAsync();
        return await db.Suppliers.AsNoTracking().OrderBy(x => x.Name).ToListAsync();
    }

    public async Task<List<StorageLocation>> StorageLocationsAsync()
    {
        await using var db = await _factory.CreateDbContextAsync();
        return await db.StorageLocations.AsNoTracking().OrderBy(x => x.Name).ToListAsync();
    }
}
