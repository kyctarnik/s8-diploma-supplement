using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.EntityFrameworkCore;
using Dapper;
using UchetMC.Web.Data;
using UchetMC.Web.Models;
using UchetMC.Web.Services;

var builder = WebApplication.CreateBuilder(args);

// --- Представление: Blazor Server ---
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();

// --- Доступ к данным ---
// EF Core (фабрика контекста — безопасно для длительно живущих компонентов Blazor).
builder.Services.AddDbContextFactory<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("УчётМЦ")));
// Dapper/ADO.NET — для вызова хранимых процедур, функций и запросов.
builder.Services.AddSingleton<IDbConnectionFactory, DbConnectionFactory>();

// Сопоставление столбцов результата (русские имена в БД) со свойствами DTO
// (английские имена) по атрибуту [Column].
SqlMapper.SetTypeMap(typeof(BalanceReportRow), new ColumnAttributeTypeMapper<BalanceReportRow>());
SqlMapper.SetTypeMap(typeof(MovementReportRow), new ColumnAttributeTypeMapper<MovementReportRow>());
SqlMapper.SetTypeMap(typeof(VarianceReportRow), new ColumnAttributeTypeMapper<VarianceReportRow>());
SqlMapper.SetTypeMap(typeof(DepreciationReportRow), new ColumnAttributeTypeMapper<DepreciationReportRow>());
SqlMapper.SetTypeMap(typeof(AssetCardRow), new ColumnAttributeTypeMapper<AssetCardRow>());
SqlMapper.SetTypeMap(typeof(AuditEntry), new ColumnAttributeTypeMapper<AuditEntry>());

// --- Аутентификация и авторизация ---
builder.Services.AddScoped<SessionAuthProvider>();
builder.Services.AddScoped<AuthenticationStateProvider>(sp =>
    sp.GetRequiredService<SessionAuthProvider>());
builder.Services.AddAuthorizationCore();

// --- Прикладные сервисы (тонкий слой над серверными объектами СУБД) ---
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<ReferenceService>();
builder.Services.AddScoped<MaterialAssetService>();
builder.Services.AddScoped<MovementService>();
builder.Services.AddScoped<InventoryService>();
builder.Services.AddScoped<ReportService>();

var app = builder.Build();

// --- Конвейер обработки запросов ---
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.MapBlazorHub();
app.MapFallbackToPage("/_Host");

app.Run();
