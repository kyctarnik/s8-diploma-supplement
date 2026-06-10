using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using UchetMC.Web.Security;

namespace UchetMC.Web.Services;

/// <summary>
/// Поставщик состояния аутентификации для Blazor Server.
/// Текущий пользователь хранится в защищённом хранилище сессии (ProtectedSessionStorage),
/// что позволяет атрибуту [Authorize] и компоненту AuthorizeView гейтить страницы по роли.
/// </summary>
public sealed class SessionAuthProvider : AuthenticationStateProvider
{
	private const string SessionKey = "uchetmc.user";
	private readonly ProtectedSessionStorage _storage;
	private readonly ClaimsPrincipal _anonymous = new(new ClaimsIdentity());

	public SessionAuthProvider(ProtectedSessionStorage storage) => _storage = storage;

	public override async Task<AuthenticationState> GetAuthenticationStateAsync()
	{
		try
		{
			var result = await _storage.GetAsync<UserSession>(SessionKey);
			if (result.Success && result.Value is { } session)
				return new AuthenticationState(CreatePrincipal(session));
		}
		catch
		{
			// На этапе пререндеринга доступ к хранилищу невозможен — считаем анонимом.
		}
		return new AuthenticationState(_anonymous);
	}

	/// <summary>Регистрирует вход пользователя: сохраняет сессию и оповещает UI.</summary>
	public async Task SignInAsync(UserSession session)
	{
		await _storage.SetAsync(SessionKey, session);
		NotifyAuthenticationStateChanged(
			Task.FromResult(new AuthenticationState(CreatePrincipal(session))));
	}

	/// <summary>Завершает сеанс пользователя.</summary>
	public async Task SignOutAsync()
	{
		await _storage.DeleteAsync(SessionKey);
		NotifyAuthenticationStateChanged(
			Task.FromResult(new AuthenticationState(_anonymous)));
	}

	private static ClaimsPrincipal CreatePrincipal(UserSession session)
	{
		var claims = new[]
		{
			new Claim(ClaimTypes.NameIdentifier, session.UserId.ToString()),
			new Claim(ClaimTypes.Name, session.Login),
			new Claim(ClaimTypes.Role, session.Role),
			new Claim("FullName", session.FullName),
			new Claim("EmployeeId", session.EmployeeId.ToString()),
		};
		return new ClaimsPrincipal(new ClaimsIdentity(claims, "UchetMC"));
	}
}
