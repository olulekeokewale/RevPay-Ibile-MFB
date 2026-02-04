

namespace Acds.Core.AccessManagement.Services
{
	using Acds.Core.AccessManagement.Users;
	using System.Threading.Tasks;

	public interface IUserActivationService
	{
		Task AddUserActivation(UserActivation userActivation);
		Task<bool> ValidateToken(string token);
		Task<UserActivation> GetUserActivationProfile(string token);
		Task<UserActivationResponse> ActivateUserProfile(string userId);
	}
}
