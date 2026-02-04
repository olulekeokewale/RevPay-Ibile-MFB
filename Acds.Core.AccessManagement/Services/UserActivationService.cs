using Acds.Core.AccessManagement.Data;
using Acds.Core.AccessManagement.Users;

namespace Acds.Core.AccessManagement.Services
{
	public class UserActivationService : IUserActivationService
	{
		private readonly IUserActivationRepository _userActivationRepository;

		public UserActivationService(IUserActivationRepository userActivationRepository)
		{
			this._userActivationRepository = userActivationRepository;
		}

		public async Task<UserActivationResponse> ActivateUserProfile(string userId)
		{
			var response = new UserActivationResponse();

			var activation = await this._userActivationRepository.TableNoTracking.FirstOrDefaultAsync(x => x.UserId == userId && x.Status == 0);
			if (activation == null)
			{
				response.Status = "Failed";
				response.StatusMessage = "Invalid activation request";

			}
			else
			{
				try
				{
					activation.Status = 1;
					activation.Updated = DateTime.UtcNow;
					activation.LastModifiedBy = userId;
					await _userActivationRepository.UpdateAsync(activation);
					//await _userActivationRepository.InsertAsync(userActivation);

					response.Status = "Success";
					response.StatusMessage = "User Activated successfully!";
				}
				catch (Exception ex)
				{

				}
			}


			return response;
		}

		public async Task AddUserActivation(UserActivation userActivation)
		{
			if (userActivation == null)
				throw new ArgumentNullException(nameof(userActivation));
			try
			{
				await _userActivationRepository.InsertAsync(userActivation);
			}
			catch (Exception ex)
			{

			}

		}

		public async Task<UserActivation> GetUserActivationProfile(string token)
		{
			return await this._userActivationRepository.TableNoTracking.FirstOrDefaultAsync(x => x.Token == token);
		}

		public async Task<bool> ValidateToken(string token)
		{
			return await this._userActivationRepository.TableNoTracking.FirstOrDefaultAsync(x => x.Token == token) != null;
		}
	}
}
