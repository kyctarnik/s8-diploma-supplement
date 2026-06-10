using Microsoft.EntityFrameworkCore;
using UchetMC.Web.Data.Entities;

namespace UchetMC.Web.Data;

/// <summary>
/// Контекст EF Core для CRUD-операций со справочниками базы «УчётМЦ».
/// Бизнес-правила движения МЦ реализованы на уровне СУБД (процедуры/триггеры)
/// и здесь не дублируются — контекст обеспечивает только доступ к данным.
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Department> Departments => Set<Department>();
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<ResponsiblePerson> ResponsiblePersons => Set<ResponsiblePerson>();
    public DbSet<AssetCategory> Categories => Set<AssetCategory>();
    public DbSet<UnitOfMeasure> Units => Set<UnitOfMeasure>();
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<StorageLocation> StorageLocations => Set<StorageLocation>();
    public DbSet<MaterialAsset> MaterialAssets => Set<MaterialAsset>();
    public DbSet<AssetBalance> Balances => Set<AssetBalance>();
    public DbSet<ReceiptDocument> ReceiptDocuments => Set<ReceiptDocument>();
    public DbSet<ReceiptLine> ReceiptLines => Set<ReceiptLine>();
    public DbSet<InventoryDocument> Inventories => Set<InventoryDocument>();
    public DbSet<InventoryLine> InventoryLines => Set<InventoryLine>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        // Точность денежных и количественных полей (соответствует DDL части 2).
        b.Entity<MaterialAsset>().Property(x => x.BookValue).HasPrecision(12, 2);
        b.Entity<AssetBalance>().Property(x => x.Quantity).HasPrecision(12, 3);
        b.Entity<ReceiptLine>().Property(x => x.Quantity).HasPrecision(12, 3);
        b.Entity<ReceiptLine>().Property(x => x.Price).HasPrecision(12, 2);
        b.Entity<ReceiptLine>().Property(x => x.Amount).HasPrecision(14, 2);
        b.Entity<InventoryLine>().Property(x => x.AccountedQuantity).HasPrecision(12, 3);
        b.Entity<InventoryLine>().Property(x => x.ActualQuantity).HasPrecision(12, 3);
        b.Entity<InventoryLine>().Property(x => x.Variance).HasPrecision(13, 3);

        // Хеш пароля хранится как VARBINARY(256).
        b.Entity<User>().Property(x => x.PasswordHash).HasColumnType("varbinary(256)");

        // Явная привязка навигационных свойств к существующим столбцам внешних ключей,
        // иначе EF Core по соглашению создаёт теневые столбцы вида «КатегорияИД_Категории».
        b.Entity<MaterialAsset>()
            .HasOne(x => x.Category).WithMany().HasForeignKey(x => x.CategoryId);
        b.Entity<MaterialAsset>()
            .HasOne(x => x.Unit).WithMany().HasForeignKey(x => x.UnitId);
        b.Entity<Employee>()
            .HasOne(x => x.Department).WithMany().HasForeignKey(x => x.DepartmentId);
        b.Entity<ResponsiblePerson>()
            .HasOne(x => x.Employee).WithMany().HasForeignKey(x => x.EmployeeId);
        b.Entity<StorageLocation>()
            .HasOne(x => x.Department).WithMany().HasForeignKey(x => x.DepartmentId);
        b.Entity<AssetBalance>()
            .HasOne(x => x.Asset).WithMany().HasForeignKey(x => x.AssetId);
        b.Entity<AssetBalance>()
            .HasOne(x => x.Department).WithMany().HasForeignKey(x => x.DepartmentId);
        b.Entity<ReceiptDocument>()
            .HasOne(x => x.Supplier).WithMany().HasForeignKey(x => x.SupplierId);
        b.Entity<InventoryDocument>()
            .HasOne(x => x.Department).WithMany().HasForeignKey(x => x.DepartmentId);
        b.Entity<InventoryLine>()
            .HasOne(x => x.Asset).WithMany().HasForeignKey(x => x.AssetId);
        b.Entity<User>()
            .HasOne(x => x.Role).WithMany().HasForeignKey(x => x.RoleId);
        b.Entity<User>()
            .HasOne(x => x.Employee).WithMany().HasForeignKey(x => x.EmployeeId);

        // Отключаем каскадное удаление по умолчанию (БД создаётся скриптами, не миграциями).
        foreach (var fk in b.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
            fk.DeleteBehavior = DeleteBehavior.NoAction;

        base.OnModelCreating(b);
    }
}
