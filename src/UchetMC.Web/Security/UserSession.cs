namespace UchetMC.Web.Security;

/// <summary>Сведения об аутентифицированном пользователе (хранятся в сессии).</summary>
public sealed class UserSession
{
    public int UserId { get; set; }
    public string Login { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public int EmployeeId { get; set; }
}
