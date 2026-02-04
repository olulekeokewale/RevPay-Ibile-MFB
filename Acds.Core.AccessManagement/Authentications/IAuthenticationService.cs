namespace Acds.Core.AccessManagement.Authentications
{
	public interface IAuthenticationService
	{
		Task<LoginResponse> LoginAsync(string userName, string password);

	}
}
